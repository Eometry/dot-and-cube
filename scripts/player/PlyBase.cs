using Godot;

public partial class PlyBase : CharacterBody2D
{
	// ===== 导出参数 =====
	[Export] // 初始生成坐标
	protected Vector2 SpawnPoint { get; set; } = new(384f, 384f);
	[Export] // 跳跃持续时间（起跳到落回）
	protected float JumpTime { get; set; } = 0.6f;

	// ===== 内部变量 =====
	protected byte _hp = 3;                 // 生命值
	protected bool _isOffGround = false;    // 是否离地
	protected bool _isInvincible = false;   // 是否无敌
	protected float _invincibleTime = 1.5f; // 伤后无敌持续时间
	protected float _speedMax;              // 最大速率
	protected float _jumpProgress = 0f;     // 跳跃进度，0 为起跳，1 为落回
	protected Tween _hurtTween;             // 受击动画 Tween 对象
	protected AudioListener2D _sndReceiver; // 2D 音效接收器
	protected JumpParticles _jumpParticles; // 跳跃粒子发射器
	protected static readonly Color OPAQUE = new(1, 1, 1, 1);      // 不透明
	protected static readonly Color TRANSPARENT = new(1, 1, 1, 0); // 透明
	protected static readonly Color HURT = new(1, 0.3f, 0.3f, 1);  // 暗红

	public override void _Ready()
	{
		Initialize();
		// 为子节点传参最大速度
		_jumpParticles.GetSpeedMax(_speedMax);
	}

	// 虚方法：初始化（由 _Ready() 调用一次）
	protected virtual void Initialize()
	{
		// 获取子节点 InnerArea 作为受击碰撞箱
		var hurtBox = GetNode<Area2D>("InnerArea");
		hurtBox.AreaEntered += OnPlyHurt;
		// 获取子节点 JumpParticles 作为粒子发射器
		_jumpParticles = GetNode<JumpParticles>("JumpParticles");
		// 移动到出生点
		GlobalPosition = SpawnPoint;
		// 图层
		ZIndex = 511;
	}

	// 方法：处理玩家受击事件
	// BUG：当玩家跳跃后落在 Hazard 判定区域内则无法判定为受伤
	protected void OnPlyHurt(Node area)
	{
		if ((area.Name != "HazardArea") || _isInvincible || _isOffGround) return;
		GD.Print("玩家扣血！！！");
		// 获得 1.5 秒的无敌时间
		_isInvincible = true;
		InvincibleVfx();
		GetTree().CreateTimer(_invincibleTime).Timeout += () => _isInvincible = false;
	}

	// 方法：无敌效果的视觉表现
	private void InvincibleVfx()
	{
		_hurtTween?.Kill();
		_hurtTween = CreateTween();
		for (int i = 0; i < 29; i++)
		{
			_hurtTween.TweenProperty(this, "modulate", TRANSPARENT, 0.025f);
			_hurtTween.TweenProperty(this, "modulate", HURT, 0.025f);
		}
		_hurtTween.TweenProperty(this, "modulate", OPAQUE, 0.05f);
	}

	// 方法：跳跃
	protected void Jump()
	{
		if (_isOffGround) return;
		_isOffGround = true;
		_jumpProgress = 0f;
	}

	// 方法：跳跃的视觉表现
	// 缩放函数 s = 2 − (2p − 1)²，p ∈ [0,1] 为跳跃进度
	// 即 y = −4/t² · (x − t/2)² + 2 的归一化形式：起跳 1 → 最高点 2 → 落回 1
	private void JumpVfx(double delta)
	{
		_jumpProgress += (float)delta / JumpTime;
		if (_jumpProgress >= 1f)
		{
			Scale = Vector2.One;
			_isOffGround = false;
			_jumpParticles.EmitFromPlyVelocity(Velocity);
			return;
		}
		float apexOffset = 2f * _jumpProgress - 1f;      // 离顶点偏移：起跳 -1 → 顶点 0 → 落回 1
		float scaleValue = 2f - apexOffset * apexOffset; // Scale 缩放倍率：1 → 2 → 1
		Scale = Vector2.One * scaleValue;
	}

	// 方法：处理未消费的输入事件
	public override void _UnhandledInput(InputEvent @event)
	{
		if (@event.IsActionPressed("confirm&jump")) OnJumpKey();
	}

	// 虚方法：跳跃键行为
	protected virtual void OnJumpKey()
	{
		// 默认为常规跳跃；PlyPos 覆写为瞬移/跳跃双语义
		Jump();
	}

	public override void _Process(double delta)
	{
		if (_isOffGround) JumpVfx(delta);
	}	
}

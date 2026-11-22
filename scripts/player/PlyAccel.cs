using Godot;

public partial class PlyAccel : PlyBase
{
	// ===== 导出参数 =====
	[Export] // 输入加速度 (px/s²)，必须满足 InputAccel > FrictionAccel
	public float InputAccel { get; set; } = 400f;
	[Export] // 摩擦加速度 (px/s²)，即 μg，其方向与运动方向相反，离地时摩擦为 0
	public float FrictionAccel { get; set; } = 150f;

	protected override void Initialize()
	{
		base.Initialize();
		_speedMax = 400f;
	}

	public override void _PhysicsProcess(double delta)
	{
		// 输入方向
		Vector2 dirInput = Vector2.Zero;
		if (Input.IsActionPressed("ui_left"))  dirInput.X -= 1;
		if (Input.IsActionPressed("ui_right")) dirInput.X += 1;
		if (Input.IsActionPressed("ui_up"))    dirInput.Y -= 1;
		if (Input.IsActionPressed("ui_down"))  dirInput.Y += 1;
		if (Input.IsActionJustPressed("confirm&jump"))  Jump();
		// 向量的归一化（零向量归一化安全返回零，无需特判）
		dirInput = dirInput.Normalized();

		Velocity = ComputeVel(dirInput, delta);
		MoveAndSlide();
	}

	// 方法：计算速度（摩擦 → 加速 → 截断）
	private Vector2 ComputeVel(Vector2 dirInput, double delta)
	{
		// 采用库仑干摩擦加速度模型，触地滑动时摩擦力恒定，方向与速度相反
		// MoveToward 即该模型的精确离散化：每帧恒定削减 |v|，余量不足一步时精确吸附为零
		if (!_isOffGround)
		{
			// 摩擦加速度 a = μg = FrictionAccel，aΔt 即减少的速度
			Velocity = Velocity.MoveToward(Vector2.Zero, FrictionAccel * (float)delta);
		}
		// 加速：方向键提供推力
		Velocity += dirInput * InputAccel * (float)delta;
		// 截断：模长超出上限则强制回归上限，方向保留，满速时输入仅改变方向不增速
		float speed = Velocity.Length();
		if (speed > _speedMax)
		{
			Velocity = Velocity * _speedMax / speed;
		}
		return Velocity;
	}
}
using Godot;

public partial class JumpParticles : GpuParticles2D
{
	// ===== 内部变量 =====
	private ParticleProcessMaterial _particleMaterial;
	private Vector3 _defaultDir;
	private float _speedMax;       // 传参的最大速度
	private bool _isValid = false; // 合法性检查

	// ===== 常量 =====
	private const float INHERIT_VEL_RATIO = 0.25f; // 继承发射器速度的比例
	private const float SPREAD_MIN = 50f;          // 达到速度参考值时的最小角度
	private const float SPREAD_MAX = 180f;         // 速度为 0 时的最大角度
	private const float K = 2.5f;                  // 映射函数的 tanh 过渡陡峭度
	private const float SPEED_EPSILON = 0.01f;     // 视为零速的阈值

	public override void _Ready()
	{
		if (ProcessMaterial is not ParticleProcessMaterial sourceMaterial)
		{
			GD.PushError("粒子节点未配置 ParticleProcessMaterial。");
			return;
		}

		// 创建独立材质，避免运行时修改影响其他共享该材质的粒子节点
		_particleMaterial = (ParticleProcessMaterial)sourceMaterial.Duplicate();
		ProcessMaterial = _particleMaterial;

		// 缓存场景中配置的默认发射方向
		_defaultDir = _particleMaterial.Direction;

		// 强制设置继承比例
		_particleMaterial.InheritVelocityRatio = INHERIT_VEL_RATIO;

		_isValid = true;
	}

	// 方法：初始化速度参考值，由 PlyBase 在子类 Initialize() 完成后调用
	public void SetSpeedMax(float speedMax)
	{
		if (speedMax <= 0f)
		{
			GD.PrintErr("_speedMax 传参异常，请检查父节点的 _speedMax。");
			_speedMax = 0f;
			return;
		}
		_speedMax = speedMax;
	}

	// 方法：根据落地时玩家速度调整粒子参数并发射
	public void EmitFromPlyVelocity(Vector2 plyVel)
	{
		if (!_isValid) return;

		float speed = plyVel.Length();
		float speedProg = _speedMax > 0f
			? Mathf.Clamp(speed / _speedMax, 0f, 1f)
			: 0f;

/* 
tanh 映射：v = 0 时 θ = 180°，v >= _speedMax 时 θ = 50°
θ(v) = A - B × tanh(K(2x - 1)) / tanh(K)
其中 A = (θMax + θMin) / 2，B = (θMax - θMin) / 2，x = clamp(v / _speedMax, 0, 1)
*/
		float spreadMid = (SPREAD_MAX + SPREAD_MIN) * 0.5f;
		float spreadHalfRange = (SPREAD_MAX - SPREAD_MIN) * 0.5f;
		_particleMaterial.Spread =
			spreadMid
			- spreadHalfRange
			* Mathf.Tanh(K * (2f * speedProg - 1f))
			/ Mathf.Tanh(K);

		if (speed > SPEED_EPSILON)
		{
			// 粒子脚本是普通子节点，会继承玩家旋转。
			// 将世界空间中与玩家速度相反的方向转为发射器局部方向。
			Vector2 dirWorld = -plyVel / speed;
			Vector2 dirLocal = GlobalTransform.BasisXformInv(dirWorld).Normalized();

			_particleMaterial.Direction = new Vector3(dirLocal.X, dirLocal.Y, 0f);
		}
		else
		{
			// 零速时恢复材质初始方向，避免沿用上一次发射的动态方向
			_particleMaterial.Direction = _defaultDir;
		}

		Restart();
	}
}

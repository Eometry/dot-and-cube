using Godot;

public partial class DotSpiral : DotBase
{
	// ===== 导出参数 =====
	[Export] // 中心
	public Vector2 Center { get; set; } = new(256f, 256f);
	[Export] // 螺距，2aπ
	public float SpiralPitch { get; set; } = 64f;
    [Export] // 旋数，非整数部分即不完整的一旋
    public float SpiralTurns { get; set; } = 3.5f;
    [Export] // 平均每圈周期
    public float AverageSpiralPeriod { get; set; } = 3.5f;
	[Export(PropertyHint.Range, "-180.0, 180.0, 0.1")] // 初始角度（角度制）
    public float RotationDeg { get; set; } = 90f;
	[Export(PropertyHint.Range, "0.0,1.0,0.01")] // 初始进度
    public float InitProg { get; set; } = 0f;
	public enum RotationDirs
    {
        Clockwise,
        Counterclockwise
    }
    [Export] // 转动方向
    public RotationDirs RotationDir { get; set; } = RotationDirs.Counterclockwise;

	// ===== 内部变量 =====
	private float _initTheta;   // 初始 θ 角（弧度制）
	private float _fullTheta;   // 满偏 θ 角（弧度制）
	private float _thetaFactor; // θ 系数，即 r = aθ 中的 a

	protected override void Initialize()
	{
		if (SpiralPitch <= 0.01f)
		{
			GD.PrintErr($"{Name} 的螺距必须大于 0。");
			return;
		}
		if (SpiralTurns <= 0.01f)
		{
			GD.PrintErr($"{Name} 的旋数必须大于 0。");
			return;
		}
		if (AverageSpiralPeriod <= 0.01f)
		{
			GD.PrintErr($"{Name} 的平均每圈周期必须大于 0。");
			return;
		}
		if (InitProg < 0f)
		{
			GD.PrintErr($"{Name} 的初始进度必须大于 0。");
			return;
		}
		_isValid = true;
		
		// 向外旋 → 向内旋，周期需乘以 2
		_period = SpiralTurns * AverageSpiralPeriod * 2f;
		// 计算初始 θ 角
		_initTheta = Mathf.DegToRad(RotationDeg);
		// 计算满偏 θ 角
		_fullTheta = SpiralTurns * Mathf.Tau;
		// 由 r = aθ 的螺距为 2aπ 推导而来
		_thetaFactor = SpiralPitch / Mathf.Tau;

		UpdatePosition();
	}

	protected override void UpdatePosition()
	{
		float timeScale = (float)(_time / _period);
		timeScale += InitProg;
		if (timeScale > 1f) timeScale %= 1f;
		// 实时进程（归一化）
		float sinValue = Mathf.Sin(Mathf.Pi * timeScale);
		float prog = sinValue * sinValue;
		// 计算 θ 角
		float theta = prog * _fullTheta;
		if (RotationDir == RotationDirs.Counterclockwise) theta = -theta;
		// 计算半径
		float radius = _thetaFactor * theta;
		Vector2 dir = Vector2.FromAngle(theta + _initTheta);

		GlobalPosition = Center + radius * dir;
	}
}

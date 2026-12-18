using Godot;

public partial class DotSpiral : DotBase
{
	// ===== 导出参数 =====
	[Export] // 中心
	public Vector2 Center { get; set; } = new(256f, 256f);
	[Export] // 螺距
	public float SpiralDist { get; set; } = 64f;
    [Export] // 旋数，非整数部分即不完整的一旋
    public float SpiralCount { get; set; } = 3.5f;
    [Export] // 每圈周期
    public float SpiralPeriod { get; set; } = 3.5f;
	[Export(PropertyHint.Range, "-180.0, 180.0, 0.1")] // 初始角度（角度制）
    public float InitAngleDeg { get; set; } = 90f;
	[Export(PropertyHint.Range, "0.0,1.0,0.01")] // 初始进度
    public float InitProg { get; set; } = 0f;
	public enum RotationDirs
    {
        Clockwise,
        Counterclockwise
    }
    [Export] // 转动方向
    public RotationDirs RotationDirection { get; set; } = RotationDirs.Counterclockwise;
	[Export] // 是否为非线性进程
	public bool NonlinearProg { get; set; } = false;

	// ===== 内部变量 =====
	private float _initTheta;   // 初始 θ 角（弧度制）
	private float _fullTheta;   // 满偏 θ 角（弧度制）
	private float _thetaFactor; // θ 系数，即 r = aθ 中的 a

	protected override void Initialize()
	{
		if (SpiralCount <= 0.01f)
		{
			GD.PrintErr("错误：旋数必须大于 0。");
			return;
		}
		if (SpiralPeriod <= 0.01f)
		{
			GD.PrintErr("错误：每圈周期必须大于 0。");
			return;
		}
		_isValid = true;
		
		_period = SpiralCount * SpiralPeriod;
		_initTheta = Mathf.DegToRad(InitAngleDeg);
		_fullTheta = SpiralCount * Mathf.Tau;

		_thetaFactor = SpiralDist / Mathf.Tau;
	}

	protected override void UpdatePosition()
	{
		float timeScale = (float)(_time / _period);
		timeScale += InitProg;
		if (timeScale > 1f) timeScale %= 1f;
		// 实时进程（归一化）
		float prog;
		switch (NonlinearProg)
		{
			case false:
				prog = 1f - Mathf.Abs(2f * timeScale - 1f);
			break;
			case true:
				float sinValue = Mathf.Sin(Mathf.Pi * timeScale);
				prog = sinValue * sinValue;
			break;
		}
		if (prog > 1f) prog %= 1f;
		float theta = prog * _fullTheta + _initTheta;
		if (RotationDirection == RotationDirs.Counterclockwise) theta = -theta;
		float radius = _thetaFactor * theta;
		Vector2 dir = Vector2.FromAngle(theta);
		GlobalPosition = Center + radius * dir;
	}
}

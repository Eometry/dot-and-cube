using Godot;

public partial class DotSprial : DotBase
{
	// ===== 导出参数 =====
	[Export] // 螺距
	public float SpiralDist { get; set; } = 64f;
    [Export] // 旋数
    public float SpiralCount { get; set; } = 3.5f;
    [Export] // 每圈周期
    public float SprialPeriod { get; set; } = 1.8f;
	[Export(PropertyHint.Range, "-180.0, 180.0, 0.1")] // 初始角度（角度制）
    public float InitialAngleDeg { get; set; } = 0f;
	[Export(PropertyHint.Range, "0.0,1.0,0.01")] // 初始进度
    public float InitialProg { get; set; } = 0f;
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
	private float _initialTheta;
	private float _转速;
	private float _radius;

	protected override void Initialize()
	{
		if (SpiralCount <= 0.01f)
		{
			GD.PrintErr("错误：旋数必须大于 0。");
			return;
		}
		if (SprialPeriod <= 0.01f)
		{
			GD.PrintErr("错误：每圈周期必须大于 0。");
			return;
		}
		_isValid = true;
		
		_period = SpiralCount * SprialPeriod;
		_initialTheta = Mathf.DegToRad(InitialAngleDeg);
	}

	protected override void UpdatePosition()
	{
		float prog = 1;
		float theta = (float)(_initialTheta + _转速 * _time);
		GlobalPosition = Vector2.Zero;
	}
}

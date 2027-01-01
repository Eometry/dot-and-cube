using Godot;

public partial class DotPow : DotBase
{
	// ===== 导出参数 =====
	[Export(PropertyHint.Range, "2,7,1")] // 幂函数次数
	public int Power { get ; set; } = 3;
	[Export] // 运动时间
	public float MoveTime { get; set; } = 0.75f;
    [Export] // 停顿时间
    public float WaitTime { get; set; } = 0.5f;
	public enum PathModes
	{
		ClosedLoop,
		BackAndForth
	}
	[Export] // 路径模式
	public PathModes PathMode { get; set; } = PathModes.ClosedLoop;

	[Export] // 路径点坐标
	public Vector2[] Waypoints { get; set; } =
	{
		new(350f, 200f),
		new(200f, 459.81f),
		new(500f, 459.81f)
	};

	// ===== 内部变量 =====
	private int _totalSeg;      // 总径段数，等于数组 Waypoints 的元素个数
	private int _halfTotalSeg;  // _totalSeg 的一半，仅应用于 BackAndForth 下 start/end-point 的分段计算
	private float _invMoveTime; // 预计算 MoveTime 的倒数
	private float _stepTime;    // 每步（径段）时间，等于 MoveTime + WaitTime
	private float _powScale;    // 预计算幂 Mathf.Pow(2, Power - 1)

	protected override void Initialize()
	{
		if (Waypoints.Length < 2)
		{
			GD.PrintErr($"{Name} 至少需要 2 个路径点坐标。");
			return;
		}
		if (MoveTime <= 0.01f || WaitTime < 0f)
		{
			GD.PrintErr($"{Name} 的移动时间或停顿时间必须大于 0。");
			return;
		}
		_isValid = true;

		_totalSeg = PathMode == PathModes.ClosedLoop
    		? Waypoints.Length
    		: 2 * (Waypoints.Length - 1);
		_halfTotalSeg = _totalSeg / 2;
		_stepTime = MoveTime + WaitTime;
		_period = _stepTime * _totalSeg;

		_powScale = Mathf.Pow(2, Power - 1);
		_invMoveTime = 1.0f / MoveTime;

		if (_isValid) GlobalPosition = Waypoints[0];
	}

	// 方法：快速幂
	private float FastPow(float x)
	{
		float x2 = x * x;
		return Power switch
		{
			2 => x2,
			3 => x2 * x,
			4 => x2 * x2,
			5 => x2 * x2 * x,
			6 => x2 * x2 * x2,
			7 => x2 * x2 * x2 * x,
			_ => Mathf.Pow(x, Power)
		};
	}

    protected override void UpdatePosition()
    {
		// 首先更新当前径段索引，动点处于 Waypoints[i] 与 Waypoints[i + 1] 的径段上
		int currentSegIdx = (int)(_time / _stepTime);
		//径段内归一化时间（大于 1 时即处于 WaitTime）
		float segTime = (float)_time - _stepTime * currentSegIdx;
		// 钳制边界点
		if (currentSegIdx >= _totalSeg)
		{
			currentSegIdx = 0;
			segTime = 0f;
		}

		// 插值端点
		(Vector2 startpoint, Vector2 endpoint) = PathMode switch
		{
			PathModes.ClosedLoop => currentSegIdx != _totalSeg - 1
				? (Waypoints[currentSegIdx], Waypoints[currentSegIdx + 1])
				: (Waypoints[currentSegIdx], Waypoints[0]),
			PathModes.BackAndForth => currentSegIdx <= _halfTotalSeg - 1
				? (Waypoints[currentSegIdx], Waypoints[currentSegIdx + 1])
				: (Waypoints[_totalSeg - currentSegIdx], Waypoints[_totalSeg - 1 - currentSegIdx]),
			_ => (Vector2.Zero, Vector2.Zero)
		};
/*
插值比例 segProg 为三段分段函数 s(t)，其中 s 为segProg，t 为 segTime / MoveTime，n 为 Power：
       ┌ 2ⁿ⁻¹ × tⁿ,         0 ≤ t ≤ 0.5
s(t) = │ 1 - 0.5 (2 - 2t)ⁿ, 0.5 < t ＜ 1
       └ 1,                 t ≥ 1
*/
		float segProg;
		if (segTime <= 0.5f * MoveTime)
		{
    		segProg = _powScale * FastPow(segTime * _invMoveTime);
		}
		else if (segTime >= MoveTime)
		{
		    segProg = 1.0f;
		}
		else
		{
		    segProg = 1.0f - FastPow(2.0f - 2.0f * segTime * _invMoveTime) * 0.5f;
		}

		GlobalPosition = startpoint.Lerp(endpoint, segProg);
    }
}

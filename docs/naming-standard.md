# 命名规范 Naming Standard

## 一、缩写 Abbreviation
缩写通常适用于复合单词的变量或对象命名；对于不常用且长度较短的单个单词，优先考虑使用完整单词。

### 1. 对象名称 Objects
| Abbr. | Full Term | 含义 |
| :--- | :--- | :--- |
| `ply` | player | 玩家 |
| `lv` | level | 关卡 |

### 2. 核心名词 Core Nouns
| Abbr. | Full Term | 含义 |
| :--- | :--- | :--- |
| `dir` | direction | 方向/方向向量 |
| `dist` | distance | 距离 |
| `idx` | index | 索引 |
| `prog` | progress | 进度 |
| `pos` | position | 空间位置 |
| `vel` | velocity | 速度 |
| `accel` | acceleration | 加速度 |
| `seg` | segment | 线段 |
| `col` | collision | 碰撞（体积） |
| `rng` | random number generator | 随机数生成器 |

### 3. 修饰词 Modifiers
| Abbr. | Full Term | 含义 |
| :--- | :--- | :--- |
| `min` | minimum | 最小值 |
| `max` | maximum | 最大值 |
| `neg` | negative | 取反/负值 |
| `abs` | absolute | 绝对值 |
| `inv` | inverse | 倒数 |
| `log` | logarithm | 对数 |
| `ln` | natural logarithm | 自然对数 |
| `exp` | exponential | 指数 |
| `pow` | power | 幂 |
| `acc` | accumulated | 累计量 |
| `init` | initial | 初始 |

### 4. 单位与量纲 Units & Dimensions
| Abbr. | Full Term | 含义 |
| :--- | :--- | :--- |
| `deg` | degree | 角度制 |
| `rad` | radian | 弧度制 |
| `px` | pixel | 像素 |
| `db` | decibel | 分贝 |

## 二、资源前缀 Resource Prefixes

### 1. 音频资源 Audio Resources
| Abbr. | Full Term | 含义 |
| :--- | :--- | :--- |
| `mus` | music | 游戏音乐 |
| `snd` | sound | 音效 |
| `vox` | voice | 语音音效 |

### 2. 美术资源 Artwork Resources
| Abbr. | Full Term | 含义 |
| :--- | :--- | :--- |
| `bg` | background | 背景 |
| `tm` | tilemap | 地块 |

## 三、字符大小写规范 Casing Conventions

| Object | Casing | Example |
| :--- | :--- | :--- |
| 类 | `PascalCase` | `class DotBase` |
| 方法 | `PascalCase` | `void UpdateSegIdx()` |
| Godot 内置虚方法 | `_PascalCase` | `override void _Ready()` |
| 导出属性 | `PascalCase` | `[Export] public float Speed` |
| 节点 | `PascalCase` | `Sprite2D CubeSprite` |
| 局部变量 | `camelCase` | `int currentSegIdx` |
| 参数 | `camelCase` | `double delta` |
| 私有字段 | `_camelCase` | `private float[] _accTimes` |
| 常量 | `UPPER_CASE` | `const float INV_LN2` |
| 静态只读对象 | `UPPER_CASE` | `static readonly Color TRANSPARENT` |
| 文件夹 | `snake_case` | `scripts/` |
| 场景文件 | `snake_case` | `test_room.tscn` |
| 资源文件 | `snake_case` | `snd_explosion.wav` |

注：常量采用 UPPER_CASE 是笔者的个人偏好，有意偏离 .NET 惯例。

## 四、代码书写建议 Code Suggestions

### 1. 大括号风格

全局采用 Allman 风格，即大括号独立成行。

```csharp
protected void ThisIsAMethod(int x, bool isValid)
{
    // Method Body
}
```

### 2. 单语句 if 省略大括号

若 `if` 后为较短的单语句，省略大括号并与 `if` 同行。

```csharp
if (_isValid) GlobalPosition = Waypoints[0];
```

### 3. 自动属性同行书写

属性声明后的 `{ get; set; }` 与属性声明写在同一行。

```csharp
public float Speed { get; set; } = 150f;
```

### 4. 长句换行

过长的语句可考虑换行，续行须缩进一级以表示语句未结束。三元运算符建议在 `?` 和 `:` 处换行。

```csharp
int tableSize = PathMode == PathModes.ClosedLoop
    ? Waypoints.Length + 1
    : Waypoints.Length;
```

### 5. 枚举与 switch 的尾项逗号

枚举成员与 switch 表达式的最后一项**不加**逗号。

```csharp
public enum PathModes
{
    ClosedLoop,
    BackAndForth
}
```
```csharp
return Power switch
{
    2 => x * x,
    3 => x * x * x,
    4 => x * x * x * x,
    _ => Mathf.Pow(x, Power)
};
```

### 6. case-break 缩进

`break;` 与所属 `case` 保持同一缩进层级，`case` 内部的语句在此基础上再缩进一级。

```csharp
switch (PathMode)
{
    case PathModes.BackAndForth:
        _timeForward = _accDist / Speed;
        _period = _timeForward * 2f;
    break;
}
```

所有 Hazard 类的危险判定碰撞箱的 Area2D 节点均需要命名为 HazardArea。

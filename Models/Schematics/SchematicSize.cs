namespace PCL.Core.Models.Schematics;

/// <summary>
/// 统一的尺寸描述
/// </summary>
public record SchematicSize(int X, int Y, int Z)
{
    /// <summary>
    /// 体积计算
    /// </summary>
    public long Volume => (long)X * Y * Z;
    
    /// <summary>
    /// 转换为字符串表示
    /// </summary>
    /// <returns>格式化的尺寸字符串</returns>
    public override string ToString() => $"{X} × {Y} × {Z}";
    
    /// <summary>
    /// 零尺寸实例
    /// </summary>
    public static SchematicSize Zero => new(0, 0, 0);
}

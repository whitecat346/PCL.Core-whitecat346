using System;

namespace PCL.Core.Models.Schematics;

/// <summary>
/// 统一的原理图元数据记录
/// </summary>
public record SchematicInfo(
    string FilePath,
    SchematicFormat Format,
    string Name,
    string? Description,
    string? Author,
    SchematicSize Size,
    int? TotalBlocks,
    int? RegionCount,
    TimeSpan? TimeSinceCreation,
    int? DataVersion
)
{
    /// <summary>
    /// 检查是否为有效的原理图
    /// </summary>
    public bool IsValid => Size.Volume > 0;
}

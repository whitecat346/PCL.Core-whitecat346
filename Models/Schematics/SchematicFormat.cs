namespace PCL.Core.Models.Schematics;

/// <summary>
/// 定义原理图/结构文件的格式类型
/// </summary>
public enum SchematicFormat
{
    /// <summary>
    /// 未知格式
    /// </summary>
    Unknown,
    /// <summary>
    /// .litematic (Litematica)
    /// </summary>
    Litematic,
    /// <summary>
    /// .schem (Sponge / WorldEdit newer)
    /// </summary>
    Sponge,
    /// <summary>
    /// .schematic (MCEdit / WorldEdit older)
    /// </summary>
    Classic,
    /// <summary>
    /// .nbt (Minecraft Internal Structure)
    /// </summary>
    VanillaStructure
}

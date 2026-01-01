using System;

namespace PCL.Core.Models;

/// <summary>
/// 组件类型枚举
/// </summary>
public enum CompType
{
    /// <summary>
    /// 允许任意种类，或种类未知。
    /// </summary>
    Any = -1,
    /// <summary> 
    /// Mod。
    /// </summary>
    Mod = 0,
    /// <summary>
    /// 整合包。
    /// </summary>
    ModPack = 1,
    /// <summary>
    /// 资源包。
    /// </summary>
    ResourcePack = 2,
    /// <summary>
    /// 光影包。
    /// </summary>
    Shader = 3,
    /// <summary>
    /// CurseForge：数据包。
    /// Modrinth：数据包，或数据包与 Mod 的混合。
    /// </summary>
    DataPack = 4,
    /// <summary>
    /// 服务端插件。
    /// </summary>
    Plugin = 5,
    /// <summary>
    /// 投影原理图。
    /// </summary>
    Schematic = 6,
    /// <summary>
    /// 世界。
    /// </summary>
    World = 7
}

/// <summary>
/// 模组加载器类型枚举
/// </summary>
public enum CompLoaderType
{
    /// <summary>
    /// 模组加载器
    /// </summary>
    Any = 0,
    /// <summary>
    /// 模组加载器
    /// </summary>
    Forge = 1,
    /// <summary>
    /// 模组加载器
    /// </summary>
    LiteLoader = 3,
    /// <summary>
    /// 模组加载器
    /// </summary>
    Fabric = 4,
    /// <summary>
    /// 模组加载器
    /// </summary>
    Quilt = 5,
    /// <summary>
    /// 模组加载器
    /// </summary>
    NeoForge = 6,
    /// <summary>
    /// 材质包
    /// </summary>
    Minecraft = 7,
    /// <summary>
    /// 光影包
    /// </summary>
    Canvas = 8,
    /// <summary>
    /// 光影包
    /// </summary>
    Iris = 9,
    /// <summary>
    /// 光影包
    /// </summary>
    OptiFine = 10,
    /// <summary>
    /// 光影包
    /// </summary>
    Vanilla = 11,
    /// <summary>
    /// LabyMod 客户端
    /// </summary>
    LabyMod = 12
}

/// <summary>
/// 组件来源类型枚举
/// </summary>
[Flags]
public enum CompSourceType
{
    /// <summary>
    /// CurseForge
    /// </summary>
    CurseForge = 1,
    /// <summary>
    /// Modrinth
    /// </summary>
    Modrinth = 2,
    /// <summary>
    /// 任意来源
    /// </summary>
    Any = CurseForge | Modrinth
}

/// <summary>
/// 搜索结果排序方式枚举
/// </summary>
public enum CompSortType
{
    /// <summary>
    /// 默认
    /// </summary>
    Default = 1,
    /// <summary>
    /// 相关性 (CurseForge Name (4) / Modrinth relevance)
    /// </summary>
    Relevance = 2,
    /// <summary>
    /// 下载量 (CurseForge TotalDownloads (6) / Modrinth downloads)
    /// </summary>
    Downloads = 3,
    /// <summary>
    /// 关注量 (CurseForge Popularity (2) / Modrinth follows)
    /// </summary>
    Follows = 4,
    /// <summary>
    /// 最新发布 (CurseForge ReleasedDate (11) / Modrinth newest)
    /// </summary>
    Newest = 5,
    /// <summary>
    /// 最近更新 (CurseForge LastUpdated (3) / Modrinth updated)
    /// </summary>
    Updated = 6
}

/// <summary>
/// 本地文件状态枚举
/// </summary>
public enum LocalFileStatus
{
    /// <summary>
    /// 正常
    /// </summary>
    Fine = 0,
    /// <summary>
    /// 已禁用
    /// </summary>
    Disabled = 1,
    /// <summary>
    /// 不可用
    /// </summary>
    Unavailable = 2
}

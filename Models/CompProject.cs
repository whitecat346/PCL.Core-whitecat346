using System.Collections.Generic;

namespace PCL.Core.Models;

/// <summary>
/// 网络项目信息
/// </summary>
public record CompProject
{
    /// <summary>
    /// 该工程信息来自 CurseForge 还是 Modrinth。
    /// </summary>
    public bool FromCurseForge { get; init; }
    
    /// <summary>
    /// 工程的种类。
    /// 由于 Modrinth 混合使用 Mod 和数据包，结果不一定准确。
    /// </summary>
    public CompType Type { get; init; }
    
    /// <summary>
    /// 工程的短名。例如 technical-enchant。
    /// </summary>
    public required string Slug { get; init; }
    
    /// <summary>
    /// CurseForge 工程的数字 ID。Modrinth 工程的乱码 ID。
    /// </summary>
    public required string Id { get; init; }
    
    /// <summary>
    /// CurseForge 文件列表的数字 ID。Modrinth 工程的此项无效。
    /// </summary>
    public required List<int> CurseForgeFileIds { get; init; }
    
    /// <summary>
    /// 原始的英文名称。
    /// </summary>
    public required string RawName { get; init; }
    
    /// <summary>
    /// 英文描述。
    /// </summary>
    public required string Description { get; init; }
    
    /// <summary>
    /// 来源网站的工程页面网址。确保格式一定标准。
    /// CurseForge：https://www.curseforge.com/minecraft/mc-mods/jei
    /// Modrinth：https://modrinth.com/mod/technical-enchant
    /// </summary>
    public required string Website { get; init; }
    
    /// <summary>
    /// 最后一次更新的时间。可能为 null。
    /// </summary>
    public System.DateTime? LastUpdate { get; init; }
    
    /// <summary>
    /// 下载量计数。注意，该计数仅为一个来源，无法反应两边加起来的下载量！
    /// </summary>
    public int DownloadCount { get; init; }
    
    /// <summary>
    /// 支持的 Mod 加载器列表。可能为空。
    /// </summary>
    public required List<CompLoaderType> ModLoaders { get; init; }
    
    /// <summary>
    /// 描述性标签的内容。已转换为中文。
    /// </summary>
    public required List<string> Tags { get; init; }
    
    /// <summary>
    /// Logo 图片的下载地址。若为 null 则没有。
    /// </summary>
    public string? LogoUrl { get; init; }
    
    /// <summary>
    /// 游戏大版本列表。例如：18, 16, 15……
    /// </summary>
    public required List<int> GameVersions { get; init; }
    
    /// <summary>
    /// MC 百科的页面 ID。若为 0 则没有。
    /// </summary>
    public int WikiId { get; init; }
    
    /// <summary>
    /// 翻译后的中文名。若数据库没有则等同于 RawName。
    /// </summary>
    public required string TranslatedName { get; init; }
    
    /// <summary>
    /// 中文描述。若为 null 则没有。
    /// </summary>
    public string? ChineseDescription { get; init; }
}

using System.Collections.Generic;

namespace PCL.Core.Models;

/// <summary>
/// 网络文件信息
/// </summary>
public record CompFile
{
    /// <summary>
    /// 该文件信息来自 CurseForge 还是 Modrinth。
    /// </summary>
    public bool FromCurseForge { get; init; }
    
    /// <summary>
    /// 该文件是否可用。
    /// </summary>
    public bool Available { get; init; }
    
    /// <summary>
    /// 文件的 ID。
    /// </summary>
    public required string Id { get; init; }
    
    /// <summary>
    /// 文件的名称。
    /// </summary>
    public required string Name { get; init; }
    
    /// <summary>
    /// 文件的下载链接。
    /// </summary>
    public required string Url { get; init; }
    
    /// <summary>
    /// 文件的 SHA1 哈希值。
    /// </summary>
    public string? Sha1 { get; init; }
    
    /// <summary>
    /// 文件的 MD5 哈希值。
    /// </summary>
    public string? Md5 { get; init; }
    
    /// <summary>
    /// 文件的大小（字节）。
    /// </summary>
    public long Size { get; init; }
    
    /// <summary>
    /// 文件的发布时间。
    /// </summary>
    public System.DateTime Published { get; init; }
    
    /// <summary>
    /// 文件支持的游戏版本。
    /// </summary>
    public required List<string> GameVersions { get; init; }
    
    /// <summary>
    /// 文件支持的 Mod 加载器。
    /// </summary>
    public required List<CompLoaderType> ModLoaders { get; init; }
    
    /// <summary>
    /// 该文件所属的项目。
    /// </summary>
    public required CompProject Project { get; init; }
}

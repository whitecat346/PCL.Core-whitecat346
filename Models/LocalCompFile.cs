using System.Collections.Generic;

namespace PCL.Core.Models;

/// <summary>
/// 本地文件信息
/// </summary>
public record LocalCompFile
{
    /// <summary>
    /// 资源的文件的地址。
    /// </summary>
    public required string Path { get; init; }
    
    /// <summary>
    /// 是否为文件夹项。
    /// </summary>
    public bool IsFolder { get; init; }
    
    /// <summary>
    /// Mod 资源的完整路径，去除最后的 .disabled 和 .old。
    /// </summary>
    public required string RawPath { get; init; }
    
    /// <summary>
    /// 资源的完整文件名。
    /// </summary>
    public required string FileName { get; init; }
    
    /// <summary>
    /// Mod 资源的完整文件名，去除最后的 .disabled 和 .old。
    /// </summary>
    public required string RawFileName { get; init; }
    
    /// <summary>
    /// 资源的状态。对于 Mod 有 Disabled
    /// </summary>
    public LocalFileStatus State { get; init; }
    
    /// <summary>
    /// Mod 的名称。若不可用则为 ModID 或无扩展的文件名。
    /// </summary>
    public required string Name { get; init; }
    
    /// <summary>
    /// Mod 的描述信息。
    /// </summary>
    public string? Description { get; init; }
    
    /// <summary>
    /// 文件类型标签。
    /// </summary>
    public required List<string> Tags { get; init; }
    
    /// <summary>
    /// Mod 的版本，不保证符合版本格式规范。
    /// </summary>
    public string? Version { get; init; }
    
    /// <summary>
    /// 用于依赖检查的 ModID。
    /// </summary>
    public string? ModId { get; init; }
    
    /// <summary>
    /// 其他可能的 ModID。
    /// </summary>
    public required List<string> PossibleModId { get; init; }
    
    /// <summary>
    /// Mod 的主页。
    /// </summary>
    public string? Url { get; init; }
    
    /// <summary>
    /// Mod 的作者列表。
    /// </summary>
    public string? Authors { get; init; }
    
    /// <summary>
    /// Mod 图标路径。
    /// </summary>
    public string? Logo { get; init; }
    
    /// <summary>
    /// 依赖项，其中包括了 Minecraft 的版本要求。格式为 ModID - VersionRequirement，若无版本要求则为 null。
    /// </summary>
    public required Dictionary<string, string> Dependencies { get; init; }
    
    /// <summary>
    /// Mod 文件是否可被正常读取。
    /// </summary>
    public bool IsFileAvailable { get; init; }
    
    /// <summary>
    /// Mod 文件出错的原因。若无错误，则为 null。
    /// </summary>
    public string? FileUnavailableReason { get; init; }
    
    /// <summary>
    /// 关联的网络项目信息。
    /// </summary>
    public CompProject? RelatedProject { get; init; }
    
    /// <summary>
    /// 关联的网络文件信息。
    /// </summary>
    public CompFile? RelatedFile { get; init; }
}

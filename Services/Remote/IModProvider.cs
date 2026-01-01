using System.Collections.Generic;
using System.Threading; 
using System.Threading.Tasks;
using PCL.Core.Models;

namespace PCL.Core.Services.Remote;

/// <summary>
/// Mod提供器接口
/// </summary>
public interface IModProvider
{
    /// <summary>
    /// 提供器名称
    /// </summary>
    string Name { get; }
    
    /// <summary>
    /// 提供器标识符
    /// </summary>
    string Identifier { get; }
    
    /// <summary>
    /// 搜索Mod
    /// </summary>
    /// <param name="query">搜索关键词</param>
    /// <param name="compType">组件类型</param>
    /// <param name="loaderType">加载器类型</param>
    /// <param name="sortType">排序类型</param>
    /// <param name="gameVersion">游戏版本</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>搜索结果列表</returns>
    Task<List<CompProject>> SearchModsAsync(
        string query,
        CompType compType = CompType.Any,
        CompLoaderType loaderType = CompLoaderType.Any,
        CompSortType sortType = CompSortType.Default,
        int gameVersion = -1,
        CancellationToken cancellationToken = default);
    
    /// <summary>
    /// 获取Mod详情
    /// </summary>
    /// <param name="projectId">项目ID</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>Mod详情</returns>
    Task<CompProject> GetModDetailsAsync(string projectId, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// 获取Mod文件列表
    /// </summary>
    /// <param name="projectId">项目ID</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>Mod文件列表</returns>
    Task<List<CompFile>> GetModFilesAsync(string projectId, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// 获取特定文件详情
    /// </summary>
    /// <param name="projectId">项目ID</param>
    /// <param name="fileId">文件ID</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>文件详情</returns>
    Task<CompFile> GetFileDetailsAsync(string projectId, string fileId, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// 通过哈希值查找文件
    /// </summary>
    /// <param name="hash">文件哈希值</param>
    /// <param name="hashType">哈希类型</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>文件详情，若没有找到则返回null</returns>
    Task<CompFile?> FindFileByHashAsync(string hash, string hashType, CancellationToken cancellationToken = default);
}

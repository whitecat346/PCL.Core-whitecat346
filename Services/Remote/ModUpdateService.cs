using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using PCL.Core.Logging;
using PCL.Core.Models;
using PCL.Core.Services.Local;
using PCL.Core.Utils.Hash;

namespace PCL.Core.Services.Remote;

/// <summary>
/// Mod更新服务
/// </summary>
public class ModUpdateService
{
    private const string ModuleName = nameof(ModUpdateService);
    private readonly IEnumerable<IModProvider> _modProviders;
    
    /// <summary>
    /// 初始化 <see cref="ModUpdateService"/> 类的新实例
    /// </summary>
    /// <param name="modProviders">Mod提供器列表</param>
    public ModUpdateService(IEnumerable<IModProvider> modProviders)
    {
        _modProviders = modProviders;
    }
    
    /// <summary>
    /// 检查本地Mod是否有更新
    /// </summary>
    /// <param name="localMod">本地Mod文件</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>更新信息，若没有更新则返回null</returns>
    public async Task<CompFile?> CheckForUpdatesAsync(LocalCompFile localMod, CancellationToken cancellationToken = default)
    {
        try
        {
            LogWrapper.Debug("检查 " + localMod.Name + " 的更新", ModuleName);
            
            // 暂时简化实现，后续需要完善哈希计算和匹配逻辑
            LogWrapper.Debug("更新检查功能暂未实现", ModuleName);
            return null;
        }
        catch (Exception ex)
        {
            LogWrapper.Error(ex, "检查更新时出错: " + localMod.Name, ModuleName);
            return null;
        }
    }
    
    /// <summary>
    /// 批量检查本地Mod是否有更新
    /// </summary>
    /// <param name="localMods">本地Mod文件列表</param>
    /// <param name="progress">进度报告</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>更新信息字典，键为本地Mod，值为对应的更新文件</returns>
    public async Task<Dictionary<LocalCompFile, CompFile>> CheckForUpdatesAsync(
        IEnumerable<LocalCompFile> localMods,
        IProgress<int>? progress = null,
        CancellationToken cancellationToken = default)
    {
        var result = new Dictionary<LocalCompFile, CompFile>();
        var mods = localMods.ToList();
        
        for (var i = 0; i < mods.Count; i++)
        {
            cancellationToken.ThrowIfCancellationRequested();
            
            var localMod = mods[i];
            var update = await CheckForUpdatesAsync(localMod, cancellationToken).ConfigureAwait(false);
            
            if (update != null)
            {
                result.Add(localMod, update);
            }
            
            progress?.Report((i + 1) * 100 / mods.Count);
        }
        
        return result;
    }
    
    /// <summary>
    /// 获取Mod的最新版本
    /// </summary>
    /// <param name="projectId">项目ID</param>
    /// <param name="providerIdentifier">提供器标识符</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>最新版本的文件信息，若没有找到则返回null</returns>
    public async Task<CompFile?> GetLatestVersionAsync(
        string projectId,
        string providerIdentifier,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var provider = _modProviders.FirstOrDefault(p => p.Identifier == providerIdentifier);
            if (provider == null)
            {
                LogWrapper.Error("没有找到提供器: " + providerIdentifier, ModuleName);
                return null;
            }
            
            var files = await provider.GetModFilesAsync(projectId, cancellationToken).ConfigureAwait(false);
            return files
                .Where(f => f.Available)
                .OrderByDescending(f => f.Published)
                .FirstOrDefault();
        }
        catch (Exception ex)
        {
            LogWrapper.Error(ex, "获取最新版本时出错: " + projectId, ModuleName);
            return null;
        }
    }
}

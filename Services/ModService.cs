using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using PCL.Core.Logging;
using PCL.Core.Models;
using PCL.Core.Services.Local;
using PCL.Core.Services.Remote;

namespace PCL.Core.Services;

/// <summary>
/// Mod服务，统一管理本地和远程服务
/// </summary>
public class ModService
{
    private const string ModuleName = nameof(ModService);
    private readonly LocalModScanner _localModScanner;
    private readonly ModUpdateService _modUpdateService;
    private readonly IEnumerable<IModProvider> _modProviders;
    
    /// <summary>
    /// 初始化 <see cref="ModService"/> 类的新实例
    /// </summary>
    /// <param name="modProviders">Mod提供器列表</param>
    public ModService(IEnumerable<IModProvider> modProviders)
    {
        _localModScanner = new LocalModScanner();
        _modUpdateService = new ModUpdateService(modProviders);
        _modProviders = modProviders;
    }
    
    /// <summary>
    /// 扫描本地Mod文件并检查更新
    /// </summary>
    /// <param name="directoryPath">目录路径</param>
    /// <param name="progress">进度报告</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>本地Mod文件列表，包含更新信息</returns>
    public async Task<List<LocalCompFile>> ScanAndCheckUpdatesAsync(
        string directoryPath,
        IProgress<(int ScanProgress, int UpdateProgress)>? progress = null,
        CancellationToken cancellationToken = default)
    {
        try
        {
            LogWrapper.Debug("开始扫描并检查更新", ModuleName);
            
            // 扫描本地Mod文件
            var scanProgress = new Progress<int>(value => progress?.Report((value, 0)));
            var localMods = await _localModScanner.ScanModsAsync(directoryPath, scanProgress, cancellationToken).ConfigureAwait(false);
            
            LogWrapper.Debug("扫描完成，共找到 " + localMods.Count + " 个本地Mod文件", ModuleName);
            
            // 检查更新
            var updateProgress = new Progress<int>(value => progress?.Report((100, value)));
            var updates = await _modUpdateService.CheckForUpdatesAsync(localMods, updateProgress, cancellationToken).ConfigureAwait(false);
            
            LogWrapper.Debug("更新检查完成，共发现 " + updates.Count + " 个Mod有更新", ModuleName);
            
            return localMods;
        }
        catch (OperationCanceledException)
        {
            LogWrapper.Info("扫描和更新检查操作被取消", ModuleName);
            return new List<LocalCompFile>();
        }
        catch (Exception ex)
        {
            LogWrapper.Error(ex, "扫描和更新检查时出错", ModuleName);
            return new List<LocalCompFile>();
        }
    }
    
    /// <summary>
    /// 搜索Mod
    /// </summary>
    /// <param name="query">搜索关键词</param>
    /// <param name="compType">组件类型</param>
    /// <param name="loaderType">加载器类型</param>
    /// <param name="sortType">排序类型</param>
    /// <param name="gameVersion">游戏版本</param>
    /// <param name="providerIdentifier">提供器标识符，若为null则搜索所有提供器</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>搜索结果列表</returns>
    public async Task<List<CompProject>> SearchModsAsync(
        string query,
        CompType compType = CompType.Any,
        CompLoaderType loaderType = CompLoaderType.Any,
        CompSortType sortType = CompSortType.Default,
        int gameVersion = -1,
        string? providerIdentifier = null,
        CancellationToken cancellationToken = default)
    {
        try
        {
            LogWrapper.Debug("搜索Mod: " + query, ModuleName);
            
            // 选择要使用的提供器
            var providers = providerIdentifier != null
                ? _modProviders.Where(p => p.Identifier == providerIdentifier)
                : _modProviders;
            
            // 并行搜索所有提供器
            var searchTasks = providers.Select(provider => provider.SearchModsAsync(
                query,
                compType,
                loaderType,
                sortType,
                gameVersion,
                cancellationToken));
            
            var results = await Task.WhenAll(searchTasks).ConfigureAwait(false);
            
            // 合并结果并去重
            var mergedResults = results
                .SelectMany(r => r)
                .DistinctBy(p => p.Id)
                .ToList();
            
            LogWrapper.Debug("搜索完成，共找到 " + mergedResults.Count + " 个Mod", ModuleName);
            return mergedResults;
        }
        catch (OperationCanceledException)
        {
            LogWrapper.Info("搜索操作被取消", ModuleName);
            return new List<CompProject>();
        }
        catch (Exception ex)
        {
            LogWrapper.Error(ex, "搜索Mod时出错", ModuleName);
            return new List<CompProject>();
        }
    }
    
    /// <summary>
    /// 获取Mod详情
    /// </summary>
    /// <param name="projectId">项目ID</param>
    /// <param name="providerIdentifier">提供器标识符</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>Mod详情</returns>
    public async Task<CompProject?> GetModDetailsAsync(
        string projectId,
        string providerIdentifier,
        CancellationToken cancellationToken = default)
    {
        try
        {
            LogWrapper.Debug("获取Mod详情: " + projectId, ModuleName);
            
            var provider = _modProviders.FirstOrDefault(p => p.Identifier == providerIdentifier);
            if (provider == null)
            {
                LogWrapper.Error("没有找到提供器: " + providerIdentifier, ModuleName);
                return null;
            }
            
            var result = await provider.GetModDetailsAsync(projectId, cancellationToken).ConfigureAwait(false);
            return result;
        }
        catch (Exception ex)
        {
            LogWrapper.Error(ex, "获取Mod详情时出错", ModuleName);
            return null;
        }
    }
    
    /// <summary>
    /// 获取Mod的最新版本
    /// </summary>
    /// <param name="projectId">项目ID</param>
    /// <param name="providerIdentifier">提供器标识符</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>最新版本的文件信息，若没有找到则返回null</returns>
    public async Task<CompFile?> GetLatestModVersionAsync(
        string projectId,
        string providerIdentifier,
        CancellationToken cancellationToken = default)
    {
        try
        {
            LogWrapper.Debug("获取Mod最新版本: " + projectId, ModuleName);
            
            var result = await _modUpdateService.GetLatestVersionAsync(
                projectId,
                providerIdentifier,
                cancellationToken).ConfigureAwait(false);
            return result;
        }
        catch (Exception ex)
        {
            LogWrapper.Error(ex, "获取Mod最新版本时出错", ModuleName);
            return null;
        }
    }
    
    /// <summary>
    /// 获取所有可用的Mod提供器
    /// </summary>
    /// <returns>Mod提供器列表</returns>
    public IReadOnlyList<IModProvider> GetAllModProviders()
    {
        return _modProviders.ToList().AsReadOnly();
    }
}

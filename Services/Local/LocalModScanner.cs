using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using PCL.Core.Logging;
using PCL.Core.Models;

namespace PCL.Core.Services.Local;

/// <summary>
/// 本地Mod扫描器
/// </summary>
public class LocalModScanner
{
    private const string ModuleName = nameof(LocalModScanner);
    private readonly MetadataReaderFactory _metadataReaderFactory;
    
    /// <summary>
    /// 初始化 <see cref="LocalModScanner"/> 类的新实例
    /// </summary>
    public LocalModScanner()
    {
        _metadataReaderFactory = new MetadataReaderFactory();
    }
    
    /// <summary>
    /// 扫描指定目录下的Mod文件
    /// </summary>
    /// <param name="directoryPath">目录路径</param>
    /// <param name="progress">进度报告</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>本地Mod文件列表</returns>
    public async Task<List<LocalCompFile>> ScanModsAsync(
        string directoryPath,
        IProgress<int>? progress = null,
        CancellationToken cancellationToken = default)
    {
        try
        {
            LogWrapper.Debug("扫描目录 " + directoryPath + " 下的Mod文件", ModuleName);
            
            if (!Directory.Exists(directoryPath))
            {
                LogWrapper.Error("目录不存在: " + directoryPath, ModuleName);
                throw new DirectoryNotFoundException("目录不存在: " + directoryPath);
            }
            
            // 获取所有JAR和ZIP文件
            var files = Directory.GetFiles(directoryPath, "*.jar", SearchOption.AllDirectories)
                .Concat(Directory.GetFiles(directoryPath, "*.zip", SearchOption.AllDirectories))
                .ToList();
            
            LogWrapper.Debug("找到 " + files.Count + " 个文件", ModuleName);
            
            var result = new List<LocalCompFile>();
            
            for (var i = 0; i < files.Count; i++)
            {
                cancellationToken.ThrowIfCancellationRequested();
                
                var filePath = files[i];
                LogWrapper.Trace("处理文件: " + filePath, ModuleName);
                
                var localMod = await ScanModFileAsync(filePath, cancellationToken).ConfigureAwait(false);
                if (localMod != null)
                {
                    result.Add(localMod);
                }
                
                progress?.Report((i + 1) * 100 / files.Count);
            }
            
            LogWrapper.Debug("成功扫描 " + result.Count + " 个Mod文件", ModuleName);
            return result;
        }
        catch (OperationCanceledException)
        {
            LogWrapper.Info("扫描操作被取消", ModuleName);
            return new List<LocalCompFile>();
        }
        catch (Exception ex)
        {
            LogWrapper.Error(ex, "扫描Mod文件时出错: " + directoryPath, ModuleName);
            return new List<LocalCompFile>();
        }
    }
    
    /// <summary>
    /// 扫描单个Mod文件
    /// </summary>
    /// <param name="filePath">文件路径</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>本地Mod文件信息，若无法扫描则返回null</returns>
    public async Task<LocalCompFile?> ScanModFileAsync(string filePath, CancellationToken cancellationToken = default)
    {
        try
        {
            if (!File.Exists(filePath))
            {
                LogWrapper.Error("文件不存在: " + filePath, ModuleName);
                return null;
            }
            
            // 创建默认的LocalCompFile对象
            var localCompFile = CreateDefaultLocalCompFile(filePath);
            
            // 尝试打开文件作为ZipArchive
            using var archive = ZipFile.OpenRead(filePath);
            
            // 获取适合的元数据读取器
            var reader = _metadataReaderFactory.GetReader(archive);
            if (reader == null)
            {
                LogWrapper.Warn("没有找到适合的元数据读取器: " + filePath, ModuleName);
                return localCompFile;
            }
            
            // 读取元数据
            var metadata = reader.ReadMetadata(archive, filePath);
            
            return metadata;
        }
        catch (Exception ex)
        {
            LogWrapper.Error(ex, "扫描单个Mod文件时出错: " + filePath, ModuleName);
            return CreateDefaultLocalCompFile(filePath);
        }
    }
    
    /// <summary>
    /// 创建默认的LocalCompFile对象
    /// </summary>
    /// <param name="filePath">文件路径</param>
    /// <returns>默认的LocalCompFile对象</returns>
    private LocalCompFile CreateDefaultLocalCompFile(string filePath)
    {
        var fileName = Path.GetFileName(filePath);
        var rawFileName = fileName.Replace(".disabled", "").Replace(".old", "");
        var rawPath = filePath.Replace(".disabled", "").Replace(".old", "");
        
        return new LocalCompFile
        {
            Path = filePath,
            IsFolder = false,
            RawPath = rawPath,
            FileName = fileName,
            RawFileName = rawFileName,
            State = GetLocalFileStatus(filePath),
            Name = Path.GetFileNameWithoutExtension(fileName),
            Description = null,
            Tags = new List<string>(),
            Version = null,
            ModId = null,
            PossibleModId = new List<string>(),
            Url = null,
            Authors = null,
            Logo = null,
            Dependencies = new Dictionary<string, string>(),
            IsFileAvailable = true,
            FileUnavailableReason = null,
            RelatedProject = null,
            RelatedFile = null
        };
    }
    
    /// <summary>
    /// 获取本地文件状态
    /// </summary>
    /// <param name="filePath">文件路径</param>
    /// <returns>本地文件状态</returns>
    private LocalFileStatus GetLocalFileStatus(string filePath)
    {
        if (filePath.EndsWith(".disabled", StringComparison.OrdinalIgnoreCase) || filePath.EndsWith(".old", StringComparison.OrdinalIgnoreCase))
        {
            return LocalFileStatus.Disabled;
        }
        
        return File.Exists(filePath) ? LocalFileStatus.Fine : LocalFileStatus.Unavailable;
    }
}

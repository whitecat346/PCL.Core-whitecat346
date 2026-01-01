using System;
using System.Collections.Generic;
using System.IO.Compression;
using PCL.Core.Logging;

namespace PCL.Core.Services.Local;

/// <summary>
/// 元数据读取器工厂
/// </summary>
public class MetadataReaderFactory
{
    private const string ModuleName = nameof(MetadataReaderFactory);
    private readonly List<IMetadataReader> _readers;
    
    /// <summary>
    /// 初始化 <see cref="MetadataReaderFactory"/> 类的新实例
    /// </summary>
    public MetadataReaderFactory()
    {
        // 注册所有可用的元数据读取器
        _readers = new List<IMetadataReader>
        {
            new FabricModMetadataReader(),
            new QuiltModMetadataReader(),
            new ForgeModMetadataReader()
        };
    }
    
    /// <summary>
    /// 获取适合指定ZipArchive的元数据读取器
    /// </summary>
    /// <param name="archive">ZipArchive对象</param>
    /// <returns>适合的元数据读取器，若没有找到则返回null</returns>
    public IMetadataReader? GetReader(ZipArchive archive)
    {
        try
        {
            foreach (var reader in _readers)
            {
                if (reader.IsSupported(archive))
                {
                    return reader;
                }
            }
            
            LogWrapper.Warn("没有找到适合的元数据读取器", ModuleName);
            return null;
        }
        catch (Exception ex)
        {
            LogWrapper.Error(ex, "获取元数据读取器时出错", ModuleName);
            return null;
        }
    }
    
    /// <summary>
    /// 获取所有可用的元数据读取器
    /// </summary>
    /// <returns>所有可用的元数据读取器列表</returns>
    public IReadOnlyList<IMetadataReader> GetAllReaders()
    {
        return _readers.AsReadOnly();
    }
}

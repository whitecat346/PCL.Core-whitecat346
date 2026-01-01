using System.IO.Compression;
using PCL.Core.Models;

namespace PCL.Core.Services.Local;

/// <summary>
/// 元数据读取器接口
/// </summary>
public interface IMetadataReader
{
    /// <summary>
    /// 检查指定的ZipArchive是否支持该读取器
    /// </summary>
    /// <param name="archive">ZipArchive对象</param>
    /// <returns>是否支持</returns>
    bool IsSupported(ZipArchive archive);
    
    /// <summary>
    /// 从ZipArchive中读取元数据
    /// </summary>
    /// <param name="archive">ZipArchive对象</param>
    /// <param name="filePath">文件路径</param>
    /// <returns>读取到的元数据</returns>
    LocalCompFile ReadMetadata(ZipArchive archive, string filePath);
}

using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Text.Json;
using PCL.Core.Logging;
using PCL.Core.Models;

namespace PCL.Core.Services.Local;

/// <summary>
/// Quilt Mod 元数据读取器
/// </summary>
public class QuiltModMetadataReader : IMetadataReader
{
    private const string ModuleName = nameof(QuiltModMetadataReader);
    
    /// <inheritdoc/>
    public bool IsSupported(ZipArchive archive)
    {
        try
        {
            var entry = archive.GetEntry("quilt.mod.json");
            if (entry == null) return false;
            
            using var stream = entry.Open();
            using var reader = new StreamReader(stream);
            var content = reader.ReadToEnd();
            
            return content.Contains("schema_version");
        }
        catch (Exception ex)
        {
            LogWrapper.Error(ex, "检查quilt.mod.json支持时出错", ModuleName);
            return false;
        }
    }
    
    /// <inheritdoc/>
    public LocalCompFile ReadMetadata(ZipArchive archive, string filePath)
    {
        try
        {
            var entry = archive.GetEntry("quilt.mod.json");
            if (entry == null)
            {
                LogWrapper.Error($"quilt.mod.json not found in {filePath}", ModuleName);
                return CreateDefaultLocalCompFile(filePath);
            }
            
            using var stream = entry.Open();
            using var reader = new StreamReader(stream);
            var content = reader.ReadToEnd();
            
            var quiltObject = JsonDocument.Parse(content).RootElement;
            
            // 获取 quilt_loader 部分
            if (!quiltObject.TryGetProperty("quilt_loader", out var quiltLoader))
            {
                LogWrapper.Error($"quilt_loader section not found in quilt.mod.json for {filePath}", ModuleName);
                return CreateDefaultLocalCompFile(filePath);
            }
            
            // 从文件中获取 Mod 信息项
            var name = string.Empty;
            var version = string.Empty;
            var modId = string.Empty;
            var description = string.Empty;
            
            if (quiltLoader.TryGetProperty("id", out var idProp))
            {
                modId = idProp.GetString() ?? string.Empty;
            }
            
            if (quiltLoader.TryGetProperty("version", out var versionProp))
            {
                version = versionProp.GetString() ?? string.Empty;
            }
            
            if (quiltLoader.TryGetProperty("metadata", out var metadataProp))
            {
                if (metadataProp.TryGetProperty("name", out var nameProp))
                {
                    name = nameProp.GetString() ?? string.Empty;
                }
                
                if (metadataProp.TryGetProperty("description", out var descProp))
                {
                    description = descProp.GetString() ?? string.Empty;
                }
            }
            
            // 创建并返回 LocalCompFile 对象
            return new LocalCompFile
            {
                Path = filePath,
                IsFolder = false,
                RawPath = filePath.Replace(".disabled", "").Replace(".old", ""),
                FileName = Path.GetFileName(filePath),
                RawFileName = Path.GetFileName(filePath).Replace(".disabled", "").Replace(".old", ""),
                State = GetLocalFileStatus(filePath),
                Name = name,
                Description = description,
                Tags = new List<string> { "Quilt" },
                Version = version,
                ModId = modId,
                PossibleModId = modId != string.Empty ? new List<string> { modId } : new List<string>(),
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
        catch (Exception ex)
        {
            LogWrapper.Error(ex, $"读取quilt.mod.json时出错：{filePath}", ModuleName);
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
        return new LocalCompFile
        {
            Path = filePath,
            IsFolder = false,
            RawPath = filePath.Replace(".disabled", "").Replace(".old", ""),
            FileName = Path.GetFileName(filePath),
            RawFileName = Path.GetFileName(filePath).Replace(".disabled", "").Replace(".old", ""),
            State = GetLocalFileStatus(filePath),
            Name = Path.GetFileNameWithoutExtension(filePath),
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

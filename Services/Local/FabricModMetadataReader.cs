using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text.Json;
using PCL.Core.Logging;
using PCL.Core.Models;

namespace PCL.Core.Services.Local;

/// <summary>
/// Fabric Mod 元数据读取器
/// </summary>
public class FabricModMetadataReader : IMetadataReader
{
    private const string ModuleName = nameof(FabricModMetadataReader);
    
    /// <inheritdoc/>
    public bool IsSupported(ZipArchive archive)
    {
        try
        {
            var entry = archive.GetEntry("fabric.mod.json");
            if (entry == null) return false;
            
            using var stream = entry.Open();
            using var reader = new StreamReader(stream);
            var content = reader.ReadToEnd();
            
            return content.Contains("schemaVersion");
        }
        catch (Exception ex)
        {
            LogWrapper.Error(ex, "检查fabric.mod.json支持时出错", ModuleName);
            return false;
        }
    }
    
    /// <inheritdoc/>
    public LocalCompFile ReadMetadata(ZipArchive archive, string filePath)
    {
        try
        {
            var entry = archive.GetEntry("fabric.mod.json");
            if (entry == null)
            {
                LogWrapper.Error("fabric.mod.json not found in " + filePath, ModuleName);
                return CreateDefaultLocalCompFile(filePath);
            }
            
            using var stream = entry.Open();
            using var reader = new StreamReader(stream);
            var content = reader.ReadToEnd();
            
            var fabricObject = JsonDocument.Parse(content).RootElement;
            
            // 从文件中获取 Mod 信息项
            var name = fabricObject.GetProperty("name").GetString() ?? string.Empty;
            var version = fabricObject.TryGetProperty("version", out var versionProp) ? versionProp.GetString() : null;
            var description = fabricObject.TryGetProperty("description", out var descriptionProp) ? descriptionProp.GetString() : null;
            var modId = fabricObject.TryGetProperty("id", out var idProp) ? idProp.GetString() : null;
            
            // 处理作者信息
            string? authors = null;
            if (fabricObject.TryGetProperty("authors", out var authorsArray))
            {
                var authorList = new List<string>();
                foreach (var author in authorsArray.EnumerateArray())
                {
                    authorList.Add(author.GetString() ?? string.Empty);
                }
                if (authorList.Any())
                {
                    authors = string.Join(", ", authorList);
                }
            }
            
            // 处理主页信息
            string? url = null;
            if (fabricObject.TryGetProperty("contact", out var contactObject))
            {
                if (contactObject.TryGetProperty("homepage", out var homepageProp))
                {
                    url = homepageProp.GetString();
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
                Tags = new List<string> { "Fabric" },
                Version = version,
                ModId = modId,
                PossibleModId = modId != null ? new List<string> { modId } : new List<string>(),
                Url = url,
                Authors = authors,
                Logo = null, // 暂时不处理图标
                Dependencies = new Dictionary<string, string>(), // 暂时不处理依赖
                IsFileAvailable = true,
                FileUnavailableReason = null,
                RelatedProject = null,
                RelatedFile = null
            };
        }
        catch (Exception ex)
        {
            LogWrapper.Error(ex, "读取fabric.mod.json时出错：" + filePath, ModuleName);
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

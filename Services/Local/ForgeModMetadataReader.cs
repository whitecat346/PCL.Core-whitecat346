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
/// Forge Mod 元数据读取器
/// </summary>
public class ForgeModMetadataReader : IMetadataReader
{
    private const string ModuleName = nameof(ForgeModMetadataReader);
    
    /// <inheritdoc/>
    public bool IsSupported(ZipArchive archive)
    {
        try
        {
            // 检查是否存在 mcmod.info 或 mods.toml 文件
            var hasMcModInfo = archive.GetEntry("mcmod.info") != null;
            var hasModsToml = archive.GetEntry("META-INF/mods.toml") != null;
            
            return hasMcModInfo || hasModsToml;
        }
        catch (Exception ex)
        {
            LogWrapper.Error(ex, "检查Forge Mod支持时出错", ModuleName);
            return false;
        }
    }
    
    /// <inheritdoc/>
    public LocalCompFile ReadMetadata(ZipArchive archive, string filePath)
    {
        try
        {
            // 优先尝试读取 mcmod.info
            var mcModInfoEntry = archive.GetEntry("mcmod.info");
            if (mcModInfoEntry != null)
            {
                return ReadMcModInfo(archive, filePath, mcModInfoEntry);
            }
            
            // 其次尝试读取 mods.toml
            var modsTomlEntry = archive.GetEntry("META-INF/mods.toml");
            if (modsTomlEntry != null)
            {
                return ReadModsToml(archive, filePath, modsTomlEntry);
            }
            
            LogWrapper.Error($"Neither mcmod.info nor mods.toml found in {filePath}", ModuleName);
            return CreateDefaultLocalCompFile(filePath);
        }
        catch (Exception ex)
        {
            LogWrapper.Error(ex, $"读取Forge Mod元数据时出错：{filePath}", ModuleName);
            return CreateDefaultLocalCompFile(filePath);
        }
    }
    
    /// <summary>
    /// 读取 mcmod.info 文件
    /// </summary>
    /// <param name="archive">ZipArchive对象</param>
    /// <param name="filePath">文件路径</param>
    /// <param name="entry">mcmod.info 条目</param>
    /// <returns>LocalCompFile对象</returns>
    private LocalCompFile ReadMcModInfo(ZipArchive archive, string filePath, ZipArchiveEntry entry)
    {
        try
        {
            using var stream = entry.Open();
            using var reader = new StreamReader(stream);
            var content = reader.ReadToEnd();
            
            var infoArray = JsonDocument.Parse(content).RootElement;
            var infoObject = infoArray.ValueKind == JsonValueKind.Array ? infoArray[0] : infoArray.GetProperty("modList")[0];
            
            // 从文件中获取 Mod 信息项
            var name = infoObject.GetProperty("name").GetString() ?? string.Empty;
            var version = infoObject.GetProperty("version").GetString() ?? string.Empty;
            var description = infoObject.GetProperty("description").GetString() ?? string.Empty;
            var modId = infoObject.GetProperty("modid").GetString() ?? string.Empty;
            var url = infoObject.TryGetProperty("url", out var urlProp) ? urlProp.GetString() : null;
            
            // 处理作者信息
            string? authors = null;
            if (infoObject.TryGetProperty("authorList", out var authorsArray))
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
                Tags = new List<string> { "Forge" },
                Version = version,
                ModId = modId,
                PossibleModId = modId != string.Empty ? new List<string> { modId } : new List<string>(),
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
            LogWrapper.Error(ex, $"读取mcmod.info时出错：{filePath}", ModuleName);
            return CreateDefaultLocalCompFile(filePath);
        }
    }
    
    /// <summary>
    /// 读取 mods.toml 文件
    /// </summary>
    /// <param name="archive">ZipArchive对象</param>
    /// <param name="filePath">文件路径</param>
    /// <param name="entry">mods.toml 条目</param>
    /// <returns>LocalCompFile对象</returns>
    private LocalCompFile ReadModsToml(ZipArchive archive, string filePath, ZipArchiveEntry entry)
    {
        try
        {
            // 这是一个简化的 mods.toml 读取实现
            // 完整的 toml 解析应该使用专门的库，如 Tomlyn
            
            using var stream = entry.Open();
            using var reader = new StreamReader(stream);
            var content = reader.ReadToEnd();
            
            // 简单解析，提取必要信息
            var name = ExtractValueFromToml(content, "displayName") ?? string.Empty;
            var version = ExtractValueFromToml(content, "version") ?? string.Empty;
            var modId = ExtractValueFromToml(content, "modId") ?? string.Empty;
            var description = ExtractValueFromToml(content, "description") ?? string.Empty;
            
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
                Tags = new List<string> { "Forge" },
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
            LogWrapper.Error(ex, $"读取mods.toml时出错：{filePath}", ModuleName);
            return CreateDefaultLocalCompFile(filePath);
        }
    }
    
    /// <summary>
    /// 从 toml 内容中提取值
    /// </summary>
    /// <param name="tomlContent">toml 内容</param>
    /// <param name="key">要提取的键</param>
    /// <returns>提取的值</returns>
    private string? ExtractValueFromToml(string tomlContent, string key)
    {
        var lines = tomlContent.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
        
        foreach (var line in lines)
        {
            var trimmedLine = line.Trim();
            if (trimmedLine.StartsWith("#") || !trimmedLine.Contains(":"))
                continue;
            
            var parts = trimmedLine.Split(':', 2);
            if (parts.Length != 2)
                continue;
            
            var currentKey = parts[0].Trim();
            if (currentKey != key)
                continue;
            
            var value = parts[1].Trim();
            // 去除引号
            if ((value.StartsWith('"') && value.EndsWith('"')) || (value.StartsWith("'") && value.EndsWith("'")))
            {
                value = value.Substring(1, value.Length - 2);
            }
            
            return value;
        }
        
        return null;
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
            Tags = new List<string> { "Forge" },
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

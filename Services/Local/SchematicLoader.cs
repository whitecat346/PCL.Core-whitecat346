using System;
using System.IO;
using System.Linq;
using fNbt;
using PCL.Core.Logging;
using PCL.Core.Models.Schematics;

namespace PCL.Core.Services.Local;

/// <summary>
/// 原理图加载器
/// </summary>
public static class SchematicLoader
{
    private const string ModuleName = nameof(SchematicLoader);
    
    /// <summary>
    /// 【万能入口】加载任意类型的原理图文件并返回统一数据
    /// </summary>
    /// <param name="path">文件路径</param>
    /// <returns>原理图信息</returns>
    public static SchematicInfo Load(string path)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(path) || !File.Exists(path))
            {
                LogWrapper.Error("文件不存在: " + path, ModuleName);
                throw new FileNotFoundException("Schematic file not found", path);
            }
            
            var extension = Path.GetExtension(path).ToLowerInvariant();
            var format = IdentifyFormat(extension);
            
            // fNbt 的 NbtFile.LoadFromStream 支持自动检测 GZip/ZLib/None 压缩
            var nbtFile = new NbtFile();
            using (var fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read))
            {
                nbtFile.LoadFromStream(fs, NbtCompression.AutoDetect);
            }
            
            // 根据格式分发处理逻辑
            return format switch
            {
                SchematicFormat.Litematic => ParseLitematic(path, nbtFile),
                SchematicFormat.Sponge => ParseSponge(path, nbtFile),
                SchematicFormat.Classic => ParseClassic(path, nbtFile),
                SchematicFormat.VanillaStructure => ParseVanilla(path, nbtFile),
                _ => CreateEmpty(path, SchematicFormat.Unknown)
            };
        }
        catch (Exception ex)
        {
            LogWrapper.Error(ex, "加载NBT文件时出错: " + path, ModuleName);
            return CreateEmpty(path, SchematicFormat.Unknown, ex.Message);
        }
    }
    
    /// <summary>
    /// 识别原理图格式
    /// </summary>
    /// <param name="extension">文件扩展名</param>
    /// <returns>原理图格式</returns>
    private static SchematicFormat IdentifyFormat(string extension) => extension switch
    {
        ".litematic" => SchematicFormat.Litematic,
        ".schem" => SchematicFormat.Sponge,
        ".schematic" => SchematicFormat.Classic,
        ".nbt" => SchematicFormat.VanillaStructure,
        _ => SchematicFormat.Unknown
    };
    
    /// <summary>
    /// 解析Litematic格式
    /// </summary>
    /// <param name="path">文件路径</param>
    /// <param name="nbt">NBT文件对象</param>
    /// <returns>原理图信息</returns>
    private static SchematicInfo ParseLitematic(string path, NbtFile nbt)
    {
        try
        {
            var root = nbt.RootTag;
            var metadata = root.Get<NbtCompound>("Metadata");
            
            if (metadata == null) return CreateEmpty(path, SchematicFormat.Litematic, "Metadata section not found");
            
            // 1. 尺寸 (Litematic 可能有多个 Region，通常取 EnclosingSize)
            var sizeTag = metadata.Get<NbtCompound>("EnclosingSize");
            var size = sizeTag != null 
                ? new SchematicSize(
                    GetIntFromTag(sizeTag, "x"),
                    GetIntFromTag(sizeTag, "y"),
                    GetIntFromTag(sizeTag, "z")) 
                : SchematicSize.Zero;
            
            // 2. 时间
            TimeSpan? timeSpan = null;
            if (metadata.TryGet<NbtLong>("TimeCreated", out var timeTag) && timeTag != null)
            {
                var time = DateTimeOffset.FromUnixTimeMilliseconds(timeTag.LongValue);
                timeSpan = DateTimeOffset.Now - time;
            }
            
            return new SchematicInfo(
                FilePath: path,
                Format: SchematicFormat.Litematic,
                Name: metadata.GetString("Name") ?? Path.GetFileNameWithoutExtension(path),
                Description: metadata.GetString("Description"),
                Author: metadata.GetString("Author"),
                Size: size,
                TotalBlocks: metadata.TryGet<NbtInt>("TotalBlocks", out var tb) && tb != null ? tb.IntValue : null,
                RegionCount: metadata.TryGet<NbtInt>("RegionCount", out var rc) && rc != null ? rc.IntValue : 0,
                TimeSinceCreation: timeSpan,
                DataVersion: root.TryGet<NbtInt>("Version", out var v) && v != null ? v.IntValue : null // Litematic format version
            );
        }
        catch (Exception ex)
        {
            LogWrapper.Error(ex, "解析Litematic文件时出错: " + path, ModuleName);
            return CreateEmpty(path, SchematicFormat.Litematic, ex.Message);
        }
    }
    
    /// <summary>
    /// 解析Sponge格式
    /// </summary>
    /// <param name="path">文件路径</param>
    /// <param name="nbt">NBT文件对象</param>
    /// <returns>原理图信息</returns>
    private static SchematicInfo ParseSponge(string path, NbtFile nbt)
    {
        try
        {
            var root = nbt.RootTag;
            
            short width = root.GetShort("Width");
            short height = root.GetShort("Height");
            short length = root.GetShort("Length");
            
            // 元数据通常在 Metadata 复合标签下，但也可能没有
            var metadata = root.Get<NbtCompound>("Metadata");
            string? name = metadata?.GetString("Name");
            string? author = metadata?.GetString("Author");
            
            return new SchematicInfo(
                FilePath: path,
                Format: SchematicFormat.Sponge,
                Name: name ?? Path.GetFileNameWithoutExtension(path),
                Description: null,
                Author: author,
                Size: new SchematicSize(width, height, length),
                TotalBlocks: (int)(width * height * length), // Sponge 包含空气，通常视为体积
                RegionCount: 1,
                TimeSinceCreation: null, // Schem 通常不存时间戳
                DataVersion: root.TryGet<NbtInt>("DataVersion", out var dv) && dv != null ? dv.IntValue : null
            );
        }
        catch (Exception ex)
        {
            LogWrapper.Error(ex, "解析Sponge文件时出错: " + path, ModuleName);
            return CreateEmpty(path, SchematicFormat.Sponge, ex.Message);
        }
    }
    
    /// <summary>
    /// 解析Classic格式
    /// </summary>
    /// <param name="path">文件路径</param>
    /// <param name="nbt">NBT文件对象</param>
    /// <returns>原理图信息</returns>
    private static SchematicInfo ParseClassic(string path, NbtFile nbt)
    {
        try
        {
            var root = nbt.RootTag;
            
            short width = root.GetShort("Width");
            short height = root.GetShort("Height");
            short length = root.GetShort("Length");
            
            return new SchematicInfo(
                FilePath: path,
                Format: SchematicFormat.Classic,
                Name: Path.GetFileNameWithoutExtension(path), // Classic 格式很少存内部名
                Description: null,
                Author: root.GetString("Author"), // 有时会有
                Size: new SchematicSize(width, height, length),
                TotalBlocks: (int)(width * height * length),
                RegionCount: 1,
                TimeSinceCreation: null,
                DataVersion: null
            );
        }
        catch (Exception ex)
        {
            LogWrapper.Error(ex, "解析Classic文件时出错: " + path, ModuleName);
            return CreateEmpty(path, SchematicFormat.Classic, ex.Message);
        }
    }
    
    /// <summary>
    /// 解析Vanilla结构
    /// </summary>
    /// <param name="path">文件路径</param>
    /// <param name="nbt">NBT文件对象</param>
    /// <returns>原理图信息</returns>
    private static SchematicInfo ParseVanilla(string path, NbtFile nbt)
    {
        try
        {
            var root = nbt.RootTag;
            
            // 尺寸是 List<Int> [x, y, z]
            var sizeList = root.Get<NbtList>("size");
            var size = SchematicSize.Zero;
            
            if (sizeList != null && sizeList.Count >= 3)
            {
                var x = sizeList.Get<NbtInt>(0);
                var y = sizeList.Get<NbtInt>(1);
                var z = sizeList.Get<NbtInt>(2);
                if (x != null && y != null && z != null)
                {
                    size = new SchematicSize(x.IntValue, y.IntValue, z.IntValue);
                }
            }
            
            // 计算方块数 (blocks 是一个 List)
            var blocksList = root.Get<NbtList>("blocks");
            int? blockCount = blocksList?.Count;
            
            return new SchematicInfo(
                FilePath: path,
                Format: SchematicFormat.VanillaStructure,
                Name: Path.GetFileNameWithoutExtension(path),
                Description: null,
                Author: root.GetString("author"),
                Size: size,
                TotalBlocks: blockCount,
                RegionCount: 1,
                TimeSinceCreation: null,
                DataVersion: root.TryGet<NbtInt>("DataVersion", out var dv) && dv != null ? dv.IntValue : null
            );
        }
        catch (Exception ex)
        {
            LogWrapper.Error(ex, "解析Vanilla结构文件时出错: " + path, ModuleName);
            return CreateEmpty(path, SchematicFormat.VanillaStructure, ex.Message);
        }
    }
    
    /// <summary>
    /// 从NbtCompound中获取字符串
    /// </summary>
    /// <param name="tag">NbtCompound对象</param>
    /// <param name="tagName">标签名</param>
    /// <returns>字符串值，若不存在则返回null</returns>
    private static string? GetString(this NbtCompound tag, string tagName)
    {
        return tag.TryGet<NbtString>(tagName, out var res) && res != null ? res.Value : null;
    }
    
    /// <summary>
    /// 从NbtCompound中获取短整数
    /// </summary>
    /// <param name="tag">NbtCompound对象</param>
    /// <param name="tagName">标签名</param>
    /// <returns>短整数值，若不存在则返回0</returns>
    private static short GetShort(this NbtCompound tag, string tagName)
    {
        return tag.TryGet<NbtShort>(tagName, out var res) && res != null ? res.Value : (short)0;
    }
    
    /// <summary>
    /// 从NbtCompound中获取整数
    /// </summary>
    /// <param name="tag">NbtCompound对象</param>
    /// <param name="tagName">标签名</param>
    /// <returns>整数值，若不存在则返回0</returns>
    private static int GetIntFromTag(NbtCompound tag, string tagName)
    {
        return tag.TryGet<NbtInt>(tagName, out var res) && res != null ? res.IntValue : 0;
    }
    
    /// <summary>
    /// 创建空的原理图信息
    /// </summary>
    /// <param name="path">文件路径</param>
    /// <param name="format">原理图格式</param>
    /// <param name="errorDesc">错误描述</param>
    /// <returns>空的原理图信息</returns>
    private static SchematicInfo CreateEmpty(string path, SchematicFormat format, string? errorDesc = null)
    {
        return new SchematicInfo(
            FilePath: path,
            Format: format,
            Name: Path.GetFileNameWithoutExtension(path),
            Description: errorDesc != null ? "Error: " + errorDesc : "Parse failed or invalid format",
            Author: null,
            Size: SchematicSize.Zero,
            TotalBlocks: null,
            RegionCount: 0,
            TimeSinceCreation: null,
            DataVersion: null
        );
    }
}

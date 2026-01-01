using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text.Json;
using System.Threading; 
using System.Threading.Tasks;
using PCL.Core.Logging;
using PCL.Core.Models;
using PCL.Core.Net;

namespace PCL.Core.Services.Remote;

/// <summary>
/// Mod提供器基础类
/// </summary>
public abstract class ModProviderBase : IModProvider
{
    protected const string ModuleName = nameof(ModProviderBase);
    protected readonly HttpClient _httpClient;
    
    /// <inheritdoc/>
    public abstract string Name { get; }
    
    /// <inheritdoc/>
    public abstract string Identifier { get; }
    
    /// <inheritdoc/>
    public abstract Task<List<CompProject>> SearchModsAsync(
        string query,
        CompType compType = CompType.Any,
        CompLoaderType loaderType = CompLoaderType.Any,
        CompSortType sortType = CompSortType.Default,
        int gameVersion = -1,
        CancellationToken cancellationToken = default);
    
    /// <inheritdoc/>
    public abstract Task<CompProject> GetModDetailsAsync(string projectId, CancellationToken cancellationToken = default);
    
    /// <inheritdoc/>
    public abstract Task<List<CompFile>> GetModFilesAsync(string projectId, CancellationToken cancellationToken = default);
    
    /// <inheritdoc/>
    public abstract Task<CompFile> GetFileDetailsAsync(string projectId, string fileId, CancellationToken cancellationToken = default);
    
    /// <inheritdoc/>
    public abstract Task<CompFile?> FindFileByHashAsync(string hash, string hashType, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// 初始化 <see cref="ModProviderBase"/> 类的新实例
    /// </summary>
    protected ModProviderBase()
    {
        _httpClient = new HttpClient();
        _httpClient.DefaultRequestHeaders.UserAgent.Add(new ProductInfoHeaderValue("PCLCE", "2.0"));
        _httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
    }
    
    /// <summary>
    /// 发送HTTP GET请求
    /// </summary>
    /// <typeparam name="T">响应类型</typeparam>
    /// <param name="url">请求URL</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>响应对象</returns>
    protected async Task<T?> GetAsync<T>(string url, CancellationToken cancellationToken = default)
    {
        try
        {
            LogWrapper.Debug("发送GET请求: " + url, ModuleName);
            
            using var response = await _httpClient.GetAsync(url, cancellationToken).ConfigureAwait(false);
            response.EnsureSuccessStatusCode();
            
            var content = await response.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);
            LogWrapper.Trace("响应内容: " + content, ModuleName);
            
            return JsonSerializer.Deserialize<T>(content, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });
        }
        catch (HttpRequestException ex)
        {
            LogWrapper.Error(ex, "HTTP请求失败: " + url, ModuleName);
            return default;
        }
        catch (JsonException ex)
        {
            LogWrapper.Error(ex, "JSON解析失败: " + url, ModuleName);
            return default;
        }
        catch (Exception ex)
        {
            LogWrapper.Error(ex, "请求处理失败: " + url, ModuleName);
            return default;
        }
    }
    
    /// <summary>
    /// 发送HTTP POST请求
    /// </summary>
    /// <typeparam name="TRequest">请求类型</typeparam>
    /// <typeparam name="TResponse">响应类型</typeparam>
    /// <param name="url">请求URL</param>
    /// <param name="requestBody">请求体</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>响应对象</returns>
    protected async Task<TResponse?> PostAsync<TRequest, TResponse>(string url, TRequest requestBody, CancellationToken cancellationToken = default)
    {
        try
        {
            LogWrapper.Debug("发送POST请求: " + url, ModuleName);
            
            var jsonContent = JsonSerializer.Serialize(requestBody);
            LogWrapper.Trace("请求内容: " + jsonContent, ModuleName);
            
            using var content = new StringContent(jsonContent, System.Text.Encoding.UTF8, "application/json");
            using var response = await _httpClient.PostAsync(url, content, cancellationToken).ConfigureAwait(false);
            response.EnsureSuccessStatusCode();
            
            var responseContent = await response.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);
            LogWrapper.Trace("响应内容: " + responseContent, ModuleName);
            
            return JsonSerializer.Deserialize<TResponse>(responseContent, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });
        }
        catch (HttpRequestException ex)
        {
            LogWrapper.Error(ex, "HTTP请求失败: " + url, ModuleName);
            return default;
        }
        catch (JsonException ex)
        {
            LogWrapper.Error(ex, "JSON解析失败: " + url, ModuleName);
            return default;
        }
        catch (Exception ex)
        {
            LogWrapper.Error(ex, "请求处理失败: " + url, ModuleName);
            return default;
        }
    }
    
    /// <summary>
    /// 配置HTTP客户端
    /// </summary>
    /// <param name="configurator">配置委托</param>
    protected void ConfigureHttpClient(Action<HttpClient> configurator)
    {
        configurator(_httpClient);
    }
}

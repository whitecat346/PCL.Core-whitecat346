using System; 
using System.Collections.Generic; 
using PCL.Core.App; 
using PCL.Core.Services; 
using PCL.Core.Services.Remote; 

namespace PCL.Core.App;

/// <summary>
/// Mod服务注册
/// </summary>
[LifecycleService(LifecycleState.Loaded)]
[LifecycleScope("mod-service", "Mod服务")]
public sealed partial class ModServiceRegistration
{
    [LifecycleStart]
    private void StartModService()
    {
        // 注册Mod服务
        var modProviders = new List<IModProvider>
        {
            new CurseForgeService(),
            new ModrinthService()
        };
        var modService = new ModService(modProviders);
        
        // 这里可以将ModService注册到依赖注入容器中，或者通过其他方式提供给上层使用
        // 由于PCL.Core项目的具体依赖注入实现不明确，这里仅创建实例
        Context.Info("Mod服务已启动");
    }
    
    [LifecycleStop]
    private void StopModService()
    {
        // 停止Mod服务
        Context.Info("Mod服务已停止");
    }
}

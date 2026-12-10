using CnCNetClient.Plugin.Abstractions;
using TipsPlugin.Services;

using Microsoft.Extensions.DependencyInjection;

namespace TipsPlugin;

/// <summary>
/// 主菜单小贴士插件入口：在布局顶栏槽位挂一个不产 DOM 的覆盖层宿主，
/// 由 tips.js 把贴士框挂到 document.body 上。
/// </summary>
public sealed class TipsPluginEntry : ICncNetPlugin
{
    public string Id => "tips";

    public string Name => "Main Menu Tips";

    /// <summary>必须与宿主 <see cref="PluginApi.CurrentVersion"/> 一致，否则宿主禁用本插件。</summary>
    public int ApiVersion => PluginApi.CurrentVersion;

    public void RegisterServices(IPluginContext context)
    {
        context.Services.AddSingleton(new TipLocalizer(context.PluginDirectory));
        context.Services.AddSingleton(sp => new TipsText(sp.GetRequiredService<TipLocalizer>()));
        context.Services.AddSingleton(sp =>
            new TipService(context.GameRoot, sp.GetRequiredService<TipsText>()));
    }

    public void RegisterUi(IPluginUiRegistrar ui)
    {
        // 追加型槽位：全局覆盖层宿主（DOM 由 tips.js 挂到 body）
        ui.ContributeSlot("layout.topbar", typeof(Components.TipsOverlayHost));
    }
}

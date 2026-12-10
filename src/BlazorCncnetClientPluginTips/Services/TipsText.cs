using CnCNetClient.Core.Extensions;

namespace TipsPlugin.Services;

/// <summary>
/// 文案查表顺序：
/// 1. 插件自带语言包 <c>插件目录\Translations\&lt;locale&gt;.ini [Values]</c>
///    （键写完整，如 <c>Plugin:Tips:Tip.1</c>）
/// 2. 客户端语言包 <c>Resources\Translations\&lt;locale&gt;\Translation.ini</c>
///    （宿主启动时会自动合并上面第 1 项，两条路等价）
/// 3. 兼容旧插件的 <c>Plugin:CwUi:Tip.N</c>
/// 4. 原文
/// </summary>
internal sealed class TipsText
{
    private readonly TipLocalizer _localizer;

    public TipsText(TipLocalizer localizer) => _localizer = localizer;

    public string T(int index, string fallback)
    {
        string key = "Plugin:Tips:Tip." + index;

        string? own = _localizer.Get(key);
        if (!string.IsNullOrWhiteSpace(own))
            return own;

        string localized = fallback.L10N(key);
        if (!string.Equals(localized, fallback, StringComparison.Ordinal))
            return localized;

        return fallback.L10N("Plugin:CwUi:Tip." + index);
    }
}

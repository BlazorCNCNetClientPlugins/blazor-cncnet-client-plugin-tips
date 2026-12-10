using CnCNetClient.Core.Extensions;

namespace TipsPlugin.Services;

/// <summary>
/// 文案查表顺序：
/// 1. 插件自带语言包 <c>插件目录\Translations\&lt;locale&gt;.ini [Values]</c>
/// 2. 客户端语言包 <c>Resources\Translations\&lt;locale&gt;\Translation.ini</c>（键 <c>Plugin:Tips:&lt;key&gt;</c>）
/// 3. 兼容旧插件的 <c>Plugin:CwUi:&lt;key&gt;</c>
/// 4. 原文
/// </summary>
internal sealed class TipsText
{
    private readonly TipLocalizer _localizer;

    public TipsText(TipLocalizer localizer) => _localizer = localizer;

    public string T(string key, string fallback)
    {
        string? own = _localizer.Get(key);
        if (!string.IsNullOrWhiteSpace(own))
            return own;

        string localized = fallback.L10N("Plugin:Tips:" + key);
        if (!string.Equals(localized, fallback, StringComparison.Ordinal))
            return localized;

        return fallback.L10N("Plugin:CwUi:" + key);
    }
}

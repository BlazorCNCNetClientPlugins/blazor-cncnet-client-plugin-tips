using CnCNetClient.Core.Extensions;

namespace TipsPlugin.Services;

/// <summary>
/// 文案查表：优先 <c>Plugin:Tips:&lt;key&gt;</c>，未收录时兼容旧插件的
/// <c>Plugin:CwUi:&lt;key&gt;</c>，仍未收录则保留原文。
/// 翻译值写在游戏 <c>Resources\Translations\&lt;语言&gt;\Translation.ini</c>。
/// </summary>
internal static class TipsText
{
    public static string T(string key, string fallback)
    {
        string localized = fallback.L10N("Plugin:Tips:" + key);
        if (!string.Equals(localized, fallback, StringComparison.Ordinal))
            return localized;

        return fallback.L10N("Plugin:CwUi:" + key);
    }
}

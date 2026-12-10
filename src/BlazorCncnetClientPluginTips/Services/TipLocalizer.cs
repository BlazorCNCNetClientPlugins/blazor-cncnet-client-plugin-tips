using System.Globalization;

namespace TipsPlugin.Services;

/// <summary>
/// 插件自带语言包：读取 <c>插件目录\Translations\&lt;locale&gt;.ini</c>。
/// 语言码按 <see cref="CultureInfo.CurrentUICulture"/> 依次尝试
/// （zh-Hans → zh → 父级），最后回退 en。
/// 文件格式与客户端一致，键写完整：
/// <code>
/// [Values]
/// Plugin:Tips:Tip.1=...
/// </code>
/// </summary>
internal sealed class TipLocalizer
{
    private readonly Dictionary<string, IniDocument> _cache =
        new(StringComparer.OrdinalIgnoreCase);

    private string? _activeFile;

    public TipLocalizer(string pluginDirectory)
    {
        PluginDirectory = pluginDirectory;
        LoadActive();
    }

    public string PluginDirectory { get; }

    /// <summary>查插件自带语言包；未命中时返回 null，交由调用方回退。</summary>
    public string? Get(string key)
    {
        if (_activeFile is null)
            return null;

        if (!_cache.TryGetValue(_activeFile, out IniDocument? ini))
            return null;

        string? value = ini.Get("Values", key);
        return string.IsNullOrWhiteSpace(value) ? null : value;
    }

    private void LoadActive()
    {
        try
        {
            foreach (string locale in GetLocaleCandidates())
            {
                string path = Path.Combine(PluginDirectory, "Translations", locale + ".ini");
                if (!File.Exists(path))
                    continue;

                _cache[path] = IniDocument.Load(path);
                _activeFile = path;
                return;
            }
        }
        catch (IOException)
        {
            // 语言包不可读时静默回退到宿主翻译
        }
        catch (UnauthorizedAccessException)
        {
        }
    }

    private static IEnumerable<string> GetLocaleCandidates()
    {
        CultureInfo culture = CultureInfo.CurrentUICulture;
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        for (CultureInfo? current = culture; current is not null; current = current.Parent)
        {
            if (string.IsNullOrWhiteSpace(current.Name))
                continue;

            if (seen.Add(current.Name))
                yield return current.Name;

            // zh-Hans / zh-Hant 这类脚本子标签再退化到两字母码
            int dash = current.Name.IndexOf('-');
            if (dash > 0)
            {
                string shortName = current.Name[..dash];
                if (seen.Add(shortName))
                    yield return shortName;
            }
        }

        if (seen.Add("en"))
            yield return "en";
    }
}

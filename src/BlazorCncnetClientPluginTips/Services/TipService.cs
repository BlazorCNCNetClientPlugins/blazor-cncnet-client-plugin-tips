namespace TipsPlugin.Services;

/// <summary>主菜单小贴士内容（Resources\MainMenu.ini [lblHintText]）。</summary>
public sealed class TipContent
{
    public TipContent(IReadOnlyList<string> items, int intervalMs)
    {
        Items = items;
        IntervalMs = intervalMs;
    }

    public IReadOnlyList<string> Items { get; }

    public int IntervalMs { get; }

    public bool HasItems => Items.Count > 0;
}

public sealed class TipService
{
    private readonly string _gameRoot;
    private readonly TipsText _text;

    internal TipService(string gameRoot, TipsText text)
    {
        _gameRoot = gameRoot;
        _text = text;
    }

    public TipContent Load()
    {
        IniDocument ini = IniDocument.Load(Path.Combine(_gameRoot, "Resources", "MainMenu.ini"));

        bool visible = ini.GetBool("lblHintText", "Visible", true);
        int interval = ini.GetInt("lblHintText", "Interval", 5000);
        string raw = ini.Get("lblHintText", "TextList") ?? string.Empty;

        // 多条贴士以 @ 分隔
        List<string> items = raw
            .Split('@', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Where(text => text.Length > 0)
            .ToList();

        // 按序号查翻译表（Plugin:Tips:Tip.N），未收录时保留原文
        for (int i = 0; i < items.Count; i++)
            items[i] = _text.T(i + 1, items[i]);

        return new TipContent(visible ? items : new List<string>(), interval <= 0 ? 5000 : interval);
    }
}

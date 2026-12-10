# Blazor CNCNet Client · 主菜单小贴士插件 / Main Menu Tips Plugin

在 Blazor CNCNet Client 主菜单右下角轮播小贴士。文本来自游戏现有的 `Resources\MainMenu.ini [lblHintText]`，支持多语言，样式可自由替换。

A small plugin for **Blazor CNCNet Client** that shows rotating tips at the bottom-right corner of the main menu. Tip texts come from the existing `Resources\MainMenu.ini [lblHintText]` section. Multi-language is supported and the look can be fully customized with CSS.

---

## 功能 / Features

- 主菜单显示贴士，离开主菜单自动隐藏 / Shows tips on the main menu only; automatically hidden on other pages.
- 多条贴士按 `Interval` 轮播 / Rotates multiple tips using the configured `Interval`.
- 直接复用客户端已有的贴士配置，无需额外数据文件 / Reuses the client's existing tip configuration — no extra data file required.
- 按序号接入 `Translation.ini` 翻译 / Localizes each tip by index through `Translation.ini`.
- 独立脚本与样式，不依赖其他插件 / Self-contained script and stylesheet; no dependency on other plugins.

## 环境要求 / Requirements

| 项目 / Item | 要求 / Requirement |
| --- | --- |
| 客户端 / Client | 支持插件（插件契约 `ApiVersion = 1`）/ Plugin-enabled client (contract `ApiVersion = 1`) |
| 构建 / Build | .NET 10 SDK |
| 宿主程序集 / Host assemblies | `CnCNetClient.Core.dll`（编译期引用，运行时由客户端加载）/ referenced at compile time only |

> 插件目录会随客户端加载 `CnCNetClient.Plugin.Abstractions`，请勿把契约 DLL 复制到插件目录，否则会出现类型身份冲突。
> The contract assembly is loaded by the client; never copy `CnCNetClient.Plugin.Abstractions.dll` into the plugin folder.

## 安装 / Installation

1. 把构建产物复制到插件目录 / Copy the build output into a plugin folder:

```
<游戏根目录>/Plugins/tips/
├─ TipsPlugin.dll
├─ plugin.ini
├─ tips.css
└─ tips.js
```

2. 在 `Resources\ClientDefinitions.ini` 的 `[Plugins]` 节登记 / Register the plugin in `Resources\ClientDefinitions.ini`:

```ini
[Plugins]
; 键 = 插件 Id，值 = 插件目录（相对安装根，正斜杠）
tips=Plugins/tips
```

3. 重启客户端。/ Restart the client.

> 目录名不必叫 `tips`，但 `[Plugins]` 的键必须与 `plugin.ini` 的 `Id` 一致。
> The folder name is free, but the `[Plugins]` key must match `Id` in `plugin.ini`.

## 配置贴士 / Configuring Tips

贴士读取客户端已有的 `Resources\MainMenu.ini`，不需要本插件自己的配置文件：

Tips are read from the existing `Resources\MainMenu.ini`:

```ini
[lblHintText]
; 是否显示贴士（true/false，缺省 true）
Visible=true
; 轮播间隔，单位毫秒（<=0 时按 5000 处理）
Interval=5000
; 多条贴士用 @ 分隔（注意：值中不要出现英文分号 ;，它会被当成行内注释截断）
TextList=第一条贴士@第二条贴士@第三条贴士
```

- 只有一条时不轮播，固定显示。/ A single tip is shown statically, no rotation.
- 修改后重新进入主菜单即可生效，无需重启。/ Re-enter the main menu to apply changes; no restart needed.

## 多语言 / Localization

插件支持两种放翻译的方式：**插件自带语言包**（推荐，插件可独立分发）和客户端语言包。

The plugin supports two places for translations: **plugin-bundled language files** (recommended, keeps the plugin self-contained) and the client translation files.

### 1. 插件自带语言包 / Plugin-bundled language files

```
Plugins/tips/Translations/
├─ zh-Hans.ini
└─ en.ini
```

```ini
[Values]
Plugin:Tips:Tip.1=点击右下角的版本号可以查看更新日志
Plugin:Tips:Tip.2=如果自动更新失败可以尝试从更新日志顶部的下载链接重新安装
```

- 键写完整（`Plugin:Tips:Tip.N`），与客户端 `Translation.ini` 一致；宿主启动时会自动合并本文件，插件内部也会直接读取，两条路等价。/ Keys are fully qualified and match `Translation.ini`; the host merges this file on startup and the plugin also reads it directly.
- 语言码按客户端当前语言匹配：`zh-Hans` → `zh` → 父级，最后回退 `en`。/ Locale matching follows the client UI culture, then falls back to `en`.
- 仓库自带两份模板，默认全部注释，不覆盖任何文案；去掉分号填写即可。/ Two templates ship with the repo; everything is commented out by default.
- 只有配置了的 `Tip.N` 才生效，未配置的条目自动回退。/ Only configured `Tip.N` entries take effect; others fall back.

### 2. 客户端语言包 / Client translation files

也可以写在客户端的语言包里（多个插件集中管理时更方便）：

You may also put keys in the client's translation files:

```
Resources/Translations/zh-Hans/Translation.ini
Resources/Translations/en/Translation.ini
```

```ini
Plugin:Tips:Tip.1=点击右下角的版本号可以查看更新日志
Plugin:Tips:Tip.2=如果自动更新失败可以尝试从更新日志顶部的下载链接重新安装
```

英文包示例 / English example:

```ini
Plugin:Tips:Tip.1=Click the version number at the bottom right to view the changelog.
Plugin:Tips:Tip.2=If the automatic update fails, try reinstalling from the download link at the top of the changelog.
```

### 查找顺序 / Lookup order

1. `插件目录\Translations\<locale>.ini [Values] Plugin:Tips:Tip.N` / plugin-bundled file
2. `Resources\Translations\<locale>\Translation.ini` 的 `Plugin:Tips:Tip.N`
3. `Plugin:CwUi:Tip.N`（兼容旧的 CW UI 插件翻译 / backward compatible with the old CW UI plugin）
4. `MainMenu.ini` 中的原文 / raw text from `MainMenu.ini`

语言由客户端当前语言决定；缺少翻译键时自动回退，不会报错。
The active language follows the client. Missing keys simply fall back — no errors.

## 构建 / Build

```powershell
# 在仓库根目录执行 / run at the repository root
dotnet build src/BlazorCncnetClientPluginTips/BlazorCncnetClientPluginTips.csproj -c Release `
  -p:CwClientAppDir="F:\path\to\client\ClientApp"
```

- `CwClientAppDir` 指向客户端安装目录下的 `ClientApp`（用于引用 `CnCNetClient.Core.dll`）。也可以在 csproj 里改默认值。
- `CwClientAppDir` points to the client's `ClientApp` folder (used for `CnCNetClient.Core.dll`). You may also edit the default in the csproj.
- 产物在 `src/BlazorCncnetClientPluginTips/bin/Release/net10.0/`，其中 `TipsPlugin.dll`、`plugin.ini`、`tips.css`、`tips.js` 即为部署所需文件。
- Output lives in `.../bin/Release/net10.0/`; deploy `TipsPlugin.dll`, `plugin.ini`, `tips.css` and `tips.js`.

## 部署 / Deployment

手动部署 / Manual: 复制上面 4 个文件到 `<游戏根>/Plugins/tips/`，并在 `[Plugins]` 中登记。

脚本部署示例 / Script example:

```powershell
$src = "src/BlazorCncnetClientPluginTips/bin/Release/net10.0"
$dst = "F:\path\to\game\Plugins\tips"
New-Item -ItemType Directory -Force -Path $dst | Out-Null
Copy-Item "$src\TipsPlugin.dll","$src\plugin.ini","$src\tips.css","$src\tips.js" $dst -Force
# 插件自带语言包（可选；没有自定义翻译时可跳过）
if (Test-Path "$src\Translations") {
  Copy-Item "$src\Translations" $dst -Recurse -Force
}
# 然后在 Resources\ClientDefinitions.ini 的 [Plugins] 加一行：tips=Plugins/tips
```

## 自定义样式 / Styling

样式在 `tips.css`，使用宿主 CSS 变量并带兜底值，换主题时会自动跟随：

The stylesheet lives in `tips.css`. It uses the client's CSS variables with fallbacks, so it follows the active theme:

| 变量 / Variable | 作用 / Purpose | 兜底 / Fallback |
| --- | --- | --- |
| `--text-2` | 文字颜色 / text color | `#b9c6d2` |
| `--line` | 边框色 / border color | 半透明浅蓝 / translucent blue |
| `--cyan` | 左侧色条与图标 / accent bar and icon | `#38e1ff` |
| `--tp-bg` | 背景（可自行覆盖）/ background override | 深色渐变 / dark gradient |

常见改动 / Common tweaks:

```css
.tp-tips {
  right: 32px;   /* 距右边距 / distance from right */
  bottom: 60px;  /* 距底边距 / distance from bottom */
  font-size: 12.5px;
  max-width: min(560px, 54vw);
}
```

> 修改 `tips.css` 后重启客户端生效；宿主会以 `<link>` 注入该文件。
> Restart the client after editing `tips.css`; the client injects it as a `<link>`.

## 与其他插件共存 / Coexistence

本插件通过 `layout.topbar` 槽位挂载覆盖层。如果你同时启用了自带贴士的插件（例如 CW UI），**两个插件都会读取同一份 `MainMenu.ini` 并各显示一份贴士**，出现重复。

This plugin mounts its overlay via the `layout.topbar` slot. If you also enable another plugin that renders the same tips (for example CW UI), both will read the same `MainMenu.ini` and show duplicate banners.

建议 / Recommendation:

- 只启用其中一个贴士插件；或 / Enable only one of them, or
- 保留 CW UI 时把本插件的 `Visible` 关掉是无法区分来源的，请直接不启用本插件。/ If CW UI already provides tips, simply disable this plugin.

## 故障排查 / Troubleshooting

| 现象 / Symptom | 排查 / Check |
| --- | --- |
| 主菜单没有贴士 / No tips | `[Plugins]` 是否登记、`plugin.ini` 的 `Id`/`ApiVersion` 是否匹配；日志中是否有插件加载记录 / check `[Plugins]`, `Id`, `ApiVersion` and the client log |
| 贴士不轮播 / No rotation | 只有一条贴士，或 `Interval` 配置异常 / only one tip exists or `Interval` is invalid |
| 贴士被截断 / Truncated text | `TextList` 值里出现英文分号 `;`，被视为注释 / a `;` inside `TextList` is treated as a comment |
| 英文不生效 / No English | 语言包里缺少 `Plugin:Tips:Tip.N`，或客户端语言不是英文 / missing keys or client language is not English |
| 出现两份贴士 / Duplicate tips | 同时启用了其他贴士插件 / another tips plugin is enabled |

日志位置 / Log location: `<游戏根>/ClientApp/logs/client-*.log`。

## 目录结构 / Repository Layout

```
blazor-cncnet-client-plugin-tips/
├─ README.md
├─ .gitignore
└─ src/BlazorCncnetClientPluginTips/
   ├─ BlazorCncnetClientPluginTips.csproj
   ├─ TipsPluginEntry.cs            # 插件入口 / plugin entry
   ├─ plugin.ini                    # 插件自描述 / plugin manifest
   ├─ tips.css                      # 贴士样式 / tip styles
   ├─ tips.js                       # 覆盖层脚本 / overlay script
   ├─ Components/
   │  └─ TipsOverlayHost.razor      # layout.topbar 槽位宿主 / slot host
   ├─ Translations/                 # 插件自带语言包模板 / bundled locale templates
   │  ├─ zh-Hans.ini
   │  └─ en.ini
   └─ Services/
      ├─ TipService.cs              # 读取 MainMenu.ini / reads MainMenu.ini
      ├─ TipLocalizer.cs            # 插件自带语言包 / bundled locale files
      ├─ TipsText.cs                # 翻译查找链 / translation lookup chain
      └─ IniDocument.cs             # 极简 INI 解析 / minimal INI parser
```

# 自定义 Toolbar

项目通过 `me.xw.toolbarextension` 把静态 IMGUI 方法注册到 Unity 主工具栏。业务代码只需添加 `[Toolbar]`，不需要修改 Unity 内部 Toolbar 类型。

## 在 Unity 6000.7 中显示按钮

点击主工具栏右端的 **⋮ → Toolbar Extension**，勾选 **Left** 即可看到 `Launcher`。**Right** 显示 `ExportExcel` 等右侧工具。要同时显示两侧，选择 **Show All**。

## 最小示例

```csharp
using ToolbarExtension;
using UnityEditor;
using UnityEngine;

namespace Game.Editor
{
    internal static class BuildToolbar
    {
        private static readonly GUIContent s_Content =
            new("Build", "Open Build Tool");

        [Toolbar(OnGUISide.Right, 10)]
        private static void OnToolbarGUI()
        {
            if (GUILayout.Button(s_Content))
            {
                EditorApplication.ExecuteMenuItem("Game/Build Tool Editor");
            }
        }
    }
}
```

方法必须是静态、无参数。ToolbarHelper 通过 `methodInfo.Invoke(null, null)` 调用；实例方法或带参数方法会在编辑器初始化或绘制时失败。

## 特性参数

```csharp
[Toolbar(OnGUISide side, int priority)]
```

| 参数 | 说明 |
| --- | --- |
| `side` | `Left` 或 `Right` 工具栏区域 |
| `priority` | 同一区域内的排序权重 |

插件在左侧按 `priority` 从小到大调用绘制方法，在右侧从大到小调用。同一区域内需要固定顺序的按钮应使用不同的权重。

## 当前项目按钮

| 按钮/控件 | Side | Priority | 作用 |
| --- | --- | --- | --- |
| 场景下拉框 | Left | -999 | 打开 `Assets/Res` 中的场景 |
| ET/GameHot 目录聚焦 | Left | -2 | 快速定位模块目录 |
| 公共目录聚焦 | Left | -1 | 快速定位常用目录 |
| `ETCompile` / `ETReload` | Left | 0 | 编译或重载 ET DLL |
| `HotCompile` | Left | 50 | 编译 GameHot DLL |
| `Launcher` | Left | 100 | 从 Launcher 场景进入播放 |
| Open 文件夹组 | Right | -1 | 打开 Excel、Proto、Build 目录 |
| `ReloadExcel` | Right | 98 | 播放中重载 ET 表 |
| `ExportExcel` | Right | 99 | 执行 ExcelExporter |

模块按钮受编译符号控制，不会在所有模式同时出现。

![Toolbar 示例](png/toolbar.png)

## Unity 版本适配

当前工程使用 Unity `6000.7.0f1`。ToolbarExtension 在 `6000.7` 起使用公开的 `MainToolbarCustomElement` 挂载左右区域，在 `6000.3` 至 `6000.6` 使用旧的 `MainToolbarCustom`。UI Toolkit 承载主工具栏，业务按钮继续由原有的 `OnToolbarGUI()` 通过 IMGUI 绘制。

## 绘制建议

- 用静态只读 `GUIContent`，避免每帧分配。
- 耗时任务使用异步流程或启动外部进程，不要阻塞 OnGUI。
- 用 `EditorGUI.BeginDisabledGroup` 明确不可用状态。
- 按钮文本保持短小，把详细说明放在 Tooltip。
- 播放状态、编译状态和重复点击保护应在方法内部处理。

## 常见问题

### 按钮没有出现

先确认对应的 **Left** 或 **Right** 已启用。如果同侧其他按钮可见，检查该脚本所在 Editor 程序集是否启用、是否引用 `ToolbarExtension`，以及绘制方法是否标记 `[Toolbar]`。

### 升级后提示 Failed loading overlay

如果 `Failed loading overlay "Left"!` 或 `"Right"!` 的堆栈指向 `ToolbarHelper.CreateCustomElement`，且内层异常为 `ArgumentNullException: type`，说明旧包仍在反射查找 `MainToolbarCustom`。在 Package Manager 中更新 **Toolbar Extension**，并核对 `Unity/Packages/packages-lock.json` 中 `me.xw.toolbarextension` 的 `hash`。本工程锁定的 `81d680a` 已包含 `6000.7` 适配，旧提交 `ecb4645` 缺少这项修复。

### 点击时报 TargetException

方法不是 static，或签名带参数。改为静态无参方法。

### 修改后没有刷新

Toolbar 方法在静态构造时扫描。等待脚本重载；仍未刷新时重开 Unity 编辑器。

## 关键代码

| 作用 | 文件 |
| --- | --- |
| 项目示例 | `Game/Editor/ToolBar/` |
| ET Toolbar | `Game/ET/Editor/ToolBar/` |
| GameHot Toolbar | `Game/Hot/Loader/Editor/ToolBar/` |
| Package 依赖 | `Unity/Packages/manifest.json` |

Package 源码来自 [ToolbarExtension](https://github.com/XuToWei/ToolbarExtension)。

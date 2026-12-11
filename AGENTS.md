# AGENTS.md

This file provides guidance to Codex (Codex.ai/code) when working with code in this repository.

## Project Overview

GameDevelopmentKit is a dual-end (client/server) game development framework for Unity. It combines:
- **Server**: ET 8.1 Framework
- **Client**: UnityGameFramework (GF) with ET modules integrated
- **Hot Reload**: HybridCLR
- **Async**: UniTask (replaces ETTask)
- **Configuration**: Luban

## Build Commands

### Prerequisites
- .NET 10 SDK (selected by `global.json`); server applications and tools target `net10.0`. Analyzers/source generators retain `netstandard2.0` for Unity compatibility.
- Aspire: .NET 10 SDK provides DNX and the pinned Aspire CLI bundle (see Book/管理后台.md).
- Unity 6000.7.0f1 (see `Unity/ProjectSettings/ProjectVersion.txt`)
- MongoDB 4.4+ (optional, for server features; required by MongoDB.Driver 3.14)
- Paid plugin: Odin Inspector 4.1.0.0; use the same version of Odin Validator when installed
- Unity CLI (optional, for Editor automation) with the project's `com.unity.pipeline` 1.1.0

### Running in Editor
1. Open Unity project, wait for compilation
2. Open `Kit.sln` in IDE and compile (needed for tools: config export, file server, code analysis)
3. Click **Launcher** on the main toolbar to run the ET Demo. If it is hidden, enable **⋮ → Toolbar Extension → Left**.

### Building
1. After changing the Unity Editor or HybridCLR package version, reinstall the local IL2CPP environment with `HybridCLR/Installer...` before preparing hot reload.
2. Run HybridCLR hot-reload preparation and regenerate DLLs/AOT metadata (see Book/HybridCLR热更.md).
3. Use the one-click build tool to rebuild resources and the Player (see Book/一键打包.md).

## Solution Files
- `Kit.sln` - Main solution for tools and utilities
- `DotNet/DotNet.sln` - Server-side .NET projects
- `Unity/Unity.sln` - Unity C# projects

## Architecture

### Directory Structure
```
DotNet/           # Server-side .NET code
├── App/          # Application entry points
├── Core/         # Core server logic
├── Hotfix/       # Hot-reloadable server code
├── Loader/       # Loading logic
├── Model/        # Data models
└── ThirdParty/   # Third-party libraries

Share/            # Shared tools
├── Analyzer/     # Code analyzers
├── FileServer/   # Resource file server
├── Libs/         # Shared libraries
└── Tool/         # Development tools

Tools/            # Build and development tools
├── Config/       # Configuration files
├── Luban/        # Luban config tool with extensions
└── Shell/        # Build scripts

Unity/Assets/Scripts/
├── Game/         # Game-specific code
│   ├── Base/     # Base classes
│   ├── Container/# Containers (e.g., EntityContainer, ResourceContainer)
│   ├── ET/       # ET framework integration (ETUI, ETEntity)
│   │   ├── Code/                    # ET框架业务代码
│   │   │   ├── Editor/              # 编辑器代码
│   │   │   ├── Hotfix/              # 热更逻辑代码
│   │   │   │   ├── Client/          # 客户端逻辑 (Demo, LockStep, Module, Plugins)
│   │   │   │   ├── Server/          # 服务器逻辑 (Benchmark, Demo, LockStep, Module)
│   │   │   │   └── Share/           # 客户端服务器共享代码
│   │   │   ├── HotfixView/          # 热更视图逻辑
│   │   │   ├── Model/               # 数据模型
│   │   │   └── ModelView/           # 视图模型
│   │   ├── Editor/                  # ET编辑器工具
│   │   └── Loader/                  # ET初始化和加载
│   │       ├── Helper/              # 工具类 (PathHelper, UGFHelper等)
│   │       ├── Mono/                # MonoBehaviour脚本
│   │       ├── Plugins/             # 扩展插件
│   │       └── UGF/                 # UnityGameFramework集成
│   │           ├── Entity/          # ETEntity - GF Entity与ET集成
│   │           ├── UIForm/          # ETUI - GF UI与ET集成
│   │           └── UIWidget/        # ET UIWidget组件
│   ├── Entity/   # GF Entity wrappers
│   ├── Generate/ # Generated code (Luban configs, proto)
│   ├── Hot/      # Hot-reloadable game code
│   │   ├── Code/                    # 热更游戏代码 (会被HybridCLR热更)
│   │   │   ├── Base/                # 入口点 (HotEntry.cs)
│   │   │   ├── Definition/          # 定义 (Constant, DataStruct, Enum)
│   │   │   ├── Editor/              # 编辑器代码
│   │   │   ├── Entity/              # 实体 (EntityData, EntityLogic)
│   │   │   ├── Game/                # 游戏模式 (GameBase, SurvivalGame)
│   │   │   ├── Generate/            # 自动生成代码 (勿手动修改)
│   │   │   │   ├── Luban/           # Luban配置表代码
│   │   │   │   ├── Message/         # Proto消息代码
│   │   │   │   └── UGF/             # UGF ID定义 (EntityId, UIFormId等)
│   │   │   ├── HPBar/               # 血条组件
│   │   │   ├── Procedure/           # 游戏流程 (Launch, Menu, Main, ChangeScene等)
│   │   │   ├── Scene/               # 场景相关
│   │   │   ├── Tables/              # Luban表加载
│   │   │   ├── UI/                  # UI界面 (MenuForm, SettingForm, DialogForm等)
│   │   │   └── Utility/             # 工具类
│   │   └── Loader/                  # 非热更初始化代码
│   │       ├── Base/                # HotComponent入口
│   │       ├── Editor/              # 编辑器工具 (Build, ToolBar)
│   │       ├── Entity/              # 基础Entity类
│   │       ├── Network/             # 网络模块 (Packet, PacketHandler)
│   │       └── UI/                  # 基础UI类
│   ├── HybridCLR/# HybridCLR integration
│   ├── Procedure/# Game procedures/states
│   └── UI/       # UI code
├── Library/      # Third-party and extension libraries
│   ├── ET/                      # ET框架核心代码
│   │   ├── Core/                # ET核心模块
│   │   └── ThirdParty/          # ET第三方依赖
│   ├── Extension/               # 扩展库
│   │   ├── StateController/     # 状态控制器
│   │   └── UniTask/             # UniTask异步库扩展
│   ├── FolderTag/               # 文件夹标签工具
│   ├── LubanLib/                # Luban运行时库
│   │   ├── Editor/              # Luban编辑器工具
│   │   └── Runtime/             # Luban运行时代码
│   ├── ReplaceComponent/        # 组件替换工具
│   ├── SocoTool/                # Soco工具集
│   ├── UGF/                     # UnityGameFramework
│   │   ├── GameFramework/       # GF核心框架
│   │   ├── GameFramework.prefab # GF预制体
│   │   ├── UnityGameFramework/  # UGF运行时
│   │   └── UnityGameFramework.Extension/  # UGF扩展
│   │       └── Runtime/
│   │           ├── Awaitable/       # 异步等待扩展
│   │           ├── AssetCollection/ # 资源集合
│   │           ├── CodeRunner/      # 代码运行器
│   │           ├── NetworkService/  # 网络服务
│   │           ├── SpriteCollection/# 精灵集合
│   │           ├── TextureSet/      # 纹理集
│   │           ├── Timer/           # 定时器
│   │           ├── TimingWheel/     # 时间轮
│   │           └── WebSocket/       # WebSocket支持
│   └── UXTool/                  # UX工具集
└── Other/        # Miscellaneous code
```

**ET关键文件**: `ET/Loader/Init.cs`, `ET/Loader/CodeLoader.cs`, `ET/Loader/UGF/UGFEntitySystemSingleton.cs`

**Hot关键文件**: `Hot/Code/Base/HotEntry.cs`, `Hot/Code/Procedure/ProcedureComponent.cs`, `Hot/Loader/Init.cs`

**Hot模块注意**: `Code/` 目录会被HybridCLR热更新，`Loader/` 目录不会热更

### Key Patterns

**Module Switching**: The framework supports flexible switching between ET logic and GF logic, and between hot-reload and non-hot-reload modes. This affects link.xml optimization for build size.

**Code Binding**: Uses custom CodeBind tool for resource-to-code mapping. Recommended for UI development.

**State Controller**: Add macro `STATE_CONTROLLER_CODE_BIND` to auto-generate state data code during code binding.

**ETUI**: GF-based UI system integrated with ET (see `Unity/Assets/Scripts/Game/ET/Loader/UGF/UIForm`)

**ETEntity**: GF-based Entity system integrated with ET (see `Unity/Assets/Scripts/Game/ET/Loader/UGF/Entity`)

## UI创建流程

### 创建新UI的步骤

#### 第一步：创建预制体

在`Unity/Assets/Res/UI/UIForm/Hot/`目录下创建预制体（如TestForm.prefab）

#### 第二步：添加UI配置到Luban

1. 编辑Excel文件：`Design/Excel/GameHot/Datas/Game/UI.xlsx`
2. 在UIForm表中添加新行：
   - `Id`: 唯一ID (如 103)
   - `CSName`: C#类名 (如 TestForm)
   - `Desc`: 描述
   - `AssetName`: 资源路径 (如 Hot/TestForm)
   - `UIGroupName`: UI分组 (Default/Pop)
   - `AllowMultiInstance`: 是否允许多实例
   - `PauseCoveredUIForm`: 是否暂停被覆盖的UI
3. 运行Luban导出工具，自动生成`UIFormId.cs`

#### 第三步：创建UI代码（二选一）

**GameHot模式**

创建UI逻辑类（`Game/Hot/Code/UI/`）：
```csharp
public class TestForm : StarForceUIForm
{
    [SerializeField]
    private Button m_TestButton = null;

    public void OnTestButtonClick()
    {
        // 按钮点击逻辑
    }

    protected override void OnOpen(object userData)
    {
        base.OnOpen(userData);
    }

    protected override void OnClose(bool isShutdown, object userData)
    {
        base.OnClose(isShutdown, userData);
    }
}
```

将脚本挂载到预制体，打开UI：
```csharp
GameEntry.UI.OpenUIForm(UIFormId.TestForm);
```

**ET框架模式（ETUI）**

创建Model层（`ET/Code/ModelView/Client/`）：
```csharp
[ComponentOf(typeof(UIComponent))]
public class UIFormTestComponent : UGFUIForm<MonoUIFormTest>,
    IAwake, IUGFUIFormOnOpen, IUGFUIFormOnClose
{
}
```

创建Hotfix层（`ET/Code/HotfixView/Client/`）：
```csharp
[EntitySystemOf(typeof(UIFormTestComponent))]
public static partial class UIFormTestComponentSystem
{
    [UGFUIFormSystem]
    private static void UGFUIFormOnOpen(this UIFormTestComponent self)
    {
        // 打开逻辑
    }
}
```

### UI生命周期方法

- `OnInit`: 初始化（仅首次）
- `OnOpen`: 每次打开时调用
- `OnUpdate`: 每帧更新
- `OnPause/OnResume`: 被覆盖/恢复时
- `OnClose`: 关闭时调用
- `OnRecycle`: 回收到对象池

### UI关键文件位置

| 功能 | 路径 |
|------|------|
| UIFormId定义 | `Game/Hot/Code/Generate/UGF/UIFormId.cs` |
| Luban配置 | `Res/Editor/Luban/dtuiform.json` |
| UI预制体 | `Res/UI/UIForm/Hot/*.prefab` |
| UI代码 | `Game/Hot/Code/UI/*.cs` |
| ET UI框架 | `Game/ET/Loader/UGF/UIForm/` |

## Entity创建流程

### 创建新Entity的步骤

#### 第一步：创建预制体

在`Unity/Assets/Res/Entity/`目录下创建预制体（如NewEntity.prefab）

#### 第二步：添加Entity配置到Luban

1. 编辑Excel文件：`Design/Excel/GameHot/Datas/Game/Entity.xlsx`
2. 在Entity表中添加新行：
   - `Id`: 唯一ID (如 10000)
   - `CSName`: C#常量名 (如 NewEntity)
   - `Desc`: 描述
   - `AssetName`: 预制体名称
   - `EntityGroupName`: Entity分组
   - `Priority`: 优先级
3. 运行Luban导出工具，自动生成`EntityId.cs`

#### 第三步：创建Entity代码（二选一）

**GameHot模式**

创建EntityLogic（`Game/Hot/Code/Entity/EntityLogic/`）：
```csharp
public class NewEntity : Entity
{
    protected override void OnShow(object userData)
    {
        base.OnShow(userData);
    }

    protected override void OnHide(bool isShutdown, object userData)
    {
        base.OnHide(isShutdown, userData);
    }
}
```

显示Entity：
```csharp
GameEntry.Entity.ShowEntity<NewEntity>(EntityId.NewEntity);
```

**ET框架模式（ETEntity）**

创建Model层（`ET/Code/ModelView/Client/`）：
```csharp
[ComponentOf(typeof(UGFEntityComponent))]
public class UGFEntityTestComponent : UGFEntity<MonoUGFEntityTest>,
    IAwake, IUGFEntityOnInit, IUGFEntityOnShow, IUGFEntityOnHide
{
}
```

创建Hotfix层（`ET/Code/HotfixView/Client/`）：
```csharp
[EntitySystemOf(typeof(UGFEntityTestComponent))]
public static partial class UGFEntityTestComponentSystem
{
    [UGFEntitySystem]
    private static void UGFEntityOnShow(this UGFEntityTestComponent self)
    {
        // 显示逻辑
    }
}
```

### Entity生命周期方法

- `OnInit`: 首次创建时初始化
- `OnShow`: 显示时调用，接收EntityData
- `OnUpdate`: 每帧更新
- `OnHide`: 隐藏时调用
- `OnRecycle`: 回收到对象池

### Entity关键文件位置

| 功能 | 路径 |
|------|------|
| EntityId定义 | `Game/Hot/Code/Generate/UGF/EntityId.cs` |
| Luban配置 | `Res/Editor/Luban/dtentity.json` |
| Entity预制体 | `Res/Entity/*.prefab` |
| EntityData | `Game/Hot/Code/Entity/EntityData/*.cs` |
| EntityLogic | `Game/Hot/Code/Entity/EntityLogic/*.cs` |
| ET Entity框架 | `Game/ET/Loader/UGF/Entity/` |

## Tools

- **Luban Config Export**: Multi-threaded config export tool (Book/Luban配置.md)
- **Proto Generator**: Generates ET and GF format proto code (Book/Proto生成工具.md)
- **ET Code Generator**: Generates ETUI and GFEntity boilerplate (Book/ET代码生成工具.md)
- **Custom Toolbar**: Unity Editor toolbar extensions (Book/自定义Toolbar.md)
- **Localization**: Auto-generated multi-language configs from Luban export (Book/多语言.md)

## Documentation

Detailed documentation is in the `Book/` directory (in Chinese):
- HybridCLR热更.md - Hot reload workflow
- Luban配置.md - Configuration export
- Proto生成工具.md - Protocol buffer generation
- ET代码生成工具.md - Code generation
- 一键打包.md - One-click build
- 多语言.md - Localization
- 自定义Toolbar.md - Custom toolbar

## QQ Group
949482664

## Unity CLI（驱动 Unity Editor）

本工程使用 Unity CLI 和 `com.unity.pipeline` 驱动已打开的 Unity Editor。Unity 工程路径为仓库下的 `Unity/`。先运行 `unity command --project-path ./Unity` 发现命令组，再用 `unity command --project-path ./Unity <group>` 查询具体命令、参数、类型和默认值。以运行时发现结果为准；新增命令需等待 Unity 编译完成。

项目命令位于 `Unity/Assets/Scripts/Game/Editor/Cli/`，按 `game.codebind`、`game.statecontroller`、`game.uxtool`、`game.excel`、`game.luban` 分组。使用独立动作子命令和 snake_case CLI 参数；复杂 Excel 写入通过 `--input` 传结构化 JSON，DTO 字段使用 camelCase。CLI 输出选项（如 `--json`）放在 `command` 前；业务参数放在动作之后。完整示例见 `Book/UnityCLI.md` 和 `Book/Luban配置.md`。

Prefab 写操作自动保存，Scene 写操作标记 dirty；Excel 修改源表，不自动导出 Luban。CodeBind 生成新字段后等待编译，再执行 `game.codebind set_serialization`。Luban 导出后可能触发编译，应再次检查编译结果。项目命令需独立调用，不放进 `job batch`；磁盘文件修改不受 Unity Undo 事务保护。未连接到 Editor 时报告实际连接错误，不创建任何旧桥接目录。

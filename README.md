<div align="center">

# GameDevelopmentKit

**把客户端、服务端和完整工具链装进同一个仓库的 Unity 游戏开发框架。**

本分支为 **联机幸存者 Demo**（ET 模式）：展示登录、房间、服务器权威模拟到 UGF 表现的双端链路。

[![Unity](https://img.shields.io/badge/Unity-6000.7-222222?style=flat-square&logo=unity)](https://unity.com/releases/editor/whats-new/6000.7.0f1)
[![.NET](https://img.shields.io/badge/.NET-10-512BD4?style=flat-square&logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/download/dotnet/10.0)
[![ET](https://img.shields.io/badge/ET-8.1-1f6feb?style=flat-square)](https://github.com/egametang/ET/commit/b7bdaa0dcd5c682d968ec8922eb7a6dc4637011c)
[![HybridCLR](https://img.shields.io/badge/Hotfix-HybridCLR-orange?style=flat-square)](https://github.com/focus-creative-games/hybridclr)
[![Luban](https://img.shields.io/badge/Config-Luban-0ea5e9?style=flat-square)](https://github.com/focus-creative-games/luban)
[![License](https://img.shields.io/badge/License-MIT-22c55e?style=flat-square)](LICENSE)

服务端基于 [ET 8.1]，客户端以 [UnityGameFramework] 为底座。  
业务可走纯 GF（GameHot）或 ET，热更新由 [HybridCLR] 按需叠加。

</div>

## 联机幸存者 Demo

仓库当前内置一个基于 ET 模式的联机幸存者 Demo，用于展示 GDK 从登录、房间、服务器权威模拟、状态同步到 UGF 表现的完整双端开发链路。服务器使用固定的 `SurvivorRoomManager` 管理房间，并为每个房间动态创建独立的 `SurvivorRoomRoot` Fiber；客户端通过 ReactiveBinding 接收完整/增量快照，使用 ETUI 和 ETEntity 驱动界面与战斗表现。

Demo 已包含房间号创建与加入、最多 4 人联机、房主开局、玩家移动与本地预测、怪物追逐、自动射击、经验拾取与升级、技能三选一、伤害数字、生命条和游戏结束界面。当前客户端 `AppType` 已设置为 `Survivor`，用 Unity 打开 `Unity/Assets/Launcher.unity` 并运行即可从登录界面进入 Demo。

详细设计和代码位置见 [联机幸存者 Demo 实现说明](Design/Document/联机幸存者Demo实现说明.md)、[架构需求](Design/Document/联机幸存者Demo架构需求.md) 和 [ET 业务模块开发与重构经验](Book/ET业务模块开发与重构经验.md)。

## 适合谁

- 要做 Unity 双端，并且需要热更新、导表和协议生成的团队
- 熟悉 Game Framework，想补齐服务端、编辑器工具和发布链路
- 熟悉 ET，想要成熟的 GF 客户端、UI 工作流和一键打包

定位与最短上手路径在本页；具体流程以 [Book 文档](Book/README.md) 为准。

## 为什么选 GDK

<table>
<tr>
<td width="50%" valign="top">

**生产级完整链路**

经商业项目验证。配置、协议、热更新、UI、网络到构建发布是一条链路，不是 Demo 拼盘。

</td>
<td width="50%" valign="top">

**双端共享，少写一遍**

Unity 客户端与 ET 服务端共用协议、配置和基础设施。改协议、改表，两端一起生效。

</td>
</tr>
<tr>
<td width="50%" valign="top">

**模式可选，不绑死架构**

GameHot 走 GF + Mono；ET 走 Entity / System / Fiber。热更新是叠加开关，不是第三条业务线。

</td>
<td width="50%" valign="top">

**工具链开箱即用**

Luban、Proto、CodeBind、一键打包、Unity CLI、管理后台都已接进工程，打开就能用。

</td>
</tr>
</table>

## 架构一览

GameHot 与 ET 二选一。`UNITY_HOTFIX` 可叠加，把当前业务改为 DLL 热更。

```mermaid
flowchart TB
    L["Launcher"] --> GF["UnityGameFramework"]
    GF --> P["ProcedurePreset"]
    P -->|"UNITY_GAMEHOT"| H["GameHot"]
    P -->|"UNITY_ET"| E["ET 客户端"]
    H -.->|"协议 / 配置"| S["ET 服务端"]
    E -->|"网络消息"| S
    S --> A["Admin / Aspire"]
```

切换模式时，编辑器会同步 Luban 工程、资源收集规则、`link.xml` 和 HybridCLR 程序集列表。目录与边界见 [项目结构](Book/Project结构.md)。

## 快速开始

**环境：** [Unity 6000.7.0f1](https://unity.com/releases/editor/whats-new/6000.7.0f1) · [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) · MongoDB 4.4+（按需）

仓库版本以 [ProjectVersion.txt](Unity/ProjectSettings/ProjectVersion.txt) 和 [global.json](global.json) 为准。Luban 扩展是 Git 子模块，克隆时请带上。

```powershell
git clone --recurse-submodules https://github.com/XuToWei/GameDevelopmentKit.git
cd GameDevelopmentKit
dotnet build Kit.sln
```

已有仓库缺少子模块时，先执行 `git submodule update --init --recursive`。

用 Unity 打开 `Unity/`，等待编译完成，点击主工具栏 **Launcher** 进入 Play。

> [!TIP]
> 看不到 Launcher 时：工具栏右端 **⋮ → Toolbar Extension → Left**。也可打开 `Assets/Launcher.unity` 后点 Play。

也可在 Rider 中编译 `Kit.sln`，或在 Unity 里选择 `Game > Build Tool Editor`。

模式切换、独立服务端、旧工程升级见 [完整快速开始](Book/快速开始.md)。

> [!NOTE]
> 编辑器依赖 [Odin Inspector](https://assetstore.unity.com/packages/tools/utilities/odin-inspector-and-serializer-89041) `4.1.0.0`，需自行购买。同时使用 Validator 时保持相同版本。

## 运行模式

| 模式 | 编译符号 | 你得到什么 |
| --- | --- | --- |
| 纯 GF（GameHot） | `UNITY_GAMEHOT`（必选） | GF 客户端 + GameHot 业务程序集 |
| ET | `UNITY_ET` | ET 实体系统，客户端与服务端共享业务模型 |
| 热更新 | 叠加 `UNITY_HOTFIX` | 当前业务改为 DLL 资源加载 |

`UNITY_ET` 与 `UNITY_GAMEHOT` 互斥。两个业务符号都未启用时，只进入基础兜底流程，不会加载 GameHot 业务。

## 能力一览

**开发**

- [ETUI][ETUI] / [ETEntity][ETEntity]：GF 的 UI 与 Entity 接入 ET 生命周期，[UniTask] 统一异步
- [CodeBind]、[StateController]、[ReactiveBinding]：组件绑定、UI 状态、响应式数据
- [UXTool] 做 UI，[AssetSet] 管图，[ResourceOptimize] 减冗余

**数据与协议**

- [Luban] 多工程并行导出配置；[多语言](Book/多语言.md) 从 Excel 到运行时加载
- [Proto2CS] 同时生成 ET / MemoryPack 与 GF / Protobuf

**发布与运维**

- [HybridCLR] 管理热更程序集、AOT 元数据与构建流程
- [一键构建]、[自定义 Toolbar][Toolbar]、[Unity CLI](Book/UnityCLI.md)
- [管理后台](Book/管理后台.md)（Blazor + Aspire）
- ET 微信小游戏：HTTPS 拉路由 + WSS 连 Router，详见 [HTTPS 与 WSS 部署](Book/HTTPS与WSS部署.md)
- GameHot 另有 [UnityWebSocket] 通道，与 ET Router 不是同一条链路

## 文档

| 你想做的事 | 去这里 |
| --- | --- |
| 第一次跑起来、选模式 | [快速开始](Book/快速开始.md) · [项目结构](Book/Project结构.md) |
| 写 UI / Entity | [UI 开发](Book/UI开发.md) · [Entity 开发](Book/Entity开发.md) · [AssetSet](Book/AssetSet.md) |
| 导表、多语言、协议 | [Luban](Book/Luban配置.md) · [多语言](Book/多语言.md) · [Proto](Book/Proto生成工具.md) |
| 生成 ET 业务模板 | [ET 代码生成](Book/ET代码生成工具.md) |
| 热更新、打包、后台 | [HybridCLR](Book/HybridCLR热更.md) · [一键打包](Book/一键打包.md) · [管理后台](Book/管理后台.md) |
| 微信小游戏联网 | [HTTPS 与 WSS 部署](Book/HTTPS与WSS部署.md) |
| WebGL / 边玩边下资源 | [一键打包](Book/一键打包.md) |
| 终端驱动 Editor | [Unity CLI](Book/UnityCLI.md) |
| 全部专题 | [Book 文档索引](Book/README.md) |

## 主要依赖

**核心框架** — [UnityGameFramework] · [UGFExtensions] · [ET 8.1]

**热更新与配置** — [HybridCLR] · [Luban] · [Luban Extension]

**异步、序列化与网络** — [UniTask] · [MemoryPack Extension] · [Protobuf Unity] · [UnityWebSocket]

**UI 与绑定** — [UXTool] · [CodeBind] · [StateController] · [ReactiveBinding] · [LoopScrollRect]

**编辑器** — [SocoTools] · [FolderTag]

## 交流与许可

QQ 群：`949482664`

项目代码采用 [MIT License](LICENSE)。第三方资源和插件遵循各自许可；Odin Inspector 需自行购买并遵守授权条款。

[Unity]: https://unity.com/
[UnityGameFramework]: https://github.com/EllanJiang/UnityGameFramework
[UGFExtensions]: https://github.com/FingerCaster/UGFExtensions
[ET 8.1]: https://github.com/egametang/ET/commit/b7bdaa0dcd5c682d968ec8922eb7a6dc4637011c
[HybridCLR]: https://github.com/focus-creative-games/hybridclr
[Luban]: https://github.com/focus-creative-games/luban
[Luban Extension]: https://github.com/XuToWei/Luban-Extension
[UniTask]: https://github.com/Cysharp/UniTask
[MemoryPack Extension]: https://github.com/XuToWei/MemoryPack-Extension
[Protobuf Unity]: https://github.com/XuToWei/Protobuf-Unity
[UnityWebSocket]: https://github.com/psygames/UnityWebSocket
[CodeBind]: https://github.com/XuToWei/CodeBind
[StateController]: https://github.com/XuToWei/StateController
[ReactiveBinding]: https://github.com/XuToWei/ReactiveBinding
[LoopScrollRect]: https://github.com/qiankanglai/LoopScrollRect
[UXTool]: https://uxtool.netease.com/
[SocoTools]: https://github.com/crossous/SocoTools
[FolderTag]: https://github.com/liyingsong99/FolderTag
[ETUI]: Book/UI开发.md
[ETEntity]: Book/Entity开发.md
[ResourceOptimize]: Unity/Assets/Scripts/Library/UGF/UnityGameFramework.Extension/Editor/Resource/ResourceOptimize.cs
[Proto2CS]: Book/Proto生成工具.md
[AssetSet]: Book/AssetSet.md
[Toolbar]: Book/自定义Toolbar.md
[一键构建]: Book/一键打包.md

# GameDevelopmentKit 文档

主 [README](../README.md) 负责项目定位和最短上手路径。Book 回答「怎么做、为什么这样做、产物在哪里」，具体流程以这里的专题为准。

## 推荐阅读路线

**第一次运行**

1. [快速开始](快速开始.md)
2. [项目结构与模式选择](Project结构.md)
3. 按所选模式阅读 [UI 开发](UI开发.md) 与 [Entity 开发](Entity开发.md)
4. 动态设置界面图片时阅读 [AssetSet 资源设置](AssetSet.md)

**配置与代码生成**

1. [Luban 配置](Luban配置.md)
2. [多语言](多语言.md)
3. [Proto 生成工具](Proto生成工具.md)
4. [ET 代码生成工具](ET代码生成工具.md)

**热更新、发布与运维**

1. [HybridCLR 热更新](HybridCLR热更.md)
2. [一键打包](一键打包.md)
3. [管理后台](管理后台.md)
4. [使用 Nginx 为微信小程序配置 HTTPS 和 WSS](HTTPS与WSS部署.md)

## 文档索引

| 分类 | 文档 | 解决的问题 |
| --- | --- | --- |
| 上手 | [快速开始](快速开始.md) | 环境、编译、模式选择与运行 |
| 架构 | [项目结构与模式选择](Project结构.md) | 代码放哪里、模块如何切换 |
| 开发 | [UI 开发](UI开发.md) | GameHot UI 与 ETUI 的完整流程 |
| 开发 | [AssetSet 资源设置](AssetSet.md) | UI 图片加载、远程缓存、共享与回收 |
| 开发 | [Entity 开发](Entity开发.md) | GameHot Entity 与 ETEntity 的完整流程 |
| 配置 | [Luban 配置](Luban配置.md) | 多工程并行导出、生成物与排错 |
| 配置 | [多语言](多语言.md) | Excel、运行时加载与编辑器预览 |
| 协议 | [Proto 生成工具](Proto生成工具.md) | ET / UGF 协议代码生成 |
| ET | [ET 代码生成工具](ET代码生成工具.md) | Component、UIForm、UIWidget、Entity 模板 |
| ET | [ET 动态事件](ET动态事件.md) | 按实体类型和 SceneType 广播事件 |
| 编辑器 | [自定义 Toolbar](自定义Toolbar.md) | 向 Unity 主工具栏注册按钮 |
| 编辑器 | [Unity CLI 自定义命令](UnityCLI.md) | 终端驱动 Editor：CodeBind、Excel、Luban |
| 构建 | [HybridCLR 热更新](HybridCLR热更.md) | 热更新 DLL 与 AOT 元数据准备 |
| 构建 | [一键打包](一键打包.md) | 资源、安装包和本地资源服务器 |
| 运维 | [管理后台](管理后台.md) | 服务器、玩家、版本与热更新管理 |
| 部署 | [HTTPS 与 WSS 部署](HTTPS与WSS部署.md) | Nginx 转发、微信合法域名和真机验收 |
| 规划中 | [动态扩容设计](动态扩容.md) | ET 服务发现、路由与弹性伸缩方案 |

<details>
<summary>阅读约定</summary>

- `Unity/...`、`Design/...` 等路径相对仓库根目录。
- `Assets/...` 是 Unity 工程内路径，完整路径需加 `Unity/` 前缀。
- 关键代码表中的 `Game/...`、`Library/...` 相对 `Unity/Assets/Scripts/`。
- 标注「自动生成」的文件只用于核对产物，不应手工修改。
- 菜单名称、编译符号和输出目录以当前代码为准。
- `Code/` 通常可进入 HybridCLR 热更新程序集；`Loader/` 是稳定加载层，不参与业务 DLL 热更新。

</details>

<details>
<summary>代码入口</summary>

| 领域 | 入口 |
| --- | --- |
| Unity 启动流程 | `Unity/Assets/Scripts/Game/Procedure/` |
| AssetSet | `Unity/Assets/Scripts/Library/UGF/UnityGameFramework.Extension/Runtime/AssetSet/` |
| ET 加载 | `Unity/Assets/Scripts/Game/ET/Loader/Init.cs` |
| GameHot 加载 | `Unity/Assets/Scripts/Game/Hot/Loader/Init.cs` |
| 配置导出 | `Share/Tool/ExcelExporter/` |
| Proto 生成 | `Share/Tool/Proto2CS/` |
| 构建工具 | `Unity/Assets/Scripts/Game/Editor/Build/` |

</details>

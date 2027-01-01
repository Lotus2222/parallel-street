# 平行街道 · 开发分区

一个功能方向对应一个开发会话。开始时说明要改的世界、触发动作和期望结果，结束时记下改过的共享文件、实机检查结果和待处理问题。跨模块需求由一个会话负责集成，避免两个会话同时改同一段输入或状态切换。

## 从哪个文件开始

| 会话 | 入口 | 重点检查 |
| --- | --- | --- |
| [平行宇宙切换系统](Assets/Street/WorldTravel) | [世界编号](Assets/Street/WorldTravel/StreetIndex.cs) · [目录](Assets/Street/WorldTravel/WorldMenu.cs) · [穿越](Assets/Street/WorldTravel/StreetPassage.cs) · [腕表选街](Assets/Street/WorldTravel/WristTravel.cs) | Crossings |
| [武器与战斗系统](Assets/Street/Combat) | [枪械操作](Assets/Street/Combat/Sidearm/SidearmControl.cs) · [命中表面](Assets/Street/Combat/Impact/StreetSurface.cs) · [出拳](Assets/Street/Combat/Melee/StreetPunch.cs) | GunKeys、Punch |
| [第一人称手臂与 UI](Assets/Street/FirstPerson) | [移动](Assets/Street/FirstPerson/Movement/StreetMovement.cs) · [手臂](Assets/Street/FirstPerson/Hands/WristRig.cs) · [士兵](Assets/Street/FirstPerson/Soldier/StreetSoldier.cs) · [物品栏](Assets/Street/FirstPerson/Inventory/InventoryPanel.cs) · [设置](Assets/Street/FirstPerson/Settings/LensPage.cs) | Soldier、Stance、Inventory、Mask |
| [敌人 AI 与角色](Assets/Street/Actors) | [锚点行为](Assets/Street/Actors/Anchor/VeilDirector.cs) · [遭遇](Assets/Street/Actors/Anchor/VeilEncounter.cs) · [动作](Assets/Street/Actors/HollowBody) · [行商与核心](Assets/Street/Actors/Merchants/CoreStory.cs) | Merchants、Story、Punch，另查 [VeilProof](Assets/Street/Validation/Checks/VeilProof.cs) 对应的遭遇场景 |
| [场景与美术资源](Assets/Street/Environment) | [街区生成](Assets/Editor/Worlds) · [美术工具](Assets/Editor/Art) · [角色导入](Assets/Editor/Actors) · [渲染](Assets/Street/Environment/Rendering) · [环境声](Assets/Street/Environment/Audio) | Spore、Pomegranate、Crossings，改水面时加 Soldier |
| [Bug 修复与性能优化](Assets/Street/Validation) | [验证入口](Assets/Street/Validation/Checks/WalkProof.cs) · [场景检查](Assets/Street/Validation/Checks) · [拍摄工具](Assets/Street/Validation/Capture) · [打包](Assets/Editor/Build/Make.cs) | 先复现，再跑受影响模块。性能对比固定世界、机位、分辨率和画质 |

## 共享代码和资源

- [Walk.cs](Assets/Street/WorldTravel/Walk.cs) 保留生命周期、输入调度与世界状态。移动、验证和拍摄分别在 StreetMovement、WalkProof 和 StreetTour 中。新增行为放在对应功能目录，输入顺序改动要同时检查菜单、持物和穿越。
- `Walk`、`WristRig`、`SummerSound` 和 `BuildLane` 等通过 C# 的 `partial` 共享类型。运行时目录共用同一程序集，编辑器脚本统一放在 [Assets/Editor](Assets/Editor) 下。移动脚本或资源时连同同名 `.meta` 一起移动，以保留场景引用。
- 世界内部编号、菜单顺序和 `earth-` 地址分别维护。用 `StreetIndex.Position` 和 `At` 转换编号与顺序。例如孢子之城的内部编号是 2，在目录排第 32。新增街区时检查 [场景生成](Assets/Editor/Build/Make.cs)、[扩展街区](Assets/Editor/Worlds/EightDistricts/EightStreet.cs)、菜单、烘焙数据和声音映射。
- [Resources](Assets/Resources) 中的模型、图标和音频按路径加载。[Assets/Street](Assets/Street) 根目录的着色器、包含文件和贴图保留原路径。地形、光照、材质和生成场景由 Unity 重建。

## 构建与复测

在装有 Windows 构建支持的 Unity 6000.5.4f1 环境中，从仓库根目录运行 PowerShell。首次构建、修改街区生成或烘焙逻辑后运行完整构建。

```powershell
./Tools/Build-Portico.ps1
./Tools/Test-Street.ps1
```

已有生成场景且只改运行时代码时，可以重新打包并选择检查项。

```powershell
./Tools/Build-Portico.ps1 -Package
./Tools/Test-Street.ps1 -Suite Soldier,Inventory,Mask
```

测试脚本按组启动 Windows 程序，检查退出码与每组的完成标记。日志和截图保存在 `Review/Tests-时间/组名`。任一组失败会返回错误。发布前从空工程重建，跑完整套检查，再核对 [版本记录](CHANGELOG.md) 与 Unity 的 `bundleVersion`。

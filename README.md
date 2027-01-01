# 平行街道 · Parallel Street

一条小巷，三十二个平行世界。每次穿越，14 号门口都停着同一辆绿自行车。

**源码 v1.2.0**　[版本记录](CHANGELOG.md)　·　[六个开发模块](MODULES.md)　·　[构建和实机检查](#从源码运行)

按 **Ctrl + .**（英文句号）直达岩窟城，也可以在 **Esc** 菜单选中 **earth-1964**。从拱门下沿坡走到观景台，远处山城的灯火会逐渐显露。

**[下载 Windows 版 v1.1.0](https://github.com/Lotus2222/parallel-street/releases/download/v1.1.0/ParallelStreet-Win64.zip)**　·　**[翻阅开发设定集](https://lotus2222.github.io/parallel-street/fieldbook.html)**　·　[全景街道 · 初版十九景](https://lotus2222.github.io/parallel-street/)

![earth-8080，永安冰室门前，雨水落在抬起的腕表上](docs/images/wrist-8080.webp)

从永安冰室门口抬起手腕，在屏幕上选中 earth-303。等波纹漫过街沿，看看手套上还剩多少雨水。

## 走进街道

下文按 v1.2.0 源码构建说明操作。上方的 v1.1.0 下载包含 30 个世界。

解压整个 Windows 64 位压缩包，运行 `ParallelStreet-26/ParallelStreet.exe`。无需安装 Unity。游戏含追逐、突然的声响和灯光闪烁。按 **F2** 可以调整视野、镜头晃动与准星。

| 操作 | 按键 |
| --- | --- |
| 走动、环顾、跑、跳 | WASD、鼠标、Shift、空格 |
| 按住蹲伏、蹲着潜行 | Ctrl、Ctrl + WASD |
| 空手出拳、左右交替 | 鼠标左键单击、连续点按 |
| 打开物品栏、移动装备 | B、鼠标拖放 |
| 抬起或放下腕表 | F |
| 空手抬腕后预选世界 | Q / E |
| 穿越、打开世界目录 | Tab、Esc |
| 放下腕表后拾取、车篮存取、组装 | E 或鼠标中键 |
| 放下腕表后向前扔出手中物品、在脚边轻放 | Q、X |
| 检视手枪或弹匣、结束检视 | V、再按一次 V |
| 退下弹匣 | R |
| 举枪、射击 | 鼠标右键、左键 |
| 静音、切换全屏 | M、F11 |

按 **Esc** 打开世界目录，当前街道会自动出现在视野内。每屏显示 3 行大卡片，每行 4 张。用鼠标滚轮上下浏览，也可以拖动右侧滑块或点击滚动条轨道。滚动时选中的目的地保持不变。

点击卡片或用**方向键**选择世界，按 **Enter** 穿越。**Page Up / Page Down** 翻页，**Home / End** 跳到首张或末张卡片。数字键和 Ctrl 加数字键都不会切换世界。

走到地面物品 **1.6 米** 内，看向枪身或弹匣再拾取。车篮存取和从篮里取零件组装需要靠到 **1.45 米** 内。拾取时角色会短暂下蹲，取车篮里的东西时动作更轻。舒适模式默认关闭这段自动动作。放进车篮的物品每次落点略有不同。在 earth-0660 的小凳旁按 **G** 坐下，再按一次起身。

检视手枪时，食指会接触扳机，枪不会自动开火。右键瞄准或左键射击都能打断检视。退下的弹匣会落在地上，余弹留在匣内。手握枪身，看向弹匣按 **E** 就能装回。

空手时，站立、行走或奔跑都能出拳。对准近处的追击者，命中可让它短暂踉跄。抬腕时不能出拳，持枪时左键仍是射击。

握在手里的物品会留在原来的世界。想把它带过街去，试试那辆车的前篮。重新启动游戏会开启新一局，保留显示与操作偏好。

## 两位行商与机械核心

在第 5 个世界 **earth-425** 的坡底蓝门外找蒸汽行商。见过它以后，连续离开这条街超过 30 秒，再回护栏旁看看。

<details>
<summary>如何获得磁吸面罩</summary>

按 **E** 拾取机械核心，用自行车篮把它带到第 16 个世界 **earth-79**。取出核心，对准咖啡车旁坐在红椅上的行商胸口按 **E**。等它恢复供电，接过面罩。按 **B**，将面罩拖到面部栏即可佩戴。要把它带到孢子之城，记得先放进车篮。

</details>

## 开发设定集

[在线阅读](https://lotus2222.github.io/parallel-street/fieldbook.html)　·　[三维模型与骨骼](https://lotus2222.github.io/parallel-street/fieldbook.html#model)　·　[下载离线 HTML](https://github.com/Lotus2222/parallel-street/releases/latest/download/ParallelStreet-Fieldbook.html)

20 页交互图册收录了角色、街道和第一人称动作的制作过程。可以旋转模型、逐帧查看动作，也可以试听窗外的声音。图册含遭遇机制剧透。下载后用浏览器直接打开，三维查看器需要 WebGL。

[![earth-303，坡底望向沙海上方的巨环和船队](docs/images/earth-303.webp)](https://lotus2222.github.io/parallel-street/fieldbook.html#p15)

网页[全景街道](https://lotus2222.github.io/parallel-street/)保留初版十九个世界。拖动画面环顾，用左右方向键穿越，或从[第七揚水区](https://lotus2222.github.io/parallel-street/#19/3)抬头看井口。

## 从源码运行

1. 使用 Unity **6000.5.4f1** 打开仓库根目录，等待资源导入。
2. 选择 **Lane → Rebuild the generated scene**。街区网格、灯光和场景由代码生成。首次生成需要几分钟，完成后按播放键。
3. 若要打包，选择 **Lane → Build Windows player**。默认输出在 `Atelier/ParallelStreet-26`。

Windows 下也可以在仓库根目录运行 `./Tools/Build-Portico.ps1`。脚本调用 `BuildLane.Build`，依次重建场景、采集窗口与碰撞数据、生成 Windows 版。需要图形设备。

打包完成后运行 `./Tools/Test-Street.ps1`。可按[模块说明](MODULES.md)选择需要的检查组。

[街区生成](Assets/Editor/Worlds)　·　[行走与渲染](Assets/Street)　·　[素材说明](CREDITS.md)

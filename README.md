# 平行街道 · Parallel Street

一条小巷，三十个平行世界。每次穿越，14 号门口都停着同一辆绿自行车。

**[下载 Windows 版](https://github.com/Lotus2222/parallel-street/releases/latest/download/ParallelStreet-Win64.zip)**　·　**[翻阅开发设定集](https://lotus2222.github.io/parallel-street/fieldbook.html)**　·　[全景街道 · 初版十九景](https://lotus2222.github.io/parallel-street/)

![earth-8080，永安冰室门前，雨水落在抬起的腕表上](docs/images/wrist-8080.webp)

从永安冰室门口抬起手腕，在屏幕上选中 earth-303。等波纹漫过街沿，看看手套上还剩多少雨水。

## 走进街道

解压整个 Windows 64 位压缩包，运行 `ParallelStreet-26/ParallelStreet.exe`。无需安装 Unity。游戏含追逐、突然的声响和灯光闪烁。按 **F2** 可以调整视野、镜头晃动与准星。

| 操作 | 按键 |
| --- | --- |
| 走动、环顾、跑、跳 | WASD、鼠标、Shift、空格 |
| 抬起或放下腕表 | F |
| 空手抬腕后预选世界 | Q / E |
| 穿越、打开世界目录 | Tab、Esc |
| 拾取、车篮存取、组装 | 鼠标中键 |
| 放下手中物品 | X |
| 举枪、射击 | 鼠标右键、左键 |
| 静音、切换全屏 | M、F11 |

握在手里的物品会留在原来的世界。想把它带过街去，试试那辆车的前篮。重新启动游戏会开启新一局，保留显示与操作偏好。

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

[街区生成](Assets/Editor)　·　[行走与渲染](Assets/Street)　·　[素材说明](CREDITS.md)

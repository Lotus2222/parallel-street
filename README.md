# 平行街道 · Parallel Street

一条小巷，十九个平行世界。每次穿越，14 号门口都停着同一辆绿自行车。

[打开全景街道](https://lotus2222.github.io/parallel-street/)　·　[下载 Windows 版](https://github.com/Lotus2222/parallel-street/releases/latest/download/ParallelStreet-Win64.zip)

![深井城，给水所对面](docs/images/19-lane.webp)

网页里可以拖动环顾，点右侧的巷口、坡中或坡底换位置。用 **← →** 原地穿越，点一下画面隐藏界面。试试在[第七揚水区](https://lotus2222.github.io/parallel-street/#19/3)抬头看井口。

想自由行走，下载 Windows 版，完整解压后运行 `ParallelStreet.exe`，无需安装 Unity。

用 **WASD** 走动，鼠标环顾，**Shift** 加速，**空格** 跳跃。按 **Tab** 原地穿越，或按 **Esc** 打开世界目录。按 **M** 静音。

## 从源码运行

使用 Unity **6000.5.4f1** 打开仓库根目录。导入完成后，选择 **Lane → Rebuild the generated scene**，等待场景与光照生成，再按播放键。首次生成需要几分钟。

选择 **Lane → Build Windows player** 可生成 Windows 64 位版本。命令行构建入口为 `-executeMethod BuildLane.Build`，默认输出到 `Builds/ParallelStreet-Loop`。

[街区生成](Assets/Editor) · [行走与渲染](Assets/Street) · [声音来源](CREDITS.md)

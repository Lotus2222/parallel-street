# 平行街道 · 素材说明

街区、标牌和图案为本项目制作。建筑与街道在 Unity 中由代码生成，网页中的图片取自游戏画面。

各街区环境声经过单独混音。深井城的泵房声、法国新浪潮的街声和收音机音乐为本项目生成和处理。部分脚步和环境声使用以下 [CC0](https://creativecommons.org/publicdomain/zero/1.0/) 录音，经剪切、重采样和调平后收录。

- [Impact Sounds](https://kenney.nl/assets/impact-sounds) · Kenney
- [Footsteps](https://lpc.opengameart.org/content/fantozzis-footsteps-grasssand-stone) · Fantozzi，qubodup 整理
- [42 Snow and Gravel Footsteps](https://opengameart.org/content/42-snow-and-gravel-footsteps) · Corsica_S，qubodup 整理
- [Different steps](https://opengameart.org/content/different-steps-on-wood-stone-leaves-gravel-and-mud) · TinyWorlds
- [Park ambiences](https://opengameart.org/content/park-ambiences) · Thimras
- [AMB Rain Loop 2](https://opengameart.org/content/amb-rain-loop-2) · Kresiek The Furry

## 角色与第一人称装备

士兵、磁吸面罩、机械行商、恶意锚点以及手套和枪械等模型使用项目参考图与 Meshy 辅助制作，经过绑定、材质处理和游戏内适配。上方的 CC0 说明仅适用于所列录音。

- 枪声取自 johanwestling 的 [靶场录音](https://freesound.org/people/johanwestling/sounds/377787/)，装填等机械声取自 e9118586020 的 [手枪操作录音](https://freesound.org/people/e9118586020/sounds/567612/)。两者均为 CC0。详见[枪声处理](Tools/RangeTakes.md)和[动作音效处理](Tools/ActionTakes.md)。
- 恶意锚点的步态曲线参考 [CMU Graphics Lab Motion Capture Database](http://mocap.cs.cmu.edu/)（NSF EIA-0196217）的 09_01、16_08、02_06，由 Bruce Hahne 转换为 [BVH](https://github.com/una-dinosauria/cmu-mocap/tree/master/data)。[步态代码](Assets/Street/Actors/Anchor/BellowsGait.cs)按角色比例重新计算手腕与脚踝的位置。
- [开发设定集](https://lotus2222.github.io/parallel-street/fieldbook.html)内嵌 Three.js 及其许可，可离线浏览。

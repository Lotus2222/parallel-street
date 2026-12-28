# Handgun handling Foley

[.40 Pistol Various Foley by e9118586020](https://freesound.org/people/e9118586020/sounds/567612/) on Freesound, [CC0 1.0](https://creativecommons.org/publicdomain/zero/1.0/). The author used a Zoom H5 to record the sounds of an M&P 40 Shield. The game uses edited excerpts of the [high-quality MP3 preview](https://cdn.freesound.org/previews/567/567612_5772061-hq.mp3). Live fire uses the separate recordings in RangeTakes.md.

The mix combines short recorded handling sounds with synthesized fabric movement. Mono conversion, pitch changes, filtering, body emphasis, short early reflections, soft saturation and fades were applied offline. No decoder or external file access is required at runtime.

ActionTakes.bytes contains eight consecutive 480 ms clips, each with 21,168 samples of 44.1 kHz mono signed 16-bit PCM, little-endian. Recorded source windows in seconds appear in bank order.

| Event | Source windows | Motion |
| --- | --- | --- |
| Glove | 2.220–2.615, 31.080–31.260 | Initial grip |
| Draw | 43.505–43.775, 20.010–20.205 | Friction and guiding taps |
| Seat | 31.540–31.834, 44.351–44.633, 5.910–6.140 | Catch engages after 11 ms |
| Back | 49.312–49.510, 19.430–19.690, 65.721–66.084 | Rear stop at 140 ms |
| Forward | 49.477–49.826, 60.140–60.427, 86.700–86.872 | Spring return at 65 ms |
| Lock | 65.737–66.054, 46.198–46.392 | Final shot |
| Dry | 78.737–79.090, 89.800–90.070 | Empty click and reset |
| Transfer | 5.253–5.676, 21.180–21.367 | Glove release and regrip |

Assembly takes 2.06 seconds. Starting with the magazine in hand adds a 300 ms handoff. The game schedules Seat, Back and Forward slightly ahead of their visible stops to account for the recorded onset offsets. Cloth and spring tails taper separately so that the contacts remain distinct.

On discharge, Forward starts after 32 ms. Its main transient coincides with the end of slide motion. The last shot uses Lock after 25 ms. The field recording starts immediately. The case bounces are original synthesized sounds with floor-dependent gain.

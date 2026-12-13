# Level values read from the real editor

These are the real values of Level_1, Level_2 and Level_3, read from the game project on the PC on 2026-12-13. They are kept here for the work on the route and the sight of the NPC. Nothing in this file is a rule. The rules are in `docs/modio_spec.md`.

## 1. How the values were read

| No. | Item | Note |
| --- | --- | --- |
| 1 | Source | Each scene was opened in the editor and each piece was read with `component.get_properties` for `Transform` and `BoxCollider`. |
| 2 | Change by the read | None. The scenes were not saved. |
| 3 | Position | The local position of the piece. The parents (the floor names) have no shift, so it is also the world position. |
| 4 | Top of a piece | The position y plus the collider middle y plus half of the collider size y. For the pieces below this is the position y plus the size y. |
| 5 | Against the desk boxes | `Tests~/CoreTests/DeskLevels.cs` holds 22 boxes for each level. Every piece matches one box in size. The largest gap in position is 0.031 m, because the desk boxes are on steps of 0.25. |
| 6 | Scale | The scale of every piece is 1. |

## 2. Level_1 pieces

| No. | Path | Position (x, y, z) | Size (x, y, z) | Collider middle | Trigger |
| --- | --- | --- | --- | --- | --- |
| 1 | `2F/grounds/Ground_5.0x0.5x5.0_Green_1` | (-4.752, 1, 7.5) | (5, 0.5, 5) | (0, 0.25, 0) | no |
| 2 | `2F/grounds/Ground_5.0x0.5x5.0_Green_2` | (-7.253, 1, 12.5) | (5, 0.5, 5) | (0, 0.25, 0) | no |
| 3 | `2F/blocks/Block_1.0x1.0x1.0_Green_1` | (-5.752, 1.5, 10) | (1, 1, 1) | (0, 0.5, 0) | no |
| 4 | `2F/blocks/Block_1.0x1.0x1.0_Plain_Green_1` | (-1.501, 1.25, 19.75) | (1, 1, 1) | (0, 0.5, 0) | no |
| 5 | `2F/blocks/Block_1.0x1.0x1.0_Plain_Green_2` | (-2.501, 1.25, 30.5) | (1, 1, 1) | (0, 0.5, 0) | no |
| 6 | `1F/grounds/Ground_10.0x0.5x10.0_Green_1` | (-0.25, -0.5, 3.75) | (10, 0.5, 10) | (0, 0.25, 0) | no |
| 7 | `1F/grounds/Ground_10.0x0.5x10.0_Green_2` | (-0.25, -0.5, 27.5) | (10, 0.5, 10) | (0, 0.25, 0) | no |
| 8 | `1F/grounds/Ground_2.5x0.5x2.5_Green_1` | (3.501, -0.5, 10) | (2.5, 0.5, 2.5) | (0, 0.25, 0) | no |
| 9 | `1F/grounds/Ground_2.5x0.5x2.5_Green_2` | (0.75, -0.75, 12.5) | (2.5, 0.5, 2.5) | (0, 0.25, 0) | no |
| 10 | `1F/grounds/Ground_2.5x0.5x2.5_Green_3` | (-3.251, -0.5, 20) | (2.5, 0.5, 2.5) | (0, 0.25, 0) | no |
| 11 | `1F/grounds/Ground_2.5x0.5x2.5_Green_4` | (-0.75, -0.5, 21.25) | (2.5, 0.5, 2.5) | (0, 0.25, 0) | no |
| 12 | `1F/grounds/Ground_5.0x0.5x5.0_Green_1` | (-2.751, -0.5, 16.25) | (5, 0.5, 5) | (0, 0.25, 0) | no |
| 13 | `1F/grounds/Ground_5.0x0.5x5.0_Green_2` | (2.251, -0.5, 16.25) | (5, 0.5, 5) | (0, 0.25, 0) | no |
| 14 | `1F/blocks/Block_1.0x1.0x1.0_Plain_Green_1` | (-1, 0, 2.5) | (1, 1, 1) | (0, 0.5, 0) | no |
| 15 | `1F/blocks/Block_1.0x1.0x1.0_Plain_Green_2` | (2.001, 1, 6.75) | (1, 1, 1) | (0, 0.5, 0) | no |
| 16 | `1F/blocks/Block_1.0x1.0x1.0_Plain_Green_3` | (2.001, 0.5, 15.75) | (1, 1, 1) | (0, 0.5, 0) | no |
| 17 | `1F/blocks/Block_1.0x1.0x1.0_Plain_Green_4` | (2.001, 0.75, 25.75) | (1, 1, 1) | (0, 0.5, 0) | no |
| 18 | `1F/blocks/Block_0.5x0.5x0.5_Green_1` | (2.751, 0, 3.25) | (0.5, 0.5, 0.5) | (0, 0.25, 0) | no |
| 19 | `1F/blocks/Block_1.0x1.0x1.0_Green_1` | (2.501, 0, 4) | (1, 1, 1) | (0, 0.5, 0) | no |
| 20 | `1F/blocks/Block_1.0x1.0x1.0_Green_2` | (-3.501, 0, 16.25) | (1, 1, 1) | (0, 0.5, 0) | no |
| 21 | `1F/blocks/Block_1.0x1.0x1.0_Green_3` | (-3.501, 0, 25.5) | (1, 1, 1) | (0, 0.5, 0) | no |
| 22 | `1F/blocks/Block_1.0x1.0x1.0_Green_4` | (1.751, 0, 30.75) | (1, 1, 1) | (0, 0.5, 0) | no |

Special objects of Level_1:

| No. | Object | Position | Scale | Detail |
| --- | --- | --- | --- | --- |
| 1 | `/Home` | (0, 0.125, 28.75) | (1, 1, 1) | box (0.5, 1, 0.5) at middle (0, 0.5, 0), trigger: yes |
| 2 | `/Despawn` | (0, -5, 14.25) | (2.5, 1, 4) | flat shape collider, convex, trigger |
| 3 | `/Human` | (0, 0.35, 0) | (1, 1, 1) | round body radius 0.15, height 0.8, middle (0, 0.345, 0.02); mass 1, falls True, moved by force False |

## 3. Level_2 pieces

| No. | Path | Position (x, y, z) | Size (x, y, z) | Collider middle | Trigger |
| --- | --- | --- | --- | --- | --- |
| 1 | `2F/grounds/Ground_5.0x0.5x5.0_Blue_1` | (-4.752, 1, 7.469) | (5, 0.5, 5) | (0, 0.25, 0) | no |
| 2 | `2F/grounds/Ground_5.0x0.5x5.0_Blue_2` | (-7.253, 1, 12.5) | (5, 0.5, 5) | (0, 0.25, 0) | no |
| 3 | `2F/blocks/Block_1.0x1.0x1.0_Blue_1` | (-5.752, 1.5, 10) | (1, 1, 1) | (0, 0.5, 0) | no |
| 4 | `1F/grounds/Ground_10.0x0.5x10.0_Blue_1` | (-0.25, -0.5, 3.75) | (10, 0.5, 10) | (0, 0.25, 0) | no |
| 5 | `1F/grounds/Ground_2.5x0.5x2.5_Blue_1` | (3.501, -0.5, 10) | (2.5, 0.5, 2.5) | (0, 0.25, 0) | no |
| 6 | `1F/grounds/Ground_2.5x0.5x2.5_Blue_2` | (0.75, -0.75, 12.5) | (2.5, 0.5, 2.5) | (0, 0.25, 0) | no |
| 7 | `1F/grounds/Ground_2.5x0.5x2.5_Blue_3` | (-3.251, -1.75, 20.75) | (2.5, 0.5, 2.5) | (0, 0.25, 0) | no |
| 8 | `1F/blocks/Block_1.0x1.0x1.0_Plain_Blue_1` | (-0.5, 0, 2.5) | (1, 1, 1) | (0, 0.5, 0) | no |
| 9 | `1F/blocks/Block_1.0x1.0x1.0_Plain_Blue_2` | (2.001, 1, 6.75) | (1, 1, 1) | (0, 0.5, 0) | no |
| 10 | `1F/blocks/Block_1.0x1.0x1.0_Plain_Blue_3` | (-1, 0, 10.5) | (1, 1, 1) | (0, 0.5, 0) | no |
| 11 | `1F/blocks/Block_0.5x0.5x0.5_Blue_1` | (1.501, 0, 3.25) | (0.5, 0.5, 0.5) | (0, 0.25, 0) | no |
| 12 | `1F/blocks/Block_1.0x1.0x1.0_Blue_1` | (1.25, 0, 4) | (1, 1, 1) | (0, 0.5, 0) | no |
| 13 | `B1F/grounds/Ground_5.0x0.5x5.0_Blue_1` | (-2.751, -3, 16.25) | (5, 0.5, 5) | (0, 0.25, 0) | no |
| 14 | `B1F/grounds/Ground_5.0x0.5x5.0_Blue_2` | (2.251, -3, 16.25) | (5, 0.5, 5) | (0, 0.25, 0) | no |
| 15 | `B1F/grounds/Ground_2.5x0.5x2.5_Blue_1` | (-0.75, -4, 21.25) | (2.5, 0.5, 2.5) | (0, 0.25, 0) | no |
| 16 | `B1F/blocks/Block_1.0x1.0x1.0_Plain_Blue_1` | (-3.001, -1.5, 12.25) | (1, 1, 1) | (0, 0.5, 0) | no |
| 17 | `B2F/grounds/Ground_10.0x0.5x10.0_Blue_1` | (-0.25, -5.5, 27.5) | (10, 0.5, 10) | (0, 0.25, 0) | no |
| 18 | `B2F/blocks/Block_1.0x1.0x1.0_Plain_Blue_1` | (2.001, -4, 20) | (1, 1, 1) | (0, 0.5, 0) | no |
| 19 | `B2F/blocks/Block_1.0x1.0x1.0_Plain_Blue_2` | (2.751, -5, 22) | (1, 1, 1) | (0, 0.5, 0) | no |
| 20 | `B2F/blocks/Block_1.0x1.0x1.0_Blue_1` | (-0.25, -5, 24.75) | (1, 1, 1) | (0, 0.5, 0) | no |
| 21 | `B2F/blocks/Block_1.0x1.0x1.0_Blue_2` | (-3.752, -5, 28.25) | (1, 1, 1) | (0, 0.5, 0) | no |
| 22 | `B2F/blocks/Block_1.0x1.0x1.0_Blue_3` | (2.501, -5, 30.5) | (1, 1, 1) | (0, 0.5, 0) | no |

Special objects of Level_2:

| No. | Object | Position | Scale | Detail |
| --- | --- | --- | --- | --- |
| 1 | `/Home` | (0, -5, 28.75) | (1, 1, 1) | box (0.5, 1, 0.5) at middle (0, 0.5, 0), trigger: yes |
| 2 | `/Despawn` | (0, -9.5, 14.25) | (2.5, 1, 4) | flat shape collider, convex, trigger |
| 3 | `/Human` | (0, 0.35, 0) | (1, 1, 1) | round body radius 0.15, height 0.8, middle (0, 0.345, 0.02); mass 1, falls True, moved by force False |

## 4. Level_3 pieces

| No. | Path | Position (x, y, z) | Size (x, y, z) | Collider middle | Trigger |
| --- | --- | --- | --- | --- | --- |
| 1 | `4F/grounds/Ground_2.5x0.5x2.5_Red_1` | (0.75, 3.25, 12.5) | (2.5, 0.5, 2.5) | (0, 0.25, 0) | no |
| 2 | `4F/grounds/Ground_2.5x0.5x2.5_Red_2` | (-3.251, 3.25, 20.25) | (2.5, 0.5, 2.5) | (0, 0.25, 0) | no |
| 3 | `4F/grounds/Ground_2.5x0.5x2.5_Red_3` | (-0.75, 6, 21.25) | (2.5, 0.5, 2.5) | (0, 0.25, 0) | no |
| 4 | `4F/grounds/Ground_10.0x0.5x10.0_Red_1` | (-0.25, 4.5, 27.5) | (10, 0.5, 10) | (0, 0.25, 0) | no |
| 5 | `4F/blocks/Block_1.0x1.0x1.0_Plain_Red_1` | (-2.751, 6, 24.25) | (1, 1, 1) | (0, 0.5, 0) | no |
| 6 | `4F/blocks/Block_1.0x1.0x1.0_Plain_Red_2` | (-1.501, 7, 26.75) | (1, 1, 1) | (0, 0.5, 0) | no |
| 7 | `4F/blocks/Block_1.0x1.0x1.0_Red_1` | (2.251, 5, 25.25) | (1, 1, 1) | (0, 0.5, 0) | no |
| 8 | `4F/blocks/Block_1.0x1.0x1.0_Red_2` | (-2.251, 5, 30.5) | (1, 1, 1) | (0, 0.5, 0) | no |
| 9 | `3F/grounds/Ground_2.5x0.5x2.5_Red_1` | (3.501, 1.5, 10) | (2.5, 0.5, 2.5) | (0, 0.25, 0) | no |
| 10 | `3F/grounds/Ground_5.0x0.5x5.0_Red_1` | (2.251, 2, 16.25) | (5, 0.5, 5) | (0, 0.25, 0) | no |
| 11 | `3F/grounds/Ground_5.0x0.5x5.0_Red_2` | (-2.751, 2, 16.272) | (5, 0.5, 5) | (0, 0.25, 0) | no |
| 12 | `3F/blocks/Block_1.0x1.0x1.0_Red_1` | (-1.25, 2.5, 16.5) | (1, 1, 1) | (0, 0.5, 0) | no |
| 13 | `3F/blocks/Block_1.0x1.0x1.0_Plain_Red_1` | (2.001, 2.5, 19.25) | (1, 1, 1) | (0, 0.5, 0) | no |
| 14 | `3F/blocks/Block_1.0x1.0x1.0_Plain_Red_2` | (3.501, 3.5, 20.75) | (1, 1, 1) | (0, 0.5, 0) | no |
| 15 | `2F/grounds/Ground_5.0x0.5x5.0_Red_1` | (-4.752, 1, 7) | (5, 0.5, 5) | (0, 0.25, 0) | no |
| 16 | `2F/grounds/Ground_5.0x0.5x5.0_Red_2` | (-6.503, 1, 12) | (5, 0.5, 5) | (0, 0.25, 0) | no |
| 17 | `2F/blocks/Block_1.0x1.0x1.0_Red_1` | (-5.752, 1.5, 9.5) | (1, 1, 1) | (0, 0.5, 0) | no |
| 18 | `1F/grounds/Ground_10.0x0.5x10.0_Red_1` | (-0.25, -0.5, 3.75) | (10, 0.5, 10) | (0, 0.25, 0) | no |
| 19 | `1F/blocks/Block_1.0x1.0x1.0_Plain_Red_1` | (-0.5, 0, 2.5) | (1, 1, 1) | (0, 0.5, 0) | no |
| 20 | `1F/blocks/Block_1.0x1.0x1.0_Plain_Red_2` | (2.001, 1, 6.75) | (1, 1, 1) | (0, 0.5, 0) | no |
| 21 | `1F/blocks/Block_0.5x0.5x0.5_Red_1` | (1.501, 0, 3.25) | (0.5, 0.5, 0.5) | (0, 0.25, 0) | no |
| 22 | `1F/blocks/Block_1.0x1.0x1.0_Red_1` | (1.25, 0, 4) | (1, 1, 1) | (0, 0.5, 0) | no |

Special objects of Level_3:

| No. | Object | Position | Scale | Detail |
| --- | --- | --- | --- | --- |
| 1 | `/Home` | (0, 5, 28.75) | (1, 1, 1) | box (0.5, 1, 0.5) at middle (0, 0.5, 0), trigger: yes |
| 2 | `/Despawn` | (0, -5, 14.25) | (2.5, 1, 4) | flat shape collider, convex, trigger |
| 3 | `/Human` | (0, 0.35, 0) | (1, 1, 1) | round body radius 0.15, height 0.8, middle (0, 0.345, 0.02); mass 1, falls True, moved by force False |

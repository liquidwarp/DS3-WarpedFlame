# DS3 Warped Flame

## Boss health

[Boss HP](patches/92-bosses.csv) drops to **33%** across the base game and both DLCs. The reduction applies once per health bar. The 32 `NpcParam.hp` edits scale base HP before area and progression modifiers.

| Boss | Base HP | Modified HP |
|---|---:|---:|
| Iudex Gundyr | 1,037 | 342 |
| Abyss Watchers (main Watcher) | 830 | 274 |
| King of the Storm | 1,025 | 338 |
| Nameless King | 1,590 | 525 |
| Darkeater Midir | 2,928 | 966 |

- Lorian's two forms and Lothric each receive a separate reduction. The same applies to Friede and Ariandel, and to both possible hosts of the Demon Prince. The additional Abyss Watchers keep their original HP.
- The Champion's Gravetender and Halflight derive HP from their builds. Their `SpEffectParam.maxHpRate` multipliers drop from 2.2 to 0.726 and from 2.6 to 0.858, respectively.

## Estus and Siegbräu

- The player's **[Estus and Ashen Estus Flasks](patches/91-flasks.csv)** no longer consume charges. `EquipParamGoods.isConsume` changes from 1 to 0 on all 22 charged variants through +10. Empty flasks and recovery amounts stay unchanged.
- **NPCs** retain limited HP and FP recovery. In `CharaInitParam`, 1,148 Estus references and 499 Ashen Estus references point to [consumable copies](patches/91-flasks.copies.csv) 98000-98010 and 98100-98110, respectively.
- **[Movement](src/Game.cs).** Players and humanoid NPCs can drink Estus, Ashen Estus and Siegbräu without slowing down. Siegbräu remains consumable.

## Arrows and bolts

[Base prices](patches/90-ammo.csv) change in `EquipParamWeapon.saleValue`. Explicit shop prices still take precedence.

| Ammunition | Base price (souls) | Modified price (souls) |
|---|---:|---:|
| Standard Arrow | 10 | 3 |
| Large Arrow | 50 | 13 |
| Feather Arrow | 100 | 25 |
| Wood Arrow | 5 | 1 |
| Standard Bolt | 30 | 8 |
| Heavy Bolt | 100 | 25 |
| Sniper Bolt | 150 | 38 |
| Wood Bolt | 10 | 3 |

## Camera and graphics

- The [standard camera](patches/40-fov.csv) widens from 43° to 55° vertical FoV. Only `LockCamParam.camFovY` on row 0 changes.
- Across 114 draw parameter files, 101 chromatic aberration switches turn off and 172 vignette power values drop to zero.

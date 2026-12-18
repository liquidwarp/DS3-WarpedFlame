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

## Estus and stamina recovery

- The player's **[Estus Flask](patches/91-flasks.csv)** no longer consumes charges. `EquipParamGoods.isConsume` changes from 1 to 0 on all 11 charged variants through +10. Empty flasks and Ashen Estus retain their original behavior.
- **NPCs** retain limited healing through 1,148 `CharaInitParam` references redirected to [consumable copies](patches/91-flasks.copies.csv) 98000–98010.
- **[Life Ring](patches/10-stamina.csv)** through +3 adds 9 stamina per second while equipped. `SpEffectParam.staminaRecoverChangeSpeed` changes from 0 to 9 alongside the existing HP bonus.

## Heavy weapons

Greatswords, ultra greatswords, curved greatswords, greataxes and great hammers receive two changes.

| Attack | Parameter | Change |
|---|---|---|
| [396 grounded attacks](patches/20-heavy-weapons.csv) | `BehaviorParam_PC.stamina` | −15% stamina cost |
| [98 fully charged attacks](patches/21-charged-attacks.csv) | `AtkParam_Pc.AtkSuperArmorCorrection` | +10% poise damage correction |

The charged bonus affects poise damage only. Integer costs round to the nearest whole point, with ties to even.

## FP costs

[Ten spells](patches/25-casting.csv) use 75% of their original `Magic.refIdFpCost1`.

| Spells | FP before | FP after |
|---|---:|---:|
| Farron Dart / Great Farron Dart | 3 / 4 | 2 / 3 |
| Soul Arrow / Great Soul Arrow | 7 / 10 | 5 / 8 |
| Heavy Soul Arrow / Great Heavy Soul Arrow | 11 / 14 | 8 / 10 |
| Fireball / Fire Orb | 10 / 14 | 8 / 10 |
| Lightning Spear / Great Lightning Spear | 23 / 32 | 17 / 24 |

[Stance, Lion Stance, Stomp and Puncture](patches/26-weapon-skills.csv) cost 20% less FP across 26 `SwordArtsParam` inputs. Each input rounds separately. Stomp (ID 307) drops from 12 to 10 FP for L2 and from 17 to 14 FP for the R2 follow-up.

## Arrows and bolts

[Base prices](patches/90-ammo.csv) change in `EquipParamWeapon.saleValue`. Explicit shop prices still take precedence. Across [20 projectile entries](patches/30-arrows-bolts.csv), including Avelyn and Repeat Fire variants, initial and maximum speed rise 25% and falloff distance rises 15%.

| Ammunition | Price (souls) | Speed | Falloff distance |
|---|---:|---:|---:|
| Standard Arrow | 10 → 3 | 30 → 37.5 | 20 → 23 |
| Large Arrow | 50 → 13 | 23 → 28.75 | 16 → 18.4 |
| Feather Arrow | 100 → 25 | 35 → 43.75 | 22 → 25.3 |
| Wood Arrow | 5 → 1 | 30 → 37.5 | 20 → 23 |
| Standard Bolt | 30 → 8 | 30 → 37.5 | 15 → 17.25 |
| Heavy Bolt | 100 → 25 | 30 → 37.5 | 15 → 17.25 |
| Sniper Bolt | 150 → 38 | 30 → 37.5 | 20 → 23 |
| Wood Bolt | 10 → 3 | 30 → 37.5 | 15 → 17.25 |

## Camera and graphics

- The [standard camera](patches/40-fov.csv) widens from 43° to 55° vertical FoV. Only `LockCamParam.camFovY` on row 0 changes.
- Across 114 draw parameter files, 101 chromatic aberration switches turn off and 172 vignette power values drop to zero.

# Elden Ring CT: Player / Character data pointer chains

Generated from `eldenring_all-in-one_Hexinton-v8_0_4_1.CT` (game 1.17.1 / FileVersion 2.7.1.0).

Chain notation: `[X]+N` = read the pointer stored at X, then add N. The table lists offsets bottom-to-top; they are already folded into these expressions.
`LocalPlayerOffset` = `10EF8`. The table writes a `0*10` offset (= +0) between pointer hops; shown here as `+0`.
Types: `4 Bytes`=int32, `Float`, `Byte`, `bit N`=one bit of the byte at the address, `String`, `bytes`=raw/array. `ID` is the memory record ID (use `getAddressList().getMemoryRecordByID(ID)`).

## [ Player Status ]  (19 entries)

| ID | Name | Type | Address chain |
|---|---|---|---|
| 1337258184 | FieldArea:PlayRegionId | 4 Bytes | `[FieldArea]+E4` |
| 1337268634 | FieldArea:MapID | 4 Bytes | `[fieldarea]+2C` |
| 1337192611 | Name (do not use) | String | `[[GameDataMan]+08]+9C` |
| 1337193286 | LastGrace | 4 Bytes | `[GameMan]+B30` |
| 1337018650 | TargetGrace | 4 Bytes | `[GameMan]+B3C` |
| 1337192612 | Level | 4 Bytes | `[[GameDataMan]+08]+68` |
| 1337192610 | WeaponLVL (do not change) | Byte | `[[GameDataMan]+08]+E2` |
| 1337192613 | HP | 4 Bytes | `[[[[[WorldChrMan]+LocalPlayerOffset]+0]+190]+0]+138` |
| 1337192614 | FP | 4 Bytes | `[[[[[WorldChrMan]+LocalPlayerOffset]+0]+190]+0]+148` |
| 1337192615 | SP | 4 Bytes | `[[[[[WorldChrMan]+LocalPlayerOffset]+0]+190]+0]+154` |
| 1337196089 | GreatRune | Byte | `[[GameDataMan]+08]+FF` |
| 1337102612 | Furcalling Finger | Byte | `[[GameDataMan]+8]+DF` |
| 1337188330 | ChrType | 4 Bytes | `[[[WorldChrMan]+LocalPlayerOffset]+0]+68` |
| 1337196146 | TeamType | Byte | `[[[WorldChrMan]+LocalPlayerOffset]+0]+6C` |
| 0 | PlayTime (ms) | 4 Bytes | `[GameDataMan]+A0` |
| 1337317243 | Death Count | 4 Bytes | `[GameDataMan]+94` |
| 2 | NG+ number (change this) | 4 Bytes | `[GameDataMan]+120` |
| 48134 | HUD Journey Number (to verify) | 4 Bytes | `[hudngaddr]+4F04` |
| 1337193259 | Save Slot (Profile Index, Copy Chr with this) | Byte | `[GameMan]+AC0` |

## Base Info  (18 entries)

| ID | Name | Type | Address chain |
|---|---|---|---|
| 1337304905 | Chr ID | 4 Bytes | `[[[WorldChrMan]+LocalPlayerOffset]+0]+188` |
| 1337304903 | Horse | bit 5 | `[[[WorldChrMan]+LocalPlayerOffset]+0]+68C` |
| 1337304904 | HandleID | 4 Bytes | `[[[WorldChrMan]+LocalPlayerOffset]+0]+8` |
| 1337193289 | HP | 4 Bytes | `[[[[[WorldChrMan]+LocalPlayerOffset]+0]+190]+0]+138` |
| 1337193290 | MaxHP | 4 Bytes | `[[[[[WorldChrMan]+LocalPlayerOffset]+0]+190]+0]+13C` |
| 1337193291 | MaxHP | 4 Bytes | `[[[[[WorldChrMan]+LocalPlayerOffset]+0]+190]+0]+140` |
| 1337193292 | BaseMaxHP | 4 Bytes | `[[[[[WorldChrMan]+LocalPlayerOffset]+0]+190]+0]+144` |
| 1337193293 | MP | 4 Bytes | `[[[[[WorldChrMan]+LocalPlayerOffset]+0]+190]+0]+148` |
| 1337193294 | MaxMP | 4 Bytes | `[[[[[WorldChrMan]+LocalPlayerOffset]+0]+190]+0]+14C` |
| 1337193295 | BaseMaxMP | 4 Bytes | `[[[[[WorldChrMan]+LocalPlayerOffset]+0]+190]+0]+150` |
| 1337193296 | SP | 4 Bytes | `[[[[[WorldChrMan]+LocalPlayerOffset]+0]+190]+0]+154` |
| 1337193297 | MaxSP | 4 Bytes | `[[[[[WorldChrMan]+LocalPlayerOffset]+0]+190]+0]+158` |
| 1337209371 | BaseMaxSP | 4 Bytes | `[[[[[WorldChrMan]+LocalPlayerOffset]+0]+190]+0]+15C` |
| 1337103861 | PlayAnimSpeed | Float | `[[[[[WorldChrMan]+LocalPlayerOffset]+0]+190]+28]+17C8` |
| 1337279546 | Animation Override | 4 Bytes | `[[[[[worldchrman]+LocalPlayerOffset]+0]+190]+58]+18` |
| 1337212620 | Current Animation | 4 Bytes | `[[[[[WorldChrMan]+LocalPlayerOffset]+0]+190]+80]+90` |
| 1337304915 | Current animation | 4 Bytes | `[[[[[[[WorldChrMan]+LocalPlayerOffset]+0]+58]+10]+190]+18]+40` |
| 1337104227 | DamageRate | Float | `[[[[[WorldChrMan]+LocalPlayerOffset]+0]+190]+98]+44` |

## Character Flags  (26 entries)

| ID | Name | Type | Address chain |
|---|---|---|---|
| 1337304874 | Disable Map Collision | bit 3 | `[[[[WorldChrMan]+1E508]+0]+58]+F0` |
| 1337304875 | Disable Gravity | Byte | `[[[[[WorldChrMan]+LocalPlayerOffset]+0]+190]+68]+1D3` |
| 1337304877 | SetEnableAI | bit 5 | `[[[[WorldChrMan]+1E508]+0]+58]+E8` |
| 1337304878 | Disable Lock-On Hp Bar | bit 4 | `[[[WorldChrMan]+1E508]+0]+1C6` |
| 1337304879 | NoDead | bit 0 | `[[[[[WorldChrMan]+LocalPlayerOffset]+0]+190]+0]+19B` |
| 1337304880 | NoDamage | bit 1 | `[[[[[WorldChrMan]+LocalPlayerOffset]+0]+190]+0]+19B` |
| 1337304881 | NoHit | bit 3 | `[[[WorldChrMan]+1E508]+0]+520` |
| 1337304882 | NoAttack | bit 4 | `[[[WorldChrMan]+1E508]+0]+520` |
| 1337304883 | NoMove | bit 5 | `[[[WorldChrMan]+1E508]+0]+520` |
| 1337304884 | NoFPConsume | bit 2 | `[[[[[WorldChrMan]+LocalPlayerOffset]+0]+190]+0]+19B` |
| 1337304885 | NoStaminaConsume | bit 3 | `[[[[[WorldChrMan]+LocalPlayerOffset]+0]+190]+0]+19B` |
| 1337304886 | NoGoodsConsume | bit 0 | `[[[WorldChrMan]+1E508]+0]+522` |
| 1337304887 | Draw Hit | bit 2 | `[[[WorldChrMan]+1E508]+0]+520` |
| 1337304889 | Draw Direction 1 | bit 6 | `[[[WorldChrMan]+1E508]+0]+520` |
| 1337304890 | Draw Direction 2 | bit 7 | `[[[WorldChrMan]+1E508]+0]+520` |
| 1337304891 | NoUpdate | bit 0 | `[[[WorldChrMan]+1E508]+0]+521` |
| 1337304893 | ToggleDraw | bit 2 | `[[[WorldChrMan]+LocalPlayerOffset]+0]+521` |
| 1337304894 | Disable Chr Sound | bit 6 | `[[[WorldChrMan]+LocalPlayerOffset]+0]+1C8` |
| 1337304895 | WaterInteraction.EnableAll | bit 3 | `[[[WorldChrMan]+LocalPlayerOffset]+0]+1C9` |
| 1337304896 | Force Fall Camera | bit 2 | `[[[WorldChrMan]+LocalPlayerOffset]+0]+1C8` |
| 1337304897 | Kill Character | bit 7 | `[[[WorldChrMan]+LocalPlayerOffset]+0]+1C5` |
| 1337304898 | AnotherNoGravityFlag | bit 5 | `[[[WorldChrMan]+LocalPlayerOffset]+0]+1C4` |
| 1337304899 | ThrowSystem | bit 6 | `[[[WorldChrMan]+LocalPlayerOffset]+0]+1C4` |
| 1337304900 | TurnByCameraAngle | bit 1 | `[[[WorldChrMan]+LocalPlayerOffset]+0]+1C5` |
| 1337304901 | ToggleDraw | bit 3 | `[[[WorldChrMan]+LocalPlayerOffset]+0]+1C5` |
| 1337304902 | NoUpdate | bit 0 | `[[[WorldChrMan]+LocalPlayerOffset]+0]+1CA` |

## Attributes  (12 entries)

| ID | Name | Type | Address chain |
|---|---|---|---|
| 1337193299 | Level | 4 Bytes | `[[GameDataMan]+08]+68` |
| 1337193300 | Vigor | 4 Bytes | `[[GameDataMan]+08]+3C` |
| 1337193301 | Mind | 4 Bytes | `[[GameDataMan]+08]+40` |
| 1337193302 | Endurance | 4 Bytes | `[[GameDataMan]+08]+44` |
| 1337193303 | Strength | 4 Bytes | `[[GameDataMan]+08]+48` |
| 1337193304 | Dexterity | 4 Bytes | `[[GameDataMan]+08]+4C` |
| 1337193305 | Intelligence | 4 Bytes | `[[GameDataMan]+08]+50` |
| 1337193306 | Faith | 4 Bytes | `[[GameDataMan]+08]+54` |
| 1337193307 | Arcane | 4 Bytes | `[[GameDataMan]+08]+58` |
| 1337193308 | Humanity | 4 Bytes | `[[GameDataMan]+08]+64` |
| 1337317024 | Scadutree Blessing Level -- DLC | Byte | `[[GameDataMan]+08]+fc` |
| 1337317025 | Revered Spirit Ash Level -- DLC | Byte | `[[GameDataMan]+08]+fd` |

## Status Effect Resist  (14 entries)

| ID | Name | Type | Address chain |
|---|---|---|---|
| 1337196727 | Immunity (Poison) | 4 Bytes | `[[[[[WorldChrMan]+LocalPlayerOffset]+0]+190]+20]+10` |
| 1337196743 | Max Immunity (Poison) | 4 Bytes | `[[[[[WorldChrMan]+LocalPlayerOffset]+0]+190]+20]+2C` |
| 1337196744 | Immunity (Scarlet Rot) | 4 Bytes | `[[[[[WorldChrMan]+LocalPlayerOffset]+0]+190]+20]+14` |
| 1337196745 | Max Immunity (Scarlet Rot) | 4 Bytes | `[[[[[WorldChrMan]+LocalPlayerOffset]+0]+190]+20]+30` |
| 1337196746 | Robustness (Hemorrhage) | 4 Bytes | `[[[[[WorldChrMan]+LocalPlayerOffset]+0]+190]+20]+18` |
| 1337196747 | Max Robustness (Hemorrhage) | 4 Bytes | `[[[[[WorldChrMan]+LocalPlayerOffset]+0]+190]+20]+34` |
| 1337196748 | Vitality (Deathblight) | 4 Bytes | `[[[[[WorldChrMan]+LocalPlayerOffset]+0]+190]+20]+1C` |
| 1337196749 | Max Vitality (Deathblight) | 4 Bytes | `[[[[[WorldChrMan]+LocalPlayerOffset]+0]+190]+20]+38` |
| 1337196750 | Robustness (Frostbite) | 4 Bytes | `[[[[[WorldChrMan]+LocalPlayerOffset]+0]+190]+20]+20` |
| 1337196751 | Max Robustness (Frostbite) | 4 Bytes | `[[[[[WorldChrMan]+LocalPlayerOffset]+0]+190]+20]+3C` |
| 1337196752 | Focus (Sleep) | 4 Bytes | `[[[[[WorldChrMan]+LocalPlayerOffset]+0]+190]+20]+24` |
| 1337196753 | Max Focus (Sleep) | 4 Bytes | `[[[[[WorldChrMan]+LocalPlayerOffset]+0]+190]+20]+40` |
| 1337196754 | Focus (Madness) | 4 Bytes | `[[[[[WorldChrMan]+LocalPlayerOffset]+0]+190]+20]+28` |
| 1337196755 | Max Focus (Madness) | 4 Bytes | `[[[[[WorldChrMan]+LocalPlayerOffset]+0]+190]+20]+44` |

## ChrAsm (Edit)  (51 entries)

| ID | Name | Type | Address chain |
|---|---|---|---|
| 1337193064 | ArmStyle | Byte | `[[GameDataMan]+8]+328` |
| 1337193065 | CurrentWepSlotOffset < LEFT > | 4 Bytes | `[[GameDataMan]+08]+32C` |
| 1337193066 | CurrentWepSlotOffset < RIGHT > | 4 Bytes | `[[GameDataMan]+08]+330` |
| 1337193067 | CurrentWepSlotOffset < LEFT_ARROW > | 4 Bytes | `[[GameDataMan]+08]+334` |
| 1337209373 | CurrentWepSlotOffset < RIGHT_ARROW > | 4 Bytes | `[[GameDataMan]+08]+338` |
| 1337193069 | CurrentWepSlotOffset < LEFT_BOLT > | 4 Bytes | `[[GameDataMan]+08]+33C` |
| 1337209374 | CurrentWepSlotOffset < RIGHT_BOLT > | 4 Bytes | `[[GameDataMan]+08]+340` |
| 1337209375 |  | 4 Bytes | `[[GameDataMan]+08]+344` |
| 1337193073 |  | 4 Bytes | `[[GameDataMan]+08]+348` |
| 1337209376 |  | 4 Bytes | `[[GameDataMan]+08]+34C` |
| 1337193075 |  | 4 Bytes | `[[GameDataMan]+08]+350` |
| 1337209377 |  | 4 Bytes | `[[GameDataMan]+08]+354` |
| 1337193077 |  | 4 Bytes | `[[GameDataMan]+08]+358` |
| 1337193078 |  | 4 Bytes | `[[GameDataMan]+08]+35C` |
| 1337193079 |  | 4 Bytes | `[[GameDataMan]+08]+360` |
| 1337193080 |  | 4 Bytes | `[[GameDataMan]+08]+364` |
| 1337193081 |  | 4 Bytes | `[[GameDataMan]+08]+368` |
| 1337193082 |  | 4 Bytes | `[[GameDataMan]+08]+36C` |
| 1337193083 |  | 4 Bytes | `[[GameDataMan]+08]+370` |
| 1337193085 |  | 4 Bytes | `[[GameDataMan]+08]+374` |
| 1337193086 |  | 4 Bytes | `[[GameDataMan]+08]+378` |
| 1337193087 |  | 4 Bytes | `[[GameDataMan]+08]+37C` |
| 1337193088 |  | 4 Bytes | `[[GameDataMan]+08]+380` |
| 1337193089 |  | 4 Bytes | `[[GameDataMan]+08]+384` |
| 1337193091 | Accessory 1 | 4 Bytes | `[[GameDataMan]+08]+388` |
| 1337193092 | Accessory 2 | 4 Bytes | `[[GameDataMan]+08]+38C` |
| 1337193093 | Accessory 3 | 4 Bytes | `[[GameDataMan]+08]+390` |
| 1337193094 | Accessory 4 | 4 Bytes | `[[GameDataMan]+08]+394` |
| 1337193095 | Accessory 5 | 4 Bytes | `[[GameDataMan]+08]+398` |
| 1337193096 | PrimaryLeftWep | 4 Bytes | `[[GameDataMan]+08]+39C` |
| 1337193097 | PrimaryRightWep | 4 Bytes | `[[GameDataMan]+08]+3A0` |
| 1337193098 | SecondaryLeftWep | 4 Bytes | `[[GameDataMan]+08]+3A4` |
| 1337193099 | SecondaryRightWep | 4 Bytes | `[[GameDataMan]+08]+3A8` |
| 1337193100 | TertiaryLeftWep | 4 Bytes | `[[GameDataMan]+08]+3AC` |
| 1337193101 | TertiaryRightWep | 4 Bytes | `[[GameDataMan]+08]+3B0` |
| 1337193102 | PrimaryArrow | 4 Bytes | `[[GameDataMan]+08]+3B4` |
| 1337193103 | PrimaryBolt | 4 Bytes | `[[GameDataMan]+08]+3B8` |
| 1337193104 | SecondaryArrow | 4 Bytes | `[[GameDataMan]+08]+3BC` |
| 1337193105 | SecondaryBolt | 4 Bytes | `[[GameDataMan]+08]+3C0` |
| 1337193106 | TertiaryArrow | 4 Bytes | `[[GameDataMan]+08]+3C4` |
| 1337193107 | TertiaryBolt | 4 Bytes | `[[GameDataMan]+08]+3C8` |
| 1337193108 | Helmet | 4 Bytes | `[[GameDataMan]+08]+3CC` |
| 1337193109 | Armor | 4 Bytes | `[[GameDataMan]+08]+3D0` |
| 1337193110 | Gauntlet | 4 Bytes | `[[GameDataMan]+08]+3D4` |
| 1337193111 | Leggings | 4 Bytes | `[[GameDataMan]+08]+3D8` |
| 1337193112 | Hair | 4 Bytes | `[[GameDataMan]+08]+3DC` |
| 1337193113 | Accessory 1 | 4 Bytes | `[[GameDataMan]+08]+3E0` |
| 1337193114 | Accessory 2 | 4 Bytes | `[[GameDataMan]+08]+3E4` |
| 1337193115 | Accessory 3 | 4 Bytes | `[[GameDataMan]+08]+3E8` |
| 1337193116 | Accessory 4 | 4 Bytes | `[[GameDataMan]+08]+3EC` |
| 1337193117 | Accessory 5 | 4 Bytes | `[[GameDataMan]+08]+3F0` |

## ChrDbg  (32 entries)

| ID | Name | Type | Address chain |
|---|---|---|---|
| 1337304772 | All Draw Hit | Byte | `[CHR_DBG]+66` |
| 1337304773 | Headhitbox draw | Byte | `[CHR_DBG]+67` |
| 1337304776 | Head Draw | Byte | `[CHR_DBG]+100` |
| 1337304777 | New KnockbackMode | Byte | `[CHR_DBG]+C2` |
| 1337304778 | 1: All Character Respawn | 4 Bytes | `[WorldChrMan]+18484` |
| 1337304795 | PlayerNoDead | Byte | `CHR_DBG_FLAGS` |
| 1337304796 | PlayerHorseNoDead | Byte | `CHR_DBG_FLAGS+1` |
| 1337304797 | Player Exterminate | Byte | `CHR_DBG_FLAGS+2` |
| 1337304798 | All No Goods Consume | Byte | `CHR_DBG_FLAGS+3` |
| 1337304799 | All No Stamina Consume | Byte | `CHR_DBG_FLAGS+4` |
| 1337304800 | All No FP Consume | Byte | `CHR_DBG_FLAGS+5` |
| 1337304801 | All No Arrow Consume | Byte | `CHR_DBG_FLAGS+6` |
| 1337304802 | All No MagicQty Consume | Byte | `CHR_DBG_FLAGS+7` |
| 1337304803 | Player Hide | Byte | `CHR_DBG_FLAGS+8` |
| 1337304804 | Player Silence | Byte | `CHR_DBG_FLAGS+9` |
| 1337304805 | All No Dead | Byte | `CHR_DBG_FLAGS+A` |
| 1337304806 | All No Damage | Byte | `CHR_DBG_FLAGS+B` |
| 1337304807 | All No Hit | Byte | `CHR_DBG_FLAGS+C` |
| 1337304808 | All No Attack | Byte | `CHR_DBG_FLAGS+D` |
| 1337304809 | All No Move | Byte | `CHR_DBG_FLAGS+E` |
| 1337304810 | All No Update AI | Byte | `CHR_DBG_FLAGS+F` |
| 1337304811 | All No WepProtDurability Damage | Byte | `CHR_DBG_FLAGS+10` |
| 1337304812 | All No AshOfWar FP Consume | Byte | `CHR_DBG_FLAGS+11` |
| 1337304813 | All No Goods Consume 2 | Byte | `CHR_DBG_FLAGS+12` |
| 1337304814 | Force Parry Mode | Byte | `CHR_DBG_FLAGS+13` |
| 1337304815 | All Omission Mode | Byte | `CHR_DBG_FLAGS+28` |
| 1337304816 | OmissionLvl | Byte | `CHR_DBG_FLAGS+29` |
| 1337304838 | Disables Summoning? | Byte | `CHR_DBG_FLAGS+14` |
| 1337304841 | ForceSummon Buddy {item Id] | 4 Bytes | `[[WorldChrMan]+18498]+20` |
| 1337304858 | HitStop | Float | `[CHR_DBG]+98` |
| 1337304859 | HitStopTime [sec] | Float | `[CHR_DBG]+9C` |
| 1337304860 | HitStop | Float | `[CHR_DBG]+A0` |

## PlayerParam  (56 entries)

| ID | Name | Type | Address chain |
|---|---|---|---|
| 1337192011 | Hp | 4 Bytes | `[[GameDataMan]+08]+10` |
| 1337192012 | BaseMaxHp | 4 Bytes | `[[GameDataMan]+08]+18` |
| 1337192013 | MaxHp | 4 Bytes | `[[GameDataMan]+08]+14` |
| 1337192014 | Mp | 4 Bytes | `[[GameDataMan]+08]+1C` |
| 1337192015 | MaxMp | 4 Bytes | `[[GameDataMan]+08]+20` |
| 1337192016 | Sp | 4 Bytes | `[[GameDataMan]+08]+2C` |
| 1337192017 | BaseMaxSp | 4 Bytes | `[[GameDataMan]+08]+34` |
| 1337192018 | MaxSp | 4 Bytes | `[[GameDataMan]+08]+30` |
| 1337192019 | Vigor | 4 Bytes | `[[GameDataMan]+08]+3C` |
| 1337192020 | Mind | 4 Bytes | `[[GameDataMan]+08]+40` |
| 1337192021 | Endurance | 4 Bytes | `[[GameDataMan]+08]+44` |
| 1337192022 | Strength | 4 Bytes | `[[GameDataMan]+08]+48` |
| 1337192023 | Dexterity | 4 Bytes | `[[GameDataMan]+08]+4C` |
| 1337192024 | Intelligence | 4 Bytes | `[[GameDataMan]+08]+50` |
| 1337192025 | Faith | 4 Bytes | `[[GameDataMan]+08]+54` |
| 1337192026 | Arcane | 4 Bytes | `[[GameDataMan]+08]+58` |
| 1337192036 | SoulLv | 4 Bytes | `[[GameDataMan]+08]+68` |
| 1337192037 | Soul | 4 Bytes | `[[GameDataMan]+08]+6C` |
| 1337192041 | Total Get Soul | 4 Bytes | `[[GameDataMan]+08]+70` |
| 1337192029 | Immunity | 4 Bytes | `[[GameDataMan]+08]+78` |
| 1337192030 | Immunity | 4 Bytes | `[[GameDataMan]+08]+7C` |
| 1337192031 | Robustness | 4 Bytes | `[[GameDataMan]+08]+80` |
| 1337192032 | Vitality | 4 Bytes | `[[GameDataMan]+08]+84` |
| 1337192033 | Robustness | 4 Bytes | `[[GameDataMan]+08]+88` |
| 1337209390 | Focus | 4 Bytes | `[[GameDataMan]+08]+8C` |
| 1337209391 | Focus | 4 Bytes | `[[GameDataMan]+08]+90` |
| 1337191982 | PlayerName | String | `[[GameDataMan]+08]+9C` |
| 1337191990 | ArcheType | Byte | `[[GameDataMan]+08]+BF` |
| 1337191991 | Appearance | Byte | `[[GameDataMan]+08]+C0` |
| 1337191992 | Gift | Byte | `[[GameDataMan]+08]+C3` |
| 1337192044 | Gender | Byte | `[[GameDataMan]+08]+BE` |
| 1337192045 | Voice Type | Byte | `[[GameDataMan]+08]+C2` |
| 1337253765 | PlayerNo | 4 Bytes | `[[GameDataMan]+8]+8` |
| 1337251570 | soloBreakInPoint | 4 Bytes | `[[GameDataMan]+8]+F4` |
| 1337251888 | White Cipher Ring | Byte | `[[GameDataMan]+8]+E3` |
| 1337252755 | Blue Cipher Ring | Byte | `[[GameDataMan]+8]+E4` |
| 1337102622 | Runes Held | 4 Bytes | `[[GameDataMan]+8]+6C` |
| 1337102926 | Total_Runes | 4 Bytes | `[[GameDataMan]+8]+70` |
| 1337102432 | Rune Arc [ON/OFF] | Byte | `[[GameDataMan]+8]+FF` |
| 1337253125 | ArcheType [Starting Class] | Byte | `[[GameDataMan]+8]+BF` |
| 1337253658 | VowType | Byte | `[[GameDataMan]+8]+C0` |
| 1337253325 | MaxEstusHP | Byte | `[[GameDataMan]+8]+101` |
| 1337253326 | MaxEstusMP | Byte | `[[GameDataMan]+8]+102` |
| 1337253336 | SwordArtPoint Num _ByStr | Byte | `[[GameDataMan]+8]+188` |
| 1337253338 | SwordArtPoint Num _ByDex | Byte | `[[GameDataMan]+8]+189` |
| 1337253337 | SwordArtPoint Num _ByInt | Byte | `[[GameDataMan]+8]+18A` |
| 1337253339 | SwordArtPoint Num _ByFaith | Byte | `[[GameDataMan]+8]+18B` |
| 1337253321 | Channel Id | 4 Bytes | `[[GameDataMan]+8]+914` |
| 1337102593 | Vigor [For Correction] | 4 Bytes | `[[GameDataMan]+8]+288` |
| 1337102601 | Mind [For Correction] | 4 Bytes | `[[GameDataMan]+8]+288` |
| 1337102604 | Endurance [For Correction] | 4 Bytes | `[[GameDataMan]+8]+28C` |
| 1337102608 | Strength [For Correction] | 4 Bytes | `[[GameDataMan]+8]+290` |
| 1337102607 | Dexterity [For Correction] | 4 Bytes | `[[GameDataMan]+8]+294` |
| 1337102606 | Intelligence [For Correction] | 4 Bytes | `[[GameDataMan]+8]+298` |
| 1337102610 | Faith [For Correction] | 4 Bytes | `[[GameDataMan]+8]+29C` |
| 1337102609 | Arcane [For Correction] | 4 Bytes | `[[GameDataMan]+8]+2A0` |

## EquipMagicData  (14 entries)

| ID | Name | Type | Address chain |
|---|---|---|---|
| 1337193430 | Memory Slot 1 | 4 Bytes | `[[[GameDataMan]+08]+518]+10` |
| 1337193431 | Memory Slot 2 | 4 Bytes | `[[[GameDataMan]+08]+518]+18` |
| 1337193441 | Memory Slot 3 | 4 Bytes | `[[[GameDataMan]+08]+518]+20` |
| 1337193440 | Memory Slot 4 | 4 Bytes | `[[[GameDataMan]+08]+518]+28` |
| 1337193439 | Memory Slot 5 | 4 Bytes | `[[[GameDataMan]+08]+518]+30` |
| 1337193438 | Memory Slot 6 | 4 Bytes | `[[[GameDataMan]+08]+518]+38` |
| 1337193437 | Memory Slot 7 | 4 Bytes | `[[[GameDataMan]+08]+518]+40` |
| 1337193436 | Memory Slot 8 | 4 Bytes | `[[[GameDataMan]+08]+518]+48` |
| 1337193435 | Memory Slot 9 | 4 Bytes | `[[[GameDataMan]+08]+518]+50` |
| 1337193434 | Memory Slot 10 | 4 Bytes | `[[[GameDataMan]+08]+518]+58` |
| 1337193433 | Memory Slot 11 | 4 Bytes | `[[[GameDataMan]+08]+518]+60` |
| 1337193432 | Memory Slot 12 | 4 Bytes | `[[[GameDataMan]+08]+518]+68` |
| 1337193443 | Memory Slot 13 | 4 Bytes | `[[[GameDataMan]+08]+518]+70` |
| 1337193442 | Memory Slot 14 | 4 Bytes | `[[[GameDataMan]+08]+518]+78` |

## GestureGameData  (72 entries)

| ID | Name | Type | Address chain |
|---|---|---|---|
| 77345 | ID (Dropdown List by CLY) | 4 Bytes | `23113010010` |
| 1337102523 | GestureParamID | 4 Bytes | `GestureParamID` |
| 1337193449 | Bow | 4 Bytes | `[[[GameDataMan]+08]+8D8]+8` |
| 1337193501 | Polite Bow | 4 Bytes | `[[[GameDataMan]+08]+8D8]+C` |
| 1337193500 | My Thanks | 4 Bytes | `[[[GameDataMan]+08]+8D8]+10` |
| 1337193464 | Curtsy | 4 Bytes | `[[[GameDataMan]+08]+8D8]+14` |
| 1337193463 | Reverential Bow | 4 Bytes | `[[[GameDataMan]+08]+8D8]+18` |
| 1337193462 | My Lord | 4 Bytes | `[[[GameDataMan]+08]+8D8]+1C` |
| 1337193461 | Warm Welcome | 4 Bytes | `[[[GameDataMan]+08]+8D8]+20` |
| 1337193467 | Wave | 4 Bytes | `[[[GameDataMan]+08]+8D8]+24` |
| 1337193466 | Casual Greeting | 4 Bytes | `[[[GameDataMan]+08]+8D8]+28` |
| 1337193465 | Strength! | 4 Bytes | `[[[GameDataMan]+08]+8D8]+2C` |
| 1337193460 | As You Wish | 4 Bytes | `[[[GameDataMan]+08]+8D8]+30` |
| 1337193470 | Point Forwards | 4 Bytes | `[[[GameDataMan]+08]+8D8]+34` |
| 1337193469 | Point Upwards | 4 Bytes | `[[[GameDataMan]+08]+8D8]+38` |
| 1337193468 | Point Downwards | 4 Bytes | `[[[GameDataMan]+08]+8D8]+3C` |
| 1337193459 | Beckon | 4 Bytes | `[[[GameDataMan]+08]+8D8]+40` |
| 1337193473 | Wait | 4 Bytes | `[[[GameDataMan]+08]+8D8]+44` |
| 1337193472 | Calm Down! | 4 Bytes | `[[[GameDataMan]+08]+8D8]+48` |
| 1337193471 | Nod In Thought | 4 Bytes | `[[[GameDataMan]+08]+8D8]+4C` |
| 1337193458 | Extreme Repentance | 4 Bytes | `[[[GameDataMan]+08]+8D8]+50` |
| 1337193476 | Grovel For Mercy | 4 Bytes | `[[[GameDataMan]+08]+8D8]+54` |
| 1337193475 | Rallying Cry | 4 Bytes | `[[[GameDataMan]+08]+8D8]+58` |
| 1337193474 | Heartening Cry | 4 Bytes | `[[[GameDataMan]+08]+8D8]+5C` |
| 1337193457 | By My Sword | 4 Bytes | `[[[GameDataMan]+08]+8D8]+60` |
| 1337193479 | Hoslow's Oath | 4 Bytes | `[[[GameDataMan]+08]+8D8]+64` |
| 1337193478 | Fire Spur Me | 4 Bytes | `[[[GameDataMan]+08]+8D8]+68` |
| 1337193477 | The Carian Oath | 4 Bytes | `[[[GameDataMan]+08]+8D8]+6C` |
| 1337193456 | Bravo | 4 Bytes | `[[[GameDataMan]+08]+8D8]+70` |
| 1337193482 | Jump for Joy | 4 Bytes | `[[[GameDataMan]+08]+8D8]+74` |
| 1337193481 | Triumphant Delight | 4 Bytes | `[[[GameDataMan]+08]+8D8]+78` |
| 1337193480 | Fancy Spin | 4 Bytes | `[[[GameDataMan]+08]+8D8]+7C` |
| 1337193455 | Finger Snap | 4 Bytes | `[[[GameDataMan]+08]+8D8]+80` |
| 1337193485 | Dejection | 4 Bytes | `[[[GameDataMan]+08]+8D8]+84` |
| 1337193484 | Patches' Crouch | 4 Bytes | `[[[GameDataMan]+08]+8D8]+88` |
| 1337193483 | Crossed Legs | 4 Bytes | `[[[GameDataMan]+08]+8D8]+8C` |
| 1337193454 | Rest | 4 Bytes | `[[[GameDataMan]+08]+8D8]+90` |
| 1337193488 | Sitting Sideways | 4 Bytes | `[[[GameDataMan]+08]+8D8]+94` |
| 1337193487 | Dozing Cross-Legged | 4 Bytes | `[[[GameDataMan]+08]+8D8]+98` |
| 1337193486 | Spread Out | 4 Bytes | `[[[GameDataMan]+08]+8D8]+9C` |
| 1337193453 | Fetal Position | 4 Bytes | `[[[GameDataMan]+08]+8D8]+A0` |
| 1337193491 | Balled Up | 4 Bytes | `[[[GameDataMan]+08]+8D8]+A4` |
| 1337193490 | What Do You Want? | 4 Bytes | `[[[GameDataMan]+08]+8D8]+A8` |
| 1337193489 | Prayer | 4 Bytes | `[[[GameDataMan]+08]+8D8]+AC` |
| 1337193452 | Desperate Prayer | 4 Bytes | `[[[GameDataMan]+08]+8D8]+B0` |
| 1337193494 | Rapture | 4 Bytes | `[[[GameDataMan]+08]+8D8]+B4` |
| 1337193493 | Erudition | 4 Bytes | `[[[GameDataMan]+08]+8D8]+B8` |
| 1337193492 | Outer Order | 4 Bytes | `[[[GameDataMan]+08]+8D8]+BC` |
| 1337193451 | Inner Order | 4 Bytes | `[[[GameDataMan]+08]+8D8]+C0` |
| 1337193497 | Golden Order Totality | 4 Bytes | `[[[GameDataMan]+08]+8D8]+C4` |
| 1337193496 | The Ring (Pre-order) | 4 Bytes | `[[[GameDataMan]+08]+8D8]+C8` |
| 1337193495 | The Ring | 4 Bytes | `[[[GameDataMan]+08]+8D8]+CC` |
| 1337193450 | ?GoodsName? | 4 Bytes | `[[[GameDataMan]+08]+8D8]+D0` |
| 1337193502 | May the Best Win | 4 Bytes | `[[[GameDataMan]+08]+8D8]+D4` |
| 1337193504 | The Two Fingers | 4 Bytes | `[[[GameDataMan]+08]+8D8]+D8` |
| 1337193516 | Ring of Miquella (Pre-order) | 4 Bytes | `[[[GameDataMan]+08]+8D8]+DC` |
| 1337193503 | Let Us Go Together | 4 Bytes | `[[[GameDataMan]+08]+8D8]+E0` |
| 1337193508 | O Mother | 4 Bytes | `[[[GameDataMan]+08]+8D8]+E4` |
| 1337193507 | Ring of Miquella | 4 Bytes | `[[[GameDataMan]+08]+8D8]+E8` |
| 1337193506 | Unused Gesture | 4 Bytes | `[[[GameDataMan]+08]+8D8]+EC` |
| 1337193505 | Unused Gesture | 4 Bytes | `[[[GameDataMan]+08]+8D8]+F0` |
| 1337193512 | Unused Gesture | 4 Bytes | `[[[GameDataMan]+08]+8D8]+F4` |
| 1337193511 | Unused Gesture | 4 Bytes | `[[[GameDataMan]+08]+8D8]+F8` |
| 1337193510 | Unused Gesture | 4 Bytes | `[[[GameDataMan]+08]+8D8]+FC` |
| 1337193509 | Unused Gesture | 4 Bytes | `[[[GameDataMan]+08]+8D8]+100` |
| 1337193515 | Unused Gesture | 4 Bytes | `[[[GameDataMan]+08]+8D8]+104` |
| 1337209267 | Slot 1 | Byte | `[[[GameDataMan]+8]+5C8]+8` |
| 1337209268 | Slot 2 | Byte | `[[[GameDataMan]+8]+5C8]+C` |
| 1337209269 | Slot 3 | Byte | `[[[GameDataMan]+8]+5C8]+10` |
| 1337209270 | Slot 4 | Byte | `[[[GameDataMan]+8]+5C8]+14` |
| 1337209271 | Slot 5 | Byte | `[[[GameDataMan]+8]+5C8]+18` |
| 1337209272 | Slot 6 | Byte | `[[[GameDataMan]+8]+5C8]+1C` |

## Face Data  (245 entries)

| ID | Name | Type | Address chain |
|---|---|---|---|
| 1337193262 | FaceData_AOB | bytes | `[[GameDataMan]+08]+754` |
| 1337193263 | Face_Model_Id | 4 Bytes | `[[GameDataMan]+08]+754` |
| 1337193264 | Hair_Model_Id | 4 Bytes | `[[GameDataMan]+08]+758` |
| 1337193265 | Eye_Model_Id | 4 Bytes | `[[GameDataMan]+08]+75C` |
| 1337193266 | Eyebrow_Model_Id | 4 Bytes | `[[GameDataMan]+08]+760` |
| 1337193267 | Beard_Model_Id | 4 Bytes | `[[GameDataMan]+08]+764` |
| 1337193268 | Accessories_Model_Id | 4 Bytes | `[[GameDataMan]+08]+768` |
| 1337193269 | Decal_Model_Id | 4 Bytes | `[[GameDataMan]+08]+76C` |
| 1337193270 | Eyelash_Model_Id | 4 Bytes | `[[GameDataMan]+08]+770` |
| 1337212968 | Apparent Age | Byte | `[[GameDataMan]+08]+740+34` |
| 1337212969 | Facial Aesthetic | Byte | `[[GameDataMan]+08]+740+35` |
| 1337212970 | Form Emphasis | Byte | `[[GameDataMan]+08]+740+36` |
| 1337212971 | Unk (Numen = 128) | Byte | `[[GameDataMan]+08]+740+37` |
| 1337212972 | Brow Ridge Height | Byte | `[[GameDataMan]+08]+740+38` |
| 1337212973 | Inner Brow Ridge | Byte | `[[GameDataMan]+08]+740+39` |
| 1337212974 | Outer Brow Ridge | Byte | `[[GameDataMan]+08]+740+3A` |
| 1337212975 | Cheekbone Height | Byte | `[[GameDataMan]+08]+740+3B` |
| 1337212976 | Cheekbone Depth | Byte | `[[GameDataMan]+08]+740+3C` |
| 1337212977 | Cheekbone Width | Byte | `[[GameDataMan]+08]+740+3D` |
| 1337212978 | Cheekbone Protrusion | Byte | `[[GameDataMan]+08]+740+3E` |
| 1337212979 | Cheeks | Byte | `[[GameDataMan]+08]+740+3F` |
| 1337212980 | Chin Tip Position | Byte | `[[GameDataMan]+08]+740+40` |
| 1337212981 | Chin Length | Byte | `[[GameDataMan]+08]+740+41` |
| 1337212982 | Chin Protrusion | Byte | `[[GameDataMan]+08]+740+42` |
| 1337212983 | Chin Depth | Byte | `[[GameDataMan]+08]+740+43` |
| 1337212984 | Chin Size | Byte | `[[GameDataMan]+08]+740+44` |
| 1337212985 | Chin Height | Byte | `[[GameDataMan]+08]+740+45` |
| 1337212986 | Chin Width | Byte | `[[GameDataMan]+08]+740+46` |
| 1337212987 | Eye Position | Byte | `[[GameDataMan]+08]+740+47` |
| 1337212988 | Eye Size | Byte | `[[GameDataMan]+08]+740+48` |
| 1337212989 | EyeSlant | Byte | `[[GameDataMan]+08]+740+49` |
| 1337212990 | Eye Spacing | Byte | `[[GameDataMan]+08]+740+4A` |
| 1337212991 | Nose Size | Byte | `[[GameDataMan]+08]+740+4B` |
| 1337212992 | Nose/Forehead Ratio | Byte | `[[GameDataMan]+08]+740+4C` |
| 1337212993 |  | Byte | `[[GameDataMan]+08]+740+4D` |
| 1337212994 | Face Protrusion | Byte | `[[GameDataMan]+08]+740+4E` |
| 1337212995 | Vertical Face Ratio | Byte | `[[GameDataMan]+08]+740+4F` |
| 1337212996 | Facial Feature Slant | Byte | `[[GameDataMan]+08]+740+50` |
| 1337212997 | Horizontal Face Ratio | Byte | `[[GameDataMan]+08]+740+51` |
| 1337212998 |  | Byte | `[[GameDataMan]+08]+740+52` |
| 1337212999 | Forehead Depth | Byte | `[[GameDataMan]+08]+740+53` |
| 1337213000 | Forehead Protrusion | Byte | `[[GameDataMan]+08]+740+54` |
| 1337213001 |  | Byte | `[[GameDataMan]+08]+740+55` |
| 1337213002 | Jaw Protrusion | Byte | `[[GameDataMan]+08]+740+56` |
| 1337213003 | Jaw With | Byte | `[[GameDataMan]+08]+740+57` |
| 1337213004 | Lower Jaw | Byte | `[[GameDataMan]+08]+740+58` |
| 1337213005 | Jaw Contour | Byte | `[[GameDataMan]+08]+740+59` |
| 1337213006 | Lip Shape | Byte | `[[GameDataMan]+08]+740+5A` |
| 1337213007 | Lip Size | Byte | `[[GameDataMan]+08]+740+5B` |
| 1337213008 | Lip Fullness | Byte | `[[GameDataMan]+08]+740+5C` |
| 1337213009 | Mouth Expression | Byte | `[[GameDataMan]+08]+740+5D` |
| 1337213010 | Lip Protrusion | Byte | `[[GameDataMan]+08]+740+5E` |
| 1337213011 | Lip Thickness | Byte | `[[GameDataMan]+08]+740+5F` |
| 1337213012 | Mouth Protrusion | Byte | `[[GameDataMan]+08]+740+60` |
| 1337213013 | Mouth Slant | Byte | `[[GameDataMan]+08]+740+61` |
| 1337213014 | Mouth Occlusion | Byte | `[[GameDataMan]+08]+740+62` |
| 1337213015 | Mouth Position | Byte | `[[GameDataMan]+08]+740+63` |
| 1337213016 | Mouth Width | Byte | `[[GameDataMan]+08]+740+64` |
| 1337213017 | Mouth-Chin Distance | Byte | `[[GameDataMan]+08]+740+65` |
| 1337213018 | Nose Ridge Depth | Byte | `[[GameDataMan]+08]+740+66` |
| 1337213019 | Nose Ridge Length | Byte | `[[GameDataMan]+08]+740+67` |
| 1337213020 | Nose Position | Byte | `[[GameDataMan]+08]+740+68` |
| 1337213021 | Nose Tip Height | Byte | `[[GameDataMan]+08]+740+69` |
| 1337213022 | Nostril Slant | Byte | `[[GameDataMan]+08]+740+6A` |
| 1337213023 | Nostril Size | Byte | `[[GameDataMan]+08]+740+6B` |
| 1337213024 | Nostril Width | Byte | `[[GameDataMan]+08]+740+6C` |
| 1337213025 | Nose Protrusion | Byte | `[[GameDataMan]+08]+740+6D` |
| 1337213026 | Nose Bridge Height | Byte | `[[GameDataMan]+08]+740+6E` |
| 1337213027 | Nose Bridge Protrusion 1 | Byte | `[[GameDataMan]+08]+740+6F` |
| 1337213028 | Nose Bridge Protrusion 2 | Byte | `[[GameDataMan]+08]+740+70` |
| 1337213029 | Nose Bridge Width | Byte | `[[GameDataMan]+08]+740+71` |
| 1337213030 | Nose Height | Byte | `[[GameDataMan]+08]+740+72` |
| 1337213031 | Nose Slant | Byte | `[[GameDataMan]+08]+740+73` |
| 1337213032 |  | Byte | `[[GameDataMan]+08]+740+74` |
| 1337213033 |  | Byte | `[[GameDataMan]+08]+740+75` |
| 1337213034 |  | Byte | `[[GameDataMan]+08]+740+76` |
| 1337213035 |  | Byte | `[[GameDataMan]+08]+740+77` |
| 1337213036 |  | Byte | `[[GameDataMan]+08]+740+78` |
| 1337213037 |  | Byte | `[[GameDataMan]+08]+740+79` |
| 1337213038 |  | Byte | `[[GameDataMan]+08]+740+7A` |
| 1337213039 |  | Byte | `[[GameDataMan]+08]+740+7B` |
| 1337213040 |  | Byte | `[[GameDataMan]+08]+740+7C` |
| 1337213041 |  | Byte | `[[GameDataMan]+08]+740+7D` |
| 1337213042 |  | Byte | `[[GameDataMan]+08]+740+7E` |
| 1337213043 |  | Byte | `[[GameDataMan]+08]+740+7F` |
| 1337213044 |  | Byte | `[[GameDataMan]+08]+740+80` |
| 1337213045 |  | Byte | `[[GameDataMan]+08]+740+81` |
| 1337213046 |  | Byte | `[[GameDataMan]+08]+740+82` |
| 1337213047 |  | Byte | `[[GameDataMan]+08]+740+83` |
| 1337213048 |  | Byte | `[[GameDataMan]+08]+740+84` |
| 1337213049 |  | Byte | `[[GameDataMan]+08]+740+85` |
| 1337213050 |  | Byte | `[[GameDataMan]+08]+740+86` |
| 1337213051 |  | Byte | `[[GameDataMan]+08]+740+87` |
| 1337213052 |  | Byte | `[[GameDataMan]+08]+740+88` |
| 1337213053 |  | Byte | `[[GameDataMan]+08]+740+89` |
| 1337213054 |  | Byte | `[[GameDataMan]+08]+740+8A` |
| 1337213055 |  | Byte | `[[GameDataMan]+08]+740+8B` |
| 1337213056 |  | Byte | `[[GameDataMan]+08]+740+8C` |
| 1337213057 |  | Byte | `[[GameDataMan]+08]+740+8D` |
| 1337213058 |  | Byte | `[[GameDataMan]+08]+740+8E` |
| 1337213059 |  | Byte | `[[GameDataMan]+08]+740+8F` |
| 1337213060 |  | Byte | `[[GameDataMan]+08]+740+90` |
| 1337213061 |  | Byte | `[[GameDataMan]+08]+740+91` |
| 1337213062 |  | Byte | `[[GameDataMan]+08]+740+92` |
| 1337213063 |  | Byte | `[[GameDataMan]+08]+740+93` |
| 1337213064 |  | Byte | `[[GameDataMan]+08]+740+94` |
| 1337213065 |  | Byte | `[[GameDataMan]+08]+740+95` |
| 1337213066 |  | Byte | `[[GameDataMan]+08]+740+96` |
| 1337213067 |  | Byte | `[[GameDataMan]+08]+740+97` |
| 1337213068 |  | Byte | `[[GameDataMan]+08]+740+98` |
| 1337213069 |  | Byte | `[[GameDataMan]+08]+740+99` |
| 1337213070 |  | Byte | `[[GameDataMan]+08]+740+9A` |
| 1337213071 |  | Byte | `[[GameDataMan]+08]+740+9B` |
| 1337213072 |  | Byte | `[[GameDataMan]+08]+740+9C` |
| 1337213073 |  | Byte | `[[GameDataMan]+08]+740+9D` |
| 1337213074 |  | Byte | `[[GameDataMan]+08]+740+9E` |
| 1337213075 |  | Byte | `[[GameDataMan]+08]+740+9F` |
| 1337213076 |  | Byte | `[[GameDataMan]+08]+740+A0` |
| 1337213077 |  | Byte | `[[GameDataMan]+08]+740+A1` |
| 1337213078 |  | Byte | `[[GameDataMan]+08]+740+A2` |
| 1337213079 |  | Byte | `[[GameDataMan]+08]+740+A3` |
| 1337213080 |  | Byte | `[[GameDataMan]+08]+740+A4` |
| 1337213081 |  | Byte | `[[GameDataMan]+08]+740+A5` |
| 1337213082 |  | Byte | `[[GameDataMan]+08]+740+A6` |
| 1337213083 |  | Byte | `[[GameDataMan]+08]+740+A7` |
| 1337213084 |  | Byte | `[[GameDataMan]+08]+740+A8` |
| 1337213085 |  | Byte | `[[GameDataMan]+08]+740+A9` |
| 1337213086 |  | Byte | `[[GameDataMan]+08]+740+AA` |
| 1337213087 |  | Byte | `[[GameDataMan]+08]+740+AB` |
| 1337213088 |  | Byte | `[[GameDataMan]+08]+740+AC` |
| 1337213089 |  | Byte | `[[GameDataMan]+08]+740+AD` |
| 1337213090 |  | Byte | `[[GameDataMan]+08]+740+AE` |
| 1337213091 |  | Byte | `[[GameDataMan]+08]+740+AF` |
| 1337213092 |  | Byte | `[[GameDataMan]+08]+740+B0` |
| 1337213093 |  | Byte | `[[GameDataMan]+08]+740+B1` |
| 1337213094 |  | Byte | `[[GameDataMan]+08]+740+B2` |
| 1337213095 |  | Byte | `[[GameDataMan]+08]+740+B3` |
| 1337213096 | Body_Scale_Head | Byte | `[[GameDataMan]+08]+740+B4` |
| 1337213097 | Body_Scale_Breast | Byte | `[[GameDataMan]+08]+740+B5` |
| 1337213098 | Body_Scale_Abdomen | Byte | `[[GameDataMan]+08]+740+B6` |
| 1337213099 | Body_Scale_Arm_Right | Byte | `[[GameDataMan]+08]+740+B7` |
| 1337213100 | Body_Scale_Leg_Right | Byte | `[[GameDataMan]+08]+740+B8` |
| 1337213101 | Body_Scale_Arm_Left | Byte | `[[GameDataMan]+08]+740+B9` |
| 1337213102 | Body_Scale_Leg_Left | Byte | `[[GameDataMan]+08]+740+BA` |
| 1337213103 | Skin_Color_r | Byte | `[[GameDataMan]+08]+740+BB` |
| 1337213104 | Skin_Color_g | Byte | `[[GameDataMan]+08]+740+BC` |
| 1337213105 | Skin_Color_b | Byte | `[[GameDataMan]+08]+740+BD` |
| 1337213106 | Skin_Color_a | Byte | `[[GameDataMan]+08]+740+BE` |
| 1337213107 | Skin_Pores | Byte | `[[GameDataMan]+08]+740+BF` |
| 1337213108 | Beard_Stubble | Byte | `[[GameDataMan]+08]+740+C0` |
| 1337213109 | Skin_Dark_Circle | Byte | `[[GameDataMan]+08]+740+C1` |
| 1337213110 | Skin_Dark_Circle_Color_r | Byte | `[[GameDataMan]+08]+740+C2` |
| 1337213111 | Skin_Dark_Circle_Color_g | Byte | `[[GameDataMan]+08]+740+C3` |
| 1337213112 | Skin_Dark_Circle_Color_b | Byte | `[[GameDataMan]+08]+740+C4` |
| 1337213113 | Cheeks | Byte | `[[GameDataMan]+08]+740+C5` |
| 1337213114 | Cheeks_Color_r | Byte | `[[GameDataMan]+08]+740+C6` |
| 1337213115 | Cheeks_Color_g | Byte | `[[GameDataMan]+08]+740+C7` |
| 1337213116 | Cheeks_Color_b | Byte | `[[GameDataMan]+08]+740+C8` |
| 1337213117 | Eyeliner | Byte | `[[GameDataMan]+08]+740+C9` |
| 1337213118 | Eyeliner_Color_r | Byte | `[[GameDataMan]+08]+740+CA` |
| 1337213119 | Eyeliner_Color_g | Byte | `[[GameDataMan]+08]+740+CB` |
| 1337213120 | Eyeliner_Color_b | Byte | `[[GameDataMan]+08]+740+CC` |
| 1337213121 | Eyeshadow_Lower | Byte | `[[GameDataMan]+08]+740+CD` |
| 1337213122 | Eyeshadow_Lower_Color_r | Byte | `[[GameDataMan]+08]+740+CE` |
| 1337213123 | Eyeshadow_Lower_Color_g | Byte | `[[GameDataMan]+08]+740+CF` |
| 1337213124 | Eyeshadow_Lower_Color_b | Byte | `[[GameDataMan]+08]+740+D0` |
| 1337213125 | Eyeshadow_Upper | Byte | `[[GameDataMan]+08]+740+D1` |
| 1337213126 | Eyeshadow_Upper_Color_r | Byte | `[[GameDataMan]+08]+740+D2` |
| 1337213127 | Eyeshadow_Upper_Color_g | Byte | `[[GameDataMan]+08]+740+D3` |
| 1337213128 | Eyeshadow_Upper_Color_b | Byte | `[[GameDataMan]+08]+740+D4` |
| 1337213129 | Lipstick | Byte | `[[GameDataMan]+08]+740+D5` |
| 1337213130 | Lipstick_Color_r | Byte | `[[GameDataMan]+08]+740+D6` |
| 1337213131 | Lipstick_Color_g | Byte | `[[GameDataMan]+08]+740+D7` |
| 1337213132 | Lipstick_Color_b | Byte | `[[GameDataMan]+08]+740+D8` |
| 1337213133 | Decal_Position_x | Byte | `[[GameDataMan]+08]+740+D9` |
| 1337213134 | Decal_Position_y | Byte | `[[GameDataMan]+08]+740+DA` |
| 1337213135 | Decal_Angle | Byte | `[[GameDataMan]+08]+740+DB` |
| 1337213136 | Decal_Scale | Byte | `[[GameDataMan]+08]+740+DC` |
| 1337213137 | Decal_Color_r | Byte | `[[GameDataMan]+08]+740+DD` |
| 1337213138 | Decal_Color_g | Byte | `[[GameDataMan]+08]+740+DE` |
| 1337213139 | Decal_Color_b | Byte | `[[GameDataMan]+08]+740+DF` |
| 1337213140 |  | Byte | `[[GameDataMan]+08]+740+E0` |
| 1337213141 | Decal_Flip | Byte | `[[GameDataMan]+08]+740+E1` |
| 1337213142 | Body_Hair | Byte | `[[GameDataMan]+08]+740+E2` |
| 1337213143 | Body_Hair_Color_r | Byte | `[[GameDataMan]+08]+740+E3` |
| 1337213144 | Body_Hair_Color_g | Byte | `[[GameDataMan]+08]+740+E4` |
| 1337213145 | Body_Hair_Color_b | Byte | `[[GameDataMan]+08]+740+E5` |
| 1337213146 | Eye_Right_Color_r | Byte | `[[GameDataMan]+08]+740+E6` |
| 1337213147 | Eye_Right_Color_g | Byte | `[[GameDataMan]+08]+740+E7` |
| 1337213148 | Eye_Right_Color_b | Byte | `[[GameDataMan]+08]+740+E8` |
| 1337213149 | Eye_Right_Iris_Size | Byte | `[[GameDataMan]+08]+740+E9` |
| 1337213150 | Eye_Right_Clouding | Byte | `[[GameDataMan]+08]+740+EA` |
| 1337213151 | Eye_Right_Clouding_r | Byte | `[[GameDataMan]+08]+740+EB` |
| 1337213152 | Eye_Right_Clouding_g | Byte | `[[GameDataMan]+08]+740+EC` |
| 1337213153 | Eye_Right_Clouding_b | Byte | `[[GameDataMan]+08]+740+ED` |
| 1337213154 | Eye_Right_Sclera_r | Byte | `[[GameDataMan]+08]+740+EE` |
| 1337213155 | Eye_Right_Sclera_g | Byte | `[[GameDataMan]+08]+740+EF` |
| 1337213156 | Eye_Right_Sclera_b | Byte | `[[GameDataMan]+08]+740+F0` |
| 1337213157 | Eye_Right_Position | Byte | `[[GameDataMan]+08]+740+F1` |
| 1337213158 | Eye_Left_Color_r | Byte | `[[GameDataMan]+08]+740+F2` |
| 1337213159 | Eye_Left_Color_g | Byte | `[[GameDataMan]+08]+740+F3` |
| 1337213160 | Eye_Left_Color_b | Byte | `[[GameDataMan]+08]+740+F4` |
| 1337213161 | Eye_Left_Iris_Size | Byte | `[[GameDataMan]+08]+740+F5` |
| 1337213162 | Eye_Left_Clouding | Byte | `[[GameDataMan]+08]+740+F6` |
| 1337213163 | Eye_Left_Clouding_r | Byte | `[[GameDataMan]+08]+740+F7` |
| 1337213164 | Eye_Left_Clouding_g | Byte | `[[GameDataMan]+08]+740+F8` |
| 1337213165 | Eye_Left_Clouding_b | Byte | `[[GameDataMan]+08]+740+F9` |
| 1337213166 | Eye_Left_Sclera_r | Byte | `[[GameDataMan]+08]+740+FA` |
| 1337213167 | Eye_Left_Sclera_g | Byte | `[[GameDataMan]+08]+740+FB` |
| 1337213168 | Eye_Left_Sclera_b | Byte | `[[GameDataMan]+08]+740+FC` |
| 1337213169 | Eye_Left_Position | Byte | `[[GameDataMan]+08]+740+FD` |
| 1337213170 | Hair_Color_r | Byte | `[[GameDataMan]+08]+740+FE` |
| 1337213171 | Hair_Color_g | Byte | `[[GameDataMan]+08]+740+FF` |
| 1337213172 | Hair_Color_b | Byte | `[[GameDataMan]+08]+740+100` |
| 1337213173 | Hair_Color_a | Byte | `[[GameDataMan]+08]+740+101` |
| 1337213174 | Hair_Color_Root_Darkness | Byte | `[[GameDataMan]+08]+740+102` |
| 1337213175 | Hair_Color_White | Byte | `[[GameDataMan]+08]+740+103` |
| 1337213176 | Beard_Color_r | Byte | `[[GameDataMan]+08]+740+104` |
| 1337213177 | Beard_Color_g | Byte | `[[GameDataMan]+08]+740+105` |
| 1337213178 | Beard_Color_b | Byte | `[[GameDataMan]+08]+740+106` |
| 1337213179 | Beard_Color_a | Byte | `[[GameDataMan]+08]+740+107` |
| 1337213180 | Beard_Color_Root_Darkness | Byte | `[[GameDataMan]+08]+740+108` |
| 1337213181 | Beard_Color_White | Byte | `[[GameDataMan]+08]+740+109` |
| 1337213182 | Eyebrow_Color_r | Byte | `[[GameDataMan]+08]+740+10A` |
| 1337213183 | Eyebrow_Color_g | Byte | `[[GameDataMan]+08]+740+10B` |
| 1337213184 | Eyebrow_Color_b | Byte | `[[GameDataMan]+08]+740+10C` |
| 1337213185 | Eyebrow_Color_a | Byte | `[[GameDataMan]+08]+740+10D` |
| 1337213186 | Eyebrow_Color_Root_Darkness | Byte | `[[GameDataMan]+08]+740+10E` |
| 1337213187 | Eyebrow_Color_White | Byte | `[[GameDataMan]+08]+740+10F` |
| 1337213188 | Eyelash_Color_r | Byte | `[[GameDataMan]+08]+740+110` |
| 1337213189 | Eyelash_Color_g | Byte | `[[GameDataMan]+08]+740+111` |
| 1337213190 | Eyelash_Color_b | Byte | `[[GameDataMan]+08]+740+112` |
| 1337213191 | Accessories_Color_r | Byte | `[[GameDataMan]+08]+740+113` |
| 1337213192 | Accessories_Color_g | Byte | `[[GameDataMan]+08]+740+114` |
| 1337213193 | Accessories_Color_b | Byte | `[[GameDataMan]+08]+740+115` |
| 1337213194 | Frenzied Flame | Byte | `[[GameDataMan]+08]+740+116` |
| 1337213195 |  | Byte | `[[GameDataMan]+08]+740+117` |
| 1337213196 |  | Byte | `[[GameDataMan]+08]+740+118` |
| 1337213197 |  | Byte | `[[GameDataMan]+08]+740+119` |
| 1337213198 |  | Byte | `[[GameDataMan]+08]+740+11A` |
| 1337213199 |  | Byte | `[[GameDataMan]+08]+740+11B` |
| 1337213200 |  | Byte | `[[GameDataMan]+08]+740+11C` |
| 1337213201 |  | Byte | `[[GameDataMan]+08]+740+11D` |
| 1337213202 |  | Byte | `[[GameDataMan]+08]+740+11E` |
| 1337213203 |  | Byte | `[[GameDataMan]+08]+740+11F` |

## Model and Body  (10 entries)

| ID | Name | Type | Address chain |
|---|---|---|---|
| 1337095387 | Head | Float | `[[GameDataMan]+8]+870` |
| 1337095391 | Chest | Float | `[[GameDataMan]+8]+874` |
| 1337095390 | Waist | Float | `[[GameDataMan]+8]+878` |
| 1337095389 | Left arm | Float | `[[GameDataMan]+8]+87C` |
| 1337095383 | Left leg | Float | `[[GameDataMan]+8]+880` |
| 1337095384 | Right arm | Float | `[[GameDataMan]+8]+884` |
| 1337095385 | Right leg | Float | `[[GameDataMan]+8]+888` |
| 1337212442 | Model width X | Float | `[[[[WorldChrMan]+LocalPlayerOffset]+0]+58]+2D4` |
| 1337212443 | Model height | Float | `[[[[WorldChrMan]+LocalPlayerOffset]+0]+58]+2D8` |
| 1337199685 | Model height Z | Float | `[[[[WorldChrMan]+LocalPlayerOffset]+0]+58]+2DC` |

## Animation  (3 entries)

| ID | Name | Type | Address chain |
|---|---|---|---|
| 1337212445 | Current animation | 4 Bytes | `[[[[[[[WorldChrMan]+LocalPlayerOffset]+0]+58]+10]+190]+18]+40` |
| 240 | Idle Animation | 4 Bytes | `[[[[[WorldChrMan]+LocalPlayerOffset]+0]+190]+58]+18` |
| 1337209264 | Animation Speed (Player Speed) | Float | `[[[[[WorldChrMan]+LocalPlayerOffset]+0]+190]+28]+17C8` |

## SpecialEffect  (64 entries)

| ID | Name | Type | Address chain |
|---|---|---|---|
| 1337193520 | 00 | 4 Bytes | `[[[[[WorldChrMan]+LocalPlayerOffset]+0]+178]+8]+8` |
| 1337193555 | Duration | Float | `+38` |
| 1337193556 | Interval | Float | `+3C` |
| 1337193557 | Total Duration | Float | `+40` |
| 1337193521 | 01 | 4 Bytes | `[[[[[[WorldChrMan]+LocalPlayerOffset]+0]+178]+8]+30]+8` |
| 1337193552 | Duration | Float | `+38` |
| 1337193553 | Interval | Float | `+3C` |
| 1337193554 | Total Duration | Float | `+40` |
| 1337193522 | 02 | 4 Bytes | `[[[[[[[WorldChrMan]+LocalPlayerOffset]+0]+178]+8]+30]+30]+8` |
| 1337193549 | Duration | Float | `+38` |
| 1337193550 | Interval | Float | `+3C` |
| 1337193551 | Total Duration | Float | `+40` |
| 1337193526 | 03 | 4 Bytes | `[[[[[[[[WorldChrMan]+LocalPlayerOffset]+0]+178]+8]+30]+30]+30]+8` |
| 1337193546 | Duration | Float | `+38` |
| 1337193547 | Interval | Float | `+3C` |
| 1337193548 | Total Duration | Float | `+40` |
| 1337193525 | 04 | 4 Bytes | `[[[[[[[[[WorldChrMan]+LocalPlayerOffset]+0]+178]+8]+30]+30]+30]+30]+8` |
| 1337193582 | Duration | Float | `+38` |
| 1337193583 | Interval | Float | `+3C` |
| 1337193584 | Total Duration | Float | `+40` |
| 1337193524 | 05 | 4 Bytes | `[[[[[[[[[[WorldChrMan]+LocalPlayerOffset]+0]+178]+8]+30]+30]+30]+30]+30]+8` |
| 1337193579 | Duration | Float | `+38` |
| 1337193580 | Interval | Float | `+3C` |
| 1337193581 | Total Duration | Float | `+40` |
| 1337193523 | 06 | 4 Bytes | `[[[[[[[[[[[WorldChrMan]+LocalPlayerOffset]+0]+178]+8]+30]+30]+30]+30]+30]+30]+8` |
| 1337193576 | Duration | Float | `+38` |
| 1337193577 | Interval | Float | `+3C` |
| 1337193578 | Total Duration | Float | `+40` |
| 1337193527 | 07 | 4 Bytes | `[[[[[[[[[[[[WorldChrMan]+LocalPlayerOffset]+0]+178]+8]+30]+30]+30]+30]+30]+30]+30]+8` |
| 1337193573 | Duration | Float | `+38` |
| 1337193574 | Interval | Float | `+3C` |
| 1337193575 | Total Duration | Float | `+40` |
| 1337193528 | 08 | 4 Bytes | `[[[[[[[[[[[[[WorldChrMan]+LocalPlayerOffset]+0]+178]+8]+30]+30]+30]+30]+30]+30]+30]+30]+8` |
| 1337193570 | Duration | Float | `+38` |
| 1337193571 | Interval | Float | `+3C` |
| 1337193572 | Total Duration | Float | `+40` |
| 1337193533 | 09 | 4 Bytes | `[[[[[[[[[[[[[[WorldChrMan]+LocalPlayerOffset]+0]+178]+8]+30]+30]+30]+30]+30]+30]+30]+30]+30]+8` |
| 1337193543 | Duration | Float | `+38` |
| 1337193544 | Interval | Float | `+3C` |
| 1337193545 | Total Duration | Float | `+40` |
| 1337193532 | 10 | 4 Bytes | `[[[[[[[[[[[[[[[WorldChrMan]+LocalPlayerOffset]+0]+178]+8]+30]+30]+30]+30]+30]+30]+30]+30]+30]+30]+8` |
| 1337193540 | Duration | Float | `+38` |
| 1337193542 | Interval | Float | `+3C` |
| 1337193541 | Total Duration | Float | `+40` |
| 1337193531 | 11 | 4 Bytes | `[[[[[[[[[[[[[[[[WorldChrMan]+LocalPlayerOffset]+0]+178]+8]+30]+30]+30]+30]+30]+30]+30]+30]+30]+30]+30]+8` |
| 1337193567 | Duration | Float | `+38` |
| 1337193568 | Interval | Float | `+3C` |
| 1337193569 | Total Duration | Float | `+40` |
| 1337193530 | 12 | 4 Bytes | `[[[[[[[[[[[[[[[[[WorldChrMan]+LocalPlayerOffset]+0]+178]+8]+30]+30]+30]+30]+30]+30]+30]+30]+30]+30]+30]+30]+8` |
| 1337193564 | Duration | Float | `+38` |
| 1337193565 | Interval | Float | `+3C` |
| 1337193566 | Total Duration | Float | `+40` |
| 1337193529 | 13 | 4 Bytes | `[[[[[[[[[[[[[[[[[[WorldChrMan]+LocalPlayerOffset]+0]+178]+8]+30]+30]+30]+30]+30]+30]+30]+30]+30]+30]+30]+30]+30]+8` |
| 1337193561 | Duration | Float | `+38` |
| 1337193562 | Interval | Float | `+3C` |
| 1337193563 | Total Duration | Float | `+40` |
| 1337193534 | 14 | 4 Bytes | `[[[[[[[[[[[[[[[[[[[WorldChrMan]+LocalPlayerOffset]+0]+178]+8]+30]+30]+30]+30]+30]+30]+30]+30]+30]+30]+30]+30]+30]+30]+8` |
| 1337193558 | Duration | Float | `+38` |
| 1337193559 | Interval | Float | `+3C` |
| 1337193560 | Total Duration | Float | `+40` |
| 1337193585 | 15 | 4 Bytes | `[[[[[[[[[[[[[[[[[[[[WorldChrMan]+LocalPlayerOffset]+0]+178]+8]+30]+30]+30]+30]+30]+30]+30]+30]+30]+30]+30]+30]+30]+30]+30]+8` |
| 1337193586 | Duration | Float | `+38` |
| 1337193587 | Interval | Float | `+3C` |
| 1337193588 | Total Duration | Float | `+40` |

## ChrRideModule  (5 entries)

| ID | Name | Type | Address chain |
|---|---|---|---|
| 1337209831 | Horse_X | Float | `[[[[[WorldChrMan]+LocalPlayerOffset]+0]+190]+E8]+70` |
| 1337209835 | Horse_Y | Float | `[[[[[WorldChrMan]+LocalPlayerOffset]+0]+190]+E8]+74` |
| 1337209834 | Horse_Z | Float | `[[[[[WorldChrMan]+LocalPlayerOffset]+0]+190]+E8]+78` |
| 1337209836 | Horse_Z | Float | `[[[[[[WorldChrMan]+LocalPlayerOffset]+0]+190]+E8]+140]+8` |
| 1337209833 | ChrRideModule | 4 Bytes | `[[[WorldChrMan]+LocalPlayerOffset]+0]+68` |

## Toughness  (4 entries)

| ID | Name | Type | Address chain |
|---|---|---|---|
| 1337190270 | ToughnessDurability / | Float | `[[[[[WorldChrMan]+LocalPlayerOffset]+0]+190]+48]+10` |
| 1337213515 | ToughnessDurability / | Float | `[[[[[WorldChrMan]+LocalPlayerOffset]+0]+190]+48]+14` |
| 1337213514 | ToughnessDurability | Float | `[[[[[WorldChrMan]+LocalPlayerOffset]+0]+190]+48]+18` |
| 1337213512 | recoverTime | Float | `[[[[[WorldChrMan]+LocalPlayerOffset]+0]+190]+48]+20` |

## SuperArmor  (6 entries)

| ID | Name | Type | Address chain |
|---|---|---|---|
| 1337213504 | break | Byte | `[[[[[WorldChrMan]+LocalPlayerOffset]+0]+190]+40]+20` |
| 1337213505 | SADurability  / | Float | `[[[[[WorldChrMan]+LocalPlayerOffset]+0]+190]+40]+10` |
| 1337213506 | SADurability | Float | `[[[[[WorldChrMan]+LocalPlayerOffset]+0]+190]+40]+14` |
| 1337213507 | ExtraSADurability  / | Float | `00000000` |
| 1337213508 | ExtraSADurability | Float | `00000000` |
| 1337213509 | recoverTime | Float | `[[[[[WorldChrMan]+LocalPlayerOffset]+0]+190]+40]+1C` |

## OptionData  (51 entries)

| ID | Name | Type | Address chain |
|---|---|---|---|
| 1337218104 | Toggle Auto Lock-On | Byte | `[[GameDataMan]+58]+C` |
| 1337218127 | Auto-Target | Byte | `[[GameDataMan]+58]+17` |
| 1337218126 | Manual Attack Aiming | Byte | `[[GameDataMan]+58]+16` |
| 1337218103 | Controller Vibration | Byte | `[[GameDataMan]+58]+1` |
| 1337218114 | Camera X-Axis | Byte | `[[GameDataMan]+58]+A` |
| 1337218115 | Camera Y-Axis | Byte | `[[GameDataMan]+58]+B` |
| 1337218116 | Reset Camera Y-Axis | Byte | `[[GameDataMan]+58]+10` |
| 1337218102 | Camera Speed | Byte | `[[GameDataMan]+58]+0` |
| 1337218128 | Camera Auto Rotation | Byte | `[[GameDataMan]+58]+2F` |
| 1337218105 | Camera Auto Wall Recovery | Byte | `[[GameDataMan]+58]+D` |
| 1337218117 | Cinematic Effects | Byte | `[[GameDataMan]+58]+11` |
| 1337218111 | Display Blood | Byte | `[[GameDataMan]+58]+7` |
| 1337218112 | Subtitles | Byte | `[[GameDataMan]+58]+8` |
| 1337218113 | HUD | Byte | `[[GameDataMan]+58]+9` |
| 1337218137 | Show Tutorials | Byte | `[[GameDataMan]+58]+2E` |
| 1337218106 | Brightness | Byte | `[[GameDataMan]+58]+2` |
| 1337218107 | Sound Type | Byte | `[[GameDataMan]+58]+3` |
| 1337218140 | Master Volume | Byte | `[[GameDataMan]+58]+20` |
| 1337218108 | BGM Volume | Byte | `[[GameDataMan]+58]+4` |
| 1337218109 | SE Volume | Byte | `[[GameDataMan]+58]+5` |
| 1337218110 | Voice Volume | Byte | `[[GameDataMan]+58]+6` |
| 1337218121 | Cross-Region Play | Byte | `[[GameDataMan]+58]+13` |
| 1337218125 | Send Summon Sign | Byte | `[[GameDataMan]+58]+19` |
| 1337218122 | Voice Chat | Byte | `[[GameDataMan]+58]+14` |
| 1337218123 | Display Player Names | Byte | `[[GameDataMan]+58]+15` |
| 1337218124 | Launch Setting | Byte | `[[GameDataMan]+58]+18` |
| 1337259085 | Mouse Sensitivity | Byte | `[CSPcKeyConfig]+830` |
| 1337259090 | Mouse X-Axis | Byte | `[CSPcKeyConfig]+831` |
| 1337259089 | Mouse Y-Axis | Byte | `[CSPcKeyConfig]+832` |
| 1337259123 | Screen Mode | Byte | `[CSWindow]+E4` |
| 1337259124 | Resolution (read only) | 8 Bytes | `[CSWindow]+28` |
| 1337259125 | Windowed Resolution | 8 Bytes | `[CSWindow]+CC` |
| 1337259126 | Fullscreen Resolution | 8 Bytes | `[CSWindow]+D4` |
| 1337259127 | Borderless Windowed Resolution | 8 Bytes | `[CSWindow]+DC` |
| 1337259131 | Auto-detect best rendering settings \| 自動描画調整 | 4 Bytes | `[CSWindow]+E8` |
| 1337259154 | Ray Tracing Quality | 4 Bytes | `[CSWindow]+120` |
| 1337259129 | Quality Setting | 4 Bytes | `[CSWindow]+EC` |
| 1337259142 | Texture quality | 4 Bytes | `[CSWindow]+F0` |
| 1337259143 | Antialiasing Quality | 4 Bytes | `[CSWindow]+F4` |
| 1337259144 | SSAO | 4 Bytes | `[CSWindow]+F8` |
| 1337259145 | Depth of Field | 4 Bytes | `[CSWindow]+FC` |
| 1337259146 | Motion Blur | 4 Bytes | `[CSWindow]+100` |
| 1337259147 | Shadow Quality | 4 Bytes | `[CSWindow]+104` |
| 1337259148 | Lightning Quality | 4 Bytes | `[CSWindow]+108` |
| 1337259149 | Effects Quality | 4 Bytes | `[CSWindow]+10C` |
| 1337259153 | Volumetric Quality | 4 Bytes | `[CSWindow]+11C` |
| 1337259150 | Reflection Quality | 4 Bytes | `[CSWindow]+110` |
| 1337259151 | Water Surface Quality | 4 Bytes | `[CSWindow]+114` |
| 1337259152 | Shader Quality | 4 Bytes | `[CSWindow]+118` |
| 1337259155 | Global Illumination Quality | 4 Bytes | `[CSWindow]+124` |
| 1337259156 | Grass Quality | 4 Bytes | `[CSWindow]+128` |

# Elden Ring CT: Param tables (ParamPatcher)

Param table index N -> memory records: table base `4030000+N*10`, ID selector `4030001+N*10`, data row `4030002+N*10`.
Row field offsets below are relative to the start of a row (`ParamIdToAddress(tableBase,id)`). The table patches these live in game memory.
In Lua: `ParamBaseV4[N]` = table base, `ParamCacheV4[N][rowId]` = row address, `readInteger(ParamID+4*N)` = currently selected row id.

## Index

| N | Param | Table-base record | Fields |
|---|---|---|---|
| 0 | Weapon | 4030000 | 273 |
| 1 | Armor | 4030010 | 209 |
| 2 | Talisman | 4030020 | 39 |
| 3 | Goods | 4030030 | 110 |
| 4 | ReinforceParamWeapon | 4030040 | 38 |
| 5 | ReinforceParamProtector | 4030050 | 19 |
| 6 | NPC Param | 4030060 | 313 |
| 7 | AtkParam_Npc | 4030070 | 202 |
| 8 | Attack | 4030080 | 202 |
| 9 | NpcThinkParam | 4030090 | 97 |
| 10 | Bullet | 4030100 | 118 |
| 11 | BulletCreateLimitParam | 4030110 | 2 |
| 12 | Behavior | 4030120 | 10 |
| 13 | BehaviorParam_PC | 4030130 | 10 |
| 14 | Magic | 4030140 | 108 |
| 15 | Effect | 4030150 | 359 |
| 16 | SpEffectVfxParam | 4030160 | 63 |
| 17 | SpEffectSetParam | 4030170 | 4 |
| 18 | TalkParam | 4030180 | 17 |
| 19 | MenuColorTableParam | 4030190 | 8 |
| 20 | ItemLotParam_enemy | 4030200 | 78 |
| 21 | ItemLotParam_map | 4030210 | 78 |
| 22 | MoveParam | 4030220 | 39 |
| 23 | CharaInitParam | 4030230 | 108 |
| 24 | EquipMtrlSetParam | 4030240 | 24 |
| 25 | FaceParam | 4030250 | 240 |
| 26 | FaceRangeParam | 4030260 | 206 |
| 27 | ShopLineupParam | 4030270 | 15 |
| 28 | ShopLineupParam_Recipe | 4030280 | 15 |
| 29 | GameAreaParam | 4030290 | 29 |
| 30 | CalcCorrectGraph | 4030300 | 19 |
| 31 | LockCamParam | 4030310 | 20 |
| 32 | ObjActParam | 4030320 | 21 |
| 33 | HitMtrlParam | 4030330 | 32 |
| 34 | KnockBackParam | 4030340 | 30 |
| 35 | DecalParam | 4030350 | 100 |
| 36 | ActionButtonParam | 4030360 | 23 |
| 37 | AiSoundParam | 4030370 | 14 |
| 38 | PlayRegionParam | 4030380 | 79 |
| 39 | NetworkAreaParam | 4030390 | 12 |
| 40 | NetworkParam | 4030400 | 143 |
| 41 | NetworkMsgParam | 4030410 | 42 |
| 42 | BudgetParam | 4030420 | 26 |
| 43 | BonfireWarpParam | 4030430 | 71 |
| 44 | BonfireWarpTabParam | 4030440 | 4 |
| 45 | BonfireWarpSubCategoryParam | 4030450 | 4 |
| 46 | MenuPropertySpecParam | 4030460 | 5 |
| 47 | MenuPropertyLayoutParam | 4030470 | 4 |
| 48 | MenuValueTableParam | 4030480 | 3 |
| 49 | Ceremony | 4030490 | 5 |
| 50 | Phantom Param By DarkMatter | 4030500 | 28 |
| 51 | CharMakeMenuTopParam | 4030510 | 11 |
| 52 | CharMakeMenuListItemParam | 4030520 | 3 |
| 53 | HitEffectSfxConceptParam | 4030530 | 12 |
| 54 | HitEffectSfxParam | 4030540 | 20 |
| 55 | WepAbsorpPosParam | 4030550 | 55 |
| 56 | ToughnessParam | 4030560 | 5 |
| 57 | SeMaterialConvertParam | 4030570 | 1 |
| 58 | ThrowDirectionSfxParam | 4030580 | 31 |
| 59 | DirectionCameraParam | 4030590 | 1 |
| 60 | RoleParam | 4030600 | 29 |
| 61 | WaypointParam | 4030610 | 4 |
| 62 | ThrowParam | 4030620 | 39 |
| 63 | GrassTypeParam | 4030630 | 35 |
| 64 | GrassTypeParam_Lv1 | 4030640 | 35 |
| 65 | GrassTypeParam_Lv2 | 4030650 | 35 |
| 66 | GrassLodRangeParam | 4030660 | 6 |
| 67 | NpcAiActionParam | 4030670 | 10 |
| 68 | PartsDrawParam | 4030680 | 38 |
| 69 | AssetEnvironmentGeometryParam | 4030690 | 118 |
| 70 | AssetModelSfxParam | 4030700 | 17 |
| 71 | AssetMaterialSfxParam | 4030710 | 32 |
| 72 | AttackElementCorrectParam | 4030720 | 75 |
| 73 | FootSfxParam | 4030730 | 200 |
| 74 | MaterialExParam | 4030740 | 7 |
| 75 | HPEstusFlaskRecoveryParam | 4030750 | 20 |
| 76 | MPEstusFlaskRecoveryParam | 4030760 | 18 |
| 77 | MultiPlayCorrectionParam | 4030770 | 5 |
| 78 | MenuOffscrRendParam | 4030780 | 15 |
| 79 | ClearCountCorrectParam | 4030790 | 31 |
| 80 | MapMimicryEstablishmentParam | 4030800 | 12 |
| 81 | WetAspectParam | 4030810 | 8 |
| 82 | Ash of War | 4030820 | 20 |
| 83 | KnowledgeLoadScreenItemParam | 4030830 | 4 |
| 84 | MultiHPEstusFlaskBonusParam | 4030840 | 16 |
| 85 | MultiMPEstusFlaskBonusParam | 4030850 | 16 |
| 86 | MultiSoulBonusRateParam | 4030860 | 16 |
| 87 | WorldMapPointParam | 4030870 | 80 |
| 88 | WorldMapPieceParam | 4030880 | 13 |
| 89 | WorldMapLegacyConvParam | 4030890 | 14 |
| 90 | WorldMapPlaceNameParam | 4030900 | 9 |
| 91 | ChrModelParam | 4030910 | 5 |
| 92 | LoadBalancerParam | 4030920 | 31 |
| 93 | LoadBalancerDrawDistScaleParam | 4030930 | 21 |
| 94 | LoadBalancerDrawDistScaleParam_ps4 | 4030940 | 21 |
| 95 | LoadBalancerDrawDistScaleParam_ps5 | 4030950 | 21 |
| 96 | LoadBalancerDrawDistScaleParam_xb1 | 4030960 | 21 |
| 97 | LoadBalancerDrawDistScaleParam_xb1x | 4030970 | 21 |
| 98 | LoadBalancerDrawDistScaleParam_xss | 4030980 | 21 |
| 99 | LoadBalancerDrawDistScaleParam_xsx | 4030990 | 21 |
| 100 | LoadBalancerNewDrawDistScaleParam_win64 | 4031000 | 8 |
| 101 | LoadBalancerNewDrawDistScaleParam_ps4 | 4031010 | 8 |
| 102 | LoadBalancerNewDrawDistScaleParam_ps5 | 4031020 | 8 |
| 103 | LoadBalancerNewDrawDistScaleParam_xb1 | 4031030 | 8 |
| 104 | LoadBalancerNewDrawDistScaleParam_xb1x | 4031040 | 8 |
| 105 | LoadBalancerNewDrawDistScaleParam_xss | 4031050 | 8 |
| 106 | LoadBalancerNewDrawDistScaleParam_xsx | 4031060 | 8 |
| 107 | WwiseValueToStrParam_Switch_AttackType | 4031070 | 2 |
| 108 | WwiseValueToStrParam_Switch_DamageAmount | 4031080 | 2 |
| 109 | WwiseValueToStrParam_Switch_DeffensiveMaterial | 4031090 | 2 |
| 110 | WwiseValueToStrParam_Switch_HitStop | 4031100 | 2 |
| 111 | WwiseValueToStrParam_Switch_OffensiveMaterial | 4031110 | 2 |
| 112 | WwiseValueToStrParam_Switch_GrassHitType | 4031120 | 2 |
| 113 | WwiseValueToStrParam_Switch_PlayerShoes | 4031130 | 2 |
| 114 | WwiseValueToStrParam_Switch_PlayerEquipmentTops | 4031140 | 2 |
| 115 | WwiseValueToStrParam_Switch_PlayerEquipmentBottoms | 4031150 | 2 |
| 116 | WwiseValueToStrParam_Switch_PlayerVoiceType | 4031160 | 2 |
| 117 | WwiseValueToStrParam_Switch_AttackStrength | 4031170 | 2 |
| 118 | WwiseValueToStrParam_EnvPlaceType | 4031180 | 2 |
| 119 | WeatherParam | 4031190 | 17 |
| 120 | WeatherLotParam | 4031200 | 38 |
| 121 | WeatherAssetCreateParam | 4031210 | 21 |
| 122 | WeatherAssetReplaceParam | 4031220 | 16 |
| 123 | SpeedtreeParam | 4031230 | 10 |
| 124 | RideParam | 4031240 | 13 |
| 125 | SeActivationRangeParam | 4031250 | 1 |
| 126 | RollingObjLotParam | 4031260 | 17 |
| 127 | NpcAiBehaviorProbability | 4031270 | 200 |
| 128 | Buddy Param | 4031280 | 25 |
| 129 | GparamRefSettings | 4031290 | 2 |
| 130 | RandomAppearParam | 4031300 | 100 |
| 131 | MapGridCreateHeightLimitInfoParam | 4031310 | 2 |
| 132 | EnvObjLotParam | 4031320 | 16 |
| 133 | MapDefaultInfoParam | 4031330 | 23 |
| 134 | BuddyStoneParam | 4031340 | 11 |
| 135 | LegacyDistantViewPartsReplaceParam | 4031350 | 18 |
| 136 | SoundCommonIngameParam | 4031360 | 2 |
| 137 | SoundAutoEnvSoundGroupParam | 4031370 | 4 |
| 138 | SoundAutoReverbEvaluationDistParam | 4031380 | 8 |
| 139 | SoundAutoReverbSelectParam | 4031390 | 10 |
| 140 | EnemyCommonParam | 4031400 | 6 |
| 141 | GameSystemCommonParam | 4031410 | 281 |
| 142 | GraphicsCommonParam | 4031420 | 2 |
| 143 | MenuCommonParam | 4031430 | 57 |
| 144 | PlayerCommonParam | 4031440 | 58 |
| 145 | CutsceneGparamWeatherParam | 4031450 | 50 |
| 146 | CutsceneGparamTimeParam | 4031460 | 10 |
| 147 | CutsceneTimezoneConvertParam | 4031470 | 2 |
| 148 | CutsceneWeatherOverrideGparamConvertParam | 4031480 | 1 |
| 149 | SoundCutsceneParam | 4031490 | 7 |
| 150 | ChrActivateConditionParam | 4031500 | 18 |
| 151 | CutsceneMapIdParam | 4031510 | 10 |
| 152 | CutSceneTextureLoadParam | 4031520 | 18 |
| 153 | GestureParam | 4031530 | 4 |
| 154 | EquipParamGem | 4031540 | 90 |
| 155 | EquipParamCustomWeapon | 4031550 | 3 |
| 156 | GraphicsConfig | 4031560 | 13 |
| 157 | SoundChrPhysicsSeParam | 4031570 | 26 |
| 158 | FeTextEffectParam | 4031580 | 4 |
| 159 | CoolTimeParam | 4031590 | 8 |
| 160 | WhiteSignCoolTimeParam | 4031600 | 4 |
| 161 | MapPieceTexParam | 4031610 | 6 |
| 162 | MapNameTexParam | 4031620 | 5 |
| 163 | WeatherLotTexParam | 4031630 | 5 |
| 164 | KeyAssignParam_TypeA | 4031640 | 5 |
| 165 | KeyAssignParam_TypeB | 4031650 | 5 |
| 166 | KeyAssignParam_TypeC | 4031660 | 5 |
| 167 | MapGdRegionInfoParam | 4031670 | 2 |
| 168 | MapGdRegionDrawParam | 4031680 | 2 |
| 169 | KeyAssignMenuItemParam | 4031690 | 9 |
| 170 | SoundAssetSoundObjEnableDistParam | 4031700 | 1 |
| 171 | SignPuddleParam | 4031710 | 2 |
| 172 | AutoCreateEnvSoundParam | 4031720 | 8 |
| 173 | WwiseValueToStrParam_BgmBossChrIdConv | 4031730 | 2 |
| 174 | ResistCorrectParam | 4031740 | 10 |
| 175 | PostureControlParam_WepRight | 4031750 | 54 |
| 176 | PostureControlParam_WepLeft | 4031760 | 9 |
| 177 | PostureControlParam_Gender | 4031770 | 27 |
| 178 | PostureControlParam_Pro | 4031780 | 36 |
| 179 | RuntimeBoneControlParam | 4031790 | 5 |
| 180 | TutorialParam | 4031800 | 9 |
| 181 | BaseChrSelectMenuParam | 4031810 | 5 |
| 182 | MimicryEstablishmentTexParam | 4031820 | 5 |
| 183 | SfxBlockResShareParam | 4031830 | 1 |
| 184 | HitEffectSeParam | 4031840 | 135 |

## [0] Weapon  (records 4030000..4030002)

| Field | Type | Offset |
|---|---|---|
| Ash of War / behaviorVariationId | 4 Bytes | +4 |
| Ash of War / swordArtsParamId | 4 Bytes | +198 |
| Ash of War / swordArtsId | 4 Bytes | +190 |
| disableParam_NT | Binary bit 0 | +0 |
| sortId | 4 Bytes | +8 |
| wanderingEquipId | 4 Bytes | +C |
| fixPrice | 4 Bytes | +18 |
| reinforcePrice | 4 Bytes | +1C |
| weight | Float | +10 |
| weaponWeightRate | Float | +14 |
| sellValue | 4 Bytes | +20 |
| Weapon Scaling / correctStrength | Float | +24 |
| Weapon Scaling / correctAgility | Float | +28 |
| Weapon Scaling / correctMagic | Float | +2C |
| Weapon Scaling / correctFaith | Float | +30 |
| Weapon Scaling / correctLuck (correctArcane) | Float | +19C |
| Guarded Damage Negation / physGuardCutRate | Float | +34 |
| Guarded Damage Negation / magGuardCutRate | Float | +38 |
| Guarded Damage Negation / fireGuardCutRate | Float | +3C |
| Guarded Damage Negation / thunGuardCutRate | Float | +40 |
| Effect applied on hit / spEffectBehaviorId0 | 4 Bytes | +44 |
| Effect applied on hit / spEffectBehaviorId1 | 4 Bytes | +48 |
| Effect applied on hit / spEffectBehaviorId2 | 4 Bytes | +4C |
| Weapon Enchants / residentSpEffectId | 4 Bytes | +50 |
| Weapon Enchants / residentSpEffectId1 | 4 Bytes | +54 |
| Weapon Enchants / residentSpEffectId2 | 4 Bytes | +58 |
| materialSetId | 4 Bytes | +5C |
| originEquipWep | 4 Bytes | +60 |
| originEquipWep1 | 4 Bytes | +64 |
| originEquipWep2 | 4 Bytes | +68 |
| originEquipWep3 | 4 Bytes | +6C |
| originEquipWep4 | 4 Bytes | +70 |
| originEquipWep5 | 4 Bytes | +74 |
| originEquipWep6 | 4 Bytes | +78 |
| originEquipWep7 | 4 Bytes | +7C |
| originEquipWep8 | 4 Bytes | +80 |
| originEquipWep9 | 4 Bytes | +84 |
| originEquipWep10 | 4 Bytes | +88 |
| originEquipWep11 | 4 Bytes | +8C |
| originEquipWep12 | 4 Bytes | +90 |
| originEquipWep13 | 4 Bytes | +94 |
| originEquipWep14 | 4 Bytes | +98 |
| originEquipWep15 | 4 Bytes | +9C |
| weakA_DamageRate | Float | +A0 |
| weakB_DamageRate | Float | +A4 |
| weakC_DamageRate | Float | +A8 |
| weakD_DamageRate | Float | +AC |
| sleepGuardResist_MaxCorrect | Float | +B0 |
| madnessGuardResist_MaxCorrect | Float | +B4 |
| Poise Damage Dealt / saWeaponDamage | Float | +B8 |
| equipModelId | 2 Bytes | +BC |
| iconId | 2 Bytes | +BE |
| durability | 2 Bytes | +C0 |
| durabilityMax | 2 Bytes | +C2 |
| attackThrowEscape | 2 Bytes | +C4 |
| parryDamageLife | 2 Bytes | +C6 |
| Base Weapon Damage / attackBasePhysics | 2 Bytes | +C8 |
| Base Weapon Damage / attackBaseMagic | 2 Bytes | +CA |
| Base Weapon Damage / attackBaseFire | 2 Bytes | +CC |
| Base Weapon Damage / attackBaseThunder | 2 Bytes | +CE |
| Base Weapon Damage / attackBaseStamina | 2 Bytes | +D0 |
| guardAngle | 2 Bytes | +D2 |
| saDurability | Float | +D4 |
| Guard Boost / staminaGuardDef | 2 Bytes | +D8 |
| reinforceTypeId | 2 Bytes | +DA |
| trophySGradeId | 2 Bytes | +DC |
| trophySeqId | 2 Bytes | +DE |
| throwAtkRate | 2 Bytes | +E0 |
| bowDistRate | 2 Bytes | +E2 |
| equipModelCategory | Byte | +E4 |
| equipModelGender | Byte | +E5 |
| weaponCategory | Byte | +E6 |
| wepmotionCategory | Byte | +E7 |
| guardmotionCategory | Byte | +E8 |
| atkMaterial | Byte | +E9 |
| defSeMaterial1 | 2 Bytes | +EA |
| correctType_Physics | Byte | +EC |
| spAttribute | Byte | +ED |
| spAtkcategory | 2 Bytes | +EE |
| wepmotionOneHandId | Byte | +F0 |
| wepmotionBothHandId | Byte | +F1 |
| Stats needed to use the Weapon / properStrength | Byte | +F2 |
| Stats needed to use the Weapon / properAgility | Byte | +F3 |
| Stats needed to use the Weapon / properMagic | Byte | +F4 |
| Stats needed to use the Weapon / properFaith | Byte | +F5 |
| Stats needed to use the Weapon / properLuck (properArcane) | Byte | +195 |
| overStrength | Byte | +F6 |
| attackBaseParry | Byte | +F7 |
| defenseBaseParry | Byte | +F8 |
| guardBaseRepel | Byte | +F9 |
| attackBaseRepel | Byte | +FA |
| guardCutCancelRate | Byte | +FB |
| guardLevel | Byte | +FC |
| slashGuardCutRate | Byte | +FD |
| blowGuardCutRate | Byte | +FE |
| thrustGuardCutRate | Byte | +FF |
| poisonGuardResist | Byte | +100 |
| diseaseGuardResist | Byte | +101 |
| bloodGuardResist | Byte | +102 |
| curseGuardResist | Byte | +103 |
| atkAttribute | Byte | +104 |
| rightHandEquipable | Binary bit 0 | +105 |
| leftHandEquipable | Binary bit 1 | +105 |
| bothHandEquipable | Binary bit 2 | +105 |
| arrowSlotEquipable | Binary bit 3 | +105 |
| boltSlotEquipable | Binary bit 4 | +105 |
| enableGuard | Binary bit 5 | +105 |
| enableParry | Binary bit 6 | +105 |
| enableMagic | Binary bit 7 | +105 |
| enableSorcery | Binary bit 0 | +106 |
| enableMiracle | Binary bit 1 | +106 |
| enableVowMagic | Binary bit 2 | +106 |
| Attack Type / isNormalAttackType | Binary bit 3 | +106 |
| Attack Type / isBlowAttackType | Binary bit 4 | +106 |
| Attack Type / isSlashAttackType | Binary bit 5 | +106 |
| Attack Type / isThrustAttackType | Binary bit 6 | +106 |
| Weapon buffable or not / isEnhance | Binary bit 7 | +106 |
| isHeroPointCorrect  (luck) | Binary bit 0 | +107 |
| isCustom  (reinforcable) | Binary bit 1 | +107 |
| disableBaseChangeReset | Binary bit 2 | +107 |
| disableRepair | Binary bit 3 | +107 |
| isDarkHand | Binary bit 4 | +107 |
| simpleModelForDlc | Binary bit 5 | +107 |
| lanternWep | Binary bit 6 | +107 |
| isVersusGhostWep | Binary bit 7 | +107 |
| baseChangeCategory | Binary bit 0 | +108 |
| baseChangeCategory | Binary bit 1 | +108 |
| baseChangeCategory | Binary bit 2 | +108 |
| baseChangeCategory | Binary bit 3 | +108 |
| baseChangeCategory | Binary bit 4 | +108 |
| baseChangeCategory | Binary bit 5 | +108 |
| isDragonSlayer | Binary bit 6 | +108 |
| isDeposit | Binary bit 7 | +108 |
| Is Dropable/Discardable or not  / disableMultiDropShare | Binary bit 0 | +109 |
| Is Dropable/Discardable or not  / isDiscard | Binary bit 1 | +109 |
| Is Dropable/Discardable or not  / isDrop | Binary bit 2 | +109 |
| showLogCondType | Binary bit 3 | +109 |
| enableThrow | Binary bit 4 | +109 |
| showDialogCondType | Binary bit 5 | +109 |
| showDialogCondType | Binary bit 6 | +109 |
| disableGemAttr | Binary bit 7 | +109 |
| defSfxMaterial1 | 2 Bytes | +10A |
| wepCollidableType0 | Byte | +10C |
| wepCollidableType1 | Byte | +10D |
| postureControlId_Right | Byte | +10E |
| postureControlId_Left | Byte | +10F |
| traceSfxId0 | 4 Bytes | +110 |
| traceDmyIdHead0 | 4 Bytes | +114 |
| traceDmyIdTail0 | 4 Bytes | +118 |
| traceSfxId1 | 4 Bytes | +11C |
| traceDmyIdHead1 | 4 Bytes | +120 |
| traceDmyIdTail1 | 4 Bytes | +124 |
| traceSfxId2 | 4 Bytes | +128 |
| traceDmyIdHead2 | 4 Bytes | +12C |
| traceDmyIdTail2 | 4 Bytes | +130 |
| traceSfxId3 | 4 Bytes | +134 |
| traceDmyIdHead3 | 4 Bytes | +138 |
| traceDmyIdTail3 | 4 Bytes | +13C |
| traceSfxId4 | 4 Bytes | +140 |
| traceDmyIdHead4 | 4 Bytes | +144 |
| traceDmyIdTail4 | 4 Bytes | +148 |
| traceSfxId5 | 4 Bytes | +14C |
| traceDmyIdHead5 | 4 Bytes | +150 |
| traceDmyIdTail5 | 4 Bytes | +154 |
| traceSfxId6 | 4 Bytes | +158 |
| traceDmyIdHead6 | 4 Bytes | +15C |
| traceDmyIdTail6 | 4 Bytes | +160 |
| traceSfxId7 | 4 Bytes | +164 |
| traceDmyIdHead7 | 4 Bytes | +168 |
| traceDmyIdTail7 | 4 Bytes | +16C |
| defSfxMaterial2 | 2 Bytes | +170 |
| defSeMaterial2 | 2 Bytes | +172 |
| absorpParamId | 4 Bytes | +174 |
| toughnessCorrectRate | Float | +178 |
| isValidTough_ProtSADmg | Binary bit 0 | +17C |
| isDualBlade | Binary bit 1 | +17C |
| isAutoEquip | Binary bit 2 | +17C |
| isEnableEmergencyStep | Binary bit 3 | +17C |
| invisibleOnRemo | Binary bit 4 | +17C |
| correctType_Magic | Byte | +17D |
| correctType_Fire | Byte | +17E |
| correctType_Thunder | Byte | +17F |
| weakE_DamageRate | Float | +180 |
| weakF_DamageRate | Float | +184 |
| darkGuardCutRate | Float | +188 |
| attackBaseDark | 2 Bytes | +18C |
| correctType_Dark | Byte | +18E |
| correctType_Poison | Byte | +18F |
| sortGroupId | Byte | +190 |
| atkAttribute2 | Byte | +191 |
| sleepGuardResist | Byte | +192 |
| madnessGuardResist | Byte | +193 |
| correctType_Blood | Byte | +194 |
| freezeGuardResist | Byte | +196 |
| autoReplenishType | Byte | +197 |
| arrowBoltEquipId | 4 Bytes | +1A0 |
| DerivationLevelType | Byte | +1A4 |
| enchantSfxSize | Byte | +1A5 |
| wepType | 2 Bytes | +1A6 |
| physGuardCutRate_MaxCorrect | Float | +1A8 |
| magGuardCutRate_MaxCorrect | Float | +1AC |
| fireGuardCutRate_MaxCorrect | Float | +1B0 |
| thunGuardCutRate_MaxCorrect | Float | +1B4 |
| darkGuardCutRate_MaxCorrect | Float | +1B8 |
| poisonGuardResist_MaxCorrect | Float | +1BC |
| diseaseGuardResist_MaxCorrect | Float | +1C0 |
| bloodGuardResist_MaxCorrect | Float | +1C4 |
| curseGuardResist_MaxCorrect | Float | +1C8 |
| freezeGuardResist_MaxCorrect | Float | +1CC |
| staminaGuardDef_MaxCorrect | Float | +1D0 |
| residentSfxId_1 | 4 Bytes | +1D4 |
| residentSfxId_2 | 4 Bytes | +1D8 |
| residentSfxId_3 | 4 Bytes | +1DC |
| residentSfxId_4 | 4 Bytes | +1E0 |
| residentSfx_DmyId_1 | 4 Bytes | +1E4 |
| residentSfx_DmyId_2 | 4 Bytes | +1E8 |
| residentSfx_DmyId_3 | 4 Bytes | +1EC |
| residentSfx_DmyId_4 | 4 Bytes | +1F0 |
| Stramina Consumption on Attack / staminaConsumptionRate | Float | +1F4 |
| vsPlayerDmgCorrectRate_Physics | Float | +1F8 |
| vsPlayerDmgCorrectRate_Magic | Float | +1FC |
| vsPlayerDmgCorrectRate_Fire | Float | +200 |
| vsPlayerDmgCorrectRate_Thunder | Float | +204 |
| vsPlayerDmgCorrectRate_Dark | Float | +208 |
| vsPlayerDmgCorrectRate_Poison | Float | +20C |
| vsPlayerDmgCorrectRate_Blood | Float | +210 |
| vsPlayerDmgCorrectRate_Freeze | Float | +214 |
| attainmentWepStatusStr | 4 Bytes | +218 |
| attainmentWepStatusDex | 4 Bytes | +21C |
| attainmentWepStatusMag | 4 Bytes | +220 |
| attainmentWepStatusFai | 4 Bytes | +224 |
| attainmentWepStatusLuc | 4 Bytes | +228 |
| attackElementCorrectId | 4 Bytes | +22C |
| saleValue | 4 Bytes | +230 |
| reinforceShopCategory | Byte | +234 |
| maxArrowQuantity | Byte | +235 |
| residentSfx_1_IsVisibleForHang | Binary bit 0 | +236 |
| residentSfx_2_IsVisibleForHang | Binary bit 1 | +236 |
| residentSfx_3_IsVisibleForHang | Binary bit 2 | +236 |
| residentSfx_4_IsVisibleForHang | Binary bit 3 | +236 |
| isSoulParamIdChange_model0 | Binary bit 4 | +236 |
| isSoulParamIdChange_model1 | Binary bit 5 | +236 |
| isSoulParamIdChange_model2 | Binary bit 6 | +236 |
| isSoulParamIdChange_model3 | Binary bit 7 | +236 |
| wepSeIdOffset | Byte | +237 |
| baseChangePrice | 4 Bytes | +238 |
| levelSyncCorrectId | 2 Bytes | +23C |
| correctType_Sleep | Byte | +23E |
| correctType_Madness | Byte | +23F |
| rarity | Byte | +240 |
| gemMountType | Byte | +241 |
| wepRegainHp | 2 Bytes | +242 |
| spEffectMsgId0 | 4 Bytes | +244 |
| spEffectMsgId1 | 4 Bytes | +248 |
| spEffectMsgId2 | 4 Bytes | +24C |
| originEquipWep16 | 4 Bytes | +250 |
| originEquipWep17 | 4 Bytes | +254 |
| originEquipWep18 | 4 Bytes | +258 |
| originEquipWep19 | 4 Bytes | +25C |
| originEquipWep20 | 4 Bytes | +260 |
| originEquipWep21 | 4 Bytes | +264 |
| originEquipWep22 | 4 Bytes | +268 |
| originEquipWep23 | 4 Bytes | +26C |
| originEquipWep24 | 4 Bytes | +270 |
| originEquipWep25 | 4 Bytes | +274 |
| vsPlayerDmgCorrectRate_Sleep | Float | +278 |
| vsPlayerDmgCorrectRate_Madness | Float | +27C |
| saGuardCutRate | Float | +280 |
| defMaterialVariationValue | Byte | +284 |
| spAttributeVariationValue | Byte | +285 |
| stealthAtkRate | 2 Bytes | +286 |
| vsPlayerDmgCorrectRate_Disease | Float | +288 |
| vsPlayerDmgCorrectRate_Curse | Float | +28C |

## [1] Armor  (records 4030010..4030012)

| Field | Type | Offset |
|---|---|---|
| disableParam_NT | Binary bit 0 | +0 |
| sortId | 4 Bytes | +4 |
| wanderingEquipId | 4 Bytes | +8 |
| resistSleep | 2 Bytes | +C |
| resistMadness | 2 Bytes | +E |
| saDurability | Float | +10 |
| toughnessCorrectRate | Float | +14 |
| fixPrice | 4 Bytes | +18 |
| basicPrice | 4 Bytes | +1C |
| sellValue | 4 Bytes | +20 |
| weight | Float | +24 |
| residentSpEffectId | 4 Bytes | +28 |
| residentSpEffectId2 | 4 Bytes | +2C |
| residentSpEffectId3 | 4 Bytes | +30 |
| materialSetId | 4 Bytes | +34 |
| partsDamageRate | Float | +38 |
| corectSARecover | Float | +3C |
| originEquipPro | 4 Bytes | +40 |
| originEquipPro1 | 4 Bytes | +44 |
| originEquipPro2 | 4 Bytes | +48 |
| originEquipPro3 | 4 Bytes | +4C |
| originEquipPro4 | 4 Bytes | +50 |
| originEquipPro5 | 4 Bytes | +54 |
| originEquipPro6 | 4 Bytes | +58 |
| originEquipPro7 | 4 Bytes | +5C |
| originEquipPro8 | 4 Bytes | +60 |
| originEquipPro9 | 4 Bytes | +64 |
| originEquipPro10 | 4 Bytes | +68 |
| originEquipPro11 | 4 Bytes | +6C |
| originEquipPro12 | 4 Bytes | +70 |
| originEquipPro13 | 4 Bytes | +74 |
| originEquipPro14 | 4 Bytes | +78 |
| originEquipPro15 | 4 Bytes | +7C |
| faceScaleM_ScaleX | Float | +80 |
| faceScaleM_ScaleZ | Float | +84 |
| faceScaleM_MaxX | Float | +88 |
| faceScaleM_MaxZ | Float | +8C |
| faceScaleF_ScaleX | Float | +90 |
| faceScaleF_ScaleZ | Float | +94 |
| faceScaleF_MaxX | Float | +98 |
| faceScaleF_MaxZ | Float | +9C |
| qwcId | 4 Bytes | +A0 |
| equipModelId | 2 Bytes | +A4 |
| iconIdM | 2 Bytes | +A6 |
| iconIdF | 2 Bytes | +A8 |
| knockBack | 2 Bytes | +AA |
| knockbackBounceRate | 2 Bytes | +AC |
| durability | 2 Bytes | +AE |
| durabilityMax | 2 Bytes | +B0 |
| Defense Stats / defFlickPower | 2 Bytes | +B4 |
| Defense Stats / defensePhysics | 2 Bytes | +B6 |
| Defense Stats / defenseMagic | 2 Bytes | +B8 |
| Defense Stats / defenseFire | 2 Bytes | +BA |
| Defense Stats / defenseThunder | 2 Bytes | +BC |
| Defense Stats / defenseSlash | 2 Bytes | +BE |
| Defense Stats / defenseBlow | 2 Bytes | +C0 |
| Defense Stats / defenseThrust | 2 Bytes | +C2 |
| resistPoison | 2 Bytes | +C4 |
| resistDisease | 2 Bytes | +C6 |
| resistBlood | 2 Bytes | +C8 |
| resistCurse | 2 Bytes | +CA |
| reinforceTypeId | 2 Bytes | +CC |
| trophySGradeId | 2 Bytes | +CE |
| shopLv | 2 Bytes | +D0 |
| knockbackParamId | Byte | +D2 |
| flickDamageCutRate | Byte | +D3 |
| equipModelCategory | Byte | +D4 |
| equipModelGender | Byte | +D5 |
| protectorCategory | Byte | +D6 |
| rarity | Byte | +D7 |
| sortGroupId | Byte | +D8 |
| partsDmgType | Byte | +D9 |
| isDeposit | Binary bit 0 | +DC |
| headEquip | Binary bit 1 | +DC |
| bodyEquip | Binary bit 2 | +DC |
| armEquip | Binary bit 3 | +DC |
| legEquip | Binary bit 4 | +DC |
| useFaceScale | Binary bit 5 | +DC |
| isSkipWeakDamageAnim | Binary bit 6 | +DC |
| defenseMaterialVariationValue_Weak | Byte | +DD |
| autoFootEffectDecalBaseId2 | 2 Bytes | +DE |
| autoFootEffectDecalBaseId3 | 2 Bytes | +E0 |
| defenseMaterialVariationValue | Byte | +E2 |
| isDiscard | Binary bit 0 | +E3 |
| isDrop | Binary bit 1 | +E3 |
| disableMultiDropShare | Binary bit 2 | +E3 |
| simpleModelForDlc | Binary bit 3 | +E3 |
| showLogCondType | Binary bit 4 | +E3 |
| showDialogCondType | Binary bit 5 | +E3 |
| showDialogCondType | Binary bit 6 | +E3 |
| neutralDamageCutRate | Float | +E4 |
| slashDamageCutRate | Float | +E8 |
| blowDamageCutRate | Float | +EC |
| thrustDamageCutRate | Float | +F0 |
| magicDamageCutRate | Float | +F4 |
| fireDamageCutRate | Float | +F8 |
| thunderDamageCutRate | Float | +FC |
| defenseMaterialSfx1 | 2 Bytes | +100 |
| defenseMaterialSfx_Weak1 | 2 Bytes | +102 |
| defenseMaterial1 | 2 Bytes | +104 |
| defenseMaterial_Weak1 | 2 Bytes | +106 |
| defenseMaterialSfx2 | 2 Bytes | +108 |
| defenseMaterialSfx_Weak2 | 2 Bytes | +10A |
| footMaterialSe | 2 Bytes | +10C |
| defenseMaterial_Weak2 | 2 Bytes | +10E |
| autoFootEffectDecalBaseId1 | 4 Bytes | +110 |
| toughnessDamageCutRate | Float | +114 |
| toughnessRecoverCorrection | Float | +118 |
| darkDamageCutRate | Float | +11C |
| defenseDark | 2 Bytes | +120 |
| postureControlId | Byte | +127 |
| saleValue | 4 Bytes | +12C |
| resistFreeze | 2 Bytes | +130 |
| invisibleFlag_SexVer00 | Byte | +132 |
| invisibleFlag_SexVer01 | Byte | +133 |
| invisibleFlag_SexVer02 | Byte | +134 |
| invisibleFlag_SexVer03 | Byte | +135 |
| invisibleFlag_SexVer04 | Byte | +136 |
| invisibleFlag_SexVer05 | Byte | +137 |
| invisibleFlag_SexVer06 | Byte | +138 |
| invisibleFlag_SexVer07 | Byte | +139 |
| invisibleFlag_SexVer08 | Byte | +13A |
| invisibleFlag_SexVer09 | Byte | +13B |
| invisibleFlag_SexVer10 | Byte | +13C |
| invisibleFlag_SexVer11 | Byte | +13D |
| invisibleFlag_SexVer12 | Byte | +13E |
| invisibleFlag_SexVer13 | Byte | +13F |
| invisibleFlag_SexVer14 | Byte | +140 |
| invisibleFlag_SexVer15 | Byte | +141 |
| invisibleFlag_SexVer16 | Byte | +142 |
| invisibleFlag_SexVer17 | Byte | +143 |
| invisibleFlag_SexVer18 | Byte | +144 |
| invisibleFlag_SexVer19 | Byte | +145 |
| invisibleFlag_SexVer20 | Byte | +146 |
| invisibleFlag_SexVer21 | Byte | +147 |
| invisibleFlag_SexVer22 | Byte | +148 |
| invisibleFlag_SexVer23 | Byte | +149 |
| invisibleFlag_SexVer24 | Byte | +14A |
| invisibleFlag_SexVer25 | Byte | +14B |
| invisibleFlag_SexVer26 | Byte | +14C |
| invisibleFlag_SexVer27 | Byte | +14D |
| invisibleFlag_SexVer28 | Byte | +14E |
| invisibleFlag_SexVer29 | Byte | +14F |
| invisibleFlag_SexVer30 | Byte | +150 |
| invisibleFlag_SexVer31 | Byte | +151 |
| invisibleFlag_SexVer32 | Byte | +152 |
| invisibleFlag_SexVer33 | Byte | +153 |
| invisibleFlag_SexVer34 | Byte | +154 |
| invisibleFlag_SexVer35 | Byte | +155 |
| invisibleFlag_SexVer36 | Byte | +156 |
| invisibleFlag_SexVer37 | Byte | +157 |
| invisibleFlag_SexVer38 | Byte | +158 |
| invisibleFlag_SexVer39 | Byte | +159 |
| invisibleFlag_SexVer40 | Byte | +15A |
| invisibleFlag_SexVer41 | Byte | +15B |
| invisibleFlag_SexVer42 | Byte | +15C |
| invisibleFlag_SexVer43 | Byte | +15D |
| invisibleFlag_SexVer44 | Byte | +15E |
| invisibleFlag_SexVer45 | Byte | +15F |
| invisibleFlag_SexVer46 | Byte | +160 |
| invisibleFlag_SexVer47 | Byte | +161 |
| invisibleFlag_SexVer48 | Byte | +162 |
| invisibleFlag_SexVer49 | Byte | +163 |
| invisibleFlag_SexVer50 | Byte | +164 |
| invisibleFlag_SexVer51 | Byte | +165 |
| invisibleFlag_SexVer52 | Byte | +166 |
| invisibleFlag_SexVer53 | Byte | +167 |
| invisibleFlag_SexVer54 | Byte | +168 |
| invisibleFlag_SexVer55 | Byte | +169 |
| invisibleFlag_SexVer56 | Byte | +16A |
| invisibleFlag_SexVer57 | Byte | +16B |
| invisibleFlag_SexVer58 | Byte | +16C |
| invisibleFlag_SexVer59 | Byte | +16D |
| invisibleFlag_SexVer60 | Byte | +16E |
| invisibleFlag_SexVer61 | Byte | +16F |
| invisibleFlag_SexVer62 | Byte | +170 |
| invisibleFlag_SexVer63 | Byte | +171 |
| invisibleFlag_SexVer64 | Byte | +172 |
| invisibleFlag_SexVer65 | Byte | +173 |
| invisibleFlag_SexVer66 | Byte | +174 |
| invisibleFlag_SexVer67 | Byte | +175 |
| invisibleFlag_SexVer68 | Byte | +176 |
| invisibleFlag_SexVer69 | Byte | +177 |
| invisibleFlag_SexVer70 | Byte | +178 |
| invisibleFlag_SexVer71 | Byte | +179 |
| invisibleFlag_SexVer72 | Byte | +17A |
| invisibleFlag_SexVer73 | Byte | +17B |
| invisibleFlag_SexVer74 | Byte | +17C |
| invisibleFlag_SexVer75 | Byte | +17D |
| invisibleFlag_SexVer76 | Byte | +17E |
| invisibleFlag_SexVer77 | Byte | +17F |
| invisibleFlag_SexVer78 | Byte | +180 |
| invisibleFlag_SexVer79 | Byte | +181 |
| invisibleFlag_SexVer80 | Byte | +182 |
| invisibleFlag_SexVer81 | Byte | +183 |
| invisibleFlag_SexVer82 | Byte | +184 |
| invisibleFlag_SexVer83 | Byte | +185 |
| invisibleFlag_SexVer84 | Byte | +186 |
| invisibleFlag_SexVer85 | Byte | +187 |
| invisibleFlag_SexVer86 | Byte | +188 |
| invisibleFlag_SexVer87 | Byte | +189 |
| invisibleFlag_SexVer88 | Byte | +18A |
| invisibleFlag_SexVer89 | Byte | +18B |
| invisibleFlag_SexVer90 | Byte | +18C |
| invisibleFlag_SexVer91 | Byte | +18D |
| invisibleFlag_SexVer92 | Byte | +18E |
| invisibleFlag_SexVer93 | Byte | +18F |
| invisibleFlag_SexVer94 | Byte | +190 |
| invisibleFlag_SexVer95 | Byte | +191 |

## [2] Talisman  (records 4030020..4030022)

| Field | Type | Offset |
|---|---|---|
| disableParam_NT | Binary bit 0 | +0 |
| refId | 4 Bytes | +4 |
| sfxVariationId | 4 Bytes | +8 |
| weight | Float | +C |
| behaviorId | 4 Bytes | +10 |
| basicPrice | 4 Bytes | +14 |
| sellValue | 4 Bytes | +18 |
| sortId | 4 Bytes | +1C |
| qwcId | 4 Bytes | +20 |
| equipModelId | 2 Bytes | +24 |
| iconId | 2 Bytes | +26 |
| shopLv | 2 Bytes | +28 |
| trophySGradeId | 2 Bytes | +2A |
| trophySeqId | 2 Bytes | +2C |
| equipModelCategory | Byte | +2E |
| equipModelGender | Byte | +2F |
| accessoryCategory | Byte | +30 |
| refCategory | Byte | +31 |
| spEffectCategory | Byte | +32 |
| sortGroupId | Byte | +33 |
| vagrantItemLotId | 4 Bytes | +34 |
| vagrantBonusEneDropItemLotId | 4 Bytes | +38 |
| vagrantItemEneDropItemLotId | 4 Bytes | +3C |
| isDeposit | Binary bit 0 | +40 |
| isEquipOutBrake | Binary bit 1 | +40 |
| disableMultiDropShare | Binary bit 2 | +40 |
| isDiscard | Binary bit 3 | +40 |
| isDrop | Binary bit 4 | +40 |
| showLogCondType | Binary bit 5 | +40 |
| showDialogCondType | Binary bit 6 | +40 |
| showDialogCondType | Binary bit 7 | +40 |
| rarity | Byte | +41 |
| saleValue | 4 Bytes | +44 |
| accessoryGroup | 2 Bytes | +48 |
| compTrophySedId | Byte | +4B |
| residentSpEffectId1 | 4 Bytes | +4C |
| residentSpEffectId2 | 4 Bytes | +50 |
| residentSpEffectId3 | 4 Bytes | +54 |
| residentSpEffectId4 | 4 Bytes | +58 |

## [3] Goods  (records 4030030..4030032)

| Field | Type | Offset |
|---|---|---|
| disableParam_NT | Binary bit 0 | +0 |
| refId_default | 4 Bytes | +4 |
| sfxVariationId | 4 Bytes | +8 |
| weight | Float | +C |
| basicPrice | 4 Bytes | +10 |
| sellValue | 4 Bytes | +14 |
| behaviorId | 4 Bytes | +18 |
| replaceItemId | 4 Bytes | +1C |
| sortId | 4 Bytes | +20 |
| appearanceReplaceItemId | 4 Bytes | +24 |
| yesNoDialogMessageId | 4 Bytes | +28 |
| useEnableSpEffectType | 2 Bytes | +2C |
| potGroupId | Byte | +2E |
| iconId | 2 Bytes | +30 |
| modelId | 2 Bytes | +32 |
| shopLv | 2 Bytes | +34 |
| compTrophySedId | 2 Bytes | +36 |
| trophySeqId | 2 Bytes | +38 |
| maxNum | 2 Bytes | +3A |
| consumeHeroPoint | Byte | +3C |
| overDexterity | Byte | +3D |
| goodsType | Byte | +3E |
| refCategory | Byte | +3F |
| spEffectCategory | Byte | +40 |
| goodsUseAnim | Byte | +42 |
| opmeMenuType | Byte | +43 |
| useLimitCategory | Byte | +44 |
| replaceCategory | Byte | +45 |
| enable_live | Binary bit 0 | +48 |
| enable_gray | Binary bit 1 | +48 |
| enable_white | Binary bit 2 | +48 |
| enable_black | Binary bit 3 | +48 |
| enable_multi | Binary bit 4 | +48 |
| disable_offline | Binary bit 5 | +48 |
| isEquip | Binary bit 6 | +48 |
| isConsume | Binary bit 7 | +48 |
| isAutoEquip | Binary bit 0 | +49 |
| isEstablishment | Binary bit 1 | +49 |
| isOnlyOne | Binary bit 2 | +49 |
| Is Dropable/Discardable or not  / isDiscard | Binary bit 3 | +49 |
| Is Dropable/Discardable or not  / isDrop | Binary bit 0 | +6F |
| isDeposit | Binary bit 4 | +49 |
| isDisableHand | Binary bit 5 | +49 |
| isRemoveItem_forGameClear | Binary bit 6 | +49 |
| isSuppleItem | Binary bit 7 | +49 |
| isFullSuppleItem | Binary bit 0 | +4A |
| isEnhance | Binary bit 1 | +4A |
| isFixItem | Binary bit 2 | +4A |
| disableMultiDropShare | Binary bit 3 | +4A |
| disableUseAtColiseum | Binary bit 4 | +4A |
| disableUseAtOutOfColiseum | Binary bit 5 | +4A |
| isEnableFastUseItem | Binary bit 6 | +4A |
| isApplySpecialEffect | Binary bit 7 | +4A |
| syncNumVaryId | Byte | +4B |
| refId_1 | 4 Bytes | +4C |
| refVirtualWepId | 4 Bytes | +50 |
| vagrantItemLotId | 4 Bytes | +54 |
| vagrantBonusEneDropItemLotId | 4 Bytes | +58 |
| vagrantItemEneDropItemLotId | 4 Bytes | +5C |
| castSfxId | 4 Bytes | +60 |
| fireSfxId | 4 Bytes | +64 |
| effectSfxId | 4 Bytes | +68 |
| enable_ActiveBigRune | Binary bit 0 | +6C |
| isBonfireWarpItem | Binary bit 1 | +6C |
| enable_Ladder | Binary bit 2 | +6C |
| isUseMultiPlayPreparation | Binary bit 3 | +6C |
| canMultiUse | Binary bit 4 | +6C |
| isShieldEnchant | Binary bit 5 | +6C |
| isWarpProhibited | Binary bit 6 | +6C |
| isUseMultiPenaltyOnly | Binary bit 7 | +6C |
| suppleType | Byte | +6D |
| autoReplenishType | Byte | +6E |
| showLogCondType | Binary bit 1 | +6F |
| isSummonHorse | Binary bit 2 | +6F |
| showDialogCondType | Binary bit 3 | +6F |
| showDialogCondType | Binary bit 4 | +6F |
| isSleepCollectionItem | Binary bit 5 | +6F |
| enableRiding | Binary bit 6 | +6F |
| disableRiding | Binary bit 7 | +6F |
| maxRepositoryNum | 2 Bytes | +6F |
| sortGroupId | Byte | +72 |
| isUseNoAttackRegion | Binary bit 0 | +73 |
| saleValue | 4 Bytes | +74 |
| rarity | Byte | +78 |
| useLimitSummonBuddy | Byte | +79 |
| useLimitSpEffectType | 2 Bytes | +7A |
| aiUseJudgeId | 4 Bytes | +7C |
| consumeMP | 2 Bytes | +80 |
| consumeHP | 2 Bytes | +82 |
| reinforceGoodsId | 4 Bytes | +84 |
| reinforceMaterialId | 4 Bytes | +88 |
| reinforcePrice | 4 Bytes | +8C |
| useLevel_vowType0 | Byte | +90 |
| useLevel_vowType1 | Byte | +91 |
| useLevel_vowType2 | Byte | +92 |
| useLevel_vowType3 | Byte | +93 |
| useLevel_vowType4 | Byte | +94 |
| useLevel_vowType5 | Byte | +95 |
| useLevel_vowType6 | Byte | +96 |
| useLevel_vowType7 | Byte | +97 |
| useLevel_vowType8 | Byte | +98 |
| useLevel_vowType9 | Byte | +99 |
| useLevel_vowType10 | Byte | +9A |
| useLevel_vowType11 | Byte | +9B |
| useLevel_vowType12 | Byte | +9C |
| useLevel_vowType13 | Byte | +9D |
| useLevel_vowType14 | Byte | +9E |
| useLevel_vowType15 | Byte | +9F |
| useLevel | 2 Bytes | +A0 |
| itemGetTutorialFlagId | 4 Bytes | +A4 |

## [4] ReinforceParamWeapon  (records 4030040..4030042)

| Field | Type | Offset |
|---|---|---|
| physicsAtkRate | Float | +0 |
| magicAtkRate | Float | +4 |
| fireAtkRate | Float | +8 |
| thunderAtkRate | Float | +C |
| staminaAtkRate | Float | +10 |
| saWeaponAtkRate | Float | +14 |
| saDurabilityRate | Float | +18 |
| correctStrengthRate | Float | +1C |
| correctAgilityRate | Float | +20 |
| correctMagicRate | Float | +24 |
| correctFaithRate | Float | +28 |
| physicsGuardCutRate | Float | +2C |
| magicGuardCutRate | Float | +30 |
| fireGuardCutRate | Float | +34 |
| thunderGuardCutRate | Float | +38 |
| poisonGuardResistRate | Float | +3C |
| diseaseGuardResistRate | Float | +40 |
| bloodGuardResistRate | Float | +44 |
| curseGuardResistRate | Float | +48 |
| staminaGuardDefRate | Float | +4C |
| spEffectId1 | Byte | +50 |
| spEffectId2 | Byte | +51 |
| spEffectId3 | Byte | +52 |
| residentSpEffectId1 | Byte | +53 |
| residentSpEffectId2 | Byte | +54 |
| residentSpEffectId3 | Byte | +55 |
| materialSetId | Byte | +56 |
| maxReinforceLevel | Byte | +57 |
| darkAtkRate | Float | +58 |
| darkGuardCutRate | Float | +5C |
| correctLuckRate | Float | +60 |
| freezeGuardDefRate | Float | +64 |
| reinforcePriceRate | Float | +68 |
| baseChangePriceRate | Float | +6C |
| enableGemRank | Byte | +70 |
| sleepGuardDefRate | Float | +74 |
| madnessGuardDefRate | Float | +78 |
| baseAtkRate | Float | +7C |

## [5] ReinforceParamProtector  (records 4030050..4030052)

| Field | Type | Offset |
|---|---|---|
| physicsDefRate | Float | +0 |
| magicDefRate | Float | +4 |
| fireDefRate | Float | +8 |
| thunderDefRate | Float | +C |
| slashDefRate | Float | +10 |
| blowDefRate | Float | +14 |
| thrustDefRate | Float | +18 |
| resistPoisonRate | Float | +1C |
| resistDiseaseRate | Float | +20 |
| resistBloodRate | Float | +24 |
| resistCurseRate | Float | +28 |
| residentSpEffectId1 | Byte | +2C |
| residentSpEffectId2 | Byte | +2D |
| residentSpEffectId3 | Byte | +2E |
| materialSetId | Byte | +2F |
| darkDefRate | Float | +30 |
| resistFreezeRate | Float | +34 |
| resistSleepRate | Float | +38 |
| resistMadnessRate | Float | +3C |

## [6] NPC Param  (records 4030060..4030062)

| Field | Type | Offset |
|---|---|---|
| disableParam_NT | Binary bit 0 | +0 |
| behaviorVariationId | 4 Bytes | +4 |
| resistCorrectId_poison | 4 Bytes | +8 |
| nameId | 4 Bytes | +C |
| teamType | Byte | +133 |
| turnVellocity | Float | +10 |
| hitHeight | Float | +14 |
| hitRadius | Float | +18 |
| weight | 4 Bytes | +1C |
| hitYOffset | Float | +20 |
| HP | 4 Bytes | +24 |
| MP | 4 Bytes | +28 |
| getSoul | 4 Bytes | +2C |
| itemLotId_enemy | 4 Bytes | +30 |
| itemLotId_map | 4 Bytes | +34 |
| maxAnkleRollAngle | Float | +38 |
| chrHitGroupAndNavimesh | Byte | +3C |
| faceIconId | Byte | +3D |
| deactivateDist | 2 Bytes | +3E |
| chrActivateConditionParamId | 4 Bytes | +40 |
| footIkErrorHeightLimit | Float | +44 |
| humanityLotId | 4 Bytes | +48 |
| spEffectID0 | 4 Bytes | +4C |
| spEffectID1 | 4 Bytes | +50 |
| spEffectID2 | 4 Bytes | +54 |
| spEffectID3 | 4 Bytes | +58 |
| spEffectID4 | 4 Bytes | +5C |
| spEffectID5 | 4 Bytes | +60 |
| spEffectID6 | 4 Bytes | +64 |
| spEffectID7 | 4 Bytes | +68 |
| GameClearSpEffectID | 4 Bytes | +6C |
| physGuardCutRate | Float | +70 |
| magGuardCutRate | Float | +74 |
| fireGuardCutRate | Float | +78 |
| thunGuardCutRate | Float | +7C |
| animIdOffset | 4 Bytes | +80 |
| lockGazePoint0 | 2 Bytes | +84 |
| lockGazePoint1 | 2 Bytes | +86 |
| lockGazePoint2 | 2 Bytes | +88 |
| lockGazePoint3 | 2 Bytes | +8A |
| lockGazePoint4 | 2 Bytes | +8C |
| lockGazePoint5 | 2 Bytes | +8E |
| networkWarpDist | Float | +90 |
| dbgBehaviorR1 | 4 Bytes | +94 |
| dbgBehaviorL1 | 4 Bytes | +98 |
| dbgBehaviorR2 | 4 Bytes | +9C |
| dbgBehaviorL2 | 4 Bytes | +A0 |
| dbgBehaviorRL | 4 Bytes | +A4 |
| dbgBehaviorRR | 4 Bytes | +A8 |
| dbgBehaviorRD | 4 Bytes | +AC |
| dbgBehaviorRU | 4 Bytes | +B0 |
| dbgBehaviorLL | 4 Bytes | +B4 |
| dbgBehaviorLR | 4 Bytes | +B8 |
| dbgBehaviorLD | 4 Bytes | +BC |
| dbgBehaviorLU | 4 Bytes | +C0 |
| animIdOffset2 | 4 Bytes | +C4 |
| partsDamageRate1 | Float | +C8 |
| partsDamageRate2 | Float | +CC |
| partsDamageRate3 | Float | +D0 |
| partsDamageRate4 | Float | +D4 |
| partsDamageRate5 | Float | +D8 |
| partsDamageRate6 | Float | +DC |
| partsDamageRate7 | Float | +E0 |
| partsDamageRate8 | Float | +E4 |
| weakPartsDamageRate | Float | +E8 |
| superArmorRecoverCorrection | Float | +EC |
| superArmorBrakeKnockbackDist | Float | +F0 |
| stamina | 2 Bytes | +F4 |
| staminaRecoverBaseVel | 2 Bytes | +F6 |
| def_phys | 2 Bytes | +F8 |
| def_slash | 2 Bytes | +FA |
| def_blow | 2 Bytes | +FC |
| def_thrust | 2 Bytes | +FE |
| def_mag | 2 Bytes | +100 |
| def_fire | 2 Bytes | +102 |
| def_thunder | 2 Bytes | +104 |
| defFlickPower | 2 Bytes | +106 |
| resist_poison | 2 Bytes | +108 |
| resist_desease | 2 Bytes | +10A |
| resist_blood | 2 Bytes | +10C |
| resist_curse | 2 Bytes | +10E |
| ghostModelId | 2 Bytes | +110 |
| normalChangeResouceId | 2 Bytes | +112 |
| guardAngle | 2 Bytes | +114 |
| slashGuardCutRate | 2 Bytes | +116 |
| blowGuardCutRate | 2 Bytes | +118 |
| thrustGuardCutRate | 2 Bytes | +11A |
| lockGazePoint6 | 2 Bytes | +11C |
| normalChangeTexChrId | 2 Bytes | +11E |
| dropType | 2 Bytes | +120 |
| knockbackRate | Byte | +122 |
| knockbackParamId | Byte | +123 |
| fallDamageDump | Byte | +124 |
| staminaGuardDef | Byte | +125 |
| resist_sleep | 2 Bytes | +126 |
| resist_madness | 2 Bytes | +128 |
| sleepGuardResist | Byte | +12A |
| madnessGuardResist | Byte | +12B |
| lockGazePoint7 | 2 Bytes | +12C |
| mpRecoverBaseVel | Byte | +12E |
| flickDamageCutRate | Byte | +12F |
| defaultLodParamId | Byte | +130 |
| drawType | Byte | +131 |
| npcType | Byte | +132 |
| moveType | Byte | +134 |
| lockDist | Byte | +135 |
| materialSe_Weak1 | 2 Bytes | +136 |
| materialSfx_Weak1 | 2 Bytes | +138 |
| partsDamageType | Byte | +13A |
| vowType | Byte | +13B |
| guardLevel | Byte | +13C |
| burnSfxType | Byte | +13D |
| poisonGuardResist | Byte | +13E |
| diseaseGuardResist | Byte | +13F |
| bloodGuardResist | Byte | +140 |
| curseGuardResist | Byte | +141 |
| parryAttack | Byte | +142 |
| parryDefence | Byte | +143 |
| sfxSize | Byte | +144 |
| pushOutCamRegionRadius | Byte | +145 |
| hitStopType | Byte | +146 |
| ladderEndChkOffsetTop | Byte | +147 |
| ladderEndChkOffsetLow | Byte | +148 |
| useRagdollCamHit | Binary bit 0 | +149 |
| disableClothRigidHit | Binary bit 1 | +149 |
| useUndulationAddAnimFB | Binary bit 2 | +149 |
| isWeakA | Binary bit 3 | +149 |
| isGhost | Binary bit 4 | +149 |
| isNoDamageMotion | Binary bit 5 | +149 |
| isUnduration | Binary bit 6 | +149 |
| isChangeWanderGhost | Binary bit 7 | +149 |
| modelDispMask0 | Binary bit 0 | +14A |
| modelDispMask1 | Binary bit 1 | +14A |
| modelDispMask2 | Binary bit 2 | +14A |
| modelDispMask3 | Binary bit 3 | +14A |
| modelDispMask4 | Binary bit 4 | +14A |
| modelDispMask5 | Binary bit 5 | +14A |
| modelDispMask6 | Binary bit 6 | +14A |
| modelDispMask7 | Binary bit 7 | +14A |
| modelDispMask8 | Binary bit 0 | +14B |
| modelDispMask9 | Binary bit 1 | +14B |
| modelDispMask10 | Binary bit 2 | +14B |
| modelDispMask11 | Binary bit 3 | +14B |
| modelDispMask12 | Binary bit 4 | +14B |
| modelDispMask13 | Binary bit 5 | +14B |
| modelDispMask14 | Binary bit 6 | +14B |
| modelDispMask15 | Binary bit 7 | +14B |
| isEnableNeckTurn | Binary bit 0 | +14C |
| disableRespawn | Binary bit 1 | +14C |
| isMoveAnimWait | Binary bit 2 | +14C |
| isCrowd | Binary bit 3 | +14C |
| isWeakB | Binary bit 4 | +14C |
| isWeakC | Binary bit 5 | +14C |
| isWeakD | Binary bit 6 | +14C |
| doesAlwaysUseSpecialTurn | Binary bit 7 | +14C |
| isRideAtkTarget | Binary bit 0 | +14D |
| isEnableStepDispInterpolate | Binary bit 1 | +14D |
| isStealthTarget | Binary bit 2 | +14D |
| disableInitializeDead | Binary bit 3 | +14D |
| isHitRumble | Binary bit 4 | +14D |
| isSmoothTurn | Binary bit 5 | +14D |
| isWeakE | Binary bit 6 | +14D |
| isWeakF | Binary bit 7 | +14D |
| modelDispMask16 | Binary bit 0 | +14E |
| modelDispMask17 | Binary bit 1 | +14E |
| modelDispMask18 | Binary bit 2 | +14E |
| modelDispMask19 | Binary bit 3 | +14E |
| modelDispMask20 | Binary bit 4 | +14E |
| modelDispMask21 | Binary bit 5 | +14E |
| modelDispMask22 | Binary bit 6 | +14E |
| modelDispMask23 | Binary bit 7 | +14E |
| modelDispMask24 | Binary bit 0 | +14F |
| modelDispMask25 | Binary bit 1 | +14F |
| modelDispMask26 | Binary bit 2 | +14F |
| modelDispMask27 | Binary bit 3 | +14F |
| modelDispMask28 | Binary bit 4 | +14F |
| modelDispMask29 | Binary bit 5 | +14F |
| modelDispMask30 | Binary bit 6 | +14F |
| modelDispMask31 | Binary bit 7 | +14F |
| itemSearchRadius | Float | +150 |
| chrHitHeight | Float | +154 |
| chrHitRadius | Float | +158 |
| specialTurnType | Byte | +15C |
| isSoulGetByBoss | Binary bit 0 | +15D |
| isBulletOwner_byObject | Binary bit 1 | +15D |
| isUseLowHitFootIk | Binary bit 2 | +15D |
| isCalculatePvPDamage | Binary bit 3 | +15D |
| isHostSyncChr | Binary bit 4 | +15D |
| isSkipWeakDamageAnim | Binary bit 5 | +15D |
| isKeepHitOnRide | Binary bit 6 | +15D |
| isSpCollide | Binary bit 7 | +15D |
| def_dark | 2 Bytes | +15E |
| threatLv | 4 Bytes | +160 |
| specialTurnDistanceThreshold | Float | +164 |
| autoFootEffectSfxId | 4 Bytes | +168 |
| materialSe1 | 2 Bytes | +16C |
| materialSfx1 | 2 Bytes | +16E |
| materialSe_Weak2 | 2 Bytes | +170 |
| materialSfx_Weak2 | 2 Bytes | +172 |
| materialSe2 | 2 Bytes | +174 |
| materialSfx2 | 2 Bytes | +176 |
| spEffectID8 | 4 Bytes | +178 |
| spEffectID9 | 4 Bytes | +17C |
| spEffectID10 | 4 Bytes | +180 |
| spEffectID11 | 4 Bytes | +184 |
| spEffectID12 | 4 Bytes | +188 |
| spEffectID13 | 4 Bytes | +18C |
| spEffectID14 | 4 Bytes | +190 |
| spEffectID15 | 4 Bytes | +194 |
| autoFootEffectDecalBaseId1 | 4 Bytes | +198 |
| toughness | 4 Bytes | +19C |
| toughnessRecoverCorrection | Float | +1A0 |
| neutralDamageCutRate | Float | +1A4 |
| slashDamageCutRate | Float | +1A8 |
| blowDamageCutRate | Float | +1AC |
| thrustDamageCutRate | Float | +1B0 |
| magicDamageCutRate | Float | +1B4 |
| fireDamageCutRate | Float | +1B8 |
| thunderDamageCutRate | Float | +1BC |
| darkDamageCutRate | Float | +1C0 |
| darkGuardCutRate | Float | +1C4 |
| clothUpdateOffset | Byte | +1C8 |
| npcPlayerWeightType | Byte | +1C9 |
| normalChangeModelId | 2 Bytes | +1CA |
| normalChangeAnimChrId | 2 Bytes | +1CC |
| paintRenderTargetSize | 2 Bytes | +1CE |
| resistCorrectId_disease | 4 Bytes | +1D0 |
| phantomShaderId | 4 Bytes | +1D4 |
| multiPlayCorrectionParamId | 4 Bytes | +1D8 |
| maxAnklePitchAngle | Float | +1DC |
| resist_freeze | 2 Bytes | +1E0 |
| freezeGuardResist | Byte | +1E2 |
| lockCameraParamId | 4 Bytes | +1E4 |
| spEffectID16 | 4 Bytes | +1E8 |
| spEffectID17 | 4 Bytes | +1EC |
| spEffectID18 | 4 Bytes | +1F0 |
| spEffectID19 | 4 Bytes | +1F4 |
| spEffectID20 | 4 Bytes | +1F8 |
| spEffectID21 | 4 Bytes | +1FC |
| spEffectID22 | 4 Bytes | +200 |
| spEffectID23 | 4 Bytes | +204 |
| spEffectID24 | 4 Bytes | +208 |
| spEffectID25 | 4 Bytes | +20C |
| spEffectID26 | 4 Bytes | +210 |
| spEffectID27 | 4 Bytes | +214 |
| spEffectID28 | 4 Bytes | +218 |
| spEffectID29 | 4 Bytes | +21C |
| spEffectID30 | 4 Bytes | +220 |
| spEffectID31 | 4 Bytes | +224 |
| disableLockOnAng | Float | +228 |
| clothOffLodLevel | Byte | +22C |
| isUseFootIKNormalByUnduration | Binary bit 0 | +22D |
| attachHitInitializeDead | Binary bit 1 | +22D |
| excludeGroupRewardCheck | Binary bit 2 | +22D |
| enableAILockDmyPoly_212 | Binary bit 3 | +22D |
| enableAILockDmyPoly_213 | Binary bit 4 | +22D |
| enableAILockDmyPoly_214 | Binary bit 5 | +22D |
| disableActivateOpen_xb1 | Binary bit 6 | +22D |
| disableActivateLegacy_xb1 | Binary bit 7 | +22D |
| estusFlaskRecoveryParamId | 2 Bytes | +22D |
| roleNameId | 4 Bytes | +230 |
| estusFlaskLotPoint | 2 Bytes | +234 |
| hpEstusFlaskLotPoint | 2 Bytes | +236 |
| mpEstusFlaskLotPoint | 2 Bytes | +238 |
| estusFlaskRecovery_failedLotPointAdd | 2 Bytes | +23A |
| hpEstusFlaskRecovery_failedLotPointAdd | 2 Bytes | +23C |
| mpEstusFlaskRecovery_failedLotPointAdd | 2 Bytes | +23E |
| WanderGhostPhantomId | 4 Bytes | +240 |
| hearingHeadSize | Float | +244 |
| SoundBankId | 2 Bytes | +248 |
| forwardUndulationLimit | Byte | +24A |
| sideUndulationLimit | Byte | +24B |
| deactiveMoveSpeed | Float | +24C |
| deactiveMoveDist | Float | +250 |
| enableSoundObjDist | Float | +254 |
| undulationCorrectGain | Float | +258 |
| autoFootEffectDecalBaseId2 | 2 Bytes | +25C |
| autoFootEffectDecalBaseId3 | 2 Bytes | +25E |
| RetargetReferenceChrId | 2 Bytes | +260 |
| SfxResBankId | 2 Bytes | +262 |
| updateActivatePriolity | Float | +264 |
| chrNavimeshFlag_Alive | Byte | +268 |
| chrNavimeshFlag_Dead | Byte | +269 |
| wheelRotType | Byte | +26B |
| wheelRotRadius | Float | +26C |
| retargetMoveRate | Float | +270 |
| ladderWarpOffset | Float | +274 |
| loadAssetId | 4 Bytes | +278 |
| overlapCameraDmypolyId | 4 Bytes | +27C |
| residentMaterialExParamId00 | 4 Bytes | +280 |
| residentMaterialExParamId01 | 4 Bytes | +284 |
| residentMaterialExParamId02 | 4 Bytes | +288 |
| residentMaterialExParamId03 | 4 Bytes | +28C |
| residentMaterialExParamId04 | 4 Bytes | +290 |
| sleepCollectorItemLotId_enemy | 4 Bytes | +294 |
| sleepCollectorItemLotId_map | 4 Bytes | +298 |
| footIkErrorOnGain | Float | +29C |
| footIkErrorOffGain | Float | +2A0 |
| SoundAddBankId | 2 Bytes | +2A4 |
| materialVariationValue | Byte | +2A6 |
| materialVariationValue_Weak | Byte | +2A7 |
| superArmorDurability | Float | +2A8 |
| saRecoveryRate | Float | +2AC |
| saGuardCutRate | Float | +2B0 |
| resistCorrectId_blood | 4 Bytes | +2B4 |
| resistCorrectId_curse | 4 Bytes | +2B8 |
| resistCorrectId_freeze | 4 Bytes | +2BC |
| resistCorrectId_sleep | 4 Bytes | +2C0 |
| resistCorrectId_madness | 4 Bytes | +2C4 |
| chrDeadTutorialFlagId | 4 Bytes | +2C8 |
| stepDispInterpolateTime | Float | +2CC |
| stepDispInterpolateTriggerValue | Float | +2D0 |
| lockScoreOffset | Float | +2D4 |

## [7] AtkParam_Npc  (records 4030070..4030072)

| Field | Type | Offset |
|---|---|---|
| hit0_Radius | Float | +0 |
| hit1_Radius | Float | +4 |
| hit2_Radius | Float | +8 |
| hit3_Radius | Float | +C |
| knockbackDist | Float | +10 |
| hitStopTime | Float | +14 |
| spEffectId0 | 4 Bytes | +18 |
| spEffectId1 | 4 Bytes | +1C |
| spEffectId2 | 4 Bytes | +20 |
| spEffectId3 | 4 Bytes | +24 |
| spEffectId4 | 4 Bytes | +28 |
| hit0_DmyPoly1 | 2 Bytes | +2C |
| hit1_DmyPoly1 | 2 Bytes | +2E |
| hit2_DmyPoly1 | 2 Bytes | +30 |
| hit3_DmyPoly1 | 2 Bytes | +32 |
| hit0_DmyPoly2 | 2 Bytes | +34 |
| hit1_DmyPoly2 | 2 Bytes | +36 |
| hit2_DmyPoly2 | 2 Bytes | +38 |
| hit3_DmyPoly2 | 2 Bytes | +3A |
| blowingCorrection | 2 Bytes | +3C |
| atkPhysCorrection | 2 Bytes | +3E |
| atkMagCorrection | 2 Bytes | +40 |
| atkFireCorrection | 2 Bytes | +42 |
| atkThunCorrection | 2 Bytes | +44 |
| atkStamCorrection | 2 Bytes | +46 |
| guardAtkRateCorrection | 2 Bytes | +48 |
| guardBreakCorrection | 2 Bytes | +4A |
| atkThrowEscapeCorrection | 2 Bytes | +4C |
| subCategory1 | Byte | +4E |
| subCategory2 | Byte | +4F |
| atkPhys | 2 Bytes | +50 |
| atkMag | 2 Bytes | +52 |
| atkFire | 2 Bytes | +54 |
| atkThun | 2 Bytes | +56 |
| atkStam | 2 Bytes | +58 |
| guardAtkRate | 2 Bytes | +5A |
| guardBreakRate | 2 Bytes | +5C |
| isEnableCalcDamageForBushesObj | Byte | +5F |
| atkThrowEscape | 2 Bytes | +60 |
| atkObj | 2 Bytes | +62 |
| guardStaminaCutRate | 2 Bytes | +64 |
| guardRate | 2 Bytes | +66 |
| throwTypeId | 2 Bytes | +68 |
| hit0_hitType | Byte | +6A |
| hit1_hitType | Byte | +6B |
| hit2_hitType | Byte | +6C |
| hit3_hitType | Byte | +6D |
| hti0_Priority | Byte | +6E |
| hti1_Priority | Byte | +6F |
| hti2_Priority | Byte | +70 |
| hti3_Priority | Byte | +71 |
| dmgLevel | Byte | +72 |
| mapHitType | Byte | +73 |
| guardCutCancelRate | Byte | +74 |
| atkAttribute | Byte | +75 |
| spAttribute | Byte | +76 |
| atkType | Byte | +77 |
| atkMaterial | Byte | +78 |
| guardRangeType | Byte | +79 |
| defSeMaterial1 | 2 Bytes | +7A |
| hitSourceType | Byte | +7C |
| throwFlag | Byte | +7D |
| disableGuard | Binary bit 0 | +7E |
| disableStaminaAttack | Binary bit 1 | +7E |
| disableHitSpEffect | Binary bit 2 | +7E |
| IgnoreNotifyMissSwingForAI | Binary bit 3 | +7E |
| repeatHitSfx | Binary bit 4 | +7E |
| isArrowAtk | Binary bit 5 | +7E |
| isGhostAtk | Binary bit 6 | +7E |
| isDisableNoDamage | Binary bit 7 | +7E |
| atkPow_forSfx | Byte | +7F |
| atkDir_forSfx | Byte | +80 |
| opposeTarget | Binary bit 0 | +81 |
| friendlyTarget | Binary bit 1 | +81 |
| selfTarget | Binary bit 2 | +81 |
| isCheckDoorPenetration | Binary bit 3 | +81 |
| isVsRideAtk | Binary bit 4 | +81 |
| isAddBaseAtk | Binary bit 5 | +81 |
| excludeThreatLvNotify | Binary bit 6 | +81 |
| atkBehaviorId | Byte | +82 |
| atkPow_forSe | Byte | +83 |
| atkSuperArmor | Float | +84 |
| decalId1 | 4 Bytes | +88 |
| decalId2 | 4 Bytes | +8C |
| AppearAiSoundId | 4 Bytes | +90 |
| HitAiSoundId | 4 Bytes | +94 |
| HitRumbleId | 4 Bytes | +98 |
| HitRumbleIdByNormal | 4 Bytes | +9C |
| HitRumbleIdByMiddle | 4 Bytes | +A0 |
| HitRumbleIdByRoot | 4 Bytes | +A4 |
| traceSfxId0 | 4 Bytes | +A8 |
| traceDmyIdHead0 | 4 Bytes | +AC |
| traceDmyIdTail0 | 4 Bytes | +B0 |
| traceSfxId1 | 4 Bytes | +B4 |
| traceDmyIdHead1 | 4 Bytes | +B8 |
| traceDmyIdTail1 | 4 Bytes | +BC |
| traceSfxId2 | 4 Bytes | +C0 |
| traceDmyIdHead2 | 4 Bytes | +C4 |
| traceDmyIdTail2 | 4 Bytes | +C8 |
| traceSfxId3 | 4 Bytes | +CC |
| traceDmyIdHead3 | 4 Bytes | +D0 |
| traceDmyIdTail3 | 4 Bytes | +D4 |
| traceSfxId4 | 4 Bytes | +D8 |
| traceDmyIdHead4 | 4 Bytes | +DC |
| traceDmyIdTail4 | 4 Bytes | +E0 |
| traceSfxId5 | 4 Bytes | +E4 |
| traceDmyIdHead5 | 4 Bytes | +E8 |
| traceDmyIdTail5 | 4 Bytes | +EC |
| traceSfxId6 | 4 Bytes | +F0 |
| traceDmyIdHead6 | 4 Bytes | +F4 |
| traceDmyIdTail6 | 4 Bytes | +F8 |
| traceSfxId7 | 4 Bytes | +FC |
| traceDmyIdHead7 | 4 Bytes | +100 |
| traceDmyIdTail7 | 4 Bytes | +104 |
| hit4_Radius | Float | +108 |
| hit5_Radius | Float | +10C |
| hit6_Radius | Float | +110 |
| hit7_Radius | Float | +114 |
| hit8_Radius | Float | +118 |
| hit9_Radius | Float | +11C |
| hit10_Radius | Float | +120 |
| hit11_Radius | Float | +124 |
| hit12_Radius | Float | +128 |
| hit13_Radius | Float | +12C |
| hit14_Radius | Float | +130 |
| hit15_Radius | Float | +134 |
| hit4_DmyPoly1 | 2 Bytes | +138 |
| hit5_DmyPoly1 | 2 Bytes | +13A |
| hit6_DmyPoly1 | 2 Bytes | +13C |
| hit7_DmyPoly1 | 2 Bytes | +13E |
| hit8_DmyPoly1 | 2 Bytes | +140 |
| hit9_DmyPoly1 | 2 Bytes | +142 |
| hit10_DmyPoly1 | 2 Bytes | +144 |
| hit11_DmyPoly1 | 2 Bytes | +146 |
| hit12_DmyPoly1 | 2 Bytes | +148 |
| hit13_DmyPoly1 | 2 Bytes | +14A |
| hit14_DmyPoly1 | 2 Bytes | +14C |
| hit15_DmyPoly1 | 2 Bytes | +14E |
| hit4_DmyPoly2 | 2 Bytes | +150 |
| hit5_DmyPoly2 | 2 Bytes | +152 |
| hit6_DmyPoly2 | 2 Bytes | +154 |
| hit7_DmyPoly2 | 2 Bytes | +156 |
| hit8_DmyPoly2 | 2 Bytes | +158 |
| hit9_DmyPoly2 | 2 Bytes | +15A |
| hit10_DmyPoly2 | 2 Bytes | +15C |
| hit11_DmyPoly2 | 2 Bytes | +15E |
| hit12_DmyPoly2 | 2 Bytes | +160 |
| hit13_DmyPoly2 | 2 Bytes | +162 |
| hit14_DmyPoly2 | 2 Bytes | +164 |
| hit15_DmyPoly2 | 2 Bytes | +166 |
| hit4_hitType | Byte | +168 |
| hit5_hitType | Byte | +169 |
| hit6_hitType | Byte | +16A |
| hit7_hitType | Byte | +16B |
| hit8_hitType | Byte | +16C |
| hit9_hitType | Byte | +16D |
| hit10_hitType | Byte | +16E |
| hit11_hitType | Byte | +16F |
| hit12_hitType | Byte | +170 |
| hit13_hitType | Byte | +171 |
| hit14_hitType | Byte | +172 |
| hit15_hitType | Byte | +173 |
| hti4_Priority | Byte | +174 |
| hti5_Priority | Byte | +175 |
| hti6_Priority | Byte | +176 |
| hti7_Priority | Byte | +177 |
| hti8_Priority | Byte | +178 |
| hti9_Priority | Byte | +179 |
| hti10_Priority | Byte | +17A |
| hti11_Priority | Byte | +17B |
| hti12_Priority | Byte | +17C |
| hti13_Priority | Byte | +17D |
| hti14_Priority | Byte | +17E |
| hti15_Priority | Byte | +17F |
| defSfxMaterial1 | 2 Bytes | +180 |
| defSeMaterial2 | 2 Bytes | +182 |
| defSfxMaterial2 | 2 Bytes | +184 |
| atkDarkCorrection | 2 Bytes | +186 |
| atkDark | 2 Bytes | +188 |
| isDisableParry | Binary bit 1 | +18A |
| isDisableBothHandsAtkBonus | Binary bit 2 | +18A |
| isInvalidatedByNoDamageInAir | Binary bit 3 | +18A |
| dmgLevel_vsPlayer | Byte | +18B |
| statusAilmentAtkPowerCorrectRate | 2 Bytes | +18C |
| spEffectAtkPowerCorrectRate_byPoint | 2 Bytes | +18E |
| spEffectAtkPowerCorrectRate_byRate | 2 Bytes | +190 |
| spEffectAtkPowerCorrectRate_byDmg | 2 Bytes | +192 |
| atkBehaviorId_2 | Byte | +194 |
| throwDamageAttribute | Byte | +195 |
| statusAilmentAtkPowerCorrectRate_byPoint | 2 Bytes | +196 |
| overwriteAttackElementCorrectId | 4 Bytes | +198 |
| decalBaseId1 | 2 Bytes | +19C |
| decalBaseId2 | 2 Bytes | +19E |
| wepRegainHpScale | 2 Bytes | +1A0 |
| atkRegainHp | 2 Bytes | +1A2 |
| regainableTimeScale | Float | +1A4 |
| regainableHpRateScale | Float | +1A8 |
| regainableSlotId | Byte | +1AC |
| spAttributeVariationValue | Byte | +1AD |
| parryForwardOffset | 2 Bytes | +1AE |
| atkSuperArmorCorrection | Float | +1B0 |
| defSfxMaterialVariationValue | Byte | +1B4 |

## [8] Attack   (records 4030080..4030082)

| Field | Type | Offset |
|---|---|---|
| hit0_Radius | Float | +0 |
| hit1_Radius | Float | +4 |
| hit2_Radius | Float | +8 |
| hit3_Radius | Float | +C |
| knockbackDist | Float | +10 |
| hitStopTime | Float | +14 |
| spEffectId0 | 4 Bytes | +18 |
| spEffectId1 | 4 Bytes | +1C |
| spEffectId2 | 4 Bytes | +20 |
| spEffectId3 | 4 Bytes | +24 |
| spEffectId4 | 4 Bytes | +28 |
| hit0_DmyPoly1 | 2 Bytes | +2C |
| hit1_DmyPoly1 | 2 Bytes | +2E |
| hit2_DmyPoly1 | 2 Bytes | +30 |
| hit3_DmyPoly1 | 2 Bytes | +32 |
| hit0_DmyPoly2 | 2 Bytes | +34 |
| hit1_DmyPoly2 | 2 Bytes | +36 |
| hit2_DmyPoly2 | 2 Bytes | +38 |
| hit3_DmyPoly2 | 2 Bytes | +3A |
| blowingCorrection | 2 Bytes | +3C |
| atkPhysCorrection | 2 Bytes | +3E |
| atkMagCorrection | 2 Bytes | +40 |
| atkFireCorrection | 2 Bytes | +42 |
| atkThunCorrection | 2 Bytes | +44 |
| atkStamCorrection | 2 Bytes | +46 |
| guardAtkRateCorrection | 2 Bytes | +48 |
| guardBreakCorrection | 2 Bytes | +4A |
| atkThrowEscapeCorrection | 2 Bytes | +4C |
| subCategory1 | Byte | +4E |
| subCategory2 | Byte | +4F |
| Attacks Damage / atkPhys | 2 Bytes | +50 |
| Attacks Damage / atkMag | 2 Bytes | +52 |
| Attacks Damage / atkFire | 2 Bytes | +54 |
| Attacks Damage / atkThun | 2 Bytes | +56 |
| Attacks Damage / atkStam | 2 Bytes | +58 |
| guardAtkRate | 2 Bytes | +5A |
| guardBreakRate | 2 Bytes | +5C |
| isEnableCalcDamageForBushesObj | Byte | +5F |
| atkThrowEscape | 2 Bytes | +60 |
| atkObj | 2 Bytes | +62 |
| guardStaminaCutRate | 2 Bytes | +64 |
| guardRate | 2 Bytes | +66 |
| throwTypeId | 2 Bytes | +68 |
| hit0_hitType | Byte | +6A |
| hit1_hitType | Byte | +6B |
| hit2_hitType | Byte | +6C |
| hit3_hitType | Byte | +6D |
| hti0_Priority | Byte | +6E |
| hti1_Priority | Byte | +6F |
| hti2_Priority | Byte | +70 |
| hti3_Priority | Byte | +71 |
| dmgLevel | Byte | +72 |
| mapHitType | Byte | +73 |
| guardCutCancelRate | Byte | +74 |
| atkAttribute | Byte | +75 |
| spAttribute | Byte | +76 |
| atkType | Byte | +77 |
| atkMaterial | Byte | +78 |
| guardRangeType | Byte | +79 |
| defSeMaterial1 | 2 Bytes | +7A |
| hitSourceType | Byte | +7C |
| throwFlag | Byte | +7D |
| disableGuard | Binary bit 0 | +7E |
| disableStaminaAttack | Binary bit 1 | +7E |
| disableHitSpEffect | Binary bit 2 | +7E |
| IgnoreNotifyMissSwingForAI | Binary bit 3 | +7E |
| repeatHitSfx | Binary bit 4 | +7E |
| isArrowAtk | Binary bit 5 | +7E |
| isGhostAtk | Binary bit 6 | +7E |
| isDisableNoDamage | Binary bit 7 | +7E |
| atkPow_forSfx | Byte | +7F |
| atkDir_forSfx | Byte | +80 |
| opposeTarget | Binary bit 0 | +81 |
| friendlyTarget | Binary bit 1 | +81 |
| selfTarget | Binary bit 2 | +81 |
| isCheckDoorPenetration | Binary bit 3 | +81 |
| isVsRideAtk | Binary bit 4 | +81 |
| isAddBaseAtk | Binary bit 5 | +81 |
| excludeThreatLvNotify | Binary bit 6 | +81 |
| atkBehaviorId | Byte | +82 |
| atkPow_forSe | Byte | +83 |
| atkSuperArmor | Float | +84 |
| decalId1 | 4 Bytes | +88 |
| decalId2 | 4 Bytes | +8C |
| AppearAiSoundId | 4 Bytes | +90 |
| HitAiSoundId | 4 Bytes | +94 |
| HitRumbleId | 4 Bytes | +98 |
| HitRumbleIdByNormal | 4 Bytes | +9C |
| HitRumbleIdByMiddle | 4 Bytes | +A0 |
| HitRumbleIdByRoot | 4 Bytes | +A4 |
| traceSfxId0 | 4 Bytes | +A8 |
| traceDmyIdHead0 | 4 Bytes | +AC |
| traceDmyIdTail0 | 4 Bytes | +B0 |
| traceSfxId1 | 4 Bytes | +B4 |
| traceDmyIdHead1 | 4 Bytes | +B8 |
| traceDmyIdTail1 | 4 Bytes | +BC |
| traceSfxId2 | 4 Bytes | +C0 |
| traceDmyIdHead2 | 4 Bytes | +C4 |
| traceDmyIdTail2 | 4 Bytes | +C8 |
| traceSfxId3 | 4 Bytes | +CC |
| traceDmyIdHead3 | 4 Bytes | +D0 |
| traceDmyIdTail3 | 4 Bytes | +D4 |
| traceSfxId4 | 4 Bytes | +D8 |
| traceDmyIdHead4 | 4 Bytes | +DC |
| traceDmyIdTail4 | 4 Bytes | +E0 |
| traceSfxId5 | 4 Bytes | +E4 |
| traceDmyIdHead5 | 4 Bytes | +E8 |
| traceDmyIdTail5 | 4 Bytes | +EC |
| traceSfxId6 | 4 Bytes | +F0 |
| traceDmyIdHead6 | 4 Bytes | +F4 |
| traceDmyIdTail6 | 4 Bytes | +F8 |
| traceSfxId7 | 4 Bytes | +FC |
| traceDmyIdHead7 | 4 Bytes | +100 |
| traceDmyIdTail7 | 4 Bytes | +104 |
| hit4_Radius | Float | +108 |
| hit5_Radius | Float | +10C |
| hit6_Radius | Float | +110 |
| hit7_Radius | Float | +114 |
| hit8_Radius | Float | +118 |
| hit9_Radius | Float | +11C |
| hit10_Radius | Float | +120 |
| hit11_Radius | Float | +124 |
| hit12_Radius | Float | +128 |
| hit13_Radius | Float | +12C |
| hit14_Radius | Float | +130 |
| hit15_Radius | Float | +134 |
| hit4_DmyPoly1 | 2 Bytes | +138 |
| hit5_DmyPoly1 | 2 Bytes | +13A |
| hit6_DmyPoly1 | 2 Bytes | +13C |
| hit7_DmyPoly1 | 2 Bytes | +13E |
| hit8_DmyPoly1 | 2 Bytes | +140 |
| hit9_DmyPoly1 | 2 Bytes | +142 |
| hit10_DmyPoly1 | 2 Bytes | +144 |
| hit11_DmyPoly1 | 2 Bytes | +146 |
| hit12_DmyPoly1 | 2 Bytes | +148 |
| hit13_DmyPoly1 | 2 Bytes | +14A |
| hit14_DmyPoly1 | 2 Bytes | +14C |
| hit15_DmyPoly1 | 2 Bytes | +14E |
| hit4_DmyPoly2 | 2 Bytes | +150 |
| hit5_DmyPoly2 | 2 Bytes | +152 |
| hit6_DmyPoly2 | 2 Bytes | +154 |
| hit7_DmyPoly2 | 2 Bytes | +156 |
| hit8_DmyPoly2 | 2 Bytes | +158 |
| hit9_DmyPoly2 | 2 Bytes | +15A |
| hit10_DmyPoly2 | 2 Bytes | +15C |
| hit11_DmyPoly2 | 2 Bytes | +15E |
| hit12_DmyPoly2 | 2 Bytes | +160 |
| hit13_DmyPoly2 | 2 Bytes | +162 |
| hit14_DmyPoly2 | 2 Bytes | +164 |
| hit15_DmyPoly2 | 2 Bytes | +166 |
| hit4_hitType | Byte | +168 |
| hit5_hitType | Byte | +169 |
| hit6_hitType | Byte | +16A |
| hit7_hitType | Byte | +16B |
| hit8_hitType | Byte | +16C |
| hit9_hitType | Byte | +16D |
| hit10_hitType | Byte | +16E |
| hit11_hitType | Byte | +16F |
| hit12_hitType | Byte | +170 |
| hit13_hitType | Byte | +171 |
| hit14_hitType | Byte | +172 |
| hit15_hitType | Byte | +173 |
| hti4_Priority | Byte | +174 |
| hti5_Priority | Byte | +175 |
| hti6_Priority | Byte | +176 |
| hti7_Priority | Byte | +177 |
| hti8_Priority | Byte | +178 |
| hti9_Priority | Byte | +179 |
| hti10_Priority | Byte | +17A |
| hti11_Priority | Byte | +17B |
| hti12_Priority | Byte | +17C |
| hti13_Priority | Byte | +17D |
| hti14_Priority | Byte | +17E |
| hti15_Priority | Byte | +17F |
| defSfxMaterial1 | 2 Bytes | +180 |
| defSeMaterial2 | 2 Bytes | +182 |
| defSfxMaterial2 | 2 Bytes | +184 |
| atkDarkCorrection | 2 Bytes | +186 |
| atkDark | 2 Bytes | +188 |
| isDisableParry | Binary bit 1 | +18A |
| isDisableBothHandsAtkBonus | Binary bit 2 | +18A |
| isInvalidatedByNoDamageInAir | Binary bit 3 | +18A |
| dmgLevel_vsPlayer | Byte | +18B |
| statusAilmentAtkPowerCorrectRate | 2 Bytes | +18C |
| spEffectAtkPowerCorrectRate_byPoint | 2 Bytes | +18E |
| spEffectAtkPowerCorrectRate_byRate | 2 Bytes | +190 |
| spEffectAtkPowerCorrectRate_byDmg | 2 Bytes | +192 |
| atkBehaviorId_2 | Byte | +194 |
| throwDamageAttribute | Byte | +195 |
| statusAilmentAtkPowerCorrectRate_byPoint | 2 Bytes | +196 |
| overwriteAttackElementCorrectId | 4 Bytes | +198 |
| decalBaseId1 | 2 Bytes | +19C |
| decalBaseId2 | 2 Bytes | +19E |
| wepRegainHpScale | 2 Bytes | +1A0 |
| atkRegainHp | 2 Bytes | +1A2 |
| regainableTimeScale | Float | +1A4 |
| regainableHpRateScale | Float | +1A8 |
| regainableSlotId | Byte | +1AC |
| spAttributeVariationValue | Byte | +1AD |
| parryForwardOffset | 2 Bytes | +1AE |
| atkSuperArmorCorrection | Float | +1B0 |
| defSfxMaterialVariationValue | Byte | +1B4 |

## [9] NpcThinkParam  (records 4030090..4030092)

| Field | Type | Offset |
|---|---|---|
| disableParam_NT | Binary bit 0 | +0 |
| logicId | 4 Bytes | +4 |
| battleGoalID | 4 Bytes | +8 |
| searchEye_dist | 2 Bytes | +C |
| searchEye_angY | Byte | +E |
| isNoAvoidHugeEnemy | Binary bit 0 | +F |
| enableWeaponOnOff | Binary bit 1 | +F |
| targetAILockDmyPoly | Binary bit 2 | +F |
| spEffectId_RangedAttack | 4 Bytes | +10 |
| searchTargetLv1ForgetTime | Float | +14 |
| searchTargetLv2ForgetTime | Float | +18 |
| BackHomeLife_OnHitEneWal | Float | +1C |
| SightTargetForgetTime | Float | +20 |
| idAttackCannotMove | 4 Bytes | +24 |
| ear_dist | Float | +28 |
| callHelp_ActionAnimId | 4 Bytes | +2C |
| callHelp_CallActionId | 4 Bytes | +30 |
| eye_dist | 2 Bytes | +34 |
| isGuard_Act | Byte | +36 |
| ear_soundcut_dist | 2 Bytes | +38 |
| nose_dist | 2 Bytes | +3A |
| maxBackhomeDist | 2 Bytes | +3C |
| backhomeDist | 2 Bytes | +3E |
| backhomeBattleDist | 2 Bytes | +40 |
| nonBattleActLife | 2 Bytes | +42 |
| BackHome_LookTargetTime | 2 Bytes | +44 |
| BackHome_LookTargetDist | 2 Bytes | +46 |
| SoundTargetForgetTime | Float | +48 |
| BattleStartDist | 2 Bytes | +4C |
| callHelp_MyPeerId | 2 Bytes | +4E |
| callHelp_CallPeerId | 2 Bytes | +50 |
| targetSys_DmgEffectRate | 2 Bytes | +52 |
| TeamAttackEffectivity | Byte | +54 |
| eye_angX | Byte | +55 |
| eye_angY | Byte | +56 |
| disableDark | Byte | +57 |
| caravanRole | Byte | +58 |
| callHelp_CallValidMinDistTarget | Byte | +59 |
| callHelp_CallValidRange | Byte | +5A |
| callHelp_ForgetTimeByArrival | Byte | +5B |
| callHelp_MinWaitTime | Byte | +5C |
| callHelp_MaxWaitTime | Byte | +5D |
| goalAction_ToCaution | Byte | +5E |
| ear_listenLevel | Byte | +5F |
| callHelp_ReplyBehaviorType | Byte | +60 |
| disablePathMove | Byte | +61 |
| skipArrivalVisibleCheck | Byte | +62 |
| thinkAttr_doAdmirer | Byte | +63 |
| enableNaviFlg_Edge | Binary bit 0 | +64 |
| enableNaviFlg_LargeSpace | Binary bit 1 | +64 |
| enableNaviFlg_Ladder | Binary bit 2 | +64 |
| enableNaviFlg_Hole | Binary bit 3 | +64 |
| enableNaviFlg_Door | Binary bit 4 | +64 |
| enableNaviFlg_InSideWall | Binary bit 5 | +64 |
| enableNaviFlg_Lava | Binary bit 6 | +64 |
| enableNaviFlg_Edge_Ordinary | Binary bit 7 | +64 |
| searchThreshold_Lv0toLv1 | 4 Bytes | +68 |
| searchThreshold_Lv1toLv2 | 4 Bytes | +6C |
| platoonReplyTime | Float | +70 |
| platoonReplyAddRandomTime | Float | +74 |
| searchEye_angX | Byte | +78 |
| isUpdateBattleSight | Byte | +79 |
| battleEye_updateDist | 2 Bytes | +7A |
| battleEye_updateAngX | Byte | +7C |
| battleEye_updateAngY | Byte | +7D |
| eye_BackOffsetDist | 2 Bytes | +8E |
| eye_BeginDist | 2 Bytes | +90 |
| actTypeOnFailedPath | Byte | +92 |
| goalAction_ToCautionImportant | Byte | +93 |
| shiftAnimeId_RangedAttack | 4 Bytes | +94 |
| actTypeOnNonBtlFailedPath | Byte | +98 |
| isBuddyAI | Byte | +99 |
| goalAction_ToSearchLv1 | Byte | +9A |
| goalAction_ToSearchLv2 | Byte | +9B |
| enableJumpMove | Byte | +9C |
| disableLocalSteering | Byte | +9D |
| goalAction_ToDisappear | Byte | +9E |
| changeStateAction_ToNormal | Byte | +9F |
| MemoryTargetForgetTime | Float | +A0 |
| rangedAttackId | 4 Bytes | +A4 |
| useFall_onNormalCaution | Byte | +A8 |
| useFall_onSearchBattle | Byte | +A9 |
| enableJumpMove_onBattle | Byte | +AA |
| backToHomeStuckAct | Byte | +AB |
| soundBehaviorId01 | 4 Bytes | +B0 |
| soundBehaviorId02 | 4 Bytes | +B4 |
| soundBehaviorId03 | 4 Bytes | +B8 |
| soundBehaviorId04 | 4 Bytes | +BC |
| soundBehaviorId05 | 4 Bytes | +C0 |
| soundBehaviorId06 | 4 Bytes | +C4 |
| soundBehaviorId07 | 4 Bytes | +C8 |
| soundBehaviorId08 | 4 Bytes | +CC |
| weaponOffSpecialEffectId | 4 Bytes | +D0 |
| weaponOnSpecialEffectId | 4 Bytes | +D4 |
| weaponOffAnimId | 4 Bytes | +D8 |
| weaponOnAnimId | 4 Bytes | +DC |
| surpriseAnimId | 4 Bytes | +E0 |

## [10] Bullet  (records 4030100..4030102)

| Field | Type | Offset |
|---|---|---|
| atkId_Bullet | 4 Bytes | +0 |
| sfxId_Bullet | 4 Bytes | +4 |
| sfxId_Hit | 4 Bytes | +8 |
| sfxId_Flick | 4 Bytes | +C |
| life | Float | +10 |
| dist | Float | +14 |
| shootInterval | Float | +18 |
| gravityInRange | Float | +1C |
| gravityOutRange | Float | +20 |
| hormingStopRange | Float | +24 |
| initVellocity | Float | +28 |
| accelInRange | Float | +2C |
| accelOutRange | Float | +30 |
| maxVellocity | Float | +34 |
| minVellocity | Float | +38 |
| accelTime | Float | +3C |
| homingBeginDist | Float | +40 |
| hitRadius | Float | +44 |
| hitRadiusMax | Float | +48 |
| spreadTime | Float | +4C |
| expDelay | Float | +50 |
| hormingOffsetRange | Float | +54 |
| dmgHitRecordLifeTime | Float | +58 |
| externalForce | Float | +5C |
| spEffectIDForShooter | 4 Bytes | +60 |
| autoSearchNPCThinkID | 4 Bytes | +64 |
| HitBulletID | 4 Bytes | +68 |
| spEffectId0 | 4 Bytes | +6C |
| spEffectId1 | 4 Bytes | +70 |
| spEffectId2 | 4 Bytes | +74 |
| spEffectId3 | 4 Bytes | +78 |
| spEffectId4 | 4 Bytes | +7C |
| numShoot | 2 Bytes | +80 |
| homingAngle | 2 Bytes | +82 |
| shootAngle | 2 Bytes | +84 |
| shootAngleInterval | 2 Bytes | +86 |
| shootAngleXInterval | 2 Bytes | +88 |
| damageDamp | Byte | +8A |
| spelDamageDamp | Byte | +8B |
| fireDamageDamp | Byte | +8C |
| thunderDamageDamp | Byte | +8D |
| staminaDamp | Byte | +8E |
| knockbackDamp | Byte | +8F |
| shootAngleXZ | Byte | +90 |
| lockShootLimitAng | Byte | +91 |
| prevVelocityDirRate | Byte | +93 |
| atkAttribute | Byte | +94 |
| spAttribute | Byte | +95 |
| Material_AttackType | Byte | +96 |
| Material_AttackMaterial | Byte | +97 |
| isPenetrateChr | Binary bit 0 | +98 |
| isPenetrateObj | Binary bit 1 | +98 |
| launchConditionType | Byte | +99 |
| FollowType | Binary bit 0 | +9A |
| FollowType | Binary bit 1 | +9A |
| FollowType | Binary bit 2 | +9A |
| EmittePosType | Binary bit 3 | +9A |
| EmittePosType | Binary bit 4 | +9A |
| EmittePosType | Binary bit 5 | +9A |
| isAttackSFX | Binary bit 6 | +9A |
| isEndlessHit | Binary bit 7 | +9A |
| isPenetrateMap | Binary bit 0 | +9B |
| isHitBothTeam | Binary bit 1 | +9B |
| isUseSharedHitList | Binary bit 2 | +9B |
| isUseMultiDmyPolyIfPlace | Binary bit 3 | +9B |
| isHitOtherBulletForceEraseA | Binary bit 4 | +9B |
| isHitOtherBulletForceEraseB | Binary bit 5 | +9B |
| isHitForceMagic | Binary bit 6 | +9B |
| isIgnoreSfxIfHitWater | Binary bit 7 | +9B |
| isIgnoreMoveStateIfHitWater | Binary bit 0 | +9C |
| isHitDarkForceMagic | Binary bit 1 | +9C |
| dmgCalcSide | Binary bit 2 | +9C |
| dmgCalcSide | Binary bit 3 | +9C |
| isEnableAutoHoming | Binary bit 4 | +9C |
| isSyncBulletCulcDumypolyPos | Binary bit 5 | +9C |
| isOwnerOverrideInitAngle | Binary bit 6 | +9C |
| isInheritSfxToChild | Binary bit 7 | +9C |
| darkDamageDamp | Byte | +9D |
| bulletSfxDeleteType_byHit | Byte | +9E |
| bulletSfxDeleteType_byLifeDead | Byte | +9F |
| targetYOffsetRange | Float | +A0 |
| shootAngleYMaxRandom | Float | +A4 |
| shootAngleXMaxRandom | Float | +A8 |
| intervalCreateBulletId | 4 Bytes | +AC |
| intervalCreateTimeMin | Float | +B0 |
| intervalCreateTimeMax | Float | +B4 |
| predictionShootObserveTime | Float | +B8 |
| intervalCreateWaitTime | Float | +BC |
| sfxPostureType | Byte | +C0 |
| createLimitGroupId | Byte | +C1 |
| isInheritSpeedToChild | Binary bit 0 | +C3 |
| isDisableHitSfx_byChrAndObj | Binary bit 1 | +C3 |
| isCheckWall_byCenterRay | Binary bit 2 | +C3 |
| isHitFlare | Binary bit 3 | +C3 |
| isUseBulletWallFilter | Binary bit 4 | +C3 |
| isNonDependenceMagicForFunnleNum | Binary bit 6 | +C3 |
| isAiInterruptShootNoDamageBullet | Binary bit 7 | +C3 |
| randomCreateRadius | Float | +C4 |
| followOffset_BaseHeight | Float | +C8 |
| assetNo_Hit | 4 Bytes | +CC |
| lifeRandomRange | Float | +D0 |
| homingAngleX | 2 Bytes | +D4 |
| ballisticCalcType | Byte | +D6 |
| attachEffectType | Byte | +D7 |
| seId_Bullet1 | 4 Bytes | +D8 |
| seId_Bullet2 | 4 Bytes | +DC |
| seId_Hit | 4 Bytes | +E0 |
| seId_Flick | 4 Bytes | +E4 |
| howitzerShootAngleXMin | 2 Bytes | +E8 |
| howitzerShootAngleXMax | 2 Bytes | +EA |
| howitzerInitMinVelocity | Float | +EC |
| howitzerInitMaxVelocity | Float | +F0 |
| sfxId_ForceErase | 4 Bytes | +F4 |
| bulletSfxDeleteType_byForceErase | Byte | +F8 |
| followDmypoly_forSfxPose | 2 Bytes | +FA |
| followOffset_Radius | Float | +FC |
| spBulletDistUpRate | Float | +100 |
| nolockTargetDist | Float | +104 |

## [11] BulletCreateLimitParam  (records 4030110..4030112)

| Field | Type | Offset |
|---|---|---|
| limitNum_byGroup | Byte | +0 |
| isLimitEachOwner | Binary bit 0 | +1 |

## [12] Behavior  (records 4030120..4030122)

| Field | Type | Offset |
|---|---|---|
| variationId | 4 Bytes | +0 |
| behaviorJudgeId | 4 Bytes | +4 |
| ezStateBehaviorType_old | Byte | +8 |
| refType | Byte | +9 |
| refId | 4 Bytes | +C |
| consumeSA | Float | +10 |
| stamina | 4 Bytes | +14 |
| consumeDurability | 4 Bytes | +18 |
| category | Byte | +1C |
| heroPoint | Byte | +1D |

## [13] BehaviorParam_PC  (records 4030130..4030132)

| Field | Type | Offset |
|---|---|---|
| variationId | 4 Bytes | +0 |
| behaviorJudgeId | 4 Bytes | +4 |
| ezStateBehaviorType_old | Byte | +8 |
| refType | Byte | +9 |
| refId | 4 Bytes | +C |
| consumeSA | Float | +10 |
| stamina | 4 Bytes | +14 |
| consumeDurability | 4 Bytes | +18 |
| category | Byte | +1C |
| heroPoint | Byte | +1D |

## [14] Magic  (records 4030140..4030142)

| Field | Type | Offset |
|---|---|---|
| Bullet Spell will shoot on cast / refId1 (Standard Cast) | 4 Bytes | +68 |
| Bullet Spell will shoot on cast / refId2 (Hold Cast) | 4 Bytes | +6C |
| Bullet Spell will shoot on cast / refId3 | 4 Bytes | +70 |
| Bullet Spell will shoot on cast / refId4 | 4 Bytes | +78 |
| Bullet Spell will shoot on cast / refId5 | 4 Bytes | +7C |
| Bullet Spell will shoot on cast / refId6 | 4 Bytes | +80 |
| Bullet Spell will shoot on cast / refId7 | 4 Bytes | +84 |
| Bullet Spell will shoot on cast / refId8 | 4 Bytes | +88 |
| Bullet Spell will shoot on cast / refId9 | 4 Bytes | +8C |
| Bullet Spell will shoot on cast / refId10 | 4 Bytes | +90 |
| disableParam_NT | Binary bit 0 | +0 |
| yesNoDialogMessageId | 4 Bytes | +4 |
| limitCancelSpEffectId | 4 Bytes | +8 |
| sortId | 2 Bytes | +C |
| aiNotifyType | Byte | +F |
| Stats required to Cast / requirementLuck (requirementArcane) | Byte | +E |
| FP consumption on cast / mp | 2 Bytes | +10 |
| Stamina consumption on cast / stamina | 2 Bytes | +12 |
| iconId | 2 Bytes | +14 |
| behaviorId | 2 Bytes | +16 |
| mtrlItemId | 2 Bytes | +18 |
| replaceMagicId | 2 Bytes | +1A |
| maxQuantity | 2 Bytes | +1C |
| refCategory1 | Byte | +1E |
| overDexterity | Byte | +1F |
| refCategory2 | Byte | +20 |
| Slots used by Spell / slotLength | Byte | +21 |
| requirementIntellect | Byte | +22 |
| requirementFaith | Byte | +23 |
| analogDexterityMin | Byte | +24 |
| analogDexterityMax | Byte | +25 |
| ezStateBehaviorType | Byte | +26 |
| refCategory3 | Byte | +27 |
| spEffectCategory | Byte | +28 |
| Cast Animation of the Spell / refType | Byte | +29 |
| opmeMenuType | Byte | +2A |
| refCategory4 | Byte | +2B |
| hasSpEffectType | 2 Bytes | +2C |
| replaceCategory | Byte | +2E |
| useLimitCategory | Byte | +2F |
| vowType0 | Binary bit 0 | +30 |
| vowType1 | Binary bit 1 | +30 |
| vowType2 | Binary bit 2 | +30 |
| vowType3 | Binary bit 3 | +30 |
| vowType4 | Binary bit 4 | +30 |
| vowType5 | Binary bit 5 | +30 |
| vowType6 | Binary bit 6 | +30 |
| vowType7 | Binary bit 7 | +30 |
| enable_multi | Binary bit 0 | +31 |
| enable_multi_only | Binary bit 1 | +31 |
| isEnchant | Binary bit 2 | +31 |
| isShieldEnchant | Binary bit 3 | +31 |
| enable_live | Binary bit 4 | +31 |
| enable_gray | Binary bit 5 | +31 |
| enable_white | Binary bit 6 | +31 |
| enable_black | Binary bit 7 | +31 |
| disableOffline | Binary bit 0 | +32 |
| castResonanceMagic | Binary bit 1 | +32 |
| isValidTough_ProtSADmg | Binary bit 2 | +32 |
| isWarpMagic | Binary bit 3 | +32 |
| enableRiding | Binary bit 4 | +32 |
| disableRiding | Binary bit 5 | +32 |
| isUseNoAttackRegion | Binary bit 6 | +32 |
| vowType8 | Binary bit 0 | +33 |
| vowType9 | Binary bit 1 | +33 |
| vowType10 | Binary bit 2 | +33 |
| vowType11 | Binary bit 3 | +33 |
| vowType12 | Binary bit 4 | +33 |
| vowType13 | Binary bit 5 | +33 |
| vowType14 | Binary bit 6 | +33 |
| vowType15 | Binary bit 7 | +33 |
| castSfxId | 4 Bytes | +34 |
| fireSfxId | 4 Bytes | +38 |
| effectSfxId | 4 Bytes | +3C |
| toughnessCorrectRate | Float | +40 |
| ReplacementStatusType | Byte | +44 |
| ReplacementStatus1 | Byte | +45 |
| ReplacementStatus2 | Byte | +46 |
| ReplacementStatus3 | Byte | +47 |
| ReplacementStatus4 | Byte | +48 |
| refCategory5 | Byte | +49 |
| consumeSA | 2 Bytes | +4A |
| ReplacementMagic1 | 4 Bytes | +4C |
| ReplacementMagic2 | 4 Bytes | +50 |
| ReplacementMagic3 | 4 Bytes | +54 |
| ReplacementMagic4 | 4 Bytes | +58 |
| mp_charge | 2 Bytes | +5C |
| stamina_charge | 2 Bytes | +5E |
| createLimitGroupId | Byte | +60 |
| refCategory6 | Byte | +61 |
| subCategory1 | Byte | +62 |
| subCategory2 | Byte | +63 |
| refCategory7 | Byte | +64 |
| refCategory8 | Byte | +65 |
| refCategory9 | Byte | +66 |
| refCategory10 | Byte | +67 |
| aiUseJudgeId | 4 Bytes | +74 |
| consumeType1 | Byte | +94 |
| consumeType2 | Byte | +95 |
| consumeType3 | Byte | +96 |
| consumeType4 | Byte | +97 |
| consumeType5 | Byte | +98 |
| consumeType6 | Byte | +99 |
| consumeType7 | Byte | +9A |
| consumeType8 | Byte | +9B |
| consumeType9 | Byte | +9C |
| consumeType10 | Byte | +9D |
| consumeLoopMP_forMenu | 2 Bytes | +9E |

## [15] Effect  (records 4030150..4030152)

| Field | Type | Offset |
|---|---|---|
| iconId | 4 Bytes | +0 |
| conditionHp | Float | +4 |
| effectEndurance | Float | +8 |
| motionInterval | Float | +C |
| maxHpRate | Float | +10 |
| maxMpRate | Float | +14 |
| maxStaminaRate | Float | +18 |
| slashDamageCutRate | Float | +1C |
| blowDamageCutRate | Float | +20 |
| thrustDamageCutRate | Float | +24 |
| neutralDamageCutRate | Float | +28 |
| magicDamageCutRate | Float | +2C |
| fireDamageCutRate | Float | +30 |
| thunderDamageCutRate | Float | +34 |
| physicsAttackRate | Float | +38 |
| magicAttackRate | Float | +3C |
| fireAttackRate | Float | +40 |
| thunderAttackRate | Float | +44 |
| physicsAttackPowerRate | Float | +48 |
| magicAttackPowerRate | Float | +4C |
| fireAttackPowerRate | Float | +50 |
| thunderAttackPowerRate | Float | +54 |
| physicsAttackPower | 4 Bytes | +58 |
| magicAttackPower | 4 Bytes | +5C |
| fireAttackPower | 4 Bytes | +60 |
| thunderAttackPower | 4 Bytes | +64 |
| physicsDiffenceRate | Float | +68 |
| magicDiffenceRate | Float | +6C |
| fireDiffenceRate | Float | +70 |
| thunderDiffenceRate | Float | +74 |
| physicsDiffence | 4 Bytes | +78 |
| magicDiffence | 4 Bytes | +7C |
| fireDiffence | 4 Bytes | +80 |
| thunderDiffence | 4 Bytes | +84 |
| NoGuardDamageRate | Float | +88 |
| vitalSpotChangeRate | Float | +8C |
| normalSpotChangeRate | Float | +90 |
| lookAtTargetPosOffset | Float | +94 |
| behaviorId | 4 Bytes | +98 |
| changeHpRate | Float | +9C |
| changeHpPoint | 4 Bytes | +A0 |
| changeMpRate | Float | +A4 |
| changeMpPoint | 4 Bytes | +A8 |
| mpRecoverChangeSpeed | 4 Bytes | +AC |
| changeStaminaRate | Float | +B0 |
| changeStaminaPoint | 4 Bytes | +B4 |
| staminaRecoverChangeSpeed | 4 Bytes | +B8 |
| magicEffectTimeChange | Float | +BC |
| insideDurability | 4 Bytes | +C0 |
| maxDurability | 4 Bytes | +C4 |
| staminaAttackRate | Float | +C8 |
| poizonAttackPower | 4 Bytes | +CC |
| diseaseAttackPower | 4 Bytes | +D0 |
| bloodAttackPower | 4 Bytes | +D4 |
| curseAttackPower | 4 Bytes | +D8 |
| fallDamageRate | Float | +DC |
| soulRate | Float | +E0 |
| equipWeightChangeRate | Float | +E4 |
| allItemWeightChangeRate | Float | +E8 |
| soul | 4 Bytes | +EC |
| animIdOffset | 4 Bytes | +F0 |
| haveSoulRate | Float | +F4 |
| targetPriority | Float | +F8 |
| sightSearchEnemyRate | Float | +FC |
| hearingSearchEnemyRate | Float | +100 |
| grabityRate | Float | +104 |
| registPoizonChangeRate | Float | +108 |
| registDiseaseChangeRate | Float | +10C |
| registBloodChangeRate | Float | +110 |
| registCurseChangeRate | Float | +114 |
| soulStealRate | Float | +118 |
| lifeReductionRate | Float | +11C |
| hpRecoverRate | Float | +120 |
| replaceSpEffectId | 4 Bytes | +124 |
| cycleOccurrenceSpEffectId | 4 Bytes | +128 |
| atkOccurrenceSpEffectId | 4 Bytes | +12C |
| guardDefFlickPowerRate | Float | +130 |
| guardStaminaCutRate | Float | +134 |
| rayCastPassedTime | 2 Bytes | +138 |
| magicSubCategoryChange1 | Byte | +13A |
| magicSubCategoryChange2 | Byte | +13B |
| bowDistRate | 2 Bytes | +13C |
| spCategory | 2 Bytes | +13E |
| categoryPriority | Byte | +140 |
| saveCategory | Byte | +141 |
| changeMagicSlot | Byte | +142 |
| changeMiracleSlot | Byte | +143 |
| heroPointDamage | Byte | +144 |
| defFlickPower | Byte | +145 |
| flickDamageCutRate | Byte | +146 |
| bloodDamageRate | Byte | +147 |
| dmgLv_None | Byte | +148 |
| dmgLv_S | Byte | +149 |
| dmgLv_M | Byte | +14A |
| dmgLv_L | Byte | +14B |
| dmgLv_BlowM | Byte | +14C |
| dmgLv_Push | Byte | +14D |
| dmgLv_Strike | Byte | +14E |
| dmgLv_BlowS | Byte | +14F |
| dmgLv_Min | Byte | +150 |
| dmgLv_Uppercut | Byte | +151 |
| dmgLv_BlowLL | Byte | +152 |
| dmgLv_Breath | Byte | +153 |
| atkAttribute | Byte | +154 |
| spAttribute | Byte | +155 |
| stateInfo | 2 Bytes | +156 |
| wepParamChange | Byte | +158 |
| moveType | Byte | +159 |
| lifeReductionType | 2 Bytes | +15A |
| throwCondition | Byte | +15C |
| addBehaviorJudgeId_condition | Byte | +15D |
| freezeDamageRate | Byte | +15E |
| effectTargetSelf | Binary bit 0 | +15F |
| effectTargetFriend | Binary bit 1 | +15F |
| effectTargetEnemy | Binary bit 2 | +15F |
| effectTargetPlayer | Binary bit 3 | +15F |
| effectTargetAI | Binary bit 4 | +15F |
| effectTargetLive | Binary bit 5 | +15F |
| effectTargetGhost | Binary bit 6 | +15F |
| disableSleep | Binary bit 7 | +15F |
| disableMadness | Binary bit 0 | +160 |
| effectTargetAttacker | Binary bit 1 | +160 |
| dispIconNonactive | Binary bit 2 | +160 |
| regainGaugeDamage | Binary bit 3 | +160 |
| bAdjustMagicAblity | Binary bit 4 | +160 |
| bAdjustFaithAblity | Binary bit 5 | +160 |
| bGameClearBonus | Binary bit 6 | +160 |
| magParamChange | Binary bit 7 | +160 |
| miracleParamChange | Binary bit 0 | +161 |
| clearSoul | Binary bit 1 | +161 |
| requestSOS | Binary bit 2 | +161 |
| requestBlackSOS | Binary bit 3 | +161 |
| requestForceJoinBlackSOS | Binary bit 4 | +161 |
| requestKickSession | Binary bit 5 | +161 |
| requestLeaveSession | Binary bit 6 | +161 |
| requestNpcInveda | Binary bit 7 | +161 |
| noDead | Binary bit 0 | +162 |
| bCurrHPIndependeMaxHP | Binary bit 1 | +162 |
| corrosionIgnore | Binary bit 2 | +162 |
| sightSearchCutIgnore | Binary bit 3 | +162 |
| hearingSearchCutIgnore | Binary bit 4 | +162 |
| antiMagicIgnore | Binary bit 5 | +162 |
| fakeTargetIgnore | Binary bit 6 | +162 |
| fakeTargetIgnoreUndead | Binary bit 7 | +162 |
| fakeTargetIgnoreAnimal | Binary bit 0 | +163 |
| grabityIgnore | Binary bit 1 | +163 |
| disablePoison | Binary bit 2 | +163 |
| disableDisease | Binary bit 3 | +163 |
| disableBlood | Binary bit 4 | +163 |
| disableCurse | Binary bit 5 | +163 |
| enableCharm | Binary bit 6 | +163 |
| enableLifeTime | Binary bit 7 | +163 |
| bAdjustStrengthAblity | Binary bit 0 | +164 |
| bAdjustAgilityAblity | Binary bit 1 | +164 |
| eraseOnBonfireRecover | Binary bit 2 | +164 |
| throwAttackParamChange | Binary bit 3 | +164 |
| requestLeaveColiseumSession | Binary bit 4 | +164 |
| isExtendSpEffectLife | Binary bit 5 | +164 |
| hasTarget | Binary bit 6 | +164 |
| replanningOnFire | Binary bit 7 | +164 |
| vowType0 | Binary bit 0 | +165 |
| vowType1 | Binary bit 1 | +165 |
| vowType2 | Binary bit 2 | +165 |
| vowType3 | Binary bit 3 | +165 |
| vowType4 | Binary bit 4 | +165 |
| vowType5 | Binary bit 5 | +165 |
| vowType6 | Binary bit 6 | +165 |
| vowType7 | Binary bit 7 | +165 |
| vowType8 | Binary bit 0 | +166 |
| vowType9 | Binary bit 1 | +166 |
| vowType10 | Binary bit 2 | +166 |
| vowType11 | Binary bit 3 | +166 |
| vowType12 | Binary bit 4 | +166 |
| vowType13 | Binary bit 5 | +166 |
| vowType14 | Binary bit 6 | +166 |
| vowType15 | Binary bit 7 | +166 |
| repAtkDmgLv | Byte | +167 |
| sightSearchRate | Float | +168 |
| effectTargetOpposeTarget | Binary bit 0 | +16C |
| effectTargetFriendlyTarget | Binary bit 1 | +16C |
| effectTargetSelfTarget | Binary bit 2 | +16C |
| effectTargetPcHorse | Binary bit 3 | +16C |
| effectTargetPcDeceased | Binary bit 4 | +16C |
| isContractSpEffectLife | Binary bit 5 | +16C |
| isWaitModeDelete | Binary bit 6 | +16C |
| isIgnoreNoDamage | Binary bit 7 | +16C |
| changeTeamType | Byte | +16D |
| dmypolyId | 2 Bytes | +16E |
| vfxId | 4 Bytes | +170 |
| accumuOverFireId | 4 Bytes | +174 |
| accumuOverVal | 4 Bytes | +178 |
| accumuUnderFireId | 4 Bytes | +17C |
| accumuUnderVal | 4 Bytes | +180 |
| accumuVal | 4 Bytes | +184 |
| eye_angX | Byte | +188 |
| eye_angY | Byte | +189 |
| addDeceasedLv | 2 Bytes | +18A |
| vfxId1 | 4 Bytes | +18C |
| vfxId2 | 4 Bytes | +190 |
| vfxId3 | 4 Bytes | +194 |
| vfxId4 | 4 Bytes | +198 |
| vfxId5 | 4 Bytes | +19C |
| vfxId6 | 4 Bytes | +1A0 |
| vfxId7 | 4 Bytes | +1A4 |
| freezeAttackPower | 4 Bytes | +1A8 |
| AppearAiSoundId | 4 Bytes | +1AC |
| addFootEffectSfxId | 2 Bytes | +1B0 |
| dexterityCancelSystemOnlyAddDexterity | Byte | +1B2 |
| teamOffenseEffectivity | Byte | +1B3 |
| toughnessDamageCutRate | Float | +1B4 |
| weakDmgRateA | Float | +1B8 |
| weakDmgRateB | Float | +1BC |
| weakDmgRateC | Float | +1C0 |
| weakDmgRateD | Float | +1C4 |
| weakDmgRateE | Float | +1C8 |
| weakDmgRateF | Float | +1CC |
| darkDamageCutRate | Float | +1D0 |
| darkDiffenceRate | Float | +1D4 |
| darkDiffence | 4 Bytes | +1D8 |
| darkAttackRate | Float | +1DC |
| darkAttackPowerRate | Float | +1E0 |
| darkAttackPower | 4 Bytes | +1E4 |
| antiDarkSightRadius | Float | +1E8 |
| antiDarkSightDmypolyId | 4 Bytes | +1EC |
| conditionHpRate | Float | +1F0 |
| consumeStaminaRate | Float | +1F4 |
| itemDropRate | Float | +1F8 |
| changePoisonResistPoint | 4 Bytes | +1FC |
| changeDiseaseResistPoint | 4 Bytes | +200 |
| changeBloodResistPoint | 4 Bytes | +204 |
| changeCurseResistPoint | 4 Bytes | +208 |
| changeFreezeResistPoint | 4 Bytes | +20C |
| slashAttackRate | Float | +210 |
| blowAttackRate | Float | +214 |
| thrustAttackRate | Float | +218 |
| neutralAttackRate | Float | +21C |
| slashAttackPowerRate | Float | +220 |
| blowAttackPowerRate | Float | +224 |
| thrustAttackPowerRate | Float | +228 |
| neutralAttackPowerRate | Float | +22C |
| slashAttackPower | 4 Bytes | +230 |
| blowAttackPower | 4 Bytes | +234 |
| thrustAttackPower | 4 Bytes | +238 |
| neutralAttackPower | 4 Bytes | +23C |
| changeStrengthPoint | 4 Bytes | +240 |
| changeAgilityPoint | 4 Bytes | +244 |
| changeMagicPoint | 4 Bytes | +248 |
| changeFaithPoint | 4 Bytes | +24C |
| changeLuckPoint | 4 Bytes | +250 |
| recoverArtsPoint_Str | Byte | +254 |
| recoverArtsPoint_Dex | Byte | +255 |
| recoverArtsPoint_Magic | Byte | +256 |
| recoverArtsPoint_Miracle | Byte | +257 |
| madnessDamageRate | Byte | +258 |
| isUseStatusAilmentAtkPowerCorrect | Binary bit 0 | +259 |
| isUseAtkParamAtkPowerCorrect | Binary bit 1 | +259 |
| dontDeleteOnDead | Binary bit 2 | +259 |
| disableFreeze | Binary bit 3 | +259 |
| isDisableNetSync | Binary bit 4 | +259 |
| shamanParamChange | Binary bit 5 | +259 |
| isStopSearchedNotify | Binary bit 6 | +259 |
| isCheckAboveShadowTest | Binary bit 7 | +259 |
| addBehaviorJudgeId_add | 2 Bytes | +25A |
| saReceiveDamageRate | Float | +25C |
| defPlayerDmgCorrectRate_Physics | Float | +260 |
| defPlayerDmgCorrectRate_Magic | Float | +264 |
| defPlayerDmgCorrectRate_Fire | Float | +268 |
| defPlayerDmgCorrectRate_Thunder | Float | +26C |
| defPlayerDmgCorrectRate_Dark | Float | +270 |
| defEnemyDmgCorrectRate_Physics | Float | +274 |
| defEnemyDmgCorrectRate_Magic | Float | +278 |
| defEnemyDmgCorrectRate_Fire | Float | +27C |
| defEnemyDmgCorrectRate_Thunder | Float | +280 |
| defEnemyDmgCorrectRate_Dark | Float | +284 |
| defObjDmgCorrectRate | Float | +288 |
| atkPlayerDmgCorrectRate_Physics | Float | +28C |
| atkPlayerDmgCorrectRate_Magic | Float | +290 |
| atkPlayerDmgCorrectRate_Fire | Float | +294 |
| atkPlayerDmgCorrectRate_Thunder | Float | +298 |
| atkPlayerDmgCorrectRate_Dark | Float | +29C |
| atkEnemyDmgCorrectRate_Physics | Float | +2A0 |
| atkEnemyDmgCorrectRate_Magic | Float | +2A4 |
| atkEnemyDmgCorrectRate_Fire | Float | +2A8 |
| atkEnemyDmgCorrectRate_Thunder | Float | +2AC |
| atkEnemyDmgCorrectRate_Dark | Float | +2B0 |
| registFreezeChangeRate | Float | +2B4 |
| invocationConditionsStateChange1 | 2 Bytes | +2B8 |
| invocationConditionsStateChange2 | 2 Bytes | +2BA |
| invocationConditionsStateChange3 | 2 Bytes | +2BC |
| hearingAiSoundLevel | 2 Bytes | +2BE |
| chrProxyHeightRate | Float | +2C0 |
| addAwarePointCorrectValue_forMe | Float | +2C4 |
| addAwarePointCorrectValue_forTarget | Float | +2C8 |
| sightSearchEnemyAdd | Float | +2CC |
| sightSearchAdd | Float | +2D0 |
| hearingSearchAdd | Float | +2D4 |
| hearingSearchRate | Float | +2D8 |
| hearingSearchEnemyAdd | Float | +2DC |
| value_Magnification | Float | +2E0 |
| artsConsumptionRate | Float | +2E4 |
| magicConsumptionRate | Float | +2E8 |
| shamanConsumptionRate | Float | +2EC |
| miracleConsumptionRate | Float | +2F0 |
| changeHpEstusFlaskRate | 4 Bytes | +2F4 |
| changeHpEstusFlaskPoint | 4 Bytes | +2F8 |
| changeMpEstusFlaskRate | 4 Bytes | +2FC |
| changeMpEstusFlaskPoint | 4 Bytes | +300 |
| changeHpEstusFlaskCorrectRate | Float | +304 |
| changeMpEstusFlaskCorrectRate | Float | +308 |
| applyIdOnGetSoul | 4 Bytes | +30C |
| extendLifeRate | Float | +310 |
| contractLifeRate | Float | +314 |
| defObjectAttackPowerRate | Float | +318 |
| effectEndDeleteDecalGroupId | 2 Bytes | +31C |
| addLifeForceStatus | Byte | +31E |
| addWillpowerStatus | Byte | +31F |
| addEndureStatus | Byte | +320 |
| addVitalityStatus | Byte | +321 |
| addStrengthStatus | Byte | +322 |
| addDexterityStatus | Byte | +323 |
| addMagicStatus | Byte | +324 |
| addFaithStatus | Byte | +325 |
| addLuckStatus | Byte | +326 |
| deleteCriteriaDamage | Byte | +327 |
| magicSubCategoryChange3 | Byte | +328 |
| spAttributeVariationValue | Byte | +329 |
| atkFlickPower | Byte | +32A |
| wetConditionDepth | Byte | +32B |
| changeSaRecoveryVelocity | Float | +32C |
| regainRate | Float | +330 |
| saAttackPowerRate | Float | +334 |
| sleepAttackPower | 4 Bytes | +338 |
| madnessAttackPower | 4 Bytes | +33C |
| registSleepChangeRate | Float | +340 |
| registMadnessChangeRate | Float | +344 |
| changeSleepResistPoint | 4 Bytes | +348 |
| changeMadnessResistPoint | 4 Bytes | +34C |
| sleepDamageRate | Byte | +350 |
| applyPartsGroup | Byte | +351 |
| clearTarget | Binary bit 0 | +352 |
| fakeTargetIgnoreAjin | Binary bit 1 | +352 |
| fakeTargetIgnoreMirageArts | Binary bit 2 | +352 |
| requestForceJoinBlackSOS_B | Binary bit 3 | +352 |
| unk353_4 | Binary bit 4 | +352 |
| changeSuperArmorPoint | Float | +353 |
| changeSaPoint | Float | +357 |
| hugeEnemyPickupHeightOverwrite | Float | +35B |
| poisonDefDamageRate | Float | +35F |
| diseaseDefDamageRate | Float | +363 |
| bloodDefDamageRate | Float | +367 |
| curseDefDamageRate | Float | +36B |
| freezeDefDamageRate | Float | +36F |
| sleepDefDamageRate | Float | +373 |
| madnessDefDamageRate | Float | +377 |
| overwrite_maxBackhomeDist | 2 Bytes | +37B |
| overwrite_backhomeDist | 2 Bytes | +37D |
| overwrite_backhomeBattleDist | 2 Bytes | +37F |
| overwrite_BackHome_LookTargetDist | 2 Bytes | +381 |
| goodsConsumptionRate | Float | +383 |

## [16] SpEffectVfxParam  (records 4030160..4030162)

| Field | Type | Offset |
|---|---|---|
| midstSfxId | 4 Bytes | +0 |
| midstSeId | 4 Bytes | +4 |
| initSfxId | 4 Bytes | +8 |
| initSeId | 4 Bytes | +C |
| finishSfxId | 4 Bytes | +10 |
| finishSeId | 4 Bytes | +14 |
| camouflageBeginDist | Float | +18 |
| camouflageEndDist | Float | +1C |
| transformProtectorId | 4 Bytes | +20 |
| midstDmyId | 2 Bytes | +24 |
| initDmyId | 2 Bytes | +26 |
| finishDmyId | 2 Bytes | +28 |
| effectType | Byte | +2A |
| soulParamIdForWepEnchant | Byte | +2B |
| playCategory | Byte | +2C |
| playPriority | Byte | +2D |
| existEffectForLarge | Binary bit 0 | +2E |
| existEffectForSoul | Binary bit 1 | +2E |
| effectInvisibleAtCamouflage | Binary bit 2 | +2E |
| useCamouflage | Binary bit 3 | +2E |
| invisibleAtFriendCamouflage | Binary bit 4 | +2E |
| isHideFootEffect_forCamouflage | Binary bit 5 | +2E |
| halfCamouflage | Binary bit 6 | +2E |
| isFullBodyTransformProtectorId | Binary bit 7 | +2E |
| isInvisibleWeapon | Binary bit 0 | +2F |
| isSilence | Binary bit 1 | +2F |
| isMidstFullbody | Binary bit 2 | +2F |
| isInitFullbody | Binary bit 3 | +2F |
| isFinishFullbody | Binary bit 4 | +2F |
| isVisibleDeadChr | Binary bit 5 | +2F |
| isUseOffsetEnchantSfxSize | Binary bit 6 | +2F |
| decalId1 | 4 Bytes | +30 |
| decalId2 | 4 Bytes | +34 |
| footEffectPriority | Byte | +38 |
| footEffectOffset | Byte | +39 |
| traceSfxIdOffsetType | Byte | +3A |
| forceDeceasedType | Byte | +3B |
| enchantStartDmyId_0 | 4 Bytes | +3C |
| enchantEndDmyId_0 | 4 Bytes | +40 |
| enchantStartDmyId_1 | 4 Bytes | +44 |
| enchantEndDmyId_1 | 4 Bytes | +48 |
| enchantStartDmyId_2 | 4 Bytes | +4C |
| enchantEndDmyId_2 | 4 Bytes | +50 |
| enchantStartDmyId_3 | 4 Bytes | +54 |
| enchantEndDmyId_3 | 4 Bytes | +58 |
| enchantStartDmyId_4 | 4 Bytes | +5C |
| enchantEndDmyId_4 | 4 Bytes | +60 |
| enchantStartDmyId_5 | 4 Bytes | +64 |
| enchantEndDmyId_5 | 4 Bytes | +68 |
| enchantStartDmyId_6 | 4 Bytes | +6C |
| enchantEndDmyId_6 | 4 Bytes | +70 |
| enchantStartDmyId_7 | 4 Bytes | +74 |
| enchantEndDmyId_7 | 4 Bytes | +78 |
| SfxIdOffsetType | Byte | +7C |
| phantomParamOverwriteType | Byte | +7D |
| camouflageMinAlpha | Byte | +7E |
| wetAspectType | Byte | +7F |
| phantomParamOverwriteId | 4 Bytes | +80 |
| materialParamId | 4 Bytes | +84 |
| materialParamInitValue | Float | +88 |
| materialParamTargetValue | Float | +8C |
| materialParamFadeTime | Float | +90 |
| footDecalMaterialOffsetOverwriteId | 2 Bytes | +94 |

## [17] SpEffectSetParam  (records 4030170..4030172)

| Field | Type | Offset |
|---|---|---|
| spEffectId1 | 4 Bytes | +0 |
| spEffectId2 | 4 Bytes | +4 |
| spEffectId3 | 4 Bytes | +8 |
| spEffectId4 | 4 Bytes | +C |

## [18] TalkParam  (records 4030180..4030182)

| Field | Type | Offset |
|---|---|---|
| disableParam_NT | Binary bit 0 | +0 |
| msgId | 4 Bytes | +4 |
| voiceId | 4 Bytes | +8 |
| spEffectId0 | 4 Bytes | +C |
| motionId0 | 4 Bytes | +10 |
| spEffectId1 | 4 Bytes | +14 |
| motionId1 | 4 Bytes | +18 |
| returnPos | 4 Bytes | +1C |
| reactionId | 4 Bytes | +20 |
| eventId | 4 Bytes | +24 |
| msgId_female | 4 Bytes | +28 |
| voiceId_female | 4 Bytes | +2C |
| lipSyncStart | 2 Bytes | +30 |
| lipSyncTime | 2 Bytes | +32 |
| timeout | Float | +38 |
| talkAnimationId | 4 Bytes | +3C |
| isForceDisp | Binary bit 0 | +40 |

## [19] MenuColorTableParam  (records 4030190..4030192)

| Field | Type | Offset |
|---|---|---|
| lerpMode | Byte | +0 |
| h | 2 Bytes | +4 |
| s1 | Float | +8 |
| v1 | Float | +C |
| s2 | Float | +10 |
| v2 | Float | +14 |
| s3 | Float | +18 |
| v3 | Float | +1C |

## [20] ItemLotParam_enemy  (records 4030200..4030202)

| Field | Type | Offset |
|---|---|---|
| lotItemId01 | 4 Bytes | +0 |
| lotItemId02 | 4 Bytes | +4 |
| lotItemId03 | 4 Bytes | +8 |
| lotItemId04 | 4 Bytes | +C |
| lotItemId05 | 4 Bytes | +10 |
| lotItemId06 | 4 Bytes | +14 |
| lotItemId07 | 4 Bytes | +18 |
| lotItemId08 | 4 Bytes | +1C |
| lotItemCategory01 | 4 Bytes | +20 |
| lotItemCategory02 | 4 Bytes | +24 |
| lotItemCategory03 | 4 Bytes | +28 |
| lotItemCategory04 | 4 Bytes | +2C |
| lotItemCategory05 | 4 Bytes | +30 |
| lotItemCategory06 | 4 Bytes | +34 |
| lotItemCategory07 | 4 Bytes | +38 |
| lotItemCategory08 | 4 Bytes | +3C |
| lotItemBasePoint01 | 2 Bytes | +40 |
| lotItemBasePoint02 | 2 Bytes | +42 |
| lotItemBasePoint03 | 2 Bytes | +44 |
| lotItemBasePoint04 | 2 Bytes | +46 |
| lotItemBasePoint05 | 2 Bytes | +48 |
| lotItemBasePoint06 | 2 Bytes | +4A |
| lotItemBasePoint07 | 2 Bytes | +4C |
| lotItemBasePoint08 | 2 Bytes | +4E |
| cumulateLotPoint01 | 2 Bytes | +50 |
| cumulateLotPoint02 | 2 Bytes | +52 |
| cumulateLotPoint03 | 2 Bytes | +54 |
| cumulateLotPoint04 | 2 Bytes | +56 |
| cumulateLotPoint05 | 2 Bytes | +58 |
| cumulateLotPoint06 | 2 Bytes | +5A |
| cumulateLotPoint07 | 2 Bytes | +5C |
| cumulateLotPoint08 | 2 Bytes | +5E |
| getItemFlagId01 | 4 Bytes | +60 |
| getItemFlagId02 | 4 Bytes | +64 |
| getItemFlagId03 | 4 Bytes | +68 |
| getItemFlagId04 | 4 Bytes | +6C |
| getItemFlagId05 | 4 Bytes | +70 |
| getItemFlagId06 | 4 Bytes | +74 |
| getItemFlagId07 | 4 Bytes | +78 |
| getItemFlagId08 | 4 Bytes | +7C |
| getItemFlagId | 4 Bytes | +80 |
| cumulateNumFlagId | 4 Bytes | +84 |
| cumulateNumMax | Byte | +88 |
| lotItem_Rarity | Byte | +89 |
| lotItemNum01 | Byte | +8A |
| lotItemNum02 | Byte | +8B |
| lotItemNum03 | Byte | +8C |
| lotItemNum04 | Byte | +8D |
| lotItemNum05 | Byte | +8E |
| lotItemNum06 | Byte | +8F |
| lotItemNum07 | Byte | +90 |
| lotItemNum08 | Byte | +91 |
| enableLuck01:1 | 2 Bytes | +92 |
| enableLuck02:1 | 2 Bytes | +94 |
| enableLuck03:1 | 2 Bytes | +96 |
| enableLuck04:1 | 2 Bytes | +98 |
| enableLuck05:1 | 2 Bytes | +9A |
| enableLuck06:1 | 2 Bytes | +9C |
| enableLuck07:1 | 2 Bytes | +9E |
| enableLuck08:1 | 2 Bytes | +A0 |
| cumulateReset01:1 | 2 Bytes | +A2 |
| cumulateReset02:1 | 2 Bytes | +A4 |
| cumulateReset03:1 | 2 Bytes | +A6 |
| cumulateReset04:1 | 2 Bytes | +A8 |
| cumulateReset05:1 | 2 Bytes | +AA |
| cumulateReset06:1 | 2 Bytes | +AC |
| cumulateReset07:1 | 2 Bytes | +AE |
| cumulateReset08:1 | 2 Bytes | +B0 |
| GameClearOffset | Byte | +B2 |
| canExecByFriendlyGhost | Binary bit 0 | +B3 |
| canExecByHostileGhost | Binary bit 1 | +B3 |
| PAD1 | Binary bit 2 | +B3 |
| PAD1 | Binary bit 3 | +B3 |
| PAD1 | Binary bit 4 | +B3 |
| PAD1 | Binary bit 5 | +B3 |
| PAD1 | Binary bit 6 | +B3 |
| PAD1 | Binary bit 7 | +B3 |
| PAD2 | 2 Bytes | +B4 |

## [21] ItemLotParam_map  (records 4030210..4030212)

| Field | Type | Offset |
|---|---|---|
| lotItemId01 | 4 Bytes | +0 |
| lotItemId02 | 4 Bytes | +4 |
| lotItemId03 | 4 Bytes | +8 |
| lotItemId04 | 4 Bytes | +C |
| lotItemId05 | 4 Bytes | +10 |
| lotItemId06 | 4 Bytes | +14 |
| lotItemId07 | 4 Bytes | +18 |
| lotItemId08 | 4 Bytes | +1C |
| lotItemCategory01 | 4 Bytes | +20 |
| lotItemCategory02 | 4 Bytes | +24 |
| lotItemCategory03 | 4 Bytes | +28 |
| lotItemCategory04 | 4 Bytes | +2C |
| lotItemCategory05 | 4 Bytes | +30 |
| lotItemCategory06 | 4 Bytes | +34 |
| lotItemCategory07 | 4 Bytes | +38 |
| lotItemCategory08 | 4 Bytes | +3C |
| lotItemBasePoint01 | 2 Bytes | +40 |
| lotItemBasePoint02 | 2 Bytes | +42 |
| lotItemBasePoint03 | 2 Bytes | +44 |
| lotItemBasePoint04 | 2 Bytes | +46 |
| lotItemBasePoint05 | 2 Bytes | +48 |
| lotItemBasePoint06 | 2 Bytes | +4A |
| lotItemBasePoint07 | 2 Bytes | +4C |
| lotItemBasePoint08 | 2 Bytes | +4E |
| cumulateLotPoint01 | 2 Bytes | +50 |
| cumulateLotPoint02 | 2 Bytes | +52 |
| cumulateLotPoint03 | 2 Bytes | +54 |
| cumulateLotPoint04 | 2 Bytes | +56 |
| cumulateLotPoint05 | 2 Bytes | +58 |
| cumulateLotPoint06 | 2 Bytes | +5A |
| cumulateLotPoint07 | 2 Bytes | +5C |
| cumulateLotPoint08 | 2 Bytes | +5E |
| getItemFlagId01 | 4 Bytes | +60 |
| getItemFlagId02 | 4 Bytes | +64 |
| getItemFlagId03 | 4 Bytes | +68 |
| getItemFlagId04 | 4 Bytes | +6C |
| getItemFlagId05 | 4 Bytes | +70 |
| getItemFlagId06 | 4 Bytes | +74 |
| getItemFlagId07 | 4 Bytes | +78 |
| getItemFlagId08 | 4 Bytes | +7C |
| getItemFlagId | 4 Bytes | +80 |
| cumulateNumFlagId | 4 Bytes | +84 |
| cumulateNumMax | Byte | +88 |
| lotItem_Rarity | Byte | +89 |
| lotItemNum01 | Byte | +8A |
| lotItemNum02 | Byte | +8B |
| lotItemNum03 | Byte | +8C |
| lotItemNum04 | Byte | +8D |
| lotItemNum05 | Byte | +8E |
| lotItemNum06 | Byte | +8F |
| lotItemNum07 | Byte | +90 |
| lotItemNum08 | Byte | +91 |
| enableLuck01:1 | 2 Bytes | +92 |
| enableLuck02:1 | 2 Bytes | +94 |
| enableLuck03:1 | 2 Bytes | +96 |
| enableLuck04:1 | 2 Bytes | +98 |
| enableLuck05:1 | 2 Bytes | +9A |
| enableLuck06:1 | 2 Bytes | +9C |
| enableLuck07:1 | 2 Bytes | +9E |
| enableLuck08:1 | 2 Bytes | +A0 |
| cumulateReset01:1 | 2 Bytes | +A2 |
| cumulateReset02:1 | 2 Bytes | +A4 |
| cumulateReset03:1 | 2 Bytes | +A6 |
| cumulateReset04:1 | 2 Bytes | +A8 |
| cumulateReset05:1 | 2 Bytes | +AA |
| cumulateReset06:1 | 2 Bytes | +AC |
| cumulateReset07:1 | 2 Bytes | +AE |
| cumulateReset08:1 | 2 Bytes | +B0 |
| GameClearOffset | Byte | +B2 |
| canExecByFriendlyGhost | Binary bit 0 | +B3 |
| canExecByHostileGhost | Binary bit 1 | +B3 |
| PAD1 | Binary bit 2 | +B3 |
| PAD1 | Binary bit 3 | +B3 |
| PAD1 | Binary bit 4 | +B3 |
| PAD1 | Binary bit 5 | +B3 |
| PAD1 | Binary bit 6 | +B3 |
| PAD1 | Binary bit 7 | +B3 |
| PAD2 | 2 Bytes | +B4 |

## [22] MoveParam  (records 4030220..4030222)

| Field | Type | Offset |
|---|---|---|
| stayId | 4 Bytes | +0 |
| walkF | 4 Bytes | +4 |
| walkB | 4 Bytes | +8 |
| walkL | 4 Bytes | +C |
| walkR | 4 Bytes | +10 |
| dashF | 4 Bytes | +14 |
| dashB | 4 Bytes | +18 |
| dashL | 4 Bytes | +1C |
| dashR | 4 Bytes | +20 |
| superDash | 4 Bytes | +24 |
| escapeF | 4 Bytes | +28 |
| escapeB | 4 Bytes | +2C |
| escapeL | 4 Bytes | +30 |
| escapeR | 4 Bytes | +34 |
| turnL | 4 Bytes | +38 |
| trunR | 4 Bytes | +3C |
| largeTurnL | 4 Bytes | +40 |
| largeTurnR | 4 Bytes | +44 |
| stepMove | 4 Bytes | +48 |
| flyStay | 4 Bytes | +4C |
| flyWalkF | 4 Bytes | +50 |
| flyWalkFL | 4 Bytes | +54 |
| flyWalkFR | 4 Bytes | +58 |
| flyWalkFL2 | 4 Bytes | +5C |
| flyWalkFR2 | 4 Bytes | +60 |
| flyDashF | 4 Bytes | +64 |
| flyDashFL | 4 Bytes | +68 |
| flyDashFR | 4 Bytes | +6C |
| flyDashFL2 | 4 Bytes | +70 |
| flyDashFR2 | 4 Bytes | +74 |
| dashEscapeF | 4 Bytes | +78 |
| dashEscapeB | 4 Bytes | +7C |
| dashEscapeL | 4 Bytes | +80 |
| dashEscapeR | 4 Bytes | +84 |
| analogMoveParamId | 4 Bytes | +88 |
| turnNoAnimAngle | Byte | +8C |
| turn45Angle | Byte | +8D |
| turn90Angle | Byte | +8E |
| turnWaitNoAnimAngle | Byte | +8F |

## [23] CharaInitParam  (records 4030230..4030232)

| Field | Type | Offset |
|---|---|---|
| baseRec_mp | Float | +0 |
| baseRec_sp | Float | +4 |
| red_Falldam | Float | +8 |
| soul | 4 Bytes | +C |
| equip_Wep_Right | 4 Bytes | +10 |
| equip_Subwep_Right | 4 Bytes | +14 |
| equip_Wep_Left | 4 Bytes | +18 |
| equip_Subwep_Left | 4 Bytes | +1C |
| equip_Helm | 4 Bytes | +20 |
| equip_Armer | 4 Bytes | +24 |
| equip_Gaunt | 4 Bytes | +28 |
| equip_Leg | 4 Bytes | +2C |
| equip_Arrow | 4 Bytes | +30 |
| equip_Bolt | 4 Bytes | +34 |
| equip_SubArrow | 4 Bytes | +38 |
| equip_SubBolt | 4 Bytes | +3C |
| equip_Accessory01 | 4 Bytes | +40 |
| equip_Accessory02 | 4 Bytes | +44 |
| equip_Accessory03 | 4 Bytes | +48 |
| equip_Accessory04 | 4 Bytes | +4C |
| elixir_material00 | 4 Bytes | +54 |
| elixir_material01 | 4 Bytes | +58 |
| elixir_material02 | 4 Bytes | +5C |
| equip_Spell_01 | 4 Bytes | +60 |
| equip_Spell_02 | 4 Bytes | +64 |
| equip_Spell_03 | 4 Bytes | +68 |
| equip_Spell_04 | 4 Bytes | +6C |
| equip_Spell_05 | 4 Bytes | +70 |
| equip_Spell_06 | 4 Bytes | +74 |
| equip_Spell_07 | 4 Bytes | +78 |
| item_01 | 4 Bytes | +7C |
| item_02 | 4 Bytes | +80 |
| item_03 | 4 Bytes | +84 |
| item_04 | 4 Bytes | +88 |
| item_05 | 4 Bytes | +8C |
| item_06 | 4 Bytes | +90 |
| item_07 | 4 Bytes | +94 |
| item_08 | 4 Bytes | +98 |
| item_09 | 4 Bytes | +9C |
| item_10 | 4 Bytes | +A0 |
| npcPlayerFaceGenId | 4 Bytes | +A4 |
| npcPlayerThinkId | 4 Bytes | +A8 |
| baseHp | 2 Bytes | +AC |
| baseMp | 2 Bytes | +AE |
| baseSp | 2 Bytes | +B0 |
| arrowNum | 2 Bytes | +B2 |
| boltNum | 2 Bytes | +B4 |
| subArrowNum | 2 Bytes | +B6 |
| subBoltNum | 2 Bytes | +B8 |
| soulLv | 2 Bytes | +C0 |
| baseVit | Byte | +C2 |
| baseWil | Byte | +C3 |
| baseEnd | Byte | +C4 |
| baseStr | Byte | +C5 |
| baseDex | Byte | +C6 |
| baseMag | Byte | +C7 |
| baseFai | Byte | +C8 |
| baseLuc | Byte | +C9 |
| baseHeroPoint | Byte | +CA |
| baseDurability | Byte | +CB |
| itemNum_01 | Byte | +CC |
| itemNum_02 | Byte | +CD |
| itemNum_03 | Byte | +CE |
| itemNum_04 | Byte | +CF |
| itemNum_05 | Byte | +D0 |
| itemNum_06 | Byte | +D1 |
| itemNum_07 | Byte | +D2 |
| itemNum_08 | Byte | +D3 |
| itemNum_09 | Byte | +D4 |
| itemNum_10 | Byte | +D5 |
| gestureId0 | Byte | +DB |
| gestureId1 | Byte | +DC |
| gestureId2 | Byte | +DD |
| gestureId3 | Byte | +DE |
| gestureId4 | Byte | +DF |
| gestureId5 | Byte | +E0 |
| gestureId6 | Byte | +E1 |
| npcPlayerType | Byte | +E2 |
| npcPlayerDrawType | Byte | +E3 |
| npcPlayerSex | Byte | +E4 |
| vowType | Binary bit 0 | +E5 |
| vowType | Binary bit 1 | +E5 |
| vowType | Binary bit 2 | +E5 |
| vowType | Binary bit 3 | +E5 |
| isSyncTarget | Binary bit 4 | +E5 |
| wepParamType_Right1 | Byte | +E8 |
| wepParamType_Right2 | Byte | +E9 |
| wepParamType_Right3 | Byte | +EA |
| wepParamType_Left1 | Byte | +EB |
| wepParamType_Left2 | Byte | +EC |
| wepParamType_Left3 | Byte | +ED |
| equip_Subwep_Right3 | 4 Bytes | +108 |
| equip_Subwep_Left3 | 4 Bytes | +10C |
| secondaryItem_01 | 4 Bytes | +114 |
| secondaryItem_02 | 4 Bytes | +118 |
| secondaryItem_03 | 4 Bytes | +11C |
| secondaryItem_04 | 4 Bytes | +120 |
| secondaryItem_05 | 4 Bytes | +124 |
| secondaryItem_06 | 4 Bytes | +128 |
| secondaryItemNum_01 | Byte | +12C |
| secondaryItemNum_02 | Byte | +12D |
| secondaryItemNum_03 | Byte | +12E |
| secondaryItemNum_04 | Byte | +12F |
| secondaryItemNum_05 | Byte | +130 |
| secondaryItemNum_06 | Byte | +131 |
| HpEstMax | Byte | +132 |
| MpEstMax | Byte | +133 |
| voiceType | Byte | +139 |

## [24] EquipMtrlSetParam  (records 4030240..4030242)

| Field | Type | Offset |
|---|---|---|
| materialId01 | 4 Bytes | +0 |
| materialId02 | 4 Bytes | +4 |
| materialId03 | 4 Bytes | +8 |
| materialId04 | 4 Bytes | +C |
| materialId05 | 4 Bytes | +10 |
| materialId06 | 4 Bytes | +14 |
| itemNum01 | Byte | +20 |
| itemNum02 | Byte | +21 |
| itemNum03 | Byte | +22 |
| itemNum04 | Byte | +23 |
| itemNum05 | Byte | +24 |
| itemNum06 | Byte | +25 |
| materialCate01 | Byte | +28 |
| materialCate02 | Byte | +29 |
| materialCate03 | Byte | +2A |
| materialCate04 | Byte | +2B |
| materialCate05 | Byte | +2C |
| materialCate06 | Byte | +2D |
| isDisableDispNum01 | Binary bit 0 | +30 |
| isDisableDispNum02 | Binary bit 1 | +30 |
| isDisableDispNum03 | Binary bit 2 | +30 |
| isDisableDispNum04 | Binary bit 3 | +30 |
| isDisableDispNum05 | Binary bit 4 | +30 |
| isDisableDispNum06 | Binary bit 5 | +30 |

## [25] FaceParam  (records 4030250..4030252)

| Field | Type | Offset |
|---|---|---|
| face_partsId | Byte | +0 |
| skin_color_R | Byte | +1 |
| skin_color_G | Byte | +2 |
| skin_color_B | Byte | +3 |
| skin_gloss | Byte | +4 |
| skin_pores | Byte | +5 |
| face_beard | Byte | +6 |
| face_aroundEye | Byte | +7 |
| face_aroundEyeColor_R | Byte | +8 |
| face_aroundEyeColor_G | Byte | +9 |
| face_aroundEyeColor_B | Byte | +A |
| face_cheek | Byte | +B |
| face_cheekColor_R | Byte | +C |
| face_cheekColor_G | Byte | +D |
| face_cheekColor_B | Byte | +E |
| face_eyeLine | Byte | +F |
| face_eyeLineColor_R | Byte | +10 |
| face_eyeLineColor_G | Byte | +11 |
| face_eyeLineColor_B | Byte | +12 |
| face_eyeShadowDown | Byte | +13 |
| face_eyeShadowDownColor_R | Byte | +14 |
| face_eyeShadowDownColor_G | Byte | +15 |
| face_eyeShadowDownColor_B | Byte | +16 |
| face_eyeShadowUp | Byte | +17 |
| face_eyeShadowUpColor_R | Byte | +18 |
| face_eyeShadowUpColor_G | Byte | +19 |
| face_eyeShadowUpColor_B | Byte | +1A |
| face_lip | Byte | +1B |
| face_lipColor_R | Byte | +1C |
| face_lipColor_G | Byte | +1D |
| face_lipColor_B | Byte | +1E |
| body_hair | Byte | +1F |
| body_hairColor_R | Byte | +20 |
| body_hairColor_G | Byte | +21 |
| body_hairColor_B | Byte | +22 |
| eye_partsId | Byte | +23 |
| eyeR_irisColor_R | Byte | +24 |
| eyeR_irisColor_G | Byte | +25 |
| eyeR_irisColor_B | Byte | +26 |
| eyeR_irisScale | Byte | +27 |
| eyeR_cataract | Byte | +28 |
| eyeR_cataractColor_R | Byte | +29 |
| eyeR_cataractColor_G | Byte | +2A |
| eyeR_cataractColor_B | Byte | +2B |
| eyeR_scleraColor_R | Byte | +2C |
| eyeR_scleraColor_G | Byte | +2D |
| eyeR_scleraColor_B | Byte | +2E |
| eyeR_irisDistance | Byte | +2F |
| eyeL_irisColor_R | Byte | +30 |
| eyeL_irisColor_G | Byte | +31 |
| eyeL_irisColor_B | Byte | +32 |
| eyeL_irisScale | Byte | +33 |
| eyeL_cataract | Byte | +34 |
| eyeL_cataractColor_R | Byte | +35 |
| eyeL_cataractColor_G | Byte | +36 |
| eyeL_cataractColor_B | Byte | +37 |
| eyeL_scleraColor_R | Byte | +38 |
| eyeL_scleraColor_G | Byte | +39 |
| eyeL_scleraColor_B | Byte | +3A |
| eyeL_irisDistance | Byte | +3B |
| hair_partsId | Byte | +3C |
| hair_color_R | Byte | +3D |
| hair_color_G | Byte | +3E |
| hair_color_B | Byte | +3F |
| hair_shininess | Byte | +40 |
| hair_rootBlack | Byte | +41 |
| hair_whiteDensity | Byte | +42 |
| beard_partsId | Byte | +43 |
| beard_color_R | Byte | +44 |
| beard_color_G | Byte | +45 |
| beard_color_B | Byte | +46 |
| beard_shininess | Byte | +47 |
| beard_rootBlack | Byte | +48 |
| beard_whiteDensity | Byte | +49 |
| eyebrow_partsId | Byte | +4A |
| eyebrow_color_R | Byte | +4B |
| eyebrow_color_G | Byte | +4C |
| eyebrow_color_B | Byte | +4D |
| eyebrow_shininess | Byte | +4E |
| eyebrow_rootBlack | Byte | +4F |
| eyebrow_whiteDensity | Byte | +50 |
| eyelash_partsId | Byte | +51 |
| eyelash_color_R | Byte | +52 |
| eyelash_color_G | Byte | +53 |
| eyelash_color_B | Byte | +54 |
| accessories_partsId | Byte | +55 |
| accessories_color_R | Byte | +56 |
| accessories_color_G | Byte | +57 |
| accessories_color_B | Byte | +58 |
| decal_partsId | Byte | +59 |
| decal_posX | Byte | +5A |
| decal_posY | Byte | +5B |
| decal_angle | Byte | +5C |
| decal_scale | Byte | +5D |
| decal_color_R | Byte | +5E |
| decal_color_G | Byte | +5F |
| decal_color_B | Byte | +60 |
| decal_gloss | Byte | +61 |
| decal_mirror | Byte | +62 |
| chrBodyScaleHead | Byte | +63 |
| chrBodyScaleBreast | Byte | +64 |
| chrBodyScaleAbdomen | Byte | +65 |
| chrBodyScaleRArm | Byte | +66 |
| chrBodyScaleRLeg | Byte | +67 |
| chrBodyScaleLArm | Byte | +68 |
| chrBodyScaleLLeg | Byte | +69 |
| burn_scar | Byte | +6A |
| override_eye_partsId | Binary bit 0 | +6B |
| override_eye_irisColor | Binary bit 1 | +6B |
| override_eye_cataract | Binary bit 2 | +6B |
| override_eye_cataractColor | Binary bit 3 | +6B |
| override_eye_scleraColor | Binary bit 4 | +6B |
| override_burn_scar | Binary bit 5 | +6B |
| age | Byte | +71 |
| gender | Byte | +72 |
| caricatureGeometry | Byte | +73 |
| caricatureTexture | Byte | +74 |
| faceGeoData00 | Byte | +75 |
| faceGeoData01 | Byte | +76 |
| faceGeoData02 | Byte | +77 |
| faceGeoData03 | Byte | +78 |
| faceGeoData04 | Byte | +79 |
| faceGeoData05 | Byte | +7A |
| faceGeoData06 | Byte | +7B |
| faceGeoData07 | Byte | +7C |
| faceGeoData08 | Byte | +7D |
| faceGeoData09 | Byte | +7E |
| faceGeoData10 | Byte | +7F |
| faceGeoData11 | Byte | +80 |
| faceGeoData12 | Byte | +81 |
| faceGeoData13 | Byte | +82 |
| faceGeoData14 | Byte | +83 |
| faceGeoData15 | Byte | +84 |
| faceGeoData16 | Byte | +85 |
| faceGeoData17 | Byte | +86 |
| faceGeoData18 | Byte | +87 |
| faceGeoData19 | Byte | +88 |
| faceGeoData20 | Byte | +89 |
| faceGeoData21 | Byte | +8A |
| faceGeoData22 | Byte | +8B |
| faceGeoData23 | Byte | +8C |
| faceGeoData24 | Byte | +8D |
| faceGeoData25 | Byte | +8E |
| faceGeoData26 | Byte | +8F |
| faceGeoData27 | Byte | +90 |
| faceGeoData28 | Byte | +91 |
| faceGeoData29 | Byte | +92 |
| faceGeoData30 | Byte | +93 |
| faceGeoData31 | Byte | +94 |
| faceGeoData32 | Byte | +95 |
| faceGeoData33 | Byte | +96 |
| faceGeoData34 | Byte | +97 |
| faceGeoData35 | Byte | +98 |
| faceGeoData36 | Byte | +99 |
| faceGeoData37 | Byte | +9A |
| faceGeoData38 | Byte | +9B |
| faceGeoData39 | Byte | +9C |
| faceGeoData40 | Byte | +9D |
| faceGeoData41 | Byte | +9E |
| faceGeoData42 | Byte | +9F |
| faceGeoData43 | Byte | +A0 |
| faceGeoData44 | Byte | +A1 |
| faceGeoData45 | Byte | +A2 |
| faceGeoData46 | Byte | +A3 |
| faceGeoData47 | Byte | +A4 |
| faceGeoData48 | Byte | +A5 |
| faceGeoData49 | Byte | +A6 |
| faceGeoData50 | Byte | +A7 |
| faceGeoData51 | Byte | +A8 |
| faceGeoData52 | Byte | +A9 |
| faceGeoData53 | Byte | +AA |
| faceGeoData54 | Byte | +AB |
| faceGeoData55 | Byte | +AC |
| faceGeoData56 | Byte | +AD |
| faceGeoData57 | Byte | +AE |
| faceGeoData58 | Byte | +AF |
| faceGeoData59 | Byte | +B0 |
| faceGeoData60 | Byte | +B1 |
| faceTexData00 | Byte | +B2 |
| faceTexData01 | Byte | +B3 |
| faceTexData02 | Byte | +B4 |
| faceTexData03 | Byte | +B5 |
| faceTexData04 | Byte | +B6 |
| faceTexData05 | Byte | +B7 |
| faceTexData06 | Byte | +B8 |
| faceTexData07 | Byte | +B9 |
| faceTexData08 | Byte | +BA |
| faceTexData09 | Byte | +BB |
| faceTexData10 | Byte | +BC |
| faceTexData11 | Byte | +BD |
| faceTexData12 | Byte | +BE |
| faceTexData13 | Byte | +BF |
| faceTexData14 | Byte | +C0 |
| faceTexData15 | Byte | +C1 |
| faceTexData16 | Byte | +C2 |
| faceTexData17 | Byte | +C3 |
| faceTexData18 | Byte | +C4 |
| faceTexData19 | Byte | +C5 |
| faceTexData20 | Byte | +C6 |
| faceTexData21 | Byte | +C7 |
| faceTexData22 | Byte | +C8 |
| faceTexData23 | Byte | +C9 |
| faceTexData24 | Byte | +CA |
| faceTexData25 | Byte | +CB |
| faceTexData26 | Byte | +CC |
| faceTexData27 | Byte | +CD |
| faceTexData28 | Byte | +CE |
| faceTexData29 | Byte | +CF |
| faceTexData30 | Byte | +D0 |
| faceTexData31 | Byte | +D1 |
| faceTexData32 | Byte | +D2 |
| faceTexData33 | Byte | +D3 |
| faceTexData34 | Byte | +D4 |
| faceTexData35 | Byte | +D5 |
| faceGeoAsymData00 | Byte | +D6 |
| faceGeoAsymData01 | Byte | +D7 |
| faceGeoAsymData02 | Byte | +D8 |
| faceGeoAsymData03 | Byte | +D9 |
| faceGeoAsymData04 | Byte | +DA |
| faceGeoAsymData05 | Byte | +DB |
| faceGeoAsymData06 | Byte | +DC |
| faceGeoAsymData07 | Byte | +DD |
| faceGeoAsymData08 | Byte | +DE |
| faceGeoAsymData09 | Byte | +DF |
| faceGeoAsymData10 | Byte | +E0 |
| faceGeoAsymData11 | Byte | +E1 |
| faceGeoAsymData12 | Byte | +E2 |
| faceGeoAsymData13 | Byte | +E3 |
| faceGeoAsymData14 | Byte | +E4 |
| faceGeoAsymData15 | Byte | +E5 |
| faceGeoAsymData16 | Byte | +E6 |
| faceGeoAsymData17 | Byte | +E7 |
| faceGeoAsymData18 | Byte | +E8 |
| faceGeoAsymData19 | Byte | +E9 |
| faceGeoAsymData20 | Byte | +EA |
| faceGeoAsymData21 | Byte | +EB |
| faceGeoAsymData22 | Byte | +EC |
| faceGeoAsymData23 | Byte | +ED |
| faceGeoAsymData24 | Byte | +EE |
| faceGeoAsymData25 | Byte | +EF |

## [26] FaceRangeParam  (records 4030260..4030262)

| Field | Type | Offset |
|---|---|---|
| face_partsId | Float | +0 |
| skin_color_R | Float | +4 |
| skin_color_G | Float | +8 |
| skin_color_B | Float | +C |
| skin_gloss | Float | +10 |
| skin_pores | Float | +14 |
| face_beard | Float | +18 |
| face_aroundEye | Float | +1C |
| face_aroundEyeColor_R | Float | +20 |
| face_aroundEyeColor_G | Float | +24 |
| face_aroundEyeColor_B | Float | +28 |
| face_cheek | Float | +2C |
| face_cheekColor_R | Float | +30 |
| face_cheekColor_G | Float | +34 |
| face_cheekColor_B | Float | +38 |
| face_eyeLine | Float | +3C |
| face_eyeLineColor_R | Float | +40 |
| face_eyeLineColor_G | Float | +44 |
| face_eyeLineColor_B | Float | +48 |
| face_eyeShadowDown | Float | +4C |
| face_eyeShadowDownColor_R | Float | +50 |
| face_eyeShadowDownColor_G | Float | +54 |
| face_eyeShadowDownColor_B | Float | +58 |
| face_eyeShadowUp | Float | +5C |
| face_eyeShadowUpColor_R | Float | +60 |
| face_eyeShadowUpColor_G | Float | +64 |
| face_eyeShadowUpColor_B | Float | +68 |
| face_lip | Float | +6C |
| face_lipColor_R | Float | +70 |
| face_lipColor_G | Float | +74 |
| face_lipColor_B | Float | +78 |
| body_hair | Float | +7C |
| body_hairColor_R | Float | +80 |
| body_hairColor_G | Float | +84 |
| body_hairColor_B | Float | +88 |
| eye_partsId | Float | +8C |
| eyeR_irisColor_R | Float | +90 |
| eyeR_irisColor_G | Float | +94 |
| eyeR_irisColor_B | Float | +98 |
| eyeR_irisScale | Float | +9C |
| eyeR_cataract | Float | +A0 |
| eyeR_cataractColor_R | Float | +A4 |
| eyeR_cataractColor_G | Float | +A8 |
| eyeR_cataractColor_B | Float | +AC |
| eyeR_scleraColor_R | Float | +B0 |
| eyeR_scleraColor_G | Float | +B4 |
| eyeR_scleraColor_B | Float | +B8 |
| eyeR_irisDistance | Float | +BC |
| eyeL_irisColor_R | Float | +C0 |
| eyeL_irisColor_G | Float | +C4 |
| eyeL_irisColor_B | Float | +C8 |
| eyeL_irisScale | Float | +CC |
| eyeL_cataract | Float | +D0 |
| eyeL_cataractColor_R | Float | +D4 |
| eyeL_cataractColor_G | Float | +D8 |
| eyeL_cataractColor_B | Float | +DC |
| eyeL_scleraColor_R | Float | +E0 |
| eyeL_scleraColor_G | Float | +E4 |
| eyeL_scleraColor_B | Float | +E8 |
| eyeL_irisDistance | Float | +EC |
| hair_partsId | Float | +F0 |
| hair_color_R | Float | +F4 |
| hair_color_G | Float | +F8 |
| hair_color_B | Float | +FC |
| hair_shininess | Float | +100 |
| hair_rootBlack | Float | +104 |
| hair_whiteDensity | Float | +108 |
| beard_partsId | Float | +10C |
| beard_color_R | Float | +110 |
| beard_color_G | Float | +114 |
| beard_color_B | Float | +118 |
| beard_shininess | Float | +11C |
| beard_rootBlack | Float | +120 |
| beard_whiteDensity | Float | +124 |
| eyebrow_partsId | Float | +128 |
| eyebrow_color_R | Float | +12C |
| eyebrow_color_G | Float | +130 |
| eyebrow_color_B | Float | +134 |
| eyebrow_shininess | Float | +138 |
| eyebrow_rootBlack | Float | +13C |
| eyebrow_whiteDensity | Float | +140 |
| eyelash_partsId | Float | +144 |
| eyelash_color_R | Float | +148 |
| eyelash_color_G | Float | +14C |
| eyelash_color_B | Float | +150 |
| accessories_partsId | Float | +154 |
| accessories_color_R | Float | +158 |
| accessories_color_G | Float | +15C |
| accessories_color_B | Float | +160 |
| decal_partsId | Float | +164 |
| decal_posX | Float | +168 |
| decal_posY | Float | +16C |
| decal_angle | Float | +170 |
| decal_scale | Float | +174 |
| decal_color_R | Float | +178 |
| decal_color_G | Float | +17C |
| decal_color_B | Float | +180 |
| decal_gloss | Float | +184 |
| decal_mirror | Float | +188 |
| chrBodyScaleHead | Float | +18C |
| chrBodyScaleBreast | Float | +190 |
| chrBodyScaleAbdomen | Float | +194 |
| chrBodyScaleArm | Float | +198 |
| chrBodyScaleLeg | Float | +19C |
| age | Float | +1A0 |
| gender | Float | +1A4 |
| caricatureGeometry | Float | +1A8 |
| caricatureTexture | Float | +1AC |
| faceGeoData00 | Float | +1B0 |
| faceGeoData01 | Float | +1B4 |
| faceGeoData02 | Float | +1B8 |
| faceGeoData03 | Float | +1BC |
| faceGeoData04 | Float | +1C0 |
| faceGeoData05 | Float | +1C4 |
| faceGeoData06 | Float | +1C8 |
| faceGeoData07 | Float | +1CC |
| faceGeoData08 | Float | +1D0 |
| faceGeoData09 | Float | +1D4 |
| faceGeoData10 | Float | +1D8 |
| faceGeoData11 | Float | +1DC |
| faceGeoData12 | Float | +1E0 |
| faceGeoData13 | Float | +1E4 |
| faceGeoData14 | Float | +1E8 |
| faceGeoData15 | Float | +1EC |
| faceGeoData16 | Float | +1F0 |
| faceGeoData17 | Float | +1F4 |
| faceGeoData18 | Float | +1F8 |
| faceGeoData19 | Float | +1FC |
| faceGeoData20 | Float | +200 |
| faceGeoData21 | Float | +204 |
| faceGeoData22 | Float | +208 |
| faceGeoData23 | Float | +20C |
| faceGeoData24 | Float | +210 |
| faceGeoData25 | Float | +214 |
| faceGeoData26 | Float | +218 |
| faceGeoData27 | Float | +21C |
| faceGeoData28 | Float | +220 |
| faceGeoData29 | Float | +224 |
| faceGeoData30 | Float | +228 |
| faceGeoData31 | Float | +22C |
| faceGeoData32 | Float | +230 |
| faceGeoData33 | Float | +234 |
| faceGeoData34 | Float | +238 |
| faceGeoData35 | Float | +23C |
| faceGeoData36 | Float | +240 |
| faceGeoData37 | Float | +244 |
| faceGeoData38 | Float | +248 |
| faceGeoData39 | Float | +24C |
| faceGeoData40 | Float | +250 |
| faceGeoData41 | Float | +254 |
| faceGeoData42 | Float | +258 |
| faceGeoData43 | Float | +25C |
| faceGeoData44 | Float | +260 |
| faceGeoData45 | Float | +264 |
| faceGeoData46 | Float | +268 |
| faceGeoData47 | Float | +26C |
| faceGeoData48 | Float | +270 |
| faceGeoData49 | Float | +274 |
| faceGeoData50 | Float | +278 |
| faceGeoData51 | Float | +27C |
| faceGeoData52 | Float | +280 |
| faceGeoData53 | Float | +284 |
| faceGeoData54 | Float | +288 |
| faceGeoData55 | Float | +28C |
| faceGeoData56 | Float | +290 |
| faceGeoData57 | Float | +294 |
| faceGeoData58 | Float | +298 |
| faceGeoData59 | Float | +29C |
| faceGeoData60 | Float | +2A0 |
| faceTexData00 | Float | +2A4 |
| faceTexData01 | Float | +2A8 |
| faceTexData02 | Float | +2AC |
| faceTexData03 | Float | +2B0 |
| faceTexData04 | Float | +2B4 |
| faceTexData05 | Float | +2B8 |
| faceTexData06 | Float | +2BC |
| faceTexData07 | Float | +2C0 |
| faceTexData08 | Float | +2C4 |
| faceTexData09 | Float | +2C8 |
| faceTexData10 | Float | +2CC |
| faceTexData11 | Float | +2D0 |
| faceTexData12 | Float | +2D4 |
| faceTexData13 | Float | +2D8 |
| faceTexData14 | Float | +2DC |
| faceTexData15 | Float | +2E0 |
| faceTexData16 | Float | +2E4 |
| faceTexData17 | Float | +2E8 |
| faceTexData18 | Float | +2EC |
| faceTexData19 | Float | +2F0 |
| faceTexData20 | Float | +2F4 |
| faceTexData21 | Float | +2F8 |
| faceTexData22 | Float | +2FC |
| faceTexData23 | Float | +300 |
| faceTexData24 | Float | +304 |
| faceTexData25 | Float | +308 |
| faceTexData26 | Float | +30C |
| faceTexData27 | Float | +310 |
| faceTexData28 | Float | +314 |
| faceTexData29 | Float | +318 |
| faceTexData30 | Float | +31C |
| faceTexData31 | Float | +320 |
| faceTexData32 | Float | +324 |
| faceTexData33 | Float | +328 |
| faceTexData34 | Float | +32C |
| faceTexData35 | Float | +330 |
| burn_scar | Float | +334 |

## [27] ShopLineupParam  (records 4030270..4030272)

| Field | Type | Offset |
|---|---|---|
| equipId | 4 Bytes | +0 |
| value | 4 Bytes | +4 |
| mtrlId | 4 Bytes | +8 |
| eventFlag_forStock | 4 Bytes | +C |
| eventFlag_forRelease | 4 Bytes | +10 |
| sellQuantity | 2 Bytes | +14 |
| equipType | Byte | +17 |
| costType | Byte | +18 |
| setNum | 2 Bytes | +1A |
| value_Add | 4 Bytes | +1C |
| value_Magnification | Float | +20 |
| iconId | 4 Bytes | +24 |
| nameMsgId | 4 Bytes | +28 |
| menuTitleMsgId | 4 Bytes | +2C |
| menuIconId | 2 Bytes | +30 |

## [28] ShopLineupParam_Recipe  (records 4030280..4030282)

| Field | Type | Offset |
|---|---|---|
| equipId | 4 Bytes | +0 |
| value | 4 Bytes | +4 |
| mtrlId | 4 Bytes | +8 |
| eventFlag_forStock | 4 Bytes | +C |
| eventFlag_forRelease | 4 Bytes | +10 |
| sellQuantity | 2 Bytes | +14 |
| equipType | Byte | +17 |
| costType | Byte | +18 |
| setNum | 2 Bytes | +1A |
| value_Add | 4 Bytes | +1C |
| value_Magnification | Float | +20 |
| iconId | 4 Bytes | +24 |
| nameMsgId | 4 Bytes | +28 |
| menuTitleMsgId | 4 Bytes | +2C |
| menuIconId | 2 Bytes | +30 |

## [29] GameAreaParam  (records 4030290..4030292)

| Field | Type | Offset |
|---|---|---|
| disableParam_NT | Binary bit 0 | +0 |
| bonusSoul_single | 4 Bytes | +4 |
| bonusSoul_multi | 4 Bytes | +8 |
| humanityPointCountFlagIdTop | 4 Bytes | +C |
| humanityDropPoint1 | 2 Bytes | +10 |
| humanityDropPoint2 | 2 Bytes | +12 |
| humanityDropPoint3 | 2 Bytes | +14 |
| humanityDropPoint4 | 2 Bytes | +16 |
| humanityDropPoint5 | 2 Bytes | +18 |
| humanityDropPoint6 | 2 Bytes | +1A |
| humanityDropPoint7 | 2 Bytes | +1C |
| humanityDropPoint8 | 2 Bytes | +1E |
| humanityDropPoint9 | 2 Bytes | +20 |
| humanityDropPoint10 | 2 Bytes | +22 |
| soloBreakInPoint_Min | 4 Bytes | +24 |
| soloBreakInPoint_Max | 4 Bytes | +28 |
| defeatBossFlagId_forSignAimList | 4 Bytes | +2C |
| displayAimFlagId | 4 Bytes | +30 |
| foundBossFlagId | 4 Bytes | +34 |
| foundBossTextId | 4 Bytes | +38 |
| notFindBossTextId | 4 Bytes | +3C |
| bossChallengeFlagId | 4 Bytes | +40 |
| defeatBossFlagId | 4 Bytes | +44 |
| bossPosX | Float | +48 |
| bossPosY | Float | +4C |
| bossPosZ | Float | +50 |
| bossMapAreaNo | Byte | +54 |
| bossMapBlockNo | Byte | +55 |
| bossMapMapNo | Byte | +56 |

## [30] CalcCorrectGraph  (records 4030300..4030302)

| Field | Type | Offset |
|---|---|---|
| stageMaxVal0 | Float | +0 |
| stageMaxVal1 | Float | +4 |
| stageMaxVal2 | Float | +8 |
| stageMaxVal3 | Float | +C |
| stageMaxVal4 | Float | +10 |
| stageMaxGrowVal0 | Float | +14 |
| stageMaxGrowVal1 | Float | +18 |
| stageMaxGrowVal2 | Float | +1C |
| stageMaxGrowVal3 | Float | +20 |
| stageMaxGrowVal4 | Float | +24 |
| adjPt_maxGrowVal0 | Float | +28 |
| adjPt_maxGrowVal1 | Float | +2C |
| adjPt_maxGrowVal2 | Float | +30 |
| adjPt_maxGrowVal3 | Float | +34 |
| adjPt_maxGrowVal4 | Float | +38 |
| init_inclination_soul | Float | +3C |
| adjustment_value | Float | +40 |
| boundry_inclination_soul | Float | +44 |
| boundry_value | Float | +48 |

## [31] LockCamParam  (records 4030310..4030312)

| Field | Type | Offset |
|---|---|---|
| camDistTarget | Float | +0 |
| rotRangeMinX | Float | +4 |
| lockRotXShiftRatio | Float | +8 |
| chrOrgOffset_Y | Float | +C |
| chrLockRangeMaxRadius | Float | +10 |
| camFovY | Float | +14 |
| chrLockRangeMaxRadius_forD | Float | +18 |
| chrLockRangeMaxRadius_forPD | Float | +1C |
| closeMaxHeight | Float | +20 |
| closeMinHeight | Float | +24 |
| closeAngRange | Float | +28 |
| closeMaxRadius | Float | +2C |
| closeMaxRadius_forD | Float | +30 |
| closeMaxRadius_forPD | Float | +34 |
| bulletMaxRadius | Float | +38 |
| bulletMaxRadius_forD | Float | +3C |
| bulletMaxRadius_forPD | Float | +40 |
| bulletAngRange | Float | +44 |
| lockTgtKeepTime | Float | +48 |
| chrTransChaseRateForNormal | Float | +4C |

## [32] ObjActParam  (records 4030320..4030322)

| Field | Type | Offset |
|---|---|---|
| actionEnableMsgId | 4 Bytes | +0 |
| actionFailedMsgId | 4 Bytes | +4 |
| spQualifiedPassEventFlag | 4 Bytes | +8 |
| playerAnimId | 4 Bytes | +C |
| chrAnimId | 4 Bytes | +10 |
| validDist | 2 Bytes | +14 |
| spQualifiedId | 2 Bytes | +16 |
| spQualifiedId2 | 2 Bytes | +18 |
| objDummyId | Byte | +1A |
| isEventKickSync | Byte | +1B |
| objAnimId | 4 Bytes | +1C |
| validPlayerAngle | Byte | +20 |
| spQualifiedType | Byte | +21 |
| spQualifiedType2 | Byte | +22 |
| validObjAngle | Byte | +23 |
| chrSorbType | Byte | +24 |
| eventKickTiming | Byte | +25 |
| actionButtonParamId | 4 Bytes | +28 |
| enableTreasureDelaySec | Float | +2C |
| preActionSfxDmypolyId | 4 Bytes | +30 |
| preActionSfxId | 4 Bytes | +34 |

## [33] HitMtrlParam  (records 4030330..4030332)

| Field | Type | Offset |
|---|---|---|
| aiVolumeRate | Float | +0 |
| spEffectIdOnHit0 | 4 Bytes | +4 |
| spEffectIdOnHit1 | 4 Bytes | +8 |
| footEffectHeightType | Binary bit 0 | +C |
| footEffectHeightType | Binary bit 1 | +C |
| footEffectDirType | Binary bit 2 | +C |
| footEffectDirType | Binary bit 3 | +C |
| floorHeightType | Binary bit 4 | +C |
| floorHeightType | Binary bit 5 | +C |
| disableFallDamage | Binary bit 6 | +C |
| isHardnessForSoundReverb | Binary bit 7 | +C |
| hardnessType | Byte | +D |
| spEffectIdOnHit0_ClearCount_2 | 4 Bytes | +14 |
| spEffectIdOnHit0_ClearCount_3 | 4 Bytes | +18 |
| spEffectIdOnHit0_ClearCount_4 | 4 Bytes | +1C |
| spEffectIdOnHit0_ClearCount_5 | 4 Bytes | +20 |
| spEffectIdOnHit0_ClearCount_6 | 4 Bytes | +24 |
| spEffectIdOnHit0_ClearCount_7 | 4 Bytes | +28 |
| spEffectIdOnHit0_ClearCount_8 | 4 Bytes | +2C |
| spEffectIdOnHit1_ClearCount_2 | 4 Bytes | +30 |
| spEffectIdOnHit1_ClearCount_3 | 4 Bytes | +34 |
| spEffectIdOnHit1_ClearCount_4 | 4 Bytes | +38 |
| spEffectIdOnHit1_ClearCount_5 | 4 Bytes | +3C |
| spEffectIdOnHit1_ClearCount_6 | 4 Bytes | +40 |
| spEffectIdOnHit1_ClearCount_7 | 4 Bytes | +44 |
| spEffectIdOnHit1_ClearCount_8 | 4 Bytes | +48 |
| replaceMateiralId_Rain | 2 Bytes | +4C |
| spEffectId_forWet00 | 4 Bytes | +50 |
| spEffectId_forWet01 | 4 Bytes | +54 |
| spEffectId_forWet02 | 4 Bytes | +58 |
| spEffectId_forWet03 | 4 Bytes | +5C |
| spEffectId_forWet04 | 4 Bytes | +60 |

## [34] KnockBackParam  (records 4030340..4030342)

| Field | Type | Offset |
|---|---|---|
| damage_Min_ContTime | Float | +0 |
| damage_S_ContTime | Float | +4 |
| damage_M_ContTime | Float | +8 |
| damage_L_ContTime | Float | +C |
| damage_BlowS_ContTime | Float | +10 |
| damage_BlowM_ContTime | Float | +14 |
| damage_Strike_ContTime | Float | +18 |
| damage_Uppercut_ContTime | Float | +1C |
| damage_Push_ContTime | Float | +20 |
| damage_Breath_ContTime | Float | +24 |
| damage_HeadShot_ContTime | Float | +28 |
| guard_S_ContTime | Float | +2C |
| guard_L_ContTime | Float | +30 |
| guard_LL_ContTime | Float | +34 |
| guardBrake_ContTime | Float | +38 |
| damage_Min_DecTime | Float | +3C |
| damage_S_DecTime | Float | +40 |
| damage_M_DecTime | Float | +44 |
| damage_L_DecTime | Float | +48 |
| damage_BlowS_DecTime | Float | +4C |
| damage_BlowM_DecTime | Float | +50 |
| damage_Strike_DecTime | Float | +54 |
| damage_Uppercut_DecTime | Float | +58 |
| damage_Push_DecTime | Float | +5C |
| damage_Breath_DecTime | Float | +60 |
| damage_HeadShot_DecTime | Float | +64 |
| guard_S_DecTime | Float | +68 |
| guard_L_DecTime | Float | +6C |
| guard_LL_DecTime | Float | +70 |
| guardBrake_DecTime | Float | +74 |

## [35] DecalParam  (records 4030350..4030352)

| Field | Type | Offset |
|---|---|---|
| textureId | 4 Bytes | +0 |
| dmypolyId | 4 Bytes | +4 |
| pitchAngle | Float | +8 |
| yawAngle | Float | +C |
| nearDistance | Float | +10 |
| farDistance | Float | +14 |
| nearSize | Float | +18 |
| farSize | Float | +1C |
| maskSpeffectId | 4 Bytes | +20 |
| replaceTextureId_byMaterial | Binary bit 4 | +24 |
| dmypolyCategory | Binary bit 5 | +24 |
| dmypolyCategory | Binary bit 6 | +24 |
| useDeferredDecal | Binary bit 3 | +25 |
| usePaintDecal | Binary bit 4 | +25 |
| bloodTypeEnable | Binary bit 5 | +25 |
| bUseNormal | Binary bit 6 | +25 |
| usePom | Binary bit 1 | +26 |
| useEmissive | Binary bit 2 | +26 |
| putVertical | Binary bit 3 | +26 |
| randomSizeMin | 2 Bytes | +28 |
| randomSizeMax | 2 Bytes | +2A |
| randomRollMin | Float | +2C |
| randomRollMax | Float | +30 |
| randomPitchMin | Float | +34 |
| randomPitchMax | Float | +38 |
| randomYawMin | Float | +3C |
| randomYawMax | Float | +40 |
| pomHightScale | Float | +44 |
| pomSampleMin | Byte | +48 |
| pomSampleMax | Byte | +49 |
| blendMode | Byte | +4A |
| appearDirType | Byte | +4B |
| emissiveValueBegin | Float | +4C |
| emissiveValueEnd | Float | +50 |
| emissiveTime | Float | +54 |
| bIntpEnable | Byte | +58 |
| intpIntervalDist | Float | +5C |
| beginIntpTextureId | 4 Bytes | +60 |
| endIntpTextureId | 4 Bytes | +64 |
| appearSfxId | 4 Bytes | +68 |
| appearSfxOffsetPos | Float | +6C |
| maskTextureId | 4 Bytes | +70 |
| diffuseTextureId | 4 Bytes | +74 |
| reflecTextureId | 4 Bytes | +78 |
| maskScale | Float | +7C |
| normalTextureId | 4 Bytes | +80 |
| heightTextureId | 4 Bytes | +84 |
| emissiveTextureId | 4 Bytes | +88 |
| diffuseColorR | Byte | +8C |
| diffuseColorG | Byte | +8D |
| diffuseColorB | Byte | +8E |
| reflecColorR | Byte | +90 |
| reflecColorG | Byte | +91 |
| reflecColorB | Byte | +92 |
| bLifeEnable | Byte | +93 |
| siniScale | Float | +94 |
| lifeTimeSec | Float | +98 |
| fadeOutTimeSec | Float | +9C |
| priority | 2 Bytes | +A0 |
| bDistThinOutEnable | Byte | +A2 |
| bAlignedTexRandomVariationEnable | Byte | +A3 |
| distThinOutCheckDist | Float | +A4 |
| distThinOutCheckAngleDeg | Float | +A8 |
| distThinOutMaxNum | Byte | +AC |
| distThinOutCheckNum | Byte | +AD |
| delayAppearFrame | 2 Bytes | +AE |
| randVaria_Diffuse | Binary bit 0 | +B0 |
| randVaria_Diffuse | Binary bit 1 | +B0 |
| randVaria_Diffuse | Binary bit 2 | +B0 |
| randVaria_Diffuse | Binary bit 3 | +B0 |
| randVaria_Mask | Binary bit 4 | +B0 |
| randVaria_Mask | Binary bit 5 | +B0 |
| randVaria_Mask | Binary bit 6 | +B0 |
| randVaria_Mask | Binary bit 7 | +B0 |
| randVaria_Reflec | Binary bit 0 | +B1 |
| randVaria_Reflec | Binary bit 1 | +B1 |
| randVaria_Reflec | Binary bit 2 | +B1 |
| randVaria_Reflec | Binary bit 3 | +B1 |
| randVaria_Normal | Binary bit 0 | +B2 |
| randVaria_Normal | Binary bit 1 | +B2 |
| randVaria_Normal | Binary bit 2 | +B2 |
| randVaria_Normal | Binary bit 3 | +B2 |
| randVaria_Height | Binary bit 4 | +B2 |
| randVaria_Height | Binary bit 5 | +B2 |
| randVaria_Height | Binary bit 6 | +B2 |
| randVaria_Height | Binary bit 7 | +B2 |
| randVaria_Emissive | Binary bit 0 | +B3 |
| randVaria_Emissive | Binary bit 1 | +B3 |
| randVaria_Emissive | Binary bit 2 | +B3 |
| randVaria_Emissive | Binary bit 3 | +B3 |
| fadeInTimeSec | Float | +B4 |
| thinOutOverlapMultiRadius | Float | +B8 |
| thinOutNeighborAddRadius | Float | +BC |
| thinOutOverlapLimitNum | 4 Bytes | +C0 |
| thinOutNeighborLimitNum | 4 Bytes | +C4 |
| thinOutMode | Byte | +C8 |
| emissiveColorR | Byte | +C9 |
| emissiveColorG | Byte | +CA |
| emissiveColorB | Byte | +CB |
| maxDecalSfxCreatableSlopeAngleDeg | Float | +CC |

## [36] ActionButtonParam  (records 4030360..4030362)

| Field | Type | Offset |
|---|---|---|
| regionType | Byte | +0 |
| category | Byte | +1 |
| dummyPoly1 | 4 Bytes | +4 |
| dummyPoly2 | 4 Bytes | +8 |
| radius | Float | +C |
| angle | 4 Bytes | +10 |
| depth | Float | +14 |
| width | Float | +18 |
| height | Float | +1C |
| baseHeightOffset | Float | +20 |
| angleCheckType | Byte | +24 |
| allowAngle | 4 Bytes | +28 |
| spotDummyPoly | 4 Bytes | +2C |
| textBoxType | Byte | +30 |
| isInvalidForRide | Binary bit 1 | +33 |
| isGrayoutForRide | Binary bit 2 | +33 |
| isInvalidForCrouching | Binary bit 3 | +33 |
| isGrayoutForCrouching | Binary bit 4 | +33 |
| textId | 4 Bytes | +34 |
| invalidFlag | 4 Bytes | +38 |
| grayoutFlag | 4 Bytes | +3C |
| overrideActionButtonIdForRide | 4 Bytes | +40 |
| execInvalidTime | Float | +44 |

## [37] AiSoundParam  (records 4030370..4030372)

| Field | Type | Offset |
|---|---|---|
| radius | Float | +0 |
| lifeFrame | Float | +4 |
| bSpEffectEnable | Byte | +8 |
| type | Byte | +9 |
| opposeTarget | Binary bit 0 | +A |
| friendlyTarget | Binary bit 1 | +A |
| selfTarget | Binary bit 2 | +A |
| disableOnTargetPCompany | Binary bit 3 | +A |
| rank | Byte | +A |
| forgetTime | Float | +B |
| priority | 4 Bytes | +F |
| soundBehaviorId | 4 Bytes | +13 |
| aiSoundLevel | Byte | +17 |
| replaningState | Byte | +18 |

## [38] PlayRegionParam  (records 4030380..4030382)

| Field | Type | Offset |
|---|---|---|
| disableParam_NT | Binary bit 0 | +0 |
| matchAreaId | 4 Bytes | +4 |
| multiPlayStartLimitEventFlagId | 4 Bytes | +8 |
| otherDisableDistance | Float | +C |
| pcPositionSaveLimitEventFlagId | 4 Bytes | +10 |
| bossAreaId | 4 Bytes | +14 |
| cultNpcWhiteGhostEntityId_byFree | 2 Bytes | +18 |
| bMapGuradianRegion | Byte | +1A |
| bYellowCostumeRegion | Binary bit 0 | +1B |
| multiPlayStartLimitEventFlagId_targetFlagState | Binary bit 1 | +1B |
| breakInLimitEventFlagId_1_targetFlagState | Binary bit 2 | +1B |
| whiteSignLimitEventFlagId_1_targetFlagState | Binary bit 3 | +1B |
| redSignLimitEventFlagId_1_targetFlagState | Binary bit 4 | +1B |
| breakInLimitEventFlagId_2_targetFlagState | Binary bit 5 | +1B |
| breakInLimitEventFlagId_3_targetFlagState | Binary bit 6 | +1B |
| whiteSignLimitEventFlagId_2_targetFlagState | Binary bit 7 | +1B |
| warpItemUsePermitBonfireId_1 | 4 Bytes | +1C |
| warpItemUsePermitBonfireId_2 | 4 Bytes | +20 |
| warpItemUsePermitBonfireId_3 | 4 Bytes | +24 |
| warpItemUsePermitBonfireId_4 | 4 Bytes | +28 |
| warpItemUsePermitBonfireId_5 | 4 Bytes | +2C |
| warpItemProhibitionEventFlagId_1 | 4 Bytes | +30 |
| warpItemProhibitionEventFlagId_2 | 4 Bytes | +34 |
| warpItemProhibitionEventFlagId_3 | 4 Bytes | +38 |
| warpItemProhibitionEventFlagId_4 | 4 Bytes | +3C |
| warpItemProhibitionEventFlagId_5 | 4 Bytes | +40 |
| enableBloodstain | Binary bit 0 | +44 |
| enableBloodMessage | Binary bit 1 | +44 |
| enableGhost | Binary bit 2 | +44 |
| dispMask00 | Binary bit 3 | +44 |
| dispMask01 | Binary bit 4 | +44 |
| whiteSignLimitEventFlagId_3_targetFlagState | Binary bit 5 | +44 |
| redSignLimitEventFlagId_2_targetFlagState | Binary bit 6 | +44 |
| redSignLimitEventFlagId_3_targetFlagState | Binary bit 7 | +44 |
| isAutoIntrudePoint | Binary bit 0 | +45 |
| multiPlayHASHostLimitEventFlagId | 4 Bytes | +48 |
| otherMaxDistance | Float | +4C |
| signPuddleOpenEventFlagId | 4 Bytes | +50 |
| areaNo | Byte | +54 |
| gridXNo | Byte | +55 |
| gridZNo | Byte | +56 |
| posX | Float | +58 |
| posY | Float | +5C |
| posZ | Float | +60 |
| breakInLimitEventFlagId_1 | 4 Bytes | +64 |
| whiteSignLimitEventFlagId_1 | 4 Bytes | +68 |
| matchAreaSignCreateLimitEventFlagId | 4 Bytes | +6C |
| signAimId_1 | 4 Bytes | +70 |
| signAimId_2 | 4 Bytes | +74 |
| signAimId_3 | 4 Bytes | +78 |
| signAimId_4 | 4 Bytes | +7C |
| signAimId_5 | 4 Bytes | +80 |
| signAimId_6 | 4 Bytes | +84 |
| signAimId_7 | 4 Bytes | +88 |
| signAimId_8 | 4 Bytes | +8C |
| redSignLimitEventFlagId_1 | 4 Bytes | +90 |
| breakInLimitEventFlagId_2 | 4 Bytes | +94 |
| breakInLimitEventFlagId_3 | 4 Bytes | +98 |
| whiteSignLimitEventFlagId_2 | 4 Bytes | +9C |
| whiteSignLimitEventFlagId_3 | 4 Bytes | +A0 |
| redSignLimitEventFlagId_2 | 4 Bytes | +A4 |
| redSignLimitEventFlagId_3 | 4 Bytes | +A8 |
| bossId_1 | 4 Bytes | +AC |
| bossId_2 | 4 Bytes | +B0 |
| bossId_3 | 4 Bytes | +B4 |
| bossId_4 | 4 Bytes | +B8 |
| bossId_5 | 4 Bytes | +BC |
| bossId_6 | 4 Bytes | +C0 |
| bossId_7 | 4 Bytes | +C4 |
| bossId_8 | 4 Bytes | +C8 |
| bossId_9 | 4 Bytes | +CC |
| bossId_10 | 4 Bytes | +D0 |
| bossId_11 | 4 Bytes | +D4 |
| bossId_12 | 4 Bytes | +D8 |
| bossId_13 | 4 Bytes | +DC |
| bossId_14 | 4 Bytes | +E0 |
| bossId_15 | 4 Bytes | +E4 |
| bossId_16 | 4 Bytes | +E8 |
| mapMenuUnlockEventId | 4 Bytes | +EC |

## [39] NetworkAreaParam  (records 4030390..4030392)

| Field | Type | Offset |
|---|---|---|
| cellSizeX | Float | +0 |
| cellSizeY | Float | +4 |
| cellSizeZ | Float | +8 |
| cellOffsetX | Float | +C |
| cellOffsetY | Float | +10 |
| cellOffsetZ | Float | +14 |
| enableBloodstain | Binary bit 0 | +18 |
| enableBloodMessage | Binary bit 1 | +18 |
| enableGhost | Binary bit 2 | +18 |
| enableMultiPlay | Binary bit 3 | +18 |
| enableRingSearch | Binary bit 4 | +18 |
| enableBreakInSearch | Binary bit 5 | +18 |

## [40] NetworkParam  (records 4030400..4030402)

| Field | Type | Offset |
|---|---|---|
| signVerticalOffset | Float | +0 |
| maxSignPosCorrectionRange | Float | +4 |
| summonTimeoutTime | Float | +8 |
| signPuddleActiveMessageIntervalSec | Float | +10 |
| keyGuideHeight | Float | +14 |
| reloadSignIntervalTime1 | Float | +18 |
| reloadSignIntervalTime2 | Float | +1C |
| reloadSignTotalCount | 4 Bytes | +20 |
| reloadSignCellCount | 4 Bytes | +24 |
| updateSignIntervalTime | Float | +28 |
| basicExclusiveRange | Float | +2C |
| basicExclusiveHeight | Float | +30 |
| previewChrWaitingTime | Float | +34 |
| signVisibleRange | Float | +38 |
| cellGroupHorizontalRange | 4 Bytes | +3C |
| cellGroupTopRange | 4 Bytes | +40 |
| cellGroupBottomRange | 4 Bytes | +44 |
| minWhitePhantomLimitTimeScale | Float | +48 |
| minSmallPhantomLimitTimeScale | Float | +4C |
| whiteKeywordLimitTimeScale | Float | +50 |
| smallKeywordLimitTimeScale | Float | +54 |
| blackKeywordLimitTimeScale | Float | +58 |
| dragonKeywordLimitTimeScale | Float | +5C |
| singGetMax | 4 Bytes | +60 |
| signDownloadSpan | Float | +64 |
| signUpdateSpan | Float | +68 |
| maxBreakInTargetListCount | 4 Bytes | +70 |
| breakInRequestIntervalTimeSec | Float | +74 |
| breakInRequestTimeOutSec | Float | +78 |
| keyGuideRange | Float | +80 |
| keyGuideHeight | Float | +84 |
| reloadSignTotalCount | 4 Bytes | +88 |
| reloadNewSignCellCount | 4 Bytes | +8C |
| reloadRandomSignCellCount | 4 Bytes | +90 |
| maxSignTotalCount | 4 Bytes | +94 |
| maxSignCellCount | 4 Bytes | +98 |
| basicExclusiveRange | Float | +9C |
| basicExclusiveHeight | Float | +A0 |
| signVisibleRange | Float | +A4 |
| maxWriteSignCount | 4 Bytes | +A8 |
| maxReadSignCount | 4 Bytes | +AC |
| reloadSignIntervalTime | Float | +B0 |
| cellGroupHorizontalRange | 4 Bytes | +B4 |
| cellGroupTopRange | 4 Bytes | +B8 |
| cellGroupBottomRange | 4 Bytes | +BC |
| lifeTime | 4 Bytes | +C0 |
| downloadSpan | Float | +C4 |
| downloadEvaluationSpan | Float | +C8 |
| deadingGhostStartPosThreshold | Float | +D0 |
| keyGuideHeight | Float | +D4 |
| keyGuideRangePlayer | Float | +D8 |
| keyGuideHeightPlayer | Float | +DC |
| reloadSignTotalCount | 4 Bytes | +E0 |
| reloadSignCellCount | 4 Bytes | +E4 |
| maxSignTotalCount | 4 Bytes | +E8 |
| maxSignCellCount | 4 Bytes | +EC |
| reloadSignIntervalTime | Float | +F0 |
| signVisibleRange | Float | +F4 |
| basicExclusiveRange | Float | +F8 |
| basicExclusiveHeight | Float | +FC |
| cellGroupHorizontalRange | 4 Bytes | +100 |
| cellGroupTopRange | 4 Bytes | +104 |
| cellGroupBottomRange | 4 Bytes | +108 |
| lifeTime | 4 Bytes | +10C |
| recordDeadingGhostTotalTime | Float | +110 |
| recordDeadingGhostMinTime | Float | +114 |
| downloadSpan | Float | +118 |
| statueCreatableDistance | Float | +11C |
| reloadGhostTotalCount | 4 Bytes | +120 |
| reloadGhostCellCount | 4 Bytes | +124 |
| maxGhostTotalCount | 4 Bytes | +128 |
| distanceOfBeginRecordVersus | Float | +12C |
| distanceOfEndRecordVersus | Float | +130 |
| updateWanderGhostIntervalTime | Float | +134 |
| updateVersusGhostIntervalTime | Float | +138 |
| recordWanderingGhostTime | Float | +13C |
| recordWanderingGhostMinTime | Float | +140 |
| updateBonfireGhostIntervalTime | Float | +144 |
| replayGhostRangeOnView | Float | +148 |
| replayGhostRangeOutView | Float | +14C |
| replayBonfireGhostTime | Float | +150 |
| minBonfireGhostValidRange | Float | +154 |
| maxBonfireGhostValidRange | Float | +158 |
| minReplayIntervalTime | Float | +15C |
| maxReplayIntervalTime | Float | +160 |
| reloadGhostIntervalTime | Float | +164 |
| cellGroupHorizontalRange | 4 Bytes | +168 |
| cellGroupTopRange | 4 Bytes | +16C |
| replayBonfirePhantomParamIdForCodename | 4 Bytes | +170 |
| replayBonfireModeRange | Float | +174 |
| replayBonfirePhantomParamId | 4 Bytes | +178 |
| reloadVisitListCoolTime | Float | +180 |
| maxCoopBlueSummonCount | 4 Bytes | +184 |
| maxBellGuardSummonCount | 4 Bytes | +188 |
| maxVisitListCount | 4 Bytes | +18C |
| reloadSearch_CoopBlue_Min | Float | +190 |
| reloadSearch_CoopBlue_Max | Float | +194 |
| reloadSearch_BellGuard_Min | Float | +198 |
| reloadSearch_BellGuard_Max | Float | +19C |
| reloadSearch_RatKing_Min | Float | +1A0 |
| reloadSearch_RatKing_Max | Float | +1A4 |
| srttMaxLimit | Float | +1B0 |
| srttMeanLimit | Float | +1B4 |
| srttMeanDeviationLimit | Float | +1B8 |
| darkPhantomLimitBoostTime | Float | +1BC |
| darkPhantomLimitBoostScale | Float | +1C0 |
| multiplayDisableLifeTime | Float | +1C4 |
| abyssMultiplayLimit | Byte | +1C8 |
| phantomWarpMinimumTime | Byte | +1C9 |
| phantomReturnDelayTime | Byte | +1CA |
| terminateTimeoutTime | Byte | +1CB |
| penaltyPointLanDisconnect | 2 Bytes | +1CC |
| penaltyPointSignout | 2 Bytes | +1CE |
| penaltyPointReboot | 2 Bytes | +1D0 |
| penaltyPointBeginPenalize | 2 Bytes | +1D2 |
| penaltyForgiveItemLimitTime | Float | +1D4 |
| allAreaSearchRate_CoopBlue | Byte | +1D8 |
| allAreaSearchRate_VsBlue | Byte | +1D9 |
| allAreaSearchRate_BellGuard | Byte | +1DA |
| bloodMessageEvalHealRate | Byte | +1DB |
| smallGoldSuccessHostRewardId | 4 Bytes | +1DC |
| doorInvalidPlayAreaExtents | Float | +1E0 |
| signDisplayMax | Byte | +1E4 |
| bloodStainDisplayMax | Byte | +1E5 |
| bloodMessageDisplayMax | Byte | +1E6 |
| summonMessageInterval | Float | +210 |
| hostRegisterUpdateTime | Float | +214 |
| hostTimeOutTime | Float | +218 |
| guestUpdateTime | Float | +21C |
| guestPlayerNoTimeOutTime | Float | +220 |
| hostPlayerNoTimeOutTime | Float | +224 |
| requestSearchQuickMatchLimit | 4 Bytes | +228 |
| AvatarMatchSearchMax | 4 Bytes | +22C |
| BattleRoyalMatchSearchMin | 4 Bytes | +230 |
| BattleRoyalMatchSearchMax | 4 Bytes | +234 |
| VisitorListMax | 4 Bytes | +240 |
| VisitorTimeOutTime | Float | +244 |
| DownloadSpan | Float | +248 |
| VisitorGuestRequestMessageIntervalSec | Float | +24C |
| wanderGhostIntervalLifeTime | Float | +250 |
| YellowMonkTimeOutTime | Float | +260 |
| YellowMonkDownloadSpan | Float | +264 |
| YellowMonkOverallFlowTimeOutTime | Float | +268 |

## [41] NetworkMsgParam  (records 4030410..4030412)

| Field | Type | Offset |
|---|---|---|
| priority | 2 Bytes | +0 |
| forcePlay | Byte | +2 |
| normalWhite | 4 Bytes | +4 |
| umbasaWhite | 4 Bytes | +8 |
| berserkerWhite | 4 Bytes | +C |
| sinnerHeroWhite | 4 Bytes | +10 |
| normalBlack | 4 Bytes | +14 |
| umbasaBlack | 4 Bytes | +18 |
| berserkerBlack | 4 Bytes | +1C |
| forceJoinBlack | 4 Bytes | +20 |
| forceJoinUmbasaBlack | 4 Bytes | +24 |
| forceJoinBerserkerBlack | 4 Bytes | +28 |
| sinnerHunterVisitor | 4 Bytes | +2C |
| redHunterVisitor | 4 Bytes | +30 |
| guardianOfBossVisitor | 4 Bytes | +34 |
| guardianOfForestMapVisitor | 4 Bytes | +38 |
| guardianOfAnolisVisitor | 4 Bytes | +3C |
| rosaliaBlack | 4 Bytes | +40 |
| forceJoinRosaliaBlack | 4 Bytes | +44 |
| redHunterVisitor2 | 4 Bytes | +48 |
| npc1 | 4 Bytes | +4C |
| npc2 | 4 Bytes | +50 |
| npc3 | 4 Bytes | +54 |
| npc4 | 4 Bytes | +58 |
| battleRoyal | 4 Bytes | +5C |
| npc5 | 4 Bytes | +60 |
| npc6 | 4 Bytes | +64 |
| npc7 | 4 Bytes | +68 |
| npc8 | 4 Bytes | +6C |
| npc9 | 4 Bytes | +70 |
| npc10 | 4 Bytes | +74 |
| npc11 | 4 Bytes | +78 |
| npc12 | 4 Bytes | +7C |
| npc13 | 4 Bytes | +80 |
| npc14 | 4 Bytes | +84 |
| npc15 | 4 Bytes | +88 |
| npc16 | 4 Bytes | +8C |
| forceJoinBlack_B | 4 Bytes | +90 |
| normalWhite_Npc | 4 Bytes | +94 |
| forceJoinBlack_Npc | 4 Bytes | +98 |
| forceJoinBlack_B_Npc | 4 Bytes | +9C |
| forceJoinBlack_C_Npc | 4 Bytes | +A0 |

## [42] BudgetParam  (records 4030420..4030422)

| Field | Type | Offset |
|---|---|---|
| vram_all | Float | +0 |
| vram_mapobj_tex | Float | +4 |
| vram_mapobj_mdl | Float | +8 |
| vram_map | Float | +C |
| vram_chr | Float | +10 |
| vram_parts | Float | +14 |
| vram_sfx | Float | +18 |
| vram_chr_tex | Float | +1C |
| vram_chr_mdl | Float | +20 |
| vram_parts_tex | Float | +24 |
| vram_parts_mdl | Float | +28 |
| vram_sfx_tex | Float | +2C |
| vram_sfx_mdl | Float | +30 |
| vram_gi | Float | +34 |
| vram_menu_tex | Float | +38 |
| vram_decal_rt | Float | +3C |
| vram_decal | Float | +40 |
| vram_other_tex | Float | +48 |
| vram_other_mdl | Float | +4C |
| havok_anim | Float | +50 |
| havok_ins | Float | +54 |
| havok_hit | Float | +58 |
| vram_other | Float | +5C |
| vram_detail_all | Float | +60 |
| vram_chr_and_parts | Float | +64 |
| havok_navimesh | Float | +68 |

## [43] BonfireWarpParam  (records 4030430..4030432)

| Field | Type | Offset |
|---|---|---|
| disableParam_NT | Binary bit 0 | +0 |
| eventflagId | 4 Bytes | +4 |
| bonfireEntityId | 4 Bytes | +8 |
| bonfireSubCategorySortId | 2 Bytes | +E |
| forbiddenIconId | 2 Bytes | +10 |
| dispMinZoomStep | Byte | +12 |
| selectMinZoomStep | Byte | +13 |
| bonfireSubCategoryId | 4 Bytes | +14 |
| clearedEventFlagId | 4 Bytes | +18 |
| iconId | 2 Bytes | +1C |
| dispMask00 | Binary bit 0 | +1E |
| dispMask01 | Binary bit 1 | +1E |
| areaNo | Byte | +20 |
| gridXNo | Byte | +21 |
| gridZNo | Byte | +22 |
| posX | Float | +24 |
| posY | Float | +28 |
| posZ | Float | +2C |
| textId1 | 4 Bytes | +30 |
| textEnableFlagId1 | 4 Bytes | +34 |
| textDisableFlagId1 | 4 Bytes | +38 |
| textId2 | 4 Bytes | +3C |
| textEnableFlagId2 | 4 Bytes | +40 |
| textDisableFlagId2 | 4 Bytes | +44 |
| textId3 | 4 Bytes | +48 |
| textEnableFlagId3 | 4 Bytes | +4C |
| textDisableFlagId3 | 4 Bytes | +50 |
| textId4 | 4 Bytes | +54 |
| textEnableFlagId4 | 4 Bytes | +58 |
| textDisableFlagId4 | 4 Bytes | +5C |
| textId5 | 4 Bytes | +60 |
| textEnableFlagId5 | 4 Bytes | +64 |
| textDisableFlagId5 | 4 Bytes | +68 |
| textId6 | 4 Bytes | +6C |
| textEnableFlagId6 | 4 Bytes | +70 |
| textDisableFlagId6 | 4 Bytes | +74 |
| textId7 | 4 Bytes | +78 |
| textEnableFlagId7 | 4 Bytes | +7C |
| textDisableFlagId7 | 4 Bytes | +80 |
| textId8 | 4 Bytes | +84 |
| textEnableFlagId8 | 4 Bytes | +88 |
| textDisableFlagId8 | 4 Bytes | +8C |
| textType1 | Byte | +90 |
| textType2 | Byte | +91 |
| textType3 | Byte | +92 |
| textType4 | Byte | +93 |
| textType5 | Byte | +94 |
| textType6 | Byte | +95 |
| textType7 | Byte | +96 |
| textType8 | Byte | +97 |
| noIgnitionSfxDmypolyId_0 | 4 Bytes | +98 |
| noIgnitionSfxId_0 | 4 Bytes | +9C |
| noIgnitionSfxDmypolyId_1 | 4 Bytes | +A0 |
| noIgnitionSfxId_1 | 4 Bytes | +A4 |
| unkA8 | 4 Bytes | +A8 |
| unkAC | 4 Bytes | +AC |
| unkB0 | 4 Bytes | +B0 |
| unkB4 | 4 Bytes | +B4 |
| unkB8 | 4 Bytes | +B8 |
| unkBC | 4 Bytes | +BC |
| unkC0 | 4 Bytes | +C0 |
| unkC4 | 4 Bytes | +C4 |
| unkC8 | 4 Bytes | +C8 |
| unkCC | 4 Bytes | +CC |
| unkD0 | 4 Bytes | +D0 |
| unkD4 | 4 Bytes | +D4 |
| unkD8 | 4 Bytes | +D8 |
| unkDC | 4 Bytes | +DC |
| unkE0 | 4 Bytes | +E0 |
| unkE4 | 4 Bytes | +E4 |
| unkE8 | 4 Bytes | +E8 |

## [44] BonfireWarpTabParam  (records 4030440..4030442)

| Field | Type | Offset |
|---|---|---|
| disableParam_NT | Binary bit 0 | +0 |
| textId | 4 Bytes | +4 |
| sortId | 4 Bytes | +8 |
| iconId | 2 Bytes | +C |

## [45] BonfireWarpSubCategoryParam  (records 4030450..4030452)

| Field | Type | Offset |
|---|---|---|
| disableParam_NT | Binary bit 0 | +0 |
| textId | 4 Bytes | +4 |
| tabId | 2 Bytes | +8 |
| sortId | 2 Bytes | +A |

## [46] MenuPropertySpecParam  (records 4030460..4030462)

| Field | Type | Offset |
|---|---|---|
| CaptionTextID | 4 Bytes | +0 |
| IconID | 4 Bytes | +4 |
| RequiredPropertyID | 4 Bytes | +8 |
| CompareType | Byte | +C |
| FormatType | 2 Bytes | +E |

## [47] MenuPropertyLayoutParam  (records 4030470..4030472)

| Field | Type | Offset |
|---|---|---|
| LayoutPath | String | +0 |
| PropertyID | 4 Bytes | +10 |
| CaptionTextID | 4 Bytes | +14 |
| HelpTextID | 4 Bytes | +18 |

## [48] MenuValueTableParam  (records 4030480..4030482)

| Field | Type | Offset |
|---|---|---|
| value | 4 Bytes | +0 |
| textId | 4 Bytes | +4 |
| compareType | Byte | +8 |

## [49] Ceremony  (records 4030490..4030492)

| Field | Type | Offset |
|---|---|---|
| eventLayerId | 4 Bytes | +0 |
| mapStudioLayerId | 4 Bytes | +4 |
| multiPlayAreaOffset | 4 Bytes | +8 |
| overrideMapPlaceNameId | 4 Bytes | +C |
| overrideSaveMapNameId | 4 Bytes | +10 |

## [50] Phantom Param By DarkMatter  (records 4030500..4030502)

| Field | Type | Offset |
|---|---|---|
| [ EDGE COLOR R | Byte | +14 |
| [ EDGE COLOR G | Byte | +15 |
| [ EDGE COLOR B | Byte | +16 |
| [ % OF EDGE COLORED | Float | +0 |
| [ % OF FRONT COLOR | Float | +4 |
| [ FRONT COLOR R | Byte | +17 |
| [ FRONT COLOR G | Byte | +18 |
| [ FRONT COLOR B | Byte | +19 |
| [ LIGHT COLOR R | Byte | +20 |
| [ LIGHT COLOR G | Byte | +21 |
| [ LIGHT COLOR B | Byte | +22 |
| [ % OF LIGHT COLOR | Float | +10 |
| [ DIFF. MULT. COLOR R | Byte | +1A |
| [ DIFF. MULT. COLOR G | Byte | +1B |
| [ DIFF. MULT. COLOR B | Byte | +1C |
| [ % OF DIFF. MULT. COLOR | Float | +8 |
| [ % OF SPEC. MULT. COLOR | Float | +C |
| [ SPEC. MULT. COLOR R | Byte | +1D |
| [ SPEC. MULT. COLOR G | Byte | +1E |
| [ SPEC. MULT. COLOR B | Byte | +1F |
| [ ALPHA ] | Float | +24 |
| [ BLEND | Float | +28 |
| [ BLEND TYPE | Byte | +2C |
| [ EDGEPOWER ] | Float | +30 |
| [ GLOW SCALE ] | Float | +34 |
| [ IS EDGE SUBTRACT ] | Byte | +2D |
| [ IS FRONT SUBTRACT ] | Byte | +2E |
| [ IS NO 2 PASS ] | Byte | +2F |

## [51] CharMakeMenuTopParam  (records 4030510..4030512)

| Field | Type | Offset |
|---|---|---|
| commandType | 4 Bytes | +0 |
| captionId | 4 Bytes | +4 |
| faceParamId | 4 Bytes | +8 |
| tableId | 4 Bytes | +C |
| viewCondition | 4 Bytes | +10 |
| previewMode | Byte | +14 |
| tableId2 | 4 Bytes | +18 |
| refFaceParamId | 4 Bytes | +1C |
| refTextId | 4 Bytes | +20 |
| helpTextId | 4 Bytes | +24 |
| unlockEventFlagId | 4 Bytes | +28 |

## [52] CharMakeMenuListItemParam  (records 4030520..4030522)

| Field | Type | Offset |
|---|---|---|
| value | 4 Bytes | +0 |
| captionId | 4 Bytes | +4 |
| iconId | Byte | +8 |

## [53] HitEffectSfxConceptParam  (records 4030530..4030532)

| Field | Type | Offset |
|---|---|---|
| atkIron_1 | 2 Bytes | +0 |
| atkIron_2 | 2 Bytes | +2 |
| atkLeather_1 | 2 Bytes | +4 |
| atkLeather_2 | 2 Bytes | +6 |
| atkWood_1 | 2 Bytes | +8 |
| atkWood_2 | 2 Bytes | +A |
| atkBody_1 | 2 Bytes | +C |
| atkBody_2 | 2 Bytes | +E |
| atkStone_1 | 2 Bytes | +10 |
| atkStone_2 | 2 Bytes | +12 |
| atkNone_1 | 2 Bytes | +18 |
| atkNone_2 | 2 Bytes | +1A |

## [54] HitEffectSfxParam  (records 4030540..4030542)

| Field | Type | Offset |
|---|---|---|
| Slash_Normal | 4 Bytes | +0 |
| Slash_S | 4 Bytes | +4 |
| Slash_L | 4 Bytes | +8 |
| Slash_Specific1 | 4 Bytes | +C |
| Slash_Specific2 | 4 Bytes | +10 |
| Blow_Normal | 4 Bytes | +14 |
| Blow_S | 4 Bytes | +18 |
| Blow_L | 4 Bytes | +1C |
| Blow_Specific1 | 4 Bytes | +20 |
| Blow_Specific2 | 4 Bytes | +24 |
| Thrust_Normal | 4 Bytes | +28 |
| Thrust_S | 4 Bytes | +2C |
| Thrust_L | 4 Bytes | +30 |
| Thrust_Specific1 | 4 Bytes | +34 |
| Thrust_Specific2 | 4 Bytes | +38 |
| Neutral_Normal | 4 Bytes | +3C |
| Neutral_S | 4 Bytes | +40 |
| Neutral_L | 4 Bytes | +44 |
| Neutral_Specific1 | 4 Bytes | +48 |
| Neutral_Specific2 | 4 Bytes | +4C |

## [55] WepAbsorpPosParam  (records 4030550..4030552)

| Field | Type | Offset |
|---|---|---|
| disableParam_NT | Binary bit 0 | +0 |
| hangPosType | Byte | +4 |
| isSkeletonBind | Byte | +5 |
| right_0 | 2 Bytes | +8 |
| left_0 | 2 Bytes | +A |
| both_0 | 2 Bytes | +C |
| leftHang_0 | 2 Bytes | +E |
| rightHang_0 | 2 Bytes | +10 |
| right_1 | 2 Bytes | +12 |
| left_1 | 2 Bytes | +14 |
| both_1 | 2 Bytes | +16 |
| leftHang_1 | 2 Bytes | +18 |
| rightHang_1 | 2 Bytes | +1A |
| right_2 | 2 Bytes | +1C |
| left_2 | 2 Bytes | +1E |
| both_2 | 2 Bytes | +20 |
| leftHang_2 | 2 Bytes | +22 |
| rightHang_2 | 2 Bytes | +24 |
| right_3 | 2 Bytes | +26 |
| left_3 | 2 Bytes | +28 |
| both_3 | 2 Bytes | +2A |
| leftHang_3 | 2 Bytes | +2C |
| rightHang_3 | 2 Bytes | +2E |
| wepInvisibleType_0 | Byte | +30 |
| wepInvisibleType_1 | Byte | +31 |
| wepInvisibleType_2 | Byte | +32 |
| wepInvisibleType_3 | Byte | +33 |
| leftBoth_0 | 2 Bytes | +34 |
| leftBoth_1 | 2 Bytes | +36 |
| leftBoth_2 | 2 Bytes | +38 |
| leftBoth_3 | 2 Bytes | +3A |
| dispPosType_right_0 | Byte | +3C |
| dispPosType_left_0 | Byte | +3D |
| dispPosType_rightBoth_0 | Byte | +3E |
| dispPosType_leftBoth_0 | Byte | +3F |
| dispPosType_rightHang_0 | Byte | +40 |
| dispPosType_leftHang_0 | Byte | +41 |
| dispPosType_right_1 | Byte | +42 |
| dispPosType_left_1 | Byte | +43 |
| dispPosType_rightBoth_1 | Byte | +44 |
| dispPosType_leftBoth_1 | Byte | +45 |
| dispPosType_rightHang_1 | Byte | +46 |
| dispPosType_leftHang_1 | Byte | +47 |
| dispPosType_right_2 | Byte | +48 |
| dispPosType_left_2 | Byte | +49 |
| dispPosType_rightBoth_2 | Byte | +4A |
| dispPosType_leftBoth_2 | Byte | +4B |
| dispPosType_rightHang_2 | Byte | +4C |
| dispPosType_leftHang_2 | Byte | +4D |
| dispPosType_right_3 | Byte | +4E |
| dispPosType_left_3 | Byte | +4F |
| dispPosType_rightBoth_3 | Byte | +50 |
| dispPosType_leftBoth_3 | Byte | +51 |
| dispPosType_rightHang_3 | Byte | +52 |
| dispPosType_leftHang_3 | Byte | +53 |

## [56] ToughnessParam  (records 4030560..4030562)

| Field | Type | Offset |
|---|---|---|
| correctionRate | Float | +0 |
| minToughness | 2 Bytes | +4 |
| isNonEffectiveCorrectionForMin | Byte | +6 |
| spEffectId | 4 Bytes | +8 |
| proCorrectionRate | Float | +C |

## [57] SeMaterialConvertParam  (records 4030570..4030572)

| Field | Type | Offset |
|---|---|---|
| seMaterialId | Byte | +0 |

## [58] ThrowDirectionSfxParam  (records 4030580..4030582)

| Field | Type | Offset |
|---|---|---|
| sfxId_00 | 4 Bytes | +0 |
| sfxId_01 | 4 Bytes | +4 |
| sfxId_02 | 4 Bytes | +8 |
| sfxId_03 | 4 Bytes | +C |
| sfxId_04 | 4 Bytes | +10 |
| sfxId_05 | 4 Bytes | +14 |
| sfxId_06 | 4 Bytes | +18 |
| sfxId_07 | 4 Bytes | +1C |
| sfxId_08 | 4 Bytes | +20 |
| sfxId_09 | 4 Bytes | +24 |
| sfxId_10 | 4 Bytes | +28 |
| sfxId_11 | 4 Bytes | +2C |
| sfxId_12 | 4 Bytes | +30 |
| sfxId_13 | 4 Bytes | +34 |
| sfxId_14 | 4 Bytes | +38 |
| sfxId_15 | 4 Bytes | +3C |
| sfxId_16 | 4 Bytes | +40 |
| sfxId_17 | 4 Bytes | +44 |
| sfxId_18 | 4 Bytes | +48 |
| sfxId_19 | 4 Bytes | +4C |
| sfxId_20 | 4 Bytes | +50 |
| sfxId_21 | 4 Bytes | +54 |
| sfxId_22 | 4 Bytes | +58 |
| sfxId_23 | 4 Bytes | +5C |
| sfxId_24 | 4 Bytes | +60 |
| sfxId_25 | 4 Bytes | +64 |
| sfxId_26 | 4 Bytes | +68 |
| sfxId_27 | 4 Bytes | +6C |
| sfxId_28 | 4 Bytes | +70 |
| sfxId_29 | 4 Bytes | +74 |
| sfxId_30 | 4 Bytes | +78 |

## [59] DirectionCameraParam  (records 4030590..4030592)

| Field | Type | Offset |
|---|---|---|
| isUseOption | Binary bit 0 | +0 |

## [60] RoleParam  (records 4030600..4030602)

| Field | Type | Offset |
|---|---|---|
| teamType | Byte | +0 |
| phantomParamId | 4 Bytes | +4 |
| spEffectID0 | 4 Bytes | +8 |
| spEffectID1 | 4 Bytes | +C |
| spEffectID2 | 4 Bytes | +10 |
| spEffectID3 | 4 Bytes | +14 |
| spEffectID4 | 4 Bytes | +18 |
| spEffectID5 | 4 Bytes | +1C |
| spEffectID6 | 4 Bytes | +20 |
| spEffectID7 | 4 Bytes | +24 |
| spEffectID8 | 4 Bytes | +28 |
| spEffectID9 | 4 Bytes | +2C |
| sosSignSfxId | 4 Bytes | +30 |
| mySosSignSfxId | 4 Bytes | +34 |
| summonStartAnimId | 4 Bytes | +38 |
| itemlotParamId | 4 Bytes | +3C |
| voiceChatGroup | Byte | +40 |
| roleNameColor | Byte | +41 |
| roleNameId | 4 Bytes | +44 |
| threatLv | 4 Bytes | +48 |
| phantomParamId_vowRank1 | 4 Bytes | +4C |
| phantomParamId_vowRank2 | 4 Bytes | +50 |
| phantomParamId_vowRank3 | 4 Bytes | +54 |
| spEffectID_vowRank0 | 4 Bytes | +58 |
| spEffectID_vowRank1 | 4 Bytes | +5C |
| spEffectID_vowRank2 | 4 Bytes | +60 |
| spEffectID_vowRank3 | 4 Bytes | +64 |
| signPhantomId | 4 Bytes | +68 |
| nonPlayerSummonStartAnimId | 4 Bytes | +6C |

## [61] WaypointParam  (records 4030610..4030612)

| Field | Type | Offset |
|---|---|---|
| attribute1 | 2 Bytes | +0 |
| attribute2 | 2 Bytes | +2 |
| attribute3 | 2 Bytes | +4 |
| attribute4 | 2 Bytes | +6 |

## [62] ThrowParam  (records 4030620..4030622)

| Field | Type | Offset |
|---|---|---|
| AtkChrId | 4 Bytes | +0 |
| DefChrId | 4 Bytes | +4 |
| Dist | Float | +8 |
| DiffAngMin | Float | +C |
| DiffAngMax | Float | +10 |
| upperYRange | Float | +14 |
| lowerYRange | Float | +18 |
| diffAngMyToDef | Float | +1C |
| throwTypeId | 4 Bytes | +20 |
| atkAnimId | 4 Bytes | +24 |
| defAnimId | 4 Bytes | +28 |
| escHp | 2 Bytes | +2C |
| selfEscCycleTime | 2 Bytes | +2E |
| sphereCastRadiusRateTop | 2 Bytes | +30 |
| sphereCastRadiusRateLow | 2 Bytes | +32 |
| PadType | Byte | +34 |
| AtkEnableState | Byte | +35 |
| throwFollowingType | Byte | +36 |
| throwType | Byte | +38 |
| selfEscCycleCnt | Byte | +39 |
| dmyHasChrDirType | Byte | +3A |
| isTurnAtker | Binary bit 0 | +3B |
| isSkipWepCate | Binary bit 1 | +3B |
| isSkipSphereCast | Binary bit 2 | +3B |
| isEnableCorrectPos_forThrowAdjust | Binary bit 3 | +3B |
| isEnableThrowFollowingFallAssist | Binary bit 4 | +3B |
| isEnableThrowFollowingFeedback | Binary bit 5 | +3B |
| atkSorbDmyId | 2 Bytes | +3C |
| defSorbDmyId | 2 Bytes | +3E |
| Dist_start | Float | +40 |
| DiffAngMin_start | Float | +44 |
| DiffAngMax_start | Float | +48 |
| upperYRange_start | Float | +4C |
| lowerYRange_start | Float | +50 |
| diffAngMyToDef_start | Float | +54 |
| judgeRangeBasePosDmyId1 | 4 Bytes | +58 |
| judgeRangeBasePosDmyId2 | 4 Bytes | +5C |
| adsrobModelPosInterpolationTime | Float | +60 |
| throwFollowingEndEasingTime | Float | +64 |

## [63] GrassTypeParam  (records 4030630..4030632)

| Field | Type | Offset |
|---|---|---|
| lodRange | 2 Bytes | +0 |
| lod0ClusterType | Byte | +2 |
| lod1ClusterType | Byte | +3 |
| lod2ClusterType | Byte | +4 |
| distributionType | Byte | +7 |
| baseDensity | Float | +8 |
| model0Name | String | +C |
| flatTextureName | String | +1C |
| billboardTextureName | String | +3C |
| normalInfluence | Byte | +5C |
| inclinationMax | Byte | +5D |
| inclinationJitter | Byte | +5E |
| scaleBaseMin | Byte | +5F |
| scaleBaseMax | Byte | +60 |
| scaleHeightMin | Byte | +61 |
| scaleHeightMax | Byte | +62 |
| colorShade1_r | Byte | +63 |
| colorShade1_g | Byte | +64 |
| colorShade1_b | Byte | +65 |
| colorShade2_r | Byte | +66 |
| colorShade2_g | Byte | +67 |
| colorShade2_b | Byte | +68 |
| flatSplitType | Byte | +69 |
| flatBladeCount | Byte | +6A |
| flatSlant | Byte | +6B |
| flatRadius | Float | +6C |
| castShadow | Byte | +70 |
| windAmplitude | Byte | +71 |
| windCycle | Byte | +73 |
| orientationAngle | Float | +74 |
| orientationRange | Float | +78 |
| spacing | Float | +7C |
| dithering | Byte | +80 |
| simpleModelName | String | +84 |
| model1Name | String | +94 |

## [64] GrassTypeParam_Lv1  (records 4030640..4030642)

| Field | Type | Offset |
|---|---|---|
| lodRange | 2 Bytes | +0 |
| lod0ClusterType | Byte | +2 |
| lod1ClusterType | Byte | +3 |
| lod2ClusterType | Byte | +4 |
| distributionType | Byte | +7 |
| baseDensity | Float | +8 |
| model0Name | String | +C |
| flatTextureName | String | +1C |
| billboardTextureName | String | +3C |
| normalInfluence | Byte | +5C |
| inclinationMax | Byte | +5D |
| inclinationJitter | Byte | +5E |
| scaleBaseMin | Byte | +5F |
| scaleBaseMax | Byte | +60 |
| scaleHeightMin | Byte | +61 |
| scaleHeightMax | Byte | +62 |
| colorShade1_r | Byte | +63 |
| colorShade1_g | Byte | +64 |
| colorShade1_b | Byte | +65 |
| colorShade2_r | Byte | +66 |
| colorShade2_g | Byte | +67 |
| colorShade2_b | Byte | +68 |
| flatSplitType | Byte | +69 |
| flatBladeCount | Byte | +6A |
| flatSlant | Byte | +6B |
| flatRadius | Float | +6C |
| castShadow | Byte | +70 |
| windAmplitude | Byte | +71 |
| windCycle | Byte | +73 |
| orientationAngle | Float | +74 |
| orientationRange | Float | +78 |
| spacing | Float | +7C |
| dithering | Byte | +80 |
| simpleModelName | String | +84 |
| model1Name | String | +94 |

## [65] GrassTypeParam_Lv2  (records 4030650..4030652)

| Field | Type | Offset |
|---|---|---|
| lodRange | 2 Bytes | +0 |
| lod0ClusterType | Byte | +2 |
| lod1ClusterType | Byte | +3 |
| lod2ClusterType | Byte | +4 |
| distributionType | Byte | +7 |
| baseDensity | Float | +8 |
| model0Name | String | +C |
| flatTextureName | String | +1C |
| billboardTextureName | String | +3C |
| normalInfluence | Byte | +5C |
| inclinationMax | Byte | +5D |
| inclinationJitter | Byte | +5E |
| scaleBaseMin | Byte | +5F |
| scaleBaseMax | Byte | +60 |
| scaleHeightMin | Byte | +61 |
| scaleHeightMax | Byte | +62 |
| colorShade1_r | Byte | +63 |
| colorShade1_g | Byte | +64 |
| colorShade1_b | Byte | +65 |
| colorShade2_r | Byte | +66 |
| colorShade2_g | Byte | +67 |
| colorShade2_b | Byte | +68 |
| flatSplitType | Byte | +69 |
| flatBladeCount | Byte | +6A |
| flatSlant | Byte | +6B |
| flatRadius | Float | +6C |
| castShadow | Byte | +70 |
| windAmplitude | Byte | +71 |
| windCycle | Byte | +73 |
| orientationAngle | Float | +74 |
| orientationRange | Float | +78 |
| spacing | Float | +7C |
| dithering | Byte | +80 |
| simpleModelName | String | +84 |
| model1Name | String | +94 |

## [66] GrassLodRangeParam  (records 4030660..4030662)

| Field | Type | Offset |
|---|---|---|
| LOD0_range | Float | +0 |
| LOD0_play | Float | +4 |
| LOD1_range | Float | +8 |
| LOD1_play | Float | +C |
| LOD2_range | Float | +10 |
| LOD2_play | Float | +14 |

## [67] NpcAiActionParam  (records 4030670..4030672)

| Field | Type | Offset |
|---|---|---|
| moveDir | Byte | +0 |
| key1 | Byte | +1 |
| key2 | Byte | +2 |
| key3 | Byte | +3 |
| bMoveDirHold | Byte | +4 |
| bKeyHold1 | Byte | +5 |
| bKeyHold2 | Byte | +6 |
| bKeyHold3 | Byte | +7 |
| gestureId | 4 Bytes | +8 |
| bLifeEndSuccess | Byte | +C |

## [68] PartsDrawParam  (records 4030680..4030682)

| Field | Type | Offset |
|---|---|---|
| lv01_BorderDist | Float | +0 |
| lv01_PlayDist | Float | +4 |
| lv12_BorderDist | Float | +8 |
| lv12_PlayDist | Float | +C |
| lv23_BorderDist | Float | +10 |
| lv23_PlayDist | Float | +14 |
| lv34_BorderDist | Float | +18 |
| lv34_PlayDist | Float | +1C |
| lv45_BorderDist | Float | +20 |
| lv45_PlayDist | Float | +24 |
| tex_lv01_BorderDist | Float | +28 |
| tex_lv01_PlayDist | Float | +2C |
| enableCrossFade | Binary bit 0 | +0 |
| drawDist | Float | +30 |
| drawFadeRange | Float | +34 |
| shadowDrawDist | Float | +38 |
| shadowFadeRange | Float | +3C |
| motionBlur_BorderDist | Float | +40 |
| isPointLightShadowSrc | Byte | +44 |
| isDirLightShadowSrc | Byte | +45 |
| isShadowDst | Byte | +46 |
| isShadowOnly | Byte | +47 |
| drawByReflectCam | Byte | +48 |
| drawOnlyReflectCam | Byte | +49 |
| IncludeLodMapLv | Byte | +4A |
| isNoFarClipDraw | Byte | +4B |
| lodType | Byte | +4C |
| shadowDrawLodOffset | Byte | +4D |
| isTraceCameraXZ | Byte | +4E |
| isSkydomeDrawPhase | Byte | +4F |
| DistantViewModel_BorderDist | Float | +50 |
| DistantViewModel_PlayDist | Float | +54 |
| LimtedActivate_BorderDist_forGrid | Float | +58 |
| LimtedActivate_PlayDist_forGrid | Float | +5C |
| zSortOffsetForNoFarClipDraw | Float | +60 |
| shadowDrawAlphaTestDist | Float | +64 |
| fowardDrawEnvmapBlendType | Byte | +68 |
| LBDrawDistScaleParamID | Byte | +69 |

## [69] AssetEnvironmentGeometryParam  (records 4030690..4030692)

| Field | Type | Offset |
|---|---|---|
| soundBankId | 4 Bytes | +0 |
| soundBreakSEId | 4 Bytes | +4 |
| refDrawParamId | 4 Bytes | +8 |
| hitCreateType | Byte | +C |
| behaviorType | Byte | +D |
| collisionType | Byte | +E |
| rainBlockingType | Byte | +F |
| hp | 2 Bytes | +10 |
| defense | 2 Bytes | +12 |
| breakStopTime | Float | +14 |
| breakSfxId | 4 Bytes | +18 |
| breakSfxCpId | 4 Bytes | +1C |
| breakLandingSfxId | 4 Bytes | +20 |
| breakBulletBehaviorId | 4 Bytes | +24 |
| breakBulletCpId | 4 Bytes | +28 |
| FragmentInvisibleWaitTime | Float | +2C |
| FragmentInvisibleTime | Float | +30 |
| BreakAiSoundID | 4 Bytes | +34 |
| breakItemLotType | Byte | +38 |
| animBreakIdMax | Byte | +39 |
| breakBulletAttributeDamageType | Byte | +3A |
| isBreakByPlayerCollide | Binary bit 0 | +3B |
| isBreakByEnemyCollide | Binary bit 1 | +3B |
| isBreak_ByChrRide | Binary bit 2 | +3B |
| isDisableBreakForFirstAppear | Binary bit 3 | +3B |
| isAnimBreak | Binary bit 4 | +3B |
| isDamageCover | Binary bit 5 | +3B |
| isAttackBacklash | Binary bit 6 | +3B |
| isLadder | Binary bit 0 | +3C |
| isMoveObj | Binary bit 1 | +3C |
| isSkydomeFlag | Binary bit 2 | +3C |
| isAnimPauseOnRemoPlay | Binary bit 3 | +3C |
| isBurn | Binary bit 4 | +3C |
| isEnableRepick | Binary bit 5 | +3C |
| isBreakOnPickUp | Binary bit 6 | +3C |
| isBreakByHugeenemyCollide | Binary bit 7 | +3C |
| navimeshFlag | Byte | +3D |
| burnBulletInterval | 2 Bytes | +3E |
| clothUpdateDist | Float | +40 |
| lifeTime_forRuntimeCreate | Float | +44 |
| contactSeId | 4 Bytes | +48 |
| repickAnimIdOffset | 4 Bytes | +4C |
| windEffectRate_0 | Float | +50 |
| windEffectRate_1 | Float | +54 |
| windEffectType_0 | Byte | +58 |
| windEffectType_1 | Byte | +59 |
| overrideMaterialId | 2 Bytes | +5A |
| autoCreateOffsetHeight | Float | +5C |
| burnTime | Float | +60 |
| burnBraekRate | Float | +64 |
| burnSfxId | 4 Bytes | +68 |
| burnSfxId_1 | 4 Bytes | +6C |
| burnSfxId_2 | 4 Bytes | +70 |
| burnSfxId_3 | 4 Bytes | +74 |
| burnSfxDelayTimeMin | Float | +78 |
| burnSfxDelayTimeMin_1 | Float | +7C |
| burnSfxDelayTimeMin_2 | Float | +80 |
| burnSfxDelayTimeMin_3 | Float | +84 |
| burnSfxDelayTimeMax | Float | +88 |
| burnSfxDelayTimeMax_1 | Float | +8C |
| burnSfxDelayTimeMax_2 | Float | +90 |
| burnSfxDelayTimeMax_3 | Float | +94 |
| burnBulletBehaviorId | 4 Bytes | +98 |
| burnBulletBehaviorId_1 | 4 Bytes | +9C |
| burnBulletBehaviorId_2 | 4 Bytes | +A0 |
| burnBulletBehaviorId_3 | 4 Bytes | +A4 |
| burnBulletDelayTime | Float | +A8 |
| paintDecalTargetTextureSize | 2 Bytes | +AC |
| navimeshFlag_after | Byte | +AE |
| camNearBehaviorType | Byte | +AF |
| breakItemLotParamId | 4 Bytes | +B0 |
| pickUpActionButtonParamId | 4 Bytes | +B4 |
| pickUpItemLotParamId | 4 Bytes | +B8 |
| autoDrawGroupBackFaceCheck | Byte | +BC |
| autoDrawGroupDepthWrite | Byte | +BD |
| autoDrawGroupShadowTest | Byte | +BE |
| debug_isHeightCheckEnable | Byte | +BF |
| hitCarverCancelAreaFlag | Byte | +C0 |
| assetNavimeshNoCombine | Byte | +C1 |
| navimeshFlagApply | Byte | +C2 |
| navimeshFlagApply_after | Byte | +C3 |
| autoDrawGroupPassPixelNum | Float | +C4 |
| pickUpReplacementEventFlag | 4 Bytes | +C8 |
| pickUpReplacementAnimIdOffset | 4 Bytes | +CC |
| pickUpReplacementActionButtonParamId | 4 Bytes | +D0 |
| pickUpReplacementItemLotParamId | 4 Bytes | +D4 |
| slidingBulletHitType | Byte | +D8 |
| isBushesForDamage | Byte | +D9 |
| penetrationBulletType | Byte | +DA |
| soundBreakSECpId | 4 Bytes | +E0 |
| debug_HeightCheckCapacityMin | Float | +E4 |
| debug_HeightCheckCapacityMax | Float | +E8 |
| repickActionButtonParamId | 4 Bytes | +EC |
| repickItemLotParamId | 4 Bytes | +F0 |
| repickReplacementAnimIdOffset | 4 Bytes | +F4 |
| repickReplacementActionButtonParamId | 4 Bytes | +F8 |
| repickReplacementItemLotParamId | 4 Bytes | +FC |
| noGenerateCarver | Byte | +100 |
| noHitHugeAfterBreak | Byte | +101 |
| isEnabledBreakSync | Binary bit 0 | +102 |
| isHiddenOnRepick | Binary bit 1 | +102 |
| isCreateMultiPlayOnly | Binary bit 2 | +102 |
| isDisableBulletHitSfx | Binary bit 3 | +102 |
| isEnableSignPreBreak | Binary bit 4 | +102 |
| isEnableSignPostBreak | Binary bit 5 | +102 |
| generateMultiForbiddenRegion | Byte | +103 |
| residentSeId0 | 4 Bytes | +104 |
| residentSeId1 | 4 Bytes | +108 |
| residentSeId2 | 4 Bytes | +10C |
| residentSeId3 | 4 Bytes | +110 |
| residentSeDmypolyId0 | 2 Bytes | +114 |
| residentSeDmypolyId1 | 2 Bytes | +116 |
| residentSeDmypolyId2 | 2 Bytes | +118 |
| residentSeDmypolyId3 | 2 Bytes | +11A |
| excludeActivateRatio_Xboxone_Grid | Byte | +11C |
| excludeActivateRatio_Xboxone_Legacy | Byte | +11D |
| excludeActivateRatio_PS4_Grid | Byte | +11E |
| excludeActivateRatio_PS4_Legacy | Byte | +11F |

## [70] AssetModelSfxParam  (records 4030700..4030702)

| Field | Type | Offset |
|---|---|---|
| sfxId_0 | 4 Bytes | +0 |
| dmypolyId_0 | 4 Bytes | +4 |
| sfxId_1 | 4 Bytes | +10 |
| dmypolyId_1 | 4 Bytes | +14 |
| sfxId_2 | 4 Bytes | +20 |
| dmypolyId_2 | 4 Bytes | +24 |
| sfxId_3 | 4 Bytes | +30 |
| dmypolyId_3 | 4 Bytes | +34 |
| sfxId_4 | 4 Bytes | +40 |
| dmypolyId_4 | 4 Bytes | +44 |
| sfxId_5 | 4 Bytes | +50 |
| dmypolyId_5 | 4 Bytes | +54 |
| sfxId_6 | 4 Bytes | +60 |
| dmypolyId_6 | 4 Bytes | +64 |
| sfxId_7 | 4 Bytes | +70 |
| dmypolyId_7 | 4 Bytes | +74 |
| isDisableIV | Byte | +78 |

## [71] AssetMaterialSfxParam  (records 4030710..4030712)

| Field | Type | Offset |
|---|---|---|
| sfxId_00 | 4 Bytes | +0 |
| sfxId_01 | 4 Bytes | +4 |
| sfxId_02 | 4 Bytes | +8 |
| sfxId_03 | 4 Bytes | +C |
| sfxId_04 | 4 Bytes | +10 |
| sfxId_05 | 4 Bytes | +14 |
| sfxId_06 | 4 Bytes | +18 |
| sfxId_07 | 4 Bytes | +1C |
| sfxId_08 | 4 Bytes | +20 |
| sfxId_09 | 4 Bytes | +24 |
| sfxId_10 | 4 Bytes | +28 |
| sfxId_11 | 4 Bytes | +2C |
| sfxId_12 | 4 Bytes | +30 |
| sfxId_13 | 4 Bytes | +34 |
| sfxId_14 | 4 Bytes | +38 |
| sfxId_15 | 4 Bytes | +3C |
| sfxId_16 | 4 Bytes | +40 |
| sfxId_17 | 4 Bytes | +44 |
| sfxId_18 | 4 Bytes | +48 |
| sfxId_19 | 4 Bytes | +4C |
| sfxId_20 | 4 Bytes | +50 |
| sfxId_21 | 4 Bytes | +54 |
| sfxId_22 | 4 Bytes | +58 |
| sfxId_23 | 4 Bytes | +5C |
| sfxId_24 | 4 Bytes | +60 |
| sfxId_25 | 4 Bytes | +64 |
| sfxId_26 | 4 Bytes | +68 |
| sfxId_27 | 4 Bytes | +6C |
| sfxId_28 | 4 Bytes | +70 |
| sfxId_29 | 4 Bytes | +74 |
| sfxId_30 | 4 Bytes | +78 |
| sfxId_31 | 4 Bytes | +7C |

## [72] AttackElementCorrectParam  (records 4030720..4030722)

| Field | Type | Offset |
|---|---|---|
| isStrengthCorrect_byPhysics | Binary bit 0 | +0 |
| isDexterityCorrect_byPhysics | Binary bit 1 | +0 |
| isMagicCorrect_byPhysics | Binary bit 2 | +0 |
| isFaithCorrect_byPhysics | Binary bit 3 | +0 |
| isLuckCorrect_byPhysics | Binary bit 4 | +0 |
| isStrengthCorrect_byMagic | Binary bit 5 | +0 |
| isDexterityCorrect_byMagic | Binary bit 6 | +0 |
| isMagicCorrect_byMagic | Binary bit 7 | +0 |
| isFaithCorrect_byMagic | Binary bit 0 | +1 |
| isLuckCorrect_byMagic | Binary bit 1 | +1 |
| isStrengthCorrect_byFire | Binary bit 2 | +1 |
| isDexterityCorrect_byFire | Binary bit 3 | +1 |
| isMagicCorrect_byFire | Binary bit 4 | +1 |
| isFaithCorrect_byFire | Binary bit 5 | +1 |
| isLuckCorrect_byFire | Binary bit 6 | +1 |
| isStrengthCorrect_byThunder | Binary bit 7 | +1 |
| isDexterityCorrect_byThunder | Binary bit 0 | +2 |
| isMagicCorrect_byThunder | Binary bit 1 | +2 |
| isFaithCorrect_byThunder | Binary bit 2 | +2 |
| isLuckCorrect_byThunder | Binary bit 3 | +2 |
| isStrengthCorrect_byDark | Binary bit 4 | +2 |
| isDexterityCorrect_byDark | Binary bit 5 | +2 |
| isMagicCorrect_byDark | Binary bit 6 | +2 |
| isFaithCorrect_byDark | Binary bit 7 | +2 |
| isLuckCorrect_byDark | Binary bit 0 | +3 |
| overwriteStrengthCorrectRate_byPhysics | 2 Bytes | +4 |
| overwriteDexterityCorrectRate_byPhysics | 2 Bytes | +6 |
| overwriteMagicCorrectRate_byPhysics | 2 Bytes | +8 |
| overwriteFaithCorrectRate_byPhysics | 2 Bytes | +A |
| overwriteLuckCorrectRate_byPhysics | 2 Bytes | +C |
| overwriteStrengthCorrectRate_byMagic | 2 Bytes | +E |
| overwriteDexterityCorrectRate_byMagic | 2 Bytes | +10 |
| overwriteMagicCorrectRate_byMagic | 2 Bytes | +12 |
| overwriteFaithCorrectRate_byMagic | 2 Bytes | +14 |
| overwriteLuckCorrectRate_byMagic | 2 Bytes | +16 |
| overwriteStrengthCorrectRate_byFire | 2 Bytes | +18 |
| overwriteDexterityCorrectRate_byFire | 2 Bytes | +1A |
| overwriteMagicCorrectRate_byFire | 2 Bytes | +1C |
| overwriteFaithCorrectRate_byFire | 2 Bytes | +1E |
| overwriteLuckCorrectRate_byFire | 2 Bytes | +20 |
| overwriteStrengthCorrectRate_byThunder | 2 Bytes | +22 |
| overwriteDexterityCorrectRate_byThunder | 2 Bytes | +24 |
| overwriteMagicCorrectRate_byThunder | 2 Bytes | +26 |
| overwriteFaithCorrectRate_byThunder | 2 Bytes | +28 |
| overwriteLuckCorrectRate_byThunder | 2 Bytes | +2A |
| overwriteStrengthCorrectRate_byDark | 2 Bytes | +2C |
| overwriteDexterityCorrectRate_byDark | 2 Bytes | +2E |
| overwriteMagicCorrectRate_byDark | 2 Bytes | +30 |
| overwriteFaithCorrectRate_byDark | 2 Bytes | +32 |
| overwriteLuckCorrectRate_byDark | 2 Bytes | +34 |
| InfluenceStrengthCorrectRate_byPhysics | 2 Bytes | +36 |
| InfluenceDexterityCorrectRate_byPhysics | 2 Bytes | +38 |
| InfluenceMagicCorrectRate_byPhysics | 2 Bytes | +3A |
| InfluenceFaithCorrectRate_byPhysics | 2 Bytes | +3C |
| InfluenceLuckCorrectRate_byPhysics | 2 Bytes | +3E |
| InfluenceStrengthCorrectRate_byMagic | 2 Bytes | +40 |
| InfluenceDexterityCorrectRate_byMagic | 2 Bytes | +42 |
| InfluenceMagicCorrectRate_byMagic | 2 Bytes | +44 |
| InfluenceFaithCorrectRate_byMagic | 2 Bytes | +46 |
| InfluenceLuckCorrectRate_byMagic | 2 Bytes | +48 |
| InfluenceStrengthCorrectRate_byFire | 2 Bytes | +4A |
| InfluenceDexterityCorrectRate_byFire | 2 Bytes | +4C |
| InfluenceMagicCorrectRate_byFire | 2 Bytes | +4E |
| InfluenceFaithCorrectRate_byFire | 2 Bytes | +50 |
| InfluenceLuckCorrectRate_byFire | 2 Bytes | +52 |
| InfluenceStrengthCorrectRate_byThunder | 2 Bytes | +54 |
| InfluenceDexterityCorrectRate_byThunder | 2 Bytes | +56 |
| InfluenceMagicCorrectRate_byThunder | 2 Bytes | +58 |
| InfluenceFaithCorrectRate_byThunder | 2 Bytes | +5A |
| InfluenceLuckCorrectRate_byThunder | 2 Bytes | +5C |
| InfluenceStrengthCorrectRate_byDark | 2 Bytes | +5E |
| InfluenceDexterityCorrectRate_byDark | 2 Bytes | +60 |
| InfluenceMagicCorrectRate_byDark | 2 Bytes | +62 |
| InfluenceFaithCorrectRate_byDark | 2 Bytes | +64 |
| InfluenceLuckCorrectRate_byDark | 2 Bytes | +66 |

## [73] FootSfxParam  (records 4030730..4030732)

| Field | Type | Offset |
|---|---|---|
| sfxId_00 | 4 Bytes | +0 |
| sfxId_01 | 4 Bytes | +4 |
| sfxId_02 | 4 Bytes | +8 |
| sfxId_03 | 4 Bytes | +C |
| sfxId_04 | 4 Bytes | +10 |
| sfxId_05 | 4 Bytes | +14 |
| sfxId_06 | 4 Bytes | +18 |
| sfxId_07 | 4 Bytes | +1C |
| sfxId_08 | 4 Bytes | +20 |
| sfxId_09 | 4 Bytes | +24 |
| sfxId_10 | 4 Bytes | +28 |
| sfxId_11 | 4 Bytes | +2C |
| sfxId_12 | 4 Bytes | +30 |
| sfxId_13 | 4 Bytes | +34 |
| sfxId_14 | 4 Bytes | +38 |
| sfxId_15 | 4 Bytes | +3C |
| sfxId_16 | 4 Bytes | +40 |
| sfxId_17 | 4 Bytes | +44 |
| sfxId_18 | 4 Bytes | +48 |
| sfxId_19 | 4 Bytes | +4C |
| sfxId_20 | 4 Bytes | +50 |
| sfxId_21 | 4 Bytes | +54 |
| sfxId_22 | 4 Bytes | +58 |
| sfxId_23 | 4 Bytes | +5C |
| sfxId_24 | 4 Bytes | +60 |
| sfxId_25 | 4 Bytes | +64 |
| sfxId_26 | 4 Bytes | +68 |
| sfxId_27 | 4 Bytes | +6C |
| sfxId_28 | 4 Bytes | +70 |
| sfxId_29 | 4 Bytes | +74 |
| sfxId_30 | 4 Bytes | +78 |
| sfxId_31 | 4 Bytes | +7C |
| sfxId_32 | 4 Bytes | +80 |
| sfxId_33 | 4 Bytes | +84 |
| sfxId_34 | 4 Bytes | +88 |
| sfxId_35 | 4 Bytes | +8C |
| sfxId_36 | 4 Bytes | +90 |
| sfxId_37 | 4 Bytes | +94 |
| sfxId_38 | 4 Bytes | +98 |
| sfxId_39 | 4 Bytes | +9C |
| sfxId_40 | 4 Bytes | +A0 |
| sfxId_41 | 4 Bytes | +A4 |
| sfxId_42 | 4 Bytes | +A8 |
| sfxId_43 | 4 Bytes | +AC |
| sfxId_44 | 4 Bytes | +B0 |
| sfxId_45 | 4 Bytes | +B4 |
| sfxId_46 | 4 Bytes | +B8 |
| sfxId_47 | 4 Bytes | +BC |
| sfxId_48 | 4 Bytes | +C0 |
| sfxId_49 | 4 Bytes | +C4 |
| sfxId_50 | 4 Bytes | +C8 |
| sfxId_51 | 4 Bytes | +CC |
| sfxId_52 | 4 Bytes | +D0 |
| sfxId_53 | 4 Bytes | +D4 |
| sfxId_54 | 4 Bytes | +D8 |
| sfxId_55 | 4 Bytes | +DC |
| sfxId_56 | 4 Bytes | +E0 |
| sfxId_57 | 4 Bytes | +E4 |
| sfxId_58 | 4 Bytes | +E8 |
| sfxId_59 | 4 Bytes | +EC |
| sfxId_60 | 4 Bytes | +F0 |
| sfxId_61 | 4 Bytes | +F4 |
| sfxId_62 | 4 Bytes | +F8 |
| sfxId_63 | 4 Bytes | +FC |
| sfxId_64 | 4 Bytes | +100 |
| sfxId_65 | 4 Bytes | +104 |
| sfxId_66 | 4 Bytes | +108 |
| sfxId_67 | 4 Bytes | +10C |
| sfxId_68 | 4 Bytes | +110 |
| sfxId_69 | 4 Bytes | +114 |
| sfxId_70 | 4 Bytes | +118 |
| sfxId_71 | 4 Bytes | +11C |
| sfxId_72 | 4 Bytes | +120 |
| sfxId_73 | 4 Bytes | +124 |
| sfxId_74 | 4 Bytes | +128 |
| sfxId_75 | 4 Bytes | +12C |
| sfxId_76 | 4 Bytes | +130 |
| sfxId_77 | 4 Bytes | +134 |
| sfxId_78 | 4 Bytes | +138 |
| sfxId_79 | 4 Bytes | +13C |
| sfxId_80 | 4 Bytes | +140 |
| sfxId_81 | 4 Bytes | +144 |
| sfxId_82 | 4 Bytes | +148 |
| sfxId_83 | 4 Bytes | +14C |
| sfxId_84 | 4 Bytes | +150 |
| sfxId_85 | 4 Bytes | +154 |
| sfxId_86 | 4 Bytes | +158 |
| sfxId_87 | 4 Bytes | +15C |
| sfxId_88 | 4 Bytes | +160 |
| sfxId_89 | 4 Bytes | +164 |
| sfxId_90 | 4 Bytes | +168 |
| sfxId_91 | 4 Bytes | +16C |
| sfxId_92 | 4 Bytes | +170 |
| sfxId_93 | 4 Bytes | +174 |
| sfxId_94 | 4 Bytes | +178 |
| sfxId_95 | 4 Bytes | +17C |
| sfxId_96 | 4 Bytes | +180 |
| sfxId_97 | 4 Bytes | +184 |
| sfxId_98 | 4 Bytes | +188 |
| sfxId_99 | 4 Bytes | +18C |
| sfxId_100 | 4 Bytes | +190 |
| sfxId_101 | 4 Bytes | +194 |
| sfxId_102 | 4 Bytes | +198 |
| sfxId_103 | 4 Bytes | +19C |
| sfxId_104 | 4 Bytes | +1A0 |
| sfxId_105 | 4 Bytes | +1A4 |
| sfxId_106 | 4 Bytes | +1A8 |
| sfxId_107 | 4 Bytes | +1AC |
| sfxId_108 | 4 Bytes | +1B0 |
| sfxId_109 | 4 Bytes | +1B4 |
| sfxId_110 | 4 Bytes | +1B8 |
| sfxId_111 | 4 Bytes | +1BC |
| sfxId_112 | 4 Bytes | +1C0 |
| sfxId_113 | 4 Bytes | +1C4 |
| sfxId_114 | 4 Bytes | +1C8 |
| sfxId_115 | 4 Bytes | +1CC |
| sfxId_116 | 4 Bytes | +1D0 |
| sfxId_117 | 4 Bytes | +1D4 |
| sfxId_118 | 4 Bytes | +1D8 |
| sfxId_119 | 4 Bytes | +1DC |
| sfxId_120 | 4 Bytes | +1E0 |
| sfxId_121 | 4 Bytes | +1E4 |
| sfxId_122 | 4 Bytes | +1E8 |
| sfxId_123 | 4 Bytes | +1EC |
| sfxId_124 | 4 Bytes | +1F0 |
| sfxId_125 | 4 Bytes | +1F4 |
| sfxId_126 | 4 Bytes | +1F8 |
| sfxId_127 | 4 Bytes | +1FC |
| sfxId_128 | 4 Bytes | +200 |
| sfxId_129 | 4 Bytes | +204 |
| sfxId_130 | 4 Bytes | +208 |
| sfxId_131 | 4 Bytes | +20C |
| sfxId_132 | 4 Bytes | +210 |
| sfxId_133 | 4 Bytes | +214 |
| sfxId_134 | 4 Bytes | +218 |
| sfxId_135 | 4 Bytes | +21C |
| sfxId_136 | 4 Bytes | +220 |
| sfxId_137 | 4 Bytes | +224 |
| sfxId_138 | 4 Bytes | +228 |
| sfxId_139 | 4 Bytes | +22C |
| sfxId_140 | 4 Bytes | +230 |
| sfxId_141 | 4 Bytes | +234 |
| sfxId_142 | 4 Bytes | +238 |
| sfxId_143 | 4 Bytes | +23C |
| sfxId_144 | 4 Bytes | +240 |
| sfxId_145 | 4 Bytes | +244 |
| sfxId_146 | 4 Bytes | +248 |
| sfxId_147 | 4 Bytes | +24C |
| sfxId_148 | 4 Bytes | +250 |
| sfxId_149 | 4 Bytes | +254 |
| sfxId_150 | 4 Bytes | +258 |
| sfxId_151 | 4 Bytes | +25C |
| sfxId_152 | 4 Bytes | +260 |
| sfxId_153 | 4 Bytes | +264 |
| sfxId_154 | 4 Bytes | +268 |
| sfxId_155 | 4 Bytes | +26C |
| sfxId_156 | 4 Bytes | +270 |
| sfxId_157 | 4 Bytes | +274 |
| sfxId_158 | 4 Bytes | +278 |
| sfxId_159 | 4 Bytes | +27C |
| sfxId_160 | 4 Bytes | +280 |
| sfxId_161 | 4 Bytes | +284 |
| sfxId_162 | 4 Bytes | +288 |
| sfxId_163 | 4 Bytes | +28C |
| sfxId_164 | 4 Bytes | +290 |
| sfxId_165 | 4 Bytes | +294 |
| sfxId_166 | 4 Bytes | +298 |
| sfxId_167 | 4 Bytes | +29C |
| sfxId_168 | 4 Bytes | +2A0 |
| sfxId_169 | 4 Bytes | +2A4 |
| sfxId_170 | 4 Bytes | +2A8 |
| sfxId_171 | 4 Bytes | +2AC |
| sfxId_172 | 4 Bytes | +2B0 |
| sfxId_173 | 4 Bytes | +2B4 |
| sfxId_174 | 4 Bytes | +2B8 |
| sfxId_175 | 4 Bytes | +2BC |
| sfxId_176 | 4 Bytes | +2C0 |
| sfxId_177 | 4 Bytes | +2C4 |
| sfxId_178 | 4 Bytes | +2C8 |
| sfxId_179 | 4 Bytes | +2CC |
| sfxId_180 | 4 Bytes | +2D0 |
| sfxId_181 | 4 Bytes | +2D4 |
| sfxId_182 | 4 Bytes | +2D8 |
| sfxId_183 | 4 Bytes | +2DC |
| sfxId_184 | 4 Bytes | +2E0 |
| sfxId_185 | 4 Bytes | +2E4 |
| sfxId_186 | 4 Bytes | +2E8 |
| sfxId_187 | 4 Bytes | +2EC |
| sfxId_188 | 4 Bytes | +2F0 |
| sfxId_189 | 4 Bytes | +2F4 |
| sfxId_190 | 4 Bytes | +2F8 |
| sfxId_191 | 4 Bytes | +2FC |
| sfxId_192 | 4 Bytes | +300 |
| sfxId_193 | 4 Bytes | +304 |
| sfxId_194 | 4 Bytes | +308 |
| sfxId_195 | 4 Bytes | +30C |
| sfxId_196 | 4 Bytes | +310 |
| sfxId_197 | 4 Bytes | +314 |
| sfxId_198 | 4 Bytes | +318 |
| sfxId_199 | 4 Bytes | +31C |

## [74] MaterialExParam  (records 4030740..4030742)

| Field | Type | Offset |
|---|---|---|
| paramName | String | +0 |
| materialId | 4 Bytes | +20 |
| materialParamValue0 | Float | +24 |
| materialParamValue1 | Float | +28 |
| materialParamValue2 | Float | +2C |
| materialParamValue3 | Float | +30 |
| materialParamValue4 | Float | +34 |

## [75] HPEstusFlaskRecoveryParam  (records 4030750..4030752)

| Field | Type | Offset |
|---|---|---|
| host | Byte | +0 |
| invadeOrb_None | Byte | +1 |
| invadeOrb_Umbasa | Byte | +2 |
| invadeOrb_Berserker | Byte | +3 |
| invadeOrb_Sinners | Byte | +4 |
| invadeSign_None | Byte | +5 |
| invadeSign_Umbasa | Byte | +6 |
| invadeSign_Berserker | Byte | +7 |
| invadeSign_Sinners | Byte | +8 |
| invadeRing_Sinners | Byte | +9 |
| invadeRing_Rosalia | Byte | +A |
| invadeRing_Forest | Byte | +B |
| coopSign_None | Byte | +C |
| coopSign_Umbasa | Byte | +D |
| coopSign_Berserker | Byte | +E |
| coopSign_Sinners | Byte | +F |
| coopRing_RedHunter | Byte | +10 |
| invadeRing_Anor | Byte | +11 |
| paramReplaceRate | 2 Bytes | +12 |
| paramReplaceId | 4 Bytes | +14 |

## [76] MPEstusFlaskRecoveryParam  (records 4030760..4030762)

| Field | Type | Offset |
|---|---|---|
| RecoveryCount6 | Byte | +0 |
| RecoveryCount7 | Byte | +1 |
| RecoveryCount8 | Byte | +2 |
| RecoveryCount9 | Byte | +3 |
| RecoveryCount10 | Byte | +4 |
| RecoveryCount11 | Byte | +5 |
| RecoveryCount12 | Byte | +6 |
| RecoveryCount13 | Byte | +7 |
| RecoveryCount14 | Byte | +8 |
| RecoveryCount15 | Byte | +9 |
| RecoveryCount16 | Byte | +A |
| RecoveryCount17 | Byte | +B |
| RecoveryCount18 | Byte | +C |
| RecoveryCount19 | Byte | +D |
| RecoveryCount20 | Byte | +E |
| RecoveryCount21 | Byte | +F |
| RecoveryCount22 | Byte | +10 |
| RecoveryCount23 | Byte | +11 |

## [77] MultiPlayCorrectionParam  (records 4030770..4030772)

| Field | Type | Offset |
|---|---|---|
| disableParam_NT | Binary bit 0 | +0 |
| client1SpEffectId | 4 Bytes | +4 |
| client2SpEffectId | 4 Bytes | +8 |
| client3SpEffectId | 4 Bytes | +C |
| bOverrideSpEffect | Byte | +10 |

## [78] MenuOffscrRendParam  (records 4030780..4030782)

| Field | Type | Offset |
|---|---|---|
| camAtPosX | Float | +0 |
| camAtPosY | Float | +4 |
| camAtPosZ | Float | +8 |
| camDist | Float | +C |
| camRotX | Float | +10 |
| camRotY | Float | +14 |
| camFov | Float | +18 |
| camDistMin | Float | +1C |
| camDistMax | Float | +20 |
| camRotXMin | Float | +24 |
| camRotXMax | Float | +28 |
| GparamID | 4 Bytes | +2C |
| envTexId | 4 Bytes | +30 |
| Grapm_ID_forPS4 | 4 Bytes | +34 |
| Grapm_ID_forXB1 | 4 Bytes | +38 |

## [79] ClearCountCorrectParam  (records 4030790..4030792)

| Field | Type | Offset |
|---|---|---|
| MaxHpRate | Float | +0 |
| MaxMpRate | Float | +4 |
| MaxStaminaRate | Float | +8 |
| PhysicsAttackRate | Float | +C |
| SlashAttackRate | Float | +10 |
| BlowAttackRate | Float | +14 |
| ThrustAttackRate | Float | +18 |
| NeturalAttackRate | Float | +1C |
| MagicAttackRate | Float | +20 |
| FireAttackRate | Float | +24 |
| ThunderAttackRate | Float | +28 |
| DarkAttackRate | Float | +2C |
| PhysicsDefenseRate | Float | +30 |
| MagicDefenseRate | Float | +34 |
| FireDefenseRate | Float | +38 |
| ThunderDefenseRate | Float | +3C |
| DarkDefenseRate | Float | +40 |
| StaminaAttackRate | Float | +44 |
| SoulRate | Float | +48 |
| PoisionResistRate | Float | +4C |
| DiseaseResistRate | Float | +50 |
| BloodResistRate | Float | +54 |
| CurseResistRate | Float | +58 |
| FreezeResistRate | Float | +5C |
| BloodDamageRate | Float | +60 |
| SuperArmorDamageRate | Float | +64 |
| FreezeDamageRate | Float | +68 |
| SleepResistRate | Float | +6C |
| MadnessResistRate | Float | +70 |
| SleepDamageRate | Float | +74 |
| MadnessDamageRate | Float | +78 |

## [80] MapMimicryEstablishmentParam  (records 4030800..4030802)

| Field | Type | Offset |
|---|---|---|
| mimicryEstablishment0 | Float | +0 |
| mimicryEstablishment1 | Float | +4 |
| mimicryEstablishment2 | Float | +8 |
| mimicryBeginSfxId0 | 4 Bytes | +C |
| mimicrySfxId0 | 4 Bytes | +10 |
| mimicryEndSfxId0 | 4 Bytes | +14 |
| mimicryBeginSfxId1 | 4 Bytes | +18 |
| mimicrySfxId1 | 4 Bytes | +1C |
| mimicryEndSfxId1 | 4 Bytes | +20 |
| mimicryBeginSfxId2 | 4 Bytes | +24 |
| mimicrySfxId2 | 4 Bytes | +28 |
| mimicryEndSfxId2 | 4 Bytes | +2C |

## [81] WetAspectParam  (records 4030810..4030812)

| Field | Type | Offset |
|---|---|---|
| baseColorR | Byte | +0 |
| baseColorG | Byte | +1 |
| baseColorB | Byte | +2 |
| baseColorA | Float | +4 |
| metallic | Byte | +8 |
| metallicRate | Float | +C |
| shininessRate | Float | +10 |
| shininess | Byte | +14 |

## [82] Ash of War  (records 4030820..4030822)

| Field | Type | Offset |
|---|---|---|
| disableParam_NT | Binary bit 0 | +0 |
| swordArtsType | Byte | +4 |
| artsSpeedType | Byte | +5 |
| refStatus | Byte | +6 |
| isRefRightArts | Binary bit 0 | +7 |
| isGrayoutLeftHand | Binary bit 1 | +7 |
| isGrayoutRightHand | Binary bit 2 | +7 |
| isGrayoutBothHand | Binary bit 3 | +7 |
| usePoint_L1 | Byte | +8 |
| usePoint_L2 | Byte | +9 |
| usePoint_R1 | Byte | +A |
| usePoint_R2 | Byte | +B |
| textId | 4 Bytes | +C |
| useMagicPoint_L1 | 2 Bytes | +10 |
| useMagicPoint_L2 | 2 Bytes | +12 |
| useMagicPoint_R1 | 2 Bytes | +14 |
| useMagicPoint_R2 | 2 Bytes | +16 |
| shieldIconType | Byte | +18 |
| iconId | 2 Bytes | +1A |
| aiUsageId | 4 Bytes | +1C |

## [83] KnowledgeLoadScreenItemParam  (records 4030830..4030832)

| Field | Type | Offset |
|---|---|---|
| disableParam_NT | Binary bit 0 | +0 |
| unlockFlagId | 4 Bytes | +4 |
| invalidFlagId | 4 Bytes | +8 |
| msgId | 4 Bytes | +C |

## [84] MultiHPEstusFlaskBonusParam  (records 4030840..4030842)

| Field | Type | Offset |
|---|---|---|
| host | Byte | +0 |
| WhiteGhost_None | Byte | +1 |
| WhiteGhost_Umbasa | Byte | +2 |
| WhiteGhost_Berserker | Byte | +3 |
| BlackGhost_None_Sign | Byte | +4 |
| BlackGhost_Umbasa_Sign | Byte | +5 |
| BlackGhost_Berserker_Sign | Byte | +6 |
| BlackGhost_None_Invade | Byte | +7 |
| BlackGhost_Umbasa_Invade | Byte | +8 |
| BlackGhost_Berserker_Invade | Byte | +9 |
| RedHunter1 | Byte | +A |
| RedHunter2 | Byte | +B |
| GuardianOfForest | Byte | +C |
| GuardianOfAnor | Byte | +D |
| BattleRoyal | Byte | +E |
| YellowMonk | Byte | +F |

## [85] MultiMPEstusFlaskBonusParam  (records 4030850..4030852)

| Field | Type | Offset |
|---|---|---|
| host | Byte | +0 |
| WhiteGhost_None | Byte | +1 |
| WhiteGhost_Umbasa | Byte | +2 |
| WhiteGhost_Berserker | Byte | +3 |
| BlackGhost_None_Sign | Byte | +4 |
| BlackGhost_Umbasa_Sign | Byte | +5 |
| BlackGhost_Berserker_Sign | Byte | +6 |
| BlackGhost_None_Invade | Byte | +7 |
| BlackGhost_Umbasa_Invade | Byte | +8 |
| BlackGhost_Berserker_Invade | Byte | +9 |
| RedHunter1 | Byte | +A |
| RedHunter2 | Byte | +B |
| GuardianOfForest | Byte | +C |
| GuardianOfAnor | Byte | +D |
| BattleRoyal | Byte | +E |
| YellowMonk | Byte | +F |

## [86] MultiSoulBonusRateParam  (records 4030860..4030862)

| Field | Type | Offset |
|---|---|---|
| host | Float | +0 |
| WhiteGhost_None | Float | +4 |
| WhiteGhost_Umbasa | Float | +8 |
| WhiteGhost_Berserker | Float | +C |
| BlackGhost_None_Sign | Float | +10 |
| BlackGhost_Umbasa_Sign | Float | +14 |
| BlackGhost_Berserker_Sign | Float | +18 |
| BlackGhost_None_Invade | Float | +1C |
| BlackGhost_Umbasa_Invade | Float | +20 |
| BlackGhost_Berserker_Invade | Float | +24 |
| RedHunter1 | Float | +28 |
| RedHunter2 | Float | +2C |
| GuardianOfForest | Float | +30 |
| GuardianOfAnor | Float | +34 |
| BattleRoyal | Float | +38 |
| YellowMonk | Float | +3C |

## [87] WorldMapPointParam  (records 4030870..4030872)

| Field | Type | Offset |
|---|---|---|
| disableParam_NT | Binary bit 0 | +0 |
| eventFlagId | 4 Bytes | +4 |
| distViewEventFlagId | 4 Bytes | +8 |
| iconId | 2 Bytes | +C |
| bgmPlaceType | 2 Bytes | +E |
| isAreaIcon | Binary bit 0 | +10 |
| isOverrideDistViewMarkPos | Binary bit 1 | +10 |
| isEnableNoText | Binary bit 2 | +10 |
| areaNo_forDistViewMark | Byte | +11 |
| gridXNo_forDistViewMark | Byte | +12 |
| gridZNo_forDistViewMark | Byte | +13 |
| clearedEventFlagId | 4 Bytes | +14 |
| dispMask00 | Binary bit 0 | +18 |
| dispMask01 | Binary bit 1 | +18 |
| distViewIconId | 2 Bytes | +1A |
| angle | Float | +1C |
| areaNo | Byte | +20 |
| gridXNo | Byte | +21 |
| gridZNo | Byte | +22 |
| posX | Float | +24 |
| posY | Float | +28 |
| posZ | Float | +2C |
| textId1 | 4 Bytes | +30 |
| textEnableFlagId1 | 4 Bytes | +34 |
| textDisableFlagId1 | 4 Bytes | +38 |
| textId2 | 4 Bytes | +3C |
| textEnableFlagId2 | 4 Bytes | +40 |
| textDisableFlagId2 | 4 Bytes | +44 |
| textId3 | 4 Bytes | +48 |
| textEnableFlagId3 | 4 Bytes | +4C |
| textDisableFlagId3 | 4 Bytes | +50 |
| textId4 | 4 Bytes | +54 |
| textEnableFlagId4 | 4 Bytes | +58 |
| textDisableFlagId4 | 4 Bytes | +5C |
| textId5 | 4 Bytes | +60 |
| textEnableFlagId5 | 4 Bytes | +64 |
| textDisableFlagId5 | 4 Bytes | +68 |
| textId6 | 4 Bytes | +6C |
| textEnableFlagId6 | 4 Bytes | +70 |
| textDisableFlagId6 | 4 Bytes | +74 |
| textId7 | 4 Bytes | +78 |
| textEnableFlagId7 | 4 Bytes | +7C |
| textDisableFlagId7 | 4 Bytes | +80 |
| textId8 | 4 Bytes | +84 |
| textEnableFlagId8 | 4 Bytes | +88 |
| textDisableFlagId8 | 4 Bytes | +8C |
| textType1 | Byte | +90 |
| textType2 | Byte | +91 |
| textType3 | Byte | +92 |
| textType4 | Byte | +93 |
| textType5 | Byte | +94 |
| textType6 | Byte | +95 |
| textType7 | Byte | +96 |
| textType8 | Byte | +97 |
| distViewId | 4 Bytes | +98 |
| posX_forDistViewMark | Float | +9C |
| posY_forDistViewMark | Float | +A0 |
| posZ_forDistViewMark | Float | +A4 |
| distViewId1 | 4 Bytes | +A8 |
| distViewId2 | 4 Bytes | +AC |
| distViewId3 | 4 Bytes | +B0 |
| dispMinZoomStep | Byte | +B4 |
| selectMinZoomStep | Byte | +B5 |
| entryFEType | Byte | +B6 |
| unkC0 | 4 Bytes | +C0 |
| unkC4 | 4 Bytes | +C4 |
| unkC8 | 4 Bytes | +C8 |
| unkCC | 4 Bytes | +CC |
| unkD0 | 4 Bytes | +D0 |
| unkD4 | 4 Bytes | +D4 |
| unkD8 | 4 Bytes | +D8 |
| unkDC | 4 Bytes | +DC |
| unkE0 | 4 Bytes | +E0 |
| unkE4 | 4 Bytes | +E4 |
| unkE8 | 4 Bytes | +E8 |
| unkEC | 4 Bytes | +EC |
| unkF0 | 4 Bytes | +F0 |
| unkF4 | 4 Bytes | +F4 |
| unkF8 | 4 Bytes | +F8 |
| unkFC | 4 Bytes | +FC |

## [88] WorldMapPieceParam  (records 4030880..4030882)

| Field | Type | Offset |
|---|---|---|
| disableParam_NT | Binary bit 0 | +0 |
| openEventFlagId | 4 Bytes | +4 |
| openTravelAreaLeft | Float | +8 |
| openTravelAreaRight | Float | +C |
| openTravelAreaTop | Float | +10 |
| openTravelAreaBottom | Float | +14 |
| acquisitionEventFlagId | 4 Bytes | +18 |
| acquisitionEventScale | Float | +1C |
| acquisitionEventCenterX | Float | +20 |
| acquisitionEventCenterY | Float | +24 |
| acquisitionEventResScale | Float | +28 |
| acquisitionEventResOffsetX | Float | +2C |
| acquisitionEventResOffsetY | Float | +30 |

## [89] WorldMapLegacyConvParam  (records 4030890..4030892)

| Field | Type | Offset |
|---|---|---|
| disableParam_NT | Binary bit 0 | +0 |
| srcAreaNo | Byte | +4 |
| srcGridXNo | Byte | +5 |
| srcGridZNo | Byte | +6 |
| srcPosX | Float | +8 |
| srcPosY | Float | +C |
| srcPosZ | Float | +10 |
| dstAreaNo | Byte | +14 |
| dstGridXNo | Byte | +15 |
| dstGridZNo | Byte | +16 |
| dstPosX | Float | +18 |
| dstPosY | Float | +1C |
| dstPosZ | Float | +20 |
| isBasePoint | Binary bit 0 | +24 |

## [90] WorldMapPlaceNameParam  (records 4030900..4030902)

| Field | Type | Offset |
|---|---|---|
| disableParam_NT | Binary bit 0 | +0 |
| worldMapPieceId | 4 Bytes | +4 |
| textId | 4 Bytes | +8 |
| areaNo | Byte | +10 |
| gridXNo | Byte | +11 |
| gridZNo | Byte | +12 |
| posX | Float | +14 |
| posY | Float | +18 |
| posZ | Float | +1C |

## [91] ChrModelParam  (records 4030910..4030912)

| Field | Type | Offset |
|---|---|---|
| disableParam_NT | Binary bit 0 | +0 |
| modelMemoryType | Byte | +4 |
| texMemoryType | Byte | +5 |
| cameraDitherFadeId | 2 Bytes | +6 |
| reportAnimMemSizeMb | Float | +8 |

## [92] LoadBalancerParam  (records 4030920..4030922)

| Field | Type | Offset |
|---|---|---|
| lowerFpsThreshold | Float | +0 |
| upperFpsThreshold | Float | +4 |
| lowerFpsContinousCount | 4 Bytes | +8 |
| upperFpsContinousCount | 4 Bytes | +C |
| downAfterChangeSleep | 4 Bytes | +10 |
| upAfterChangeSleep | 4 Bytes | +14 |
| postProcessLightShaft | Byte | +18 |
| postProcessBloom | Byte | +19 |
| postProcessGlow | Byte | +1A |
| postProcessAA | Byte | +1B |
| postProcessSSAO | Byte | +1C |
| postProcessDOF | Byte | +1D |
| postProcessMotionBlur | Byte | +1E |
| postProcessMotionBlurIteration | Byte | +1F |
| shadowBlur | Byte | +21 |
| sfxParticleHalf | Byte | +22 |
| sfxReflection | Byte | +23 |
| sfxWaterInteraction | Byte | +24 |
| sfxGlow | Byte | +25 |
| sfxDistortion | Byte | +26 |
| sftSoftSprite | Byte | +27 |
| sfxLightShaft | Byte | +28 |
| sfxScaleRenderDistanceScale | Byte | +29 |
| dynamicResolution | Byte | +2A |
| shadowCascade0ResolutionHalf | Byte | +2B |
| shadowCascade1ResolutionHalf | Byte | +2C |
| chrWetDisablePlayer | Byte | +2D |
| chrWetDisableRemotePlayer | Byte | +2E |
| chrWetDisableEnemy | Byte | +2F |
| dynamicResolutionPercentageMin | Byte | +30 |
| dynamicResolutionPercentageMax | Byte | +31 |

## [93] LoadBalancerDrawDistScaleParam  (records 4030930..4030932)

| Field | Type | Offset |
|---|---|---|
| Lv00 | Float | +0 |
| Lv01 | Float | +4 |
| Lv02 | Float | +8 |
| Lv03 | Float | +C |
| Lv04 | Float | +10 |
| Lv05 | Float | +14 |
| Lv06 | Float | +18 |
| Lv07 | Float | +1C |
| Lv08 | Float | +20 |
| Lv09 | Float | +24 |
| Lv10 | Float | +28 |
| Lv11 | Float | +2C |
| Lv12 | Float | +30 |
| Lv13 | Float | +34 |
| Lv14 | Float | +38 |
| Lv15 | Float | +3C |
| Lv16 | Float | +40 |
| Lv17 | Float | +44 |
| Lv18 | Float | +48 |
| Lv19 | Float | +4C |
| Lv20 | Float | +50 |

## [94] LoadBalancerDrawDistScaleParam_ps4  (records 4030940..4030942)

| Field | Type | Offset |
|---|---|---|
| Lv00 | Float | +0 |
| Lv01 | Float | +4 |
| Lv02 | Float | +8 |
| Lv03 | Float | +C |
| Lv04 | Float | +10 |
| Lv05 | Float | +14 |
| Lv06 | Float | +18 |
| Lv07 | Float | +1C |
| Lv08 | Float | +20 |
| Lv09 | Float | +24 |
| Lv10 | Float | +28 |
| Lv11 | Float | +2C |
| Lv12 | Float | +30 |
| Lv13 | Float | +34 |
| Lv14 | Float | +38 |
| Lv15 | Float | +3C |
| Lv16 | Float | +40 |
| Lv17 | Float | +44 |
| Lv18 | Float | +48 |
| Lv19 | Float | +4C |
| Lv20 | Float | +50 |

## [95] LoadBalancerDrawDistScaleParam_ps5  (records 4030950..4030952)

| Field | Type | Offset |
|---|---|---|
| Lv00 | Float | +0 |
| Lv01 | Float | +4 |
| Lv02 | Float | +8 |
| Lv03 | Float | +C |
| Lv04 | Float | +10 |
| Lv05 | Float | +14 |
| Lv06 | Float | +18 |
| Lv07 | Float | +1C |
| Lv08 | Float | +20 |
| Lv09 | Float | +24 |
| Lv10 | Float | +28 |
| Lv11 | Float | +2C |
| Lv12 | Float | +30 |
| Lv13 | Float | +34 |
| Lv14 | Float | +38 |
| Lv15 | Float | +3C |
| Lv16 | Float | +40 |
| Lv17 | Float | +44 |
| Lv18 | Float | +48 |
| Lv19 | Float | +4C |
| Lv20 | Float | +50 |

## [96] LoadBalancerDrawDistScaleParam_xb1  (records 4030960..4030962)

| Field | Type | Offset |
|---|---|---|
| Lv00 | Float | +0 |
| Lv01 | Float | +4 |
| Lv02 | Float | +8 |
| Lv03 | Float | +C |
| Lv04 | Float | +10 |
| Lv05 | Float | +14 |
| Lv06 | Float | +18 |
| Lv07 | Float | +1C |
| Lv08 | Float | +20 |
| Lv09 | Float | +24 |
| Lv10 | Float | +28 |
| Lv11 | Float | +2C |
| Lv12 | Float | +30 |
| Lv13 | Float | +34 |
| Lv14 | Float | +38 |
| Lv15 | Float | +3C |
| Lv16 | Float | +40 |
| Lv17 | Float | +44 |
| Lv18 | Float | +48 |
| Lv19 | Float | +4C |
| Lv20 | Float | +50 |

## [97] LoadBalancerDrawDistScaleParam_xb1x  (records 4030970..4030972)

| Field | Type | Offset |
|---|---|---|
| Lv00 | Float | +0 |
| Lv01 | Float | +4 |
| Lv02 | Float | +8 |
| Lv03 | Float | +C |
| Lv04 | Float | +10 |
| Lv05 | Float | +14 |
| Lv06 | Float | +18 |
| Lv07 | Float | +1C |
| Lv08 | Float | +20 |
| Lv09 | Float | +24 |
| Lv10 | Float | +28 |
| Lv11 | Float | +2C |
| Lv12 | Float | +30 |
| Lv13 | Float | +34 |
| Lv14 | Float | +38 |
| Lv15 | Float | +3C |
| Lv16 | Float | +40 |
| Lv17 | Float | +44 |
| Lv18 | Float | +48 |
| Lv19 | Float | +4C |
| Lv20 | Float | +50 |

## [98] LoadBalancerDrawDistScaleParam_xss  (records 4030980..4030982)

| Field | Type | Offset |
|---|---|---|
| Lv00 | Float | +0 |
| Lv01 | Float | +4 |
| Lv02 | Float | +8 |
| Lv03 | Float | +C |
| Lv04 | Float | +10 |
| Lv05 | Float | +14 |
| Lv06 | Float | +18 |
| Lv07 | Float | +1C |
| Lv08 | Float | +20 |
| Lv09 | Float | +24 |
| Lv10 | Float | +28 |
| Lv11 | Float | +2C |
| Lv12 | Float | +30 |
| Lv13 | Float | +34 |
| Lv14 | Float | +38 |
| Lv15 | Float | +3C |
| Lv16 | Float | +40 |
| Lv17 | Float | +44 |
| Lv18 | Float | +48 |
| Lv19 | Float | +4C |
| Lv20 | Float | +50 |

## [99] LoadBalancerDrawDistScaleParam_xsx  (records 4030990..4030992)

| Field | Type | Offset |
|---|---|---|
| Lv00 | Float | +0 |
| Lv01 | Float | +4 |
| Lv02 | Float | +8 |
| Lv03 | Float | +C |
| Lv04 | Float | +10 |
| Lv05 | Float | +14 |
| Lv06 | Float | +18 |
| Lv07 | Float | +1C |
| Lv08 | Float | +20 |
| Lv09 | Float | +24 |
| Lv10 | Float | +28 |
| Lv11 | Float | +2C |
| Lv12 | Float | +30 |
| Lv13 | Float | +34 |
| Lv14 | Float | +38 |
| Lv15 | Float | +3C |
| Lv16 | Float | +40 |
| Lv17 | Float | +44 |
| Lv18 | Float | +48 |
| Lv19 | Float | +4C |
| Lv20 | Float | +50 |

## [100] LoadBalancerNewDrawDistScaleParam_win64  (records 4031000..4031002)

| Field | Type | Offset |
|---|---|---|
| DrawDist_LvBegin | Byte | +0 |
| DrawDist_LvEnd | Byte | +1 |
| DrawDist_ScaleBegin | Float | +4 |
| DrawDist_ScaleEnd | Float | +8 |
| ShadwDrawDist_LvBegin | Byte | +C |
| ShadwDrawDist_LvEnd | Byte | +D |
| ShadwDrawDist_ScaleBegin | Float | +10 |
| ShadwDrawDist_ScaleEnd | Float | +14 |

## [101] LoadBalancerNewDrawDistScaleParam_ps4  (records 4031010..4031012)

| Field | Type | Offset |
|---|---|---|
| DrawDist_LvBegin | Byte | +0 |
| DrawDist_LvEnd | Byte | +1 |
| DrawDist_ScaleBegin | Float | +4 |
| DrawDist_ScaleEnd | Float | +8 |
| ShadwDrawDist_LvBegin | Byte | +C |
| ShadwDrawDist_LvEnd | Byte | +D |
| ShadwDrawDist_ScaleBegin | Float | +10 |
| ShadwDrawDist_ScaleEnd | Float | +14 |

## [102] LoadBalancerNewDrawDistScaleParam_ps5  (records 4031020..4031022)

| Field | Type | Offset |
|---|---|---|
| DrawDist_LvBegin | Byte | +0 |
| DrawDist_LvEnd | Byte | +1 |
| DrawDist_ScaleBegin | Float | +4 |
| DrawDist_ScaleEnd | Float | +8 |
| ShadwDrawDist_LvBegin | Byte | +C |
| ShadwDrawDist_LvEnd | Byte | +D |
| ShadwDrawDist_ScaleBegin | Float | +10 |
| ShadwDrawDist_ScaleEnd | Float | +14 |

## [103] LoadBalancerNewDrawDistScaleParam_xb1  (records 4031030..4031032)

| Field | Type | Offset |
|---|---|---|
| DrawDist_LvBegin | Byte | +0 |
| DrawDist_LvEnd | Byte | +1 |
| DrawDist_ScaleBegin | Float | +4 |
| DrawDist_ScaleEnd | Float | +8 |
| ShadwDrawDist_LvBegin | Byte | +C |
| ShadwDrawDist_LvEnd | Byte | +D |
| ShadwDrawDist_ScaleBegin | Float | +10 |
| ShadwDrawDist_ScaleEnd | Float | +14 |

## [104] LoadBalancerNewDrawDistScaleParam_xb1x  (records 4031040..4031042)

| Field | Type | Offset |
|---|---|---|
| DrawDist_LvBegin | Byte | +0 |
| DrawDist_LvEnd | Byte | +1 |
| DrawDist_ScaleBegin | Float | +4 |
| DrawDist_ScaleEnd | Float | +8 |
| ShadwDrawDist_LvBegin | Byte | +C |
| ShadwDrawDist_LvEnd | Byte | +D |
| ShadwDrawDist_ScaleBegin | Float | +10 |
| ShadwDrawDist_ScaleEnd | Float | +14 |

## [105] LoadBalancerNewDrawDistScaleParam_xss  (records 4031050..4031052)

| Field | Type | Offset |
|---|---|---|
| DrawDist_LvBegin | Byte | +0 |
| DrawDist_LvEnd | Byte | +1 |
| DrawDist_ScaleBegin | Float | +4 |
| DrawDist_ScaleEnd | Float | +8 |
| ShadwDrawDist_LvBegin | Byte | +C |
| ShadwDrawDist_LvEnd | Byte | +D |
| ShadwDrawDist_ScaleBegin | Float | +10 |
| ShadwDrawDist_ScaleEnd | Float | +14 |

## [106] LoadBalancerNewDrawDistScaleParam_xsx  (records 4031060..4031062)

| Field | Type | Offset |
|---|---|---|
| DrawDist_LvBegin | Byte | +0 |
| DrawDist_LvEnd | Byte | +1 |
| DrawDist_ScaleBegin | Float | +4 |
| DrawDist_ScaleEnd | Float | +8 |
| ShadwDrawDist_LvBegin | Byte | +C |
| ShadwDrawDist_LvEnd | Byte | +D |
| ShadwDrawDist_ScaleBegin | Float | +10 |
| ShadwDrawDist_ScaleEnd | Float | +14 |

## [107] WwiseValueToStrParam_Switch_AttackType  (records 4031070..4031072)

| Field | Type | Offset |
|---|---|---|
| disableParam_NT | Binary bit 0 | +0 |
| ParamStr | String | +4 |

## [108] WwiseValueToStrParam_Switch_DamageAmount  (records 4031080..4031082)

| Field | Type | Offset |
|---|---|---|
| disableParam_NT | Binary bit 0 | +0 |
| ParamStr | String | +4 |

## [109] WwiseValueToStrParam_Switch_DeffensiveMaterial  (records 4031090..4031092)

| Field | Type | Offset |
|---|---|---|
| disableParam_NT | Binary bit 0 | +0 |
| ParamStr | String | +4 |

## [110] WwiseValueToStrParam_Switch_HitStop  (records 4031100..4031102)

| Field | Type | Offset |
|---|---|---|
| disableParam_NT | Binary bit 0 | +0 |
| ParamStr | String | +4 |

## [111] WwiseValueToStrParam_Switch_OffensiveMaterial  (records 4031110..4031112)

| Field | Type | Offset |
|---|---|---|
| disableParam_NT | Binary bit 0 | +0 |
| ParamStr | String | +4 |

## [112] WwiseValueToStrParam_Switch_GrassHitType  (records 4031120..4031122)

| Field | Type | Offset |
|---|---|---|
| disableParam_NT | Binary bit 0 | +0 |
| ParamStr | String | +4 |

## [113] WwiseValueToStrParam_Switch_PlayerShoes  (records 4031130..4031132)

| Field | Type | Offset |
|---|---|---|
| disableParam_NT | Binary bit 0 | +0 |
| ParamStr | String | +4 |

## [114] WwiseValueToStrParam_Switch_PlayerEquipmentTops  (records 4031140..4031142)

| Field | Type | Offset |
|---|---|---|
| disableParam_NT | Binary bit 0 | +0 |
| ParamStr | String | +4 |

## [115] WwiseValueToStrParam_Switch_PlayerEquipmentBottoms  (records 4031150..4031152)

| Field | Type | Offset |
|---|---|---|
| disableParam_NT | Binary bit 0 | +0 |
| ParamStr | String | +4 |

## [116] WwiseValueToStrParam_Switch_PlayerVoiceType  (records 4031160..4031162)

| Field | Type | Offset |
|---|---|---|
| disableParam_NT | Binary bit 0 | +0 |
| ParamStr | String | +4 |

## [117] WwiseValueToStrParam_Switch_AttackStrength  (records 4031170..4031172)

| Field | Type | Offset |
|---|---|---|
| disableParam_NT | Binary bit 0 | +0 |
| ParamStr | String | +4 |

## [118] WwiseValueToStrParam_EnvPlaceType  (records 4031180..4031182)

| Field | Type | Offset |
|---|---|---|
| disableParam_NT | Binary bit 0 | +0 |
| ParamStr | String | +4 |

## [119] WeatherParam  (records 4031190..4031192)

| Field | Type | Offset |
|---|---|---|
| SfxId | 4 Bytes | +0 |
| WindSfxId | 4 Bytes | +4 |
| GroundHitSfxId | 4 Bytes | +8 |
| SoundId | 4 Bytes | +C |
| WetTime | Float | +10 |
| GparamId | 4 Bytes | +14 |
| NextLotIngameSecondsMin | 4 Bytes | +18 |
| NextLotIngameSecondsMax | 4 Bytes | +1C |
| WetSpEffectId00 | 4 Bytes | +20 |
| WetSpEffectId01 | 4 Bytes | +24 |
| WetSpEffectId02 | 4 Bytes | +28 |
| WetSpEffectId03 | 4 Bytes | +2C |
| WetSpEffectId04 | 4 Bytes | +30 |
| SfxIdInoor | 4 Bytes | +34 |
| SfxIdOutdoor | 4 Bytes | +38 |
| aiSightRate | Float | +3C |
| DistViewWeatherGparamOverrideWeight | Float | +40 |

## [120] WeatherLotParam  (records 4031200..4031202)

| Field | Type | Offset |
|---|---|---|
| disableParam_NT | Binary bit 0 | +0 |
| weatherType0 | 2 Bytes | +4 |
| weatherType1 | 2 Bytes | +6 |
| weatherType2 | 2 Bytes | +8 |
| weatherType3 | 2 Bytes | +A |
| weatherType4 | 2 Bytes | +C |
| weatherType5 | 2 Bytes | +E |
| weatherType6 | 2 Bytes | +10 |
| weatherType7 | 2 Bytes | +12 |
| weatherType8 | 2 Bytes | +14 |
| weatherType9 | 2 Bytes | +16 |
| weatherType10 | 2 Bytes | +18 |
| weatherType11 | 2 Bytes | +1A |
| weatherType12 | 2 Bytes | +1C |
| weatherType13 | 2 Bytes | +1E |
| weatherType14 | 2 Bytes | +20 |
| weatherType15 | 2 Bytes | +22 |
| lotteryWeight0 | 2 Bytes | +24 |
| lotteryWeight1 | 2 Bytes | +26 |
| lotteryWeight2 | 2 Bytes | +28 |
| lotteryWeight3 | 2 Bytes | +2A |
| lotteryWeight4 | 2 Bytes | +2C |
| lotteryWeight5 | 2 Bytes | +2E |
| lotteryWeight6 | 2 Bytes | +30 |
| lotteryWeight7 | 2 Bytes | +32 |
| lotteryWeight8 | 2 Bytes | +34 |
| lotteryWeight9 | 2 Bytes | +36 |
| lotteryWeight10 | 2 Bytes | +38 |
| lotteryWeight11 | 2 Bytes | +3A |
| lotteryWeight12 | 2 Bytes | +3C |
| lotteryWeight13 | 2 Bytes | +3E |
| lotteryWeight14 | 2 Bytes | +40 |
| lotteryWeight15 | 2 Bytes | +42 |
| timezoneLimit | Byte | +44 |
| timezoneStartHour | Byte | +45 |
| timezoneStartMinute | Byte | +46 |
| timezoneEndHour | Byte | +47 |
| timezoneEndMinute | Byte | +48 |

## [121] WeatherAssetCreateParam  (records 4031210..4031212)

| Field | Type | Offset |
|---|---|---|
| AssetId | 4 Bytes | +0 |
| SlotNo | 4 Bytes | +4 |
| CreateConditionType | Byte | +8 |
| TransitionSrcWeather | 2 Bytes | +C |
| TransitionDstWeather | 2 Bytes | +E |
| ElapsedTimeCheckweather | 2 Bytes | +10 |
| ElapsedTime | Float | +14 |
| CreateDelayTime | Float | +18 |
| CreateProbability | 4 Bytes | +1C |
| LifeTime | Float | +20 |
| FadeTime | Float | +24 |
| EnableCreateTimeMin | Float | +28 |
| EnableCreateTimeMax | Float | +2C |
| CreatePoint0 | 2 Bytes | +30 |
| CreatePoint1 | 2 Bytes | +32 |
| CreatePoint2 | 2 Bytes | +34 |
| CreatePoint3 | 2 Bytes | +36 |
| CreateAssetLimitId0 | Byte | +38 |
| CreateAssetLimitId1 | Byte | +39 |
| CreateAssetLimitId2 | Byte | +3A |
| CreateAssetLimitId3 | Byte | +3B |

## [122] WeatherAssetReplaceParam  (records 4031220..4031222)

| Field | Type | Offset |
|---|---|---|
| mapId | 4 Bytes | +0 |
| TransitionSrcWeather | 2 Bytes | +4 |
| isFireAsh | Byte | +8 |
| reserved2 | 4 Bytes | +C |
| AssetId0 | 4 Bytes | +10 |
| AssetId1 | 4 Bytes | +14 |
| AssetId2 | 4 Bytes | +18 |
| AssetId3 | 4 Bytes | +1C |
| AssetId4 | 4 Bytes | +20 |
| AssetId5 | 4 Bytes | +24 |
| AssetId6 | 4 Bytes | +28 |
| AssetId7 | 4 Bytes | +2C |
| CreateAssetLimitId0 | Byte | +38 |
| CreateAssetLimitId1 | Byte | +39 |
| CreateAssetLimitId2 | Byte | +3A |
| CreateAssetLimitId3 | Byte | +3B |

## [123] SpeedtreeParam  (records 4031230..4031232)

| Field | Type | Offset |
|---|---|---|
| MinFadeLeaf | Float | +0 |
| MinFadeFrond | Float | +4 |
| MinFadeBranch | Float | +8 |
| MinTranslucencyLeaf | Float | +C |
| MaxTranslucencyLeaf | Float | +10 |
| MinTranslucencyFrond | Float | +14 |
| MaxTranslucencyFrond | Float | +18 |
| MinTranslucencyBranch | Float | +1C |
| MaxTranslucencyBranch | Float | +20 |
| BillboardBackSpecularWeakenParam | Float | +24 |

## [124] RideParam  (records 4031240..4031242)

| Field | Type | Offset |
|---|---|---|
| atkChrId | 4 Bytes | +0 |
| defChrId | 4 Bytes | +4 |
| rideCamParamId | 4 Bytes | +8 |
| atkChrAnimId | 4 Bytes | +C |
| defChrAnimId | 4 Bytes | +10 |
| defAdjustDmyId | 4 Bytes | +14 |
| defCheckDmyId | 4 Bytes | +18 |
| diffAngMyToDef | Float | +1C |
| dist | Float | +20 |
| upperYRange | Float | +24 |
| lowerYRange | Float | +28 |
| diffAngMin | Float | +2C |
| diffAngMax | Float | +30 |

## [125] SeActivationRangeParam  (records 4031250..4031252)

| Field | Type | Offset |
|---|---|---|
| activateRange | Float | +0 |

## [126] RollingObjLotParam  (records 4031260..4031262)

| Field | Type | Offset |
|---|---|---|
| disableParam_NT | Binary bit 0 | +0 |
| AssetId_0 | 4 Bytes | +4 |
| AssetId_1 | 4 Bytes | +8 |
| AssetId_2 | 4 Bytes | +C |
| AssetId_3 | 4 Bytes | +10 |
| AssetId_4 | 4 Bytes | +14 |
| AssetId_5 | 4 Bytes | +18 |
| AssetId_6 | 4 Bytes | +1C |
| AssetId_7 | 4 Bytes | +20 |
| CreateWeight_0 | Byte | +24 |
| CreateWeight_1 | Byte | +25 |
| CreateWeight_2 | Byte | +26 |
| CreateWeight_3 | Byte | +27 |
| CreateWeight_4 | Byte | +28 |
| CreateWeight_5 | Byte | +29 |
| CreateWeight_6 | Byte | +2A |
| CreateWeight_7 | Byte | +2B |

## [127] NpcAiBehaviorProbability  (records 4031270..4031272)

| Field | Type | Offset |
|---|---|---|
| param000 | 2 Bytes | +0 |
| param001 | 2 Bytes | +2 |
| param002 | 2 Bytes | +4 |
| param003 | 2 Bytes | +6 |
| param004 | 2 Bytes | +8 |
| param005 | 2 Bytes | +A |
| param006 | 2 Bytes | +C |
| param007 | 2 Bytes | +E |
| param008 | 2 Bytes | +10 |
| param009 | 2 Bytes | +12 |
| param010 | 2 Bytes | +14 |
| param011 | 2 Bytes | +16 |
| param012 | 2 Bytes | +18 |
| param013 | 2 Bytes | +1A |
| param014 | 2 Bytes | +1C |
| param015 | 2 Bytes | +1E |
| param016 | 2 Bytes | +20 |
| param017 | 2 Bytes | +22 |
| param018 | 2 Bytes | +24 |
| param019 | 2 Bytes | +26 |
| param020 | 2 Bytes | +28 |
| param021 | 2 Bytes | +2A |
| param022 | 2 Bytes | +2C |
| param023 | 2 Bytes | +2E |
| param024 | 2 Bytes | +30 |
| param025 | 2 Bytes | +32 |
| param026 | 2 Bytes | +34 |
| param027 | 2 Bytes | +36 |
| param028 | 2 Bytes | +38 |
| param029 | 2 Bytes | +3A |
| param030 | 2 Bytes | +3C |
| param031 | 2 Bytes | +3E |
| param032 | 2 Bytes | +40 |
| param033 | 2 Bytes | +42 |
| param034 | 2 Bytes | +44 |
| param035 | 2 Bytes | +46 |
| param036 | 2 Bytes | +48 |
| param037 | 2 Bytes | +4A |
| param038 | 2 Bytes | +4C |
| param039 | 2 Bytes | +4E |
| param040 | 2 Bytes | +50 |
| param041 | 2 Bytes | +52 |
| param042 | 2 Bytes | +54 |
| param043 | 2 Bytes | +56 |
| param044 | 2 Bytes | +58 |
| param045 | 2 Bytes | +5A |
| param046 | 2 Bytes | +5C |
| param047 | 2 Bytes | +5E |
| param048 | 2 Bytes | +60 |
| param049 | 2 Bytes | +62 |
| param050 | 2 Bytes | +64 |
| param051 | 2 Bytes | +66 |
| param052 | 2 Bytes | +68 |
| param053 | 2 Bytes | +6A |
| param054 | 2 Bytes | +6C |
| param055 | 2 Bytes | +6E |
| param056 | 2 Bytes | +70 |
| param057 | 2 Bytes | +72 |
| param058 | 2 Bytes | +74 |
| param059 | 2 Bytes | +76 |
| param060 | 2 Bytes | +78 |
| param061 | 2 Bytes | +7A |
| param062 | 2 Bytes | +7C |
| param063 | 2 Bytes | +7E |
| param064 | 2 Bytes | +80 |
| param065 | 2 Bytes | +82 |
| param066 | 2 Bytes | +84 |
| param067 | 2 Bytes | +86 |
| param068 | 2 Bytes | +88 |
| param069 | 2 Bytes | +8A |
| param070 | 2 Bytes | +8C |
| param071 | 2 Bytes | +8E |
| param072 | 2 Bytes | +90 |
| param073 | 2 Bytes | +92 |
| param074 | 2 Bytes | +94 |
| param075 | 2 Bytes | +96 |
| param076 | 2 Bytes | +98 |
| param077 | 2 Bytes | +9A |
| param078 | 2 Bytes | +9C |
| param079 | 2 Bytes | +9E |
| param080 | 2 Bytes | +A0 |
| param081 | 2 Bytes | +A2 |
| param082 | 2 Bytes | +A4 |
| param083 | 2 Bytes | +A6 |
| param084 | 2 Bytes | +A8 |
| param085 | 2 Bytes | +AA |
| param086 | 2 Bytes | +AC |
| param087 | 2 Bytes | +AE |
| param088 | 2 Bytes | +B0 |
| param089 | 2 Bytes | +B2 |
| param090 | 2 Bytes | +B4 |
| param091 | 2 Bytes | +B6 |
| param092 | 2 Bytes | +B8 |
| param093 | 2 Bytes | +BA |
| param094 | 2 Bytes | +BC |
| param095 | 2 Bytes | +BE |
| param096 | 2 Bytes | +C0 |
| param097 | 2 Bytes | +C2 |
| param098 | 2 Bytes | +C4 |
| param099 | 2 Bytes | +C6 |
| param100 | 2 Bytes | +C8 |
| param101 | 2 Bytes | +CA |
| param102 | 2 Bytes | +CC |
| param103 | 2 Bytes | +CE |
| param104 | 2 Bytes | +D0 |
| param105 | 2 Bytes | +D2 |
| param106 | 2 Bytes | +D4 |
| param107 | 2 Bytes | +D6 |
| param108 | 2 Bytes | +D8 |
| param109 | 2 Bytes | +DA |
| param110 | 2 Bytes | +DC |
| param111 | 2 Bytes | +DE |
| param112 | 2 Bytes | +E0 |
| param113 | 2 Bytes | +E2 |
| param114 | 2 Bytes | +E4 |
| param115 | 2 Bytes | +E6 |
| param116 | 2 Bytes | +E8 |
| param117 | 2 Bytes | +EA |
| param118 | 2 Bytes | +EC |
| param119 | 2 Bytes | +EE |
| param120 | 2 Bytes | +F0 |
| param121 | 2 Bytes | +F2 |
| param122 | 2 Bytes | +F4 |
| param123 | 2 Bytes | +F6 |
| param124 | 2 Bytes | +F8 |
| param125 | 2 Bytes | +FA |
| param126 | 2 Bytes | +FC |
| param127 | 2 Bytes | +FE |
| param128 | 2 Bytes | +100 |
| param129 | 2 Bytes | +102 |
| param130 | 2 Bytes | +104 |
| param131 | 2 Bytes | +106 |
| param132 | 2 Bytes | +108 |
| param133 | 2 Bytes | +10A |
| param134 | 2 Bytes | +10C |
| param135 | 2 Bytes | +10E |
| param136 | 2 Bytes | +110 |
| param137 | 2 Bytes | +112 |
| param138 | 2 Bytes | +114 |
| param139 | 2 Bytes | +116 |
| param140 | 2 Bytes | +118 |
| param141 | 2 Bytes | +11A |
| param142 | 2 Bytes | +11C |
| param143 | 2 Bytes | +11E |
| param144 | 2 Bytes | +120 |
| param145 | 2 Bytes | +122 |
| param146 | 2 Bytes | +124 |
| param147 | 2 Bytes | +126 |
| param148 | 2 Bytes | +128 |
| param149 | 2 Bytes | +12A |
| param150 | 2 Bytes | +12C |
| param151 | 2 Bytes | +12E |
| param152 | 2 Bytes | +130 |
| param153 | 2 Bytes | +132 |
| param154 | 2 Bytes | +134 |
| param155 | 2 Bytes | +136 |
| param156 | 2 Bytes | +138 |
| param157 | 2 Bytes | +13A |
| param158 | 2 Bytes | +13C |
| param159 | 2 Bytes | +13E |
| param160 | 2 Bytes | +140 |
| param161 | 2 Bytes | +142 |
| param162 | 2 Bytes | +144 |
| param163 | 2 Bytes | +146 |
| param164 | 2 Bytes | +148 |
| param165 | 2 Bytes | +14A |
| param166 | 2 Bytes | +14C |
| param167 | 2 Bytes | +14E |
| param168 | 2 Bytes | +150 |
| param169 | 2 Bytes | +152 |
| param170 | 2 Bytes | +154 |
| param171 | 2 Bytes | +156 |
| param172 | 2 Bytes | +158 |
| param173 | 2 Bytes | +15A |
| param174 | 2 Bytes | +15C |
| param175 | 2 Bytes | +15E |
| param176 | 2 Bytes | +160 |
| param177 | 2 Bytes | +162 |
| param178 | 2 Bytes | +164 |
| param179 | 2 Bytes | +166 |
| param180 | 2 Bytes | +168 |
| param181 | 2 Bytes | +16A |
| param182 | 2 Bytes | +16C |
| param183 | 2 Bytes | +16E |
| param184 | 2 Bytes | +170 |
| param185 | 2 Bytes | +172 |
| param186 | 2 Bytes | +174 |
| param187 | 2 Bytes | +176 |
| param188 | 2 Bytes | +178 |
| param189 | 2 Bytes | +17A |
| param190 | 2 Bytes | +17C |
| param191 | 2 Bytes | +17E |
| param192 | 2 Bytes | +180 |
| param193 | 2 Bytes | +182 |
| param194 | 2 Bytes | +184 |
| param195 | 2 Bytes | +186 |
| param196 | 2 Bytes | +188 |
| param197 | 2 Bytes | +18A |
| param198 | 2 Bytes | +18C |
| param199 | 2 Bytes | +18E |

## [128] Buddy Param  (records 4031280..4031282)

| Field | Type | Offset |
|---|---|---|
| disableParam_NT | Binary bit 0 | +0 |
| triggerSpEffectId (AssociatedItemID) | 4 Bytes | +4 |
| NPC ID | 4 Bytes | +8 |
| NPC Think ID | 4 Bytes | +C |
| npcParamId_ridden | 4 Bytes | +10 |
| npcThinkParamId_ridden | 4 Bytes | +14 |
| x_offset | Float | +18 |
| z_offset | Float | +1C |
| y_angle | Float | +20 |
| appearOnAroundSekihi | Byte | +24 |
| disablePCTargetShare | Byte | +25 |
| pcFollowType | Byte | +26 |
| dopingSpEffect_lv0 | 4 Bytes | +28 |
| dopingSpEffect_lv1 | 4 Bytes | +2C |
| dopingSpEffect_lv2 | 4 Bytes | +30 |
| dopingSpEffect_lv3 | 4 Bytes | +34 |
| dopingSpEffect_lv4 | 4 Bytes | +38 |
| dopingSpEffect_lv5 | 4 Bytes | +3C |
| dopingSpEffect_lv6 | 4 Bytes | +40 |
| dopingSpEffect_lv7 | 4 Bytes | +44 |
| dopingSpEffect_lv8 | 4 Bytes | +48 |
| dopingSpEffect_lv9 | 4 Bytes | +4C |
| dopingSpEffect_lv10 | 4 Bytes | +50 |
| npcPlayerInitParamId | 4 Bytes | +54 |
| generateAnimId | 4 Bytes | +58 |

## [129] GparamRefSettings  (records 4031290..4031292)

| Field | Type | Offset |
|---|---|---|
| disableParam_NT | Binary bit 0 | +0 |
| RefTargetMapId | 4 Bytes | +4 |

## [130] RandomAppearParam  (records 4031300..4031302)

| Field | Type | Offset |
|---|---|---|
| slot0 | Binary bit 0 | +0 |
| slot1 | Binary bit 1 | +0 |
| slot2 | Binary bit 2 | +0 |
| slot3 | Binary bit 3 | +0 |
| slot4 | Binary bit 4 | +0 |
| slot5 | Binary bit 5 | +0 |
| slot6 | Binary bit 6 | +0 |
| slot7 | Binary bit 7 | +0 |
| slot8 | Binary bit 0 | +1 |
| slot9 | Binary bit 1 | +1 |
| slot10 | Binary bit 2 | +1 |
| slot11 | Binary bit 3 | +1 |
| slot12 | Binary bit 4 | +1 |
| slot13 | Binary bit 5 | +1 |
| slot14 | Binary bit 6 | +1 |
| slot15 | Binary bit 7 | +1 |
| slot16 | Binary bit 0 | +2 |
| slot17 | Binary bit 1 | +2 |
| slot18 | Binary bit 2 | +2 |
| slot19 | Binary bit 3 | +2 |
| slot20 | Binary bit 4 | +2 |
| slot21 | Binary bit 5 | +2 |
| slot22 | Binary bit 6 | +2 |
| slot23 | Binary bit 7 | +2 |
| slot24 | Binary bit 0 | +3 |
| slot25 | Binary bit 1 | +3 |
| slot26 | Binary bit 2 | +3 |
| slot27 | Binary bit 3 | +3 |
| slot28 | Binary bit 4 | +3 |
| slot29 | Binary bit 5 | +3 |
| slot30 | Binary bit 6 | +3 |
| slot31 | Binary bit 7 | +3 |
| slot32 | Binary bit 0 | +4 |
| slot33 | Binary bit 1 | +4 |
| slot34 | Binary bit 2 | +4 |
| slot35 | Binary bit 3 | +4 |
| slot36 | Binary bit 4 | +4 |
| slot37 | Binary bit 5 | +4 |
| slot38 | Binary bit 6 | +4 |
| slot39 | Binary bit 7 | +4 |
| slot40 | Binary bit 0 | +5 |
| slot41 | Binary bit 1 | +5 |
| slot42 | Binary bit 2 | +5 |
| slot43 | Binary bit 3 | +5 |
| slot44 | Binary bit 4 | +5 |
| slot45 | Binary bit 5 | +5 |
| slot46 | Binary bit 6 | +5 |
| slot47 | Binary bit 7 | +5 |
| slot48 | Binary bit 0 | +6 |
| slot49 | Binary bit 1 | +6 |
| slot50 | Binary bit 2 | +6 |
| slot51 | Binary bit 3 | +6 |
| slot52 | Binary bit 4 | +6 |
| slot53 | Binary bit 5 | +6 |
| slot54 | Binary bit 6 | +6 |
| slot55 | Binary bit 7 | +6 |
| slot56 | Binary bit 0 | +7 |
| slot57 | Binary bit 1 | +7 |
| slot58 | Binary bit 2 | +7 |
| slot59 | Binary bit 3 | +7 |
| slot60 | Binary bit 4 | +7 |
| slot61 | Binary bit 5 | +7 |
| slot62 | Binary bit 6 | +7 |
| slot63 | Binary bit 7 | +7 |
| slot64 | Binary bit 0 | +8 |
| slot65 | Binary bit 1 | +8 |
| slot66 | Binary bit 2 | +8 |
| slot67 | Binary bit 3 | +8 |
| slot68 | Binary bit 4 | +8 |
| slot69 | Binary bit 5 | +8 |
| slot70 | Binary bit 6 | +8 |
| slot71 | Binary bit 7 | +8 |
| slot72 | Binary bit 0 | +9 |
| slot73 | Binary bit 1 | +9 |
| slot74 | Binary bit 2 | +9 |
| slot75 | Binary bit 3 | +9 |
| slot76 | Binary bit 4 | +9 |
| slot77 | Binary bit 5 | +9 |
| slot78 | Binary bit 6 | +9 |
| slot79 | Binary bit 7 | +9 |
| slot80 | Binary bit 0 | +A |
| slot81 | Binary bit 1 | +A |
| slot82 | Binary bit 2 | +A |
| slot83 | Binary bit 3 | +A |
| slot84 | Binary bit 4 | +A |
| slot85 | Binary bit 5 | +A |
| slot86 | Binary bit 6 | +A |
| slot87 | Binary bit 7 | +A |
| slot88 | Binary bit 0 | +B |
| slot89 | Binary bit 1 | +B |
| slot90 | Binary bit 2 | +B |
| slot91 | Binary bit 3 | +B |
| slot92 | Binary bit 4 | +B |
| slot93 | Binary bit 5 | +B |
| slot94 | Binary bit 6 | +B |
| slot95 | Binary bit 7 | +B |
| slot96 | Binary bit 0 | +C |
| slot97 | Binary bit 1 | +C |
| slot98 | Binary bit 2 | +C |
| slot99 | Binary bit 3 | +C |

## [131] MapGridCreateHeightLimitInfoParam  (records 4031310..4031312)

| Field | Type | Offset |
|---|---|---|
| GridEnableCreateHeightMin | Float | +0 |
| GridEnableCreateHeightMax | Float | +4 |

## [132] EnvObjLotParam  (records 4031320..4031322)

| Field | Type | Offset |
|---|---|---|
| AssetId_0 | 4 Bytes | +0 |
| AssetId_1 | 4 Bytes | +4 |
| AssetId_2 | 4 Bytes | +8 |
| AssetId_3 | 4 Bytes | +C |
| AssetId_4 | 4 Bytes | +10 |
| AssetId_5 | 4 Bytes | +14 |
| AssetId_6 | 4 Bytes | +18 |
| AssetId_7 | 4 Bytes | +1C |
| CreateWeight_0 | Byte | +20 |
| CreateWeight_1 | Byte | +21 |
| CreateWeight_2 | Byte | +22 |
| CreateWeight_3 | Byte | +23 |
| CreateWeight_4 | Byte | +24 |
| CreateWeight_5 | Byte | +25 |
| CreateWeight_6 | Byte | +26 |
| CreateWeight_7 | Byte | +27 |

## [133] MapDefaultInfoParam  (records 4031330..4031332)

| Field | Type | Offset |
|---|---|---|
| disableParam_NT | Binary bit 0 | +0 |
| EnableFastTravelEventFlagId | 4 Bytes | +4 |
| WeatherLotTimeOffsetIngameSeconds | 4 Bytes | +8 |
| WeatherCreateAssetLimitId | Byte | +C |
| MapAiSightType | Byte | +D |
| SoundIndoorType | Byte | +E |
| ReverbDefaultType | Byte | +F |
| BgmPlaceInfo | 2 Bytes | +10 |
| EnvPlaceInfo | 2 Bytes | +12 |
| MapAdditionalSoundBankId | 4 Bytes | +14 |
| MapHeightForSound | 2 Bytes | +18 |
| IsEnableBlendTimezoneEnvmap | Byte | +1A |
| OverrideGIResolution_XSS | Byte | +1B |
| MapLoHiChangeBorderDist_XZ | Float | +1C |
| MapLoHiChangeBorderDist_Y | Float | +20 |
| MapLoHiChangePlayDist | Float | +24 |
| MapAutoDrawGroupBackFacePixelNum | 4 Bytes | +28 |
| PlayerLigntScale | Float | +2C |
| IsEnableTimezonnePlayerLigntScale | Byte | +30 |
| isDisableAutoCliffWind | Byte | +31 |
| OpenChrActivateThreshold | 2 Bytes | +32 |
| MapMimicryEstablishmentParamId | 4 Bytes | +34 |
| OverrideGIResolution_XSX | Byte | +38 |

## [134] BuddyStoneParam  (records 4031340..4031342)

| Field | Type | Offset |
|---|---|---|
| disableParam_NT | Binary bit 0 | +0 |
| talkChrEntityId | 4 Bytes | +4 |
| eliminateTargetEntityId | 4 Bytes | +8 |
| summonedEventFlagId | 4 Bytes | +C |
| isSpecial | Binary bit 0 | +10 |
| buddyId | 4 Bytes | +14 |
| dopingSpEffectId | 4 Bytes | +18 |
| activateRange | 2 Bytes | +1C |
| overwriteReturnRange | 2 Bytes | +1E |
| overwriteActivateRegionEntityId | 4 Bytes | +20 |
| warnRegionEntityId | 4 Bytes | +24 |

## [135] LegacyDistantViewPartsReplaceParam  (records 4031350..4031352)

| Field | Type | Offset |
|---|---|---|
| TargetMapId | 4 Bytes | +0 |
| TargetEventId | 4 Bytes | +4 |
| SrcAssetId | 4 Bytes | +8 |
| SrcAssetPartsNo | 4 Bytes | +C |
| DstAssetId | 4 Bytes | +10 |
| DstAssetPartsNo | 4 Bytes | +14 |
| SrcAssetIdRangeMin | 4 Bytes | +18 |
| SrcAssetIdRangeMax | 4 Bytes | +1C |
| DstAssetIdRangeMin | 4 Bytes | +20 |
| DstAssetIdRangeMax | 4 Bytes | +24 |
| LimitedMapRegionId0 | Byte | +28 |
| LimitedMapRegionId1 | Byte | +29 |
| LimitedMapRegionId2 | Byte | +2A |
| LimitedMapRegionId3 | Byte | +2B |
| LimitedMapRegionAssetId | 4 Bytes | +30 |
| LimitedMapRegioAssetPartsNo | 4 Bytes | +34 |
| LimitedMapRegioAssetIdRangeMin | 4 Bytes | +38 |
| LimitedMapRegioAssetIdRangeMax | 4 Bytes | +3C |

## [136] SoundCommonIngameParam  (records 4031360..4031362)

| Field | Type | Offset |
|---|---|---|
| ParamKeyStr | String | +0 |
| ParamValueStr | String | +20 |

## [137] SoundAutoEnvSoundGroupParam  (records 4031370..4031372)

| Field | Type | Offset |
|---|---|---|
| SoundNo | 4 Bytes | +0 |
| ExpandRange | Float | +4 |
| FollowSpeed | Float | +8 |
| FollowRate | Float | +C |

## [138] SoundAutoReverbEvaluationDistParam  (records 4031380..4031382)

| Field | Type | Offset |
|---|---|---|
| NoHitDist | Float | +0 |
| isCollectNoHitPoint | Byte | +4 |
| isCollectOutdoorPoint | Byte | +5 |
| isCollectFloorPoint | Byte | +6 |
| distValCalcType | Byte | +7 |
| enableLifeTime | Float | +8 |
| maxDistRecordNum | 4 Bytes | +C |
| ignoreDistNumForMax | 4 Bytes | +10 |

## [139] SoundAutoReverbSelectParam  (records 4031390..4031392)

| Field | Type | Offset |
|---|---|---|
| reverbType | 4 Bytes | +0 |
| AreaNo | 4 Bytes | +4 |
| IndoorOutdoor | Byte | +8 |
| useDistNoA | Byte | +9 |
| useDistNoB | Byte | +A |
| DistMinA | Float | +C |
| DistMaxA | Float | +10 |
| DistMinB | Float | +14 |
| DistMaxB | Float | +18 |
| NoHitNumMin | 4 Bytes | +1C |

## [140] EnemyCommonParam  (records 4031400..4031402)

| Field | Type | Offset |
|---|---|---|
| soundTargetTryApproachTime | 4 Bytes | +8 |
| searchTargetTryApproachTime | 4 Bytes | +C |
| memoryTargetTryApproachTime | 4 Bytes | +10 |
| activateChrByTime_PhantomId | 4 Bytes | +3C |
| findUnfavorableFailedPointDist | Float | +40 |
| findUnfavorableFailedPointHeight | Float | +44 |

## [141] GameSystemCommonParam  (records 4031410..4031412)

| Field | Type | Offset |
|---|---|---|
| baseToughnessRecoverTime | Float | +0 |
| chrEventTrun_byLeft90 | 4 Bytes | +4 |
| chrEventTrun_byRight90 | 4 Bytes | +8 |
| chrEventTrun_byLeft180 | 4 Bytes | +C |
| chrEventTrun_byRight180 | 4 Bytes | +10 |
| chrEventTrun_90TurnStartAngle | 2 Bytes | +14 |
| chrEventTrun_180TurnStartAngle | 2 Bytes | +16 |
| stealthAtkDamageRate | Float | +18 |
| flickDamageCutRateSuccessGurad | Float | +1C |
| npcTalkAnimBeginDiffAngle | Float | +20 |
| npcTalkAnimEndDiffAngle | Float | +24 |
| sleepCollectorItemActionButtonParamId | 4 Bytes | +28 |
| allowUseBuddyItem_sfxInterval | Float | +2C |
| allowUseBuddyItem_sfxDmyPolyId | 4 Bytes | +30 |
| allowUseBuddyItem_sfxDmyPolyId_horse | 4 Bytes | +34 |
| allowUseBuddyItem_sfxId | 4 Bytes | +38 |
| onBuddySummon_inActivateRange_sfxInterval | Float | +3C |
| onBuddySummon_inActivateRange_sfxDmyPolyId | 4 Bytes | +40 |
| onBuddySummon_inActivateRange_sfxDmyPolyId_horse | 4 Bytes | +44 |
| onBuddySummon_inActivateRange_sfxId | 4 Bytes | +48 |
| onBuddySummon_inActivateRange_spEffectId_pc | 4 Bytes | +4C |
| onBuddySummon_inWarnRange_spEffectId_pc | 4 Bytes | +50 |
| onBuddySummon_atBuddyUnsummon_spEffectId_pc | 4 Bytes | +54 |
| onBuddySummon_inWarnRange_spEffectId_buddy | 4 Bytes | +58 |
| morningIngameHour | Byte | +5C |
| morningIngameMinute | Byte | +5D |
| morningIngameSecond | Byte | +5E |
| noonIngameHour | Byte | +5F |
| noonIngameMinute | Byte | +60 |
| noonIngameSecond | Byte | +61 |
| nightIngameHour | Byte | +62 |
| nightIngameMinute | Byte | +63 |
| nightIngameSecond | Byte | +64 |
| aiSightRateStart_Morning_Hour | Byte | +65 |
| aiSightRateStart_Morning_Minute | Byte | +66 |
| aiSightRateStart_Noon_Hour | Byte | +67 |
| aiSightRateStart_Noon_Minute | Byte | +68 |
| aiSightRateStart_Evening_Hour | Byte | +69 |
| aiSightRateStart_Evening_Minute | Byte | +6A |
| aiSightRateStart_Night_Hour | Byte | +6B |
| aiSightRateStart_Night_Minute | Byte | +6C |
| aiSightRateStart_Midnight_Hour | Byte | +6D |
| aiSightRateStart_Midnight_Minute | Byte | +6E |
| saLargeDamageHitSfx_Threshold | Byte | +6F |
| saLargeDamageHitSfx_SfxId | 4 Bytes | +70 |
| signCreatableDistFromSafePos | Float | +74 |
| guestResummonDist | Float | +78 |
| guestLeavingMessageDistMax | Float | +7C |
| guestLeavingMessageDistMin | Float | +80 |
| guestLeaveSessionDist | Float | +84 |
| retryPointAreaRadius | Float | +88 |
| sleepCollectorSpEffectId | 4 Bytes | +8C |
| recoverBelowMaxHpCompletionNoticeSpEffectId | 4 Bytes | +90 |
| estusFlaskRecovery_AbsorptionProductionSfxId_byHp | 4 Bytes | +94 |
| estusFlaskRecovery_AbsorptionProductionSfxId_byMp | 4 Bytes | +98 |
| respawnSpecialEffectActiveCheckerSpEffectId | 4 Bytes | +9C |
| onBuddySummon_inActivateRange_spEffectId_buddy | 4 Bytes | +A0 |
| estusFlaskRecovery_AddEstusTime | Float | +A4 |
| defeatMultiModeEnemyOfSoulCorrectRate_byHost | Float | +A8 |
| defeatMultiModeEnemyOfSoulCorrectRate_byTeamGhost | Float | +AC |
| defeatMultiModeBossOfSoulCorrectRate_byHost | Float | +B0 |
| defeatMultiModeBossOfSoulCorrectRate_byTeamGhost | Float | +B4 |
| enemyHpGaugeScreenOffset_byUp | 2 Bytes | +B8 |
| playRegionCollectDist | 2 Bytes | +BA |
| enemyDetectionSpEffect_ShootBulletDummypolyId | 2 Bytes | +BC |
| bigRuneGreaterDemonBreakInGoodsNum | 2 Bytes | +BE |
| bigRuneGreaterDemonBreakInGoodsId | 4 Bytes | +C0 |
| rideJumpRegionDefaultSfxId | 4 Bytes | +C4 |
| saAttackRate_forVsRideAtk | Float | +C8 |
| enemySpEffectIdAfterSleepCollectorItemLot | 4 Bytes | +CC |
| afterEndingMapUid | 4 Bytes | +D0 |
| afterEndingReturnPointEntityId | 4 Bytes | +D4 |
| enemyDetectionSpEffect_BulletId_byCoopRing_RedHunter | 4 Bytes | +D8 |
| enemyDetectionSpEffect_BulletId_byInvadeOrb_None | 4 Bytes | +DC |
| tutorialFlagOnAccessDistView | 4 Bytes | +E0 |
| tutorialFlagOnAccessRetryPoint | 4 Bytes | +E4 |
| tutorialFlagOnGetGroupReward | 4 Bytes | +E8 |
| tutorialFlagOnEnterRideJumpRegion | 4 Bytes | +EC |
| tutorialCheckRideJumpRegionExpandRange | Float | +F0 |
| retryPointActivatedPcAnimId | 4 Bytes | +F4 |
| retryPointActivatedDialogDelayTime | Float | +F8 |
| retryPointActivatedDialogTextId | 4 Bytes | +FC |
| signPuddleOpenPcAnimId | 4 Bytes | +100 |
| signPuddleOpenDialogDelayTime | Float | +104 |
| activityOfDeadSpEffect_BulletId | 4 Bytes | +108 |
| activityOfDeadSpEffect_ShootBulletDummypolyId | 4 Bytes | +10C |
| activityOfDeadSpEffect_DeadFadeOutTime | Float | +110 |
| ignorNetStateSyncTime_ForThrow | Float | +114 |
| netPenaltyPointLanDisconnect | 2 Bytes | +118 |
| netPenaltyPointProfileSignout | 2 Bytes | +11A |
| netPenaltyPointReboot | 2 Bytes | +11C |
| netPnaltyPointSuspend | 2 Bytes | +11E |
| netPenaltyForgiveItemLimitTime | Float | +120 |
| netPenaltyPointThreshold | 2 Bytes | +124 |
| uncontrolledMoveThresholdTime | 2 Bytes | +126 |
| enemyDetectionSpEffect_BulletId_byNpcEnemy | 4 Bytes | +128 |
| activityOfDeadTargetSearchSpEffect_OnHitSpEffect | 4 Bytes | +12C |
| activityOfDeadTargetSearchSpEffect_MaxLength | Float | +130 |
| sightRangeLowerPromiseRate | Float | +134 |
| saLargeDamageHitSfx_MinDamage | 2 Bytes | +138 |
| saLargeDamageHitSfx_ForceDamage | 2 Bytes | +13A |
| soloBreakInMaxPoint | 4 Bytes | +13C |
| npcTalkTimeOutThreshold | Float | +140 |
| sendPlayLogIntervalTime | Float | +144 |
| item370_MaxSfxNum | Byte | +148 |
| chrActivateDist_forLeavePC | Byte | +149 |
| summonDataCoopMatchingLevelUpperAbs | 2 Bytes | +14A |
| summonDataCoopMatchingLevelUpperRel | 2 Bytes | +14C |
| summonDataCoopMatchingWepLevelMul | 2 Bytes | +14E |
| pickUpBerserkerSignSpEffectBulletId | 4 Bytes | +150 |
| succeedBerserkerSelfKillingEffectId | 4 Bytes | +154 |
| machingLevelWhiteSignUpperRel | Byte | +158 |
| machingLevelWhiteSignUpperAbs | Byte | +159 |
| machingLevelRedSignUpperRel | Byte | +15A |
| machingLevelRedSignUpperAbs | Byte | +15B |
| machingWeaponLevelUpperWhiteSign_0 | Byte | +15C |
| machingWeaponLevelUpperWhiteSign_1 | Byte | +15D |
| machingWeaponLevelUpperWhiteSign_2 | Byte | +15E |
| machingWeaponLevelUpperWhiteSign_3 | Byte | +15F |
| machingWeaponLevelUpperWhiteSign_4 | Byte | +160 |
| machingWeaponLevelUpperWhiteSign_5 | Byte | +161 |
| machingWeaponLevelUpperWhiteSign_6 | Byte | +162 |
| machingWeaponLevelUpperWhiteSign_7 | Byte | +163 |
| machingWeaponLevelUpperWhiteSign_8 | Byte | +164 |
| machingWeaponLevelUpperWhiteSign_9 | Byte | +165 |
| machingWeaponLevelUpperWhiteSign_10 | Byte | +166 |
| machingWeaponLevelUpperRedSign_0 | Byte | +167 |
| machingWeaponLevelUpperRedSign_1 | Byte | +168 |
| machingWeaponLevelUpperRedSign_2 | Byte | +169 |
| machingWeaponLevelUpperRedSign_3 | Byte | +16A |
| machingWeaponLevelUpperRedSign_4 | Byte | +16B |
| machingWeaponLevelUpperRedSign_5 | Byte | +16C |
| machingWeaponLevelUpperRedSign_6 | Byte | +16D |
| machingWeaponLevelUpperRedSign_7 | Byte | +16E |
| machingWeaponLevelUpperRedSign_8 | Byte | +16F |
| machingWeaponLevelUpperRedSign_9 | Byte | +170 |
| machingWeaponLevelUpperRedSign_10 | Byte | +171 |
| autoInvadePoint_generateDist | Byte | +172 |
| autoInvadePoint_cancelDist | Byte | +173 |
| sendGlobalEventLogIntervalTime | Float | +174 |
| addSoloBreakInPoint_White | 2 Bytes | +178 |
| addSoloBreakInPoint_Black | 2 Bytes | +17A |
| addSoloBreakInPoint_ForceJoin | 2 Bytes | +17C |
| addSoloBreakInPoint_VisitorGuardian | 2 Bytes | +17E |
| addSoloBreakInPoint_VisitorRedHunter | 2 Bytes | +180 |
| invincibleTimer_forNetPC_initSync | Byte | +182 |
| invincibleTimer_forNetPC | Byte | +183 |
| redHunter_HostBossAreaGetSoulRate | Float | +184 |
| ghostFootprintDecalParamId | 4 Bytes | +188 |
| leaveAroundHostWarningTime | Float | +18C |
| hostModeCostItemId | 4 Bytes | +190 |
| aIJump_DecelerateParam | Float | +194 |
| buddyDisappearDelaySec | Float | +198 |
| aIJump_AnimYMoveCorrectRate_onJumpOff | Float | +19C |
| stealthSystemSightRate_NotInStealthRigid_NotSightHide_StealthMode | Float | +1A0 |
| stealthSystemSightRate_NotInStealthRigid_SightHide_NotStealthMode | Float | +1A4 |
| stealthSystemSightRate_NotInStealthRigid_SightHide_StealthMode | Float | +1A8 |
| stealthSystemSightRate_InStealthRigid_NotSightHide_NotStealthMode | Float | +1AC |
| stealthSystemSightRate_InStealthRigid_NotSightHide_StealthMode | Float | +1B0 |
| stealthSystemSightRate_InStealthRigid_SightHide_NotStealthMode | Float | +1B4 |
| stealthSystemSightRate_InStealthRigid_SightHide_StealthMode | Float | +1B8 |
| msbEventGeomTreasureInfo_actionButtonParamId_corpse | 4 Bytes | +1BC |
| msbEventGeomTreasureInfo_itemGetAnimId_corpse | 4 Bytes | +1C0 |
| msbEventGeomTreasureInfo_actionButtonParamId_box | 4 Bytes | +1C4 |
| msbEventGeomTreasureInfo_itemGetAnimId_box | 4 Bytes | +1C8 |
| msbEventGeomTreasureInfo_actionButtonParamId_shine | 4 Bytes | +1CC |
| msbEventGeomTreasureInfo_itemGetAnimId_shine | 4 Bytes | +1D0 |
| signPuddleAssetId | 4 Bytes | +1D4 |
| signPuddleAppearDmypolyId0 | 4 Bytes | +1D8 |
| signPuddleAppearDmypolyId1 | 4 Bytes | +1DC |
| signPuddleAppearDmypolyId2 | 4 Bytes | +1E0 |
| signPuddleAppearDmypolyId3 | 4 Bytes | +1E4 |
| fallDamageRate_forRidePC | Float | +1E8 |
| fallDamageRate_forRideNPC | Float | +1EC |
| OldMonkOfYellow_CreateSignSpEffectId | 4 Bytes | +1F0 |
| StragglerActivateDist | Float | +1F4 |
| SpEffectId_EnableUseItem_StragglerActivate | 4 Bytes | +1F8 |
| SpEffectId_StragglerWakeUp | 4 Bytes | +1FC |
| SpEffectId_StragglerTarget | 4 Bytes | +200 |
| SpEffectId_StragglerOppose | 4 Bytes | +204 |
| buddyWarp_TriggerTimeRayBlocked | Float | +208 |
| buddyWarp_TriggerDistToPlayer | Float | +20C |
| buddyWarp_ThresholdTimePathStacked | Float | +210 |
| buddyWarp_ThresholdRangePathStacked | Float | +214 |
| aiSightRate_morning | Float | +218 |
| aiSightRate_noonA | Float | +21C |
| buddyPassThroughTriggerTime | Float | +220 |
| aiSightRate_evening | Float | +224 |
| aiSightRate_night | Float | +228 |
| aiSightRate_midnightA | Float | +22C |
| aiSightRate_sunloss_light | Float | +234 |
| aiSightRate_sunloss_dark | Float | +238 |
| aiSightRate_sunloss_veryDark | Float | +23C |
| stealthSystemSightAngleReduceRate_NotInStealthRigid_NotSightHide_StealthMode | Float | +240 |
| stealthSystemSightAngleReduceRate_NotInStealthRigid_SightHide_NotStealthMode | Float | +244 |
| stealthSystemSightAngleReduceRate_NotInStealthRigid_SightHide_StealthMode | Float | +248 |
| stealthSystemSightAngleReduceRate_InStealthRigid_NotSightHide_NotStealthMode | Float | +24C |
| stealthSystemSightAngleReduceRate_InStealthRigid_NotSightHide_StealthMode | Float | +250 |
| stealthSystemSightAngleReduceRate_InStealthRigid_SightHide_NotStealthMode | Float | +254 |
| stealthSystemSightAngleReduceRate_InStealthRigid_SightHide_StealthMode | Float | +258 |
| weatherLotConditionStart_Morning_Hour | Byte | +25C |
| weatherLotConditionStart_Morning_Minute | Byte | +25D |
| weatherLotConditionStart_Day_Hour | Byte | +25E |
| weatherLotConditionStart_Day_Minute | Byte | +25F |
| weatherLotConditionStart_Evening_Hour | Byte | +260 |
| weatherLotConditionStart_Evening_Minute | Byte | +261 |
| weatherLotConditionStart_Night_Hour | Byte | +262 |
| weatherLotConditionStart_Night_Minute | Byte | +263 |
| weatherLotConditionStart_DayBreak_Hour | Byte | +264 |
| weatherLotConditionStart_DayBreak_Minute | Byte | +265 |
| pclightScaleChangeStart_Hour | Byte | +268 |
| pclightScaleChangeStart_Minute | Byte | +269 |
| pclightScaleChangeEnd_Hour | Byte | +26A |
| pclightScaleChangeEnd_Minute | Byte | +26B |
| pclightScaleByTimezone | Float | +26C |
| bigRuneGreaterDemon_SummonBuddySpecialEffectId_Buddy | 4 Bytes | +270 |
| bigRuneGreaterDemon_SummonBuddySpecialEffectId_Pc | 4 Bytes | +274 |
| homeBonfireParamId | 4 Bytes | +278 |
| machingWeaponLevelUpperWhiteSign_11 | Byte | +27C |
| machingWeaponLevelUpperWhiteSign_12 | Byte | +27D |
| machingWeaponLevelUpperWhiteSign_13 | Byte | +27E |
| machingWeaponLevelUpperWhiteSign_14 | Byte | +27F |
| machingWeaponLevelUpperWhiteSign_15 | Byte | +280 |
| machingWeaponLevelUpperWhiteSign_16 | Byte | +281 |
| machingWeaponLevelUpperWhiteSign_17 | Byte | +282 |
| machingWeaponLevelUpperWhiteSign_18 | Byte | +283 |
| machingWeaponLevelUpperWhiteSign_19 | Byte | +284 |
| machingWeaponLevelUpperWhiteSign_20 | Byte | +285 |
| machingWeaponLevelUpperWhiteSign_21 | Byte | +286 |
| machingWeaponLevelUpperWhiteSign_22 | Byte | +287 |
| machingWeaponLevelUpperWhiteSign_23 | Byte | +288 |
| machingWeaponLevelUpperWhiteSign_24 | Byte | +289 |
| machingWeaponLevelUpperWhiteSign_25 | Byte | +28A |
| machingWeaponLevelUpperRedSign_11 | Byte | +28B |
| machingWeaponLevelUpperRedSign_12 | Byte | +28C |
| machingWeaponLevelUpperRedSign_13 | Byte | +28D |
| machingWeaponLevelUpperRedSign_14 | Byte | +28E |
| machingWeaponLevelUpperRedSign_15 | Byte | +28F |
| machingWeaponLevelUpperRedSign_16 | Byte | +290 |
| machingWeaponLevelUpperRedSign_17 | Byte | +291 |
| machingWeaponLevelUpperRedSign_18 | Byte | +292 |
| machingWeaponLevelUpperRedSign_19 | Byte | +293 |
| machingWeaponLevelUpperRedSign_20 | Byte | +294 |
| machingWeaponLevelUpperRedSign_21 | Byte | +295 |
| machingWeaponLevelUpperRedSign_22 | Byte | +296 |
| machingWeaponLevelUpperRedSign_23 | Byte | +297 |
| machingWeaponLevelUpperRedSign_24 | Byte | +298 |
| machingWeaponLevelUpperRedSign_25 | Byte | +299 |
| menuTimezoneStart_Morning_Hour | Byte | +29A |
| menuTimezoneStart_Morning_Minute | Byte | +29B |
| menuTimezoneStart_Day1_Hour | Byte | +29C |
| menuTimezoneStart_Day1_Minute | Byte | +29D |
| menuTimezoneStart_Day2_Hour | Byte | +29E |
| menuTimezoneStart_Day2_Minute | Byte | +29F |
| menuTimezoneStart_Evening_Hour | Byte | +2A0 |
| menuTimezoneStart_Evening_Minute | Byte | +2A1 |
| menuTimezoneStart_Night_Hour | Byte | +2A2 |
| menuTimezoneStart_Night_Minute | Byte | +2A3 |
| menuTimezoneStart_Midnight_Hour | Byte | +2A4 |
| menuTimezoneStart_Midnight_Minute | Byte | +2A5 |
| remotePlayerThreatLvNotify_ThreatLv | 2 Bytes | +2A6 |
| remotePlayerThreatLvNotify_NotifyDist | Float | +2A8 |
| remotePlayerThreatLvNotify_EndNotifyDist | Float | +2AC |
| worldMapPointDiscoveryExpandRange | Float | +2B0 |
| worldMapPointReentryExpandRange | Float | +2B4 |
| remotePlayerThreatLvNotify_NotifyTime | 2 Bytes | +2B8 |
| breakIn_A_rebreakInGoodsNum | 2 Bytes | +2BA |
| breakIn_A_rebreakInGoodsId | 4 Bytes | +2BC |
| rideJumpoff_SfxId | 4 Bytes | +2C0 |
| rideJumpoff_SfxHeightOffset | Float | +2C4 |
| rideJumpoff_SpEffectId | 4 Bytes | +2C8 |
| rideJumpoff_SpEffectIdPc | 4 Bytes | +2CC |
| unlockExchangeMenuEventFlagId | 4 Bytes | +2D0 |
| unlockMessageMenuEventFlagId | 4 Bytes | +2D4 |
| breakInOnce_A_rebreakInGoodsNum | 2 Bytes | +2D8 |
| breakIn_B_rebreakInGoodsNum | 2 Bytes | +2DA |
| breakInOnce_A_rebreakInGoodsId | 4 Bytes | +2DC |
| breakIn_B_rebreakInGoodsId | 4 Bytes | +2E0 |
| actionButtonInputCancelTime | Float | +2E4 |
| blockClearBonusDelayTime | Float | +2E8 |
| bonfireCheckEnemyRange | Float | +2EC |

## [142] GraphicsCommonParam  (records 4031420..4031422)

| Field | Type | Offset |
|---|---|---|
| hitBulletDecalOffset_HitIns | Float | +0 |
| charaWetDecalFadeRange | Float | +C |

## [143] MenuCommonParam  (records 4031430..4031432)

| Field | Type | Offset |
|---|---|---|
| soloPlayDeath_ToFadeOutTime | Float | +0 |
| partyGhostDeath_ToFadeOutTime | Float | +4 |
| playerMaxHpLimit | 4 Bytes | +8 |
| playerMaxMpLimit | 4 Bytes | +C |
| playerMaxSpLimit | 4 Bytes | +10 |
| actionPanelChangeThreshold_Vel | Float | +14 |
| actionPanelChangeThreshold_PassTime | Float | +18 |
| kgIconVspace | 4 Bytes | +1C |
| worldMapCursorSelectRadius | Float | +20 |
| decalPosOffsetX | 4 Bytes | +28 |
| decalPosOffsetY | 4 Bytes | +2C |
| targetStateSearchDurationTime | Float | +30 |
| targetStateBattleDurationTime | Float | +34 |
| worldMapCursorSpeed | Float | +38 |
| worldMapCursorFirstDistance | Float | +3C |
| worldMapCursorFirstDelay | Float | +40 |
| worldMapCursorWaitTime | Float | +44 |
| worldMapCursorSnapRadius | Float | +48 |
| worldMapCursorSnapTime | Float | +4C |
| itemGetLogAliveTime | Float | +50 |
| playerMaxSaLimit | 4 Bytes | +54 |
| worldMap_IsChangeableLayerEventFlagId | 4 Bytes | +58 |
| worldMap_TravelMargin | Float | +5C |
| systemAnnounceScrollBufferTime | Float | +60 |
| systemAnnounceScrollSpeed | 4 Bytes | +64 |
| systemAnnounceNoScrollWaitTime | Float | +68 |
| systemAnnounceScrollCount | Byte | +6C |
| compassMemoDispDistance | Float | +70 |
| compassBonfireDispDistance | Float | +74 |
| markerGoalThreshold | Float | +78 |
| svSliderStep | Float | +7C |
| preOpeningMovie_WaitSec | Float | +80 |
| kgIconScale | Float | +84 |
| kgIconScale_forTable | Float | +88 |
| kgIconVspace_forTable | 4 Bytes | +8C |
| kgIconScale_forConfig | Float | +90 |
| kgIconVspace_forConfig | 4 Bytes | +94 |
| worldMap_SearchRadius | Float | +98 |
| tutorialDisplayTime | Float | +9C |
| compassFriendHostInnerDistance | Float | +A0 |
| compassEnemyHostInnerDistance | Float | +A4 |
| compassFriendGuestInnerDistance | Float | +A8 |
| cutsceneKeyGuideAliveTime | Float | +AC |
| autoHideHpThresholdRatio | Float | +B0 |
| autoHideHpThresholdValue | 4 Bytes | +B4 |
| autoHideMpThresholdRatio | Float | +B8 |
| autoHideMpThresholdValue | 4 Bytes | +BC |
| autoHideSpThresholdRatio | Float | +C0 |
| autoHideSpThresholdValue | 4 Bytes | +C4 |
| worldMapZoomAnimationTime | Float | +C8 |
| worldMapIconScaleMin | Float | +CC |
| worldMap_TravelMargin_Point | Float | +D0 |
| enemyTagSafeLeft | 2 Bytes | +D4 |
| enemyTagSafeRight | 2 Bytes | +D6 |
| enemyTagSafeTop | 2 Bytes | +D8 |
| enemyTagSafeBottom | 2 Bytes | +DA |
| pcHorseHpRecoverDispThreshold | 4 Bytes | +DC |

## [144] PlayerCommonParam  (records 4031440..4031442)

| Field | Type | Offset |
|---|---|---|
| playerFootEffect_bySFX | 4 Bytes | +0 |
| snipeModeDrawAlpha_FadeTime | Float | +4 |
| toughnessRecoverCorrection | Float | +8 |
| baseMagicSlotSize | Byte | +C |
| baseAccSlotNum | Byte | +D |
| animeID_DropItemPick | 4 Bytes | +10 |
| resistRecoverPoint_Sleep_Player | Float | +14 |
| flareOverrideHomingAngle | 4 Bytes | +18 |
| flareOverrideHomingStopRange | Float | +1C |
| animeID_SleepCollectorItemPick | 4 Bytes | +20 |
| unlockEventFlagBaseId_forWepAttr | 4 Bytes | +24 |
| systemEnchant_BigRune | 4 Bytes | +28 |
| lowStatus_AtkPowDown | Float | +2C |
| lowStatus_ConsumeStaminaRate | Float | +30 |
| lowStatus_AtkGuardBreak | 2 Bytes | +34 |
| guardStatusCorrect_MaxStatusVal | 2 Bytes | +36 |
| unlockEventFlagStepNum_forWepAttr | 2 Bytes | +38 |
| retributionMagic_damageCountNum | 2 Bytes | +3A |
| retributionMagic_damageCountRemainTime | 2 Bytes | +3C |
| retributionMagic_burstDmypolyId | 2 Bytes | +3E |
| retributionMagic_burstMagicParamId | 4 Bytes | +40 |
| chrAimCam_rideOffsetHeight | Float | +44 |
| arrowCaseWepBindDmypolyId | 4 Bytes | +4C |
| boltPouchWepBindDmypolyId | 4 Bytes | +50 |
| estusFlaskAllocateRate | Float | +54 |
| kickAcceptanceDeg | Byte | +5A |
| npcPlayerAnalogWeightRate_Light | Byte | +5B |
| npcPlayerAnalogWeightRate_Normal | Byte | +5C |
| npcPlayerAnalogWeightRate_Heavy | Byte | +5D |
| npcPlayerAnalogWeightRate_WeightOver | Byte | +5E |
| npcPlayerAnalogWeightRate_SuperLight | Byte | +5F |
| clearCountCorrectBaseSpEffectId | 4 Bytes | +64 |
| arrowBoltModelIdOffset | 4 Bytes | +68 |
| arrowBoltRemainingNumModelMaskThreshold1 | Byte | +6C |
| arrowBoltRemainingNumModelMaskThreshold2 | Byte | +6D |
| resistRecoverPoint_Poision_Player | Float | +70 |
| resistRecoverPoint_Desease_Player | Float | +74 |
| resistRecoverPoint_Blood_Player | Float | +78 |
| resistRecoverPoint_Curse_Player | Float | +7C |
| resistRecoverPoint_Freeze_Player | Float | +80 |
| resistRecoverPoint_Poision_Enemy | Float | +84 |
| resistRecoverPoint_Desease_Enemy | Float | +88 |
| resistRecoverPoint_Blood_Enemy | Float | +8C |
| resistRecoverPoint_Curse_Enemy | Float | +90 |
| resistRecoverPoint_Freeze_Enemy | Float | +94 |
| requestTimeLeftBothHand | Float | +98 |
| resistRecoverPoint_Madness_Player | Float | +9C |
| animeID_MaterialItemPick | 4 Bytes | +A0 |
| hpEstusFlaskAllocateRateForYellowMonk | Float | +A4 |
| hpEstusFlaskAllocateOffsetForYellowMonk | 4 Bytes | +A8 |
| mpEstusFlaskAllocateRateForYellowMonk | Float | +AC |
| mpEstusFlaskAllocateOffsetForYellowMonk | 4 Bytes | +B0 |
| resistRecoverPoint_Sleep_Enemy | Float | +B4 |
| resistRecoverPoint_Madness_Enemy | Float | +B8 |
| resistCurseItemId | 4 Bytes | +BC |
| resistCurseItemMaxNum | Byte | +C0 |
| resistCurseItemSpEffectBaseId | 4 Bytes | +C4 |
| resistCurseItemLotParamId_map | 4 Bytes | +C8 |

## [145] CutsceneGparamWeatherParam  (records 4031450..4031452)

| Field | Type | Offset |
|---|---|---|
| disableParam_NT | Binary bit 0 | +0 |
| disableParam_Debug | Binary bit 1 | +0 |
| DstWeather_Sunny | 2 Bytes | +4 |
| DstWeather_ClearSky | 2 Bytes | +6 |
| DstWeather_WeakCloudy | 2 Bytes | +8 |
| DstWeather_Cloud | 2 Bytes | +A |
| DstWeather_Rain | 2 Bytes | +C |
| DstWeather_HeavyRain | 2 Bytes | +E |
| DstWeather_Storm | 2 Bytes | +10 |
| DstWeather_StormForBattle | 2 Bytes | +12 |
| DstWeather_Snow | 2 Bytes | +14 |
| DstWeather_HeavySnow | 2 Bytes | +16 |
| DstWeather_Fog | 2 Bytes | +18 |
| DstWeather_HeavyFog | 2 Bytes | +1A |
| DstWeather_SandStorm | 2 Bytes | +1C |
| DstWeather_HeavyFogRain | 2 Bytes | +1E |
| PostPlayIngameWeather | 2 Bytes | +20 |
| IndoorOutdoorType | Byte | +22 |
| TakeOverDstWeather_Sunny | Byte | +23 |
| TakeOverDstWeather_ClearSky | Byte | +24 |
| TakeOverDstWeather_WeakCloudy | Byte | +25 |
| TakeOverDstWeather_Cloud | Byte | +26 |
| TakeOverDstWeather_Rain | Byte | +27 |
| TakeOverDstWeather_HeavyRain | Byte | +28 |
| TakeOverDstWeather_Storm | Byte | +29 |
| TakeOverDstWeather_StormForBattle | Byte | +2A |
| TakeOverDstWeather_Snow | Byte | +2B |
| TakeOverDstWeather_HeavySnow | Byte | +2C |
| TakeOverDstWeather_Fog | Byte | +2D |
| TakeOverDstWeather_HeavyFog | Byte | +2E |
| TakeOverDstWeather_SandStorm | Byte | +2F |
| TakeOverDstWeather_HeavyFogRain | Byte | +30 |
| DstWeather_Snowstorm | 2 Bytes | +38 |
| DstWeather_LightningStorm | 2 Bytes | +3A |
| DstWeather_Reserved3 | 2 Bytes | +3C |
| DstWeather_Reserved4 | 2 Bytes | +3E |
| DstWeather_Reserved5 | 2 Bytes | +40 |
| DstWeather_Reserved6 | 2 Bytes | +42 |
| DstWeather_Reserved7 | 2 Bytes | +44 |
| DstWeather_Reserved8 | 2 Bytes | +46 |
| TakeOverDstWeather_Snowstorm | Byte | +48 |
| TakeOverDstWeather_LightningStorm | Byte | +49 |
| TakeOverDstWeather_Reserved3 | Byte | +4A |
| TakeOverDstWeather_Reserved4 | Byte | +4B |
| TakeOverDstWeather_Reserved5 | Byte | +4C |
| TakeOverDstWeather_Reserved6 | Byte | +4D |
| TakeOverDstWeather_Reserved7 | Byte | +4E |
| TakeOverDstWeather_Reserved8 | Byte | +4F |
| IsEnableApplyMapGdRegionIdForGparam | Byte | +50 |
| OverrideMapGdRegionId | 2 Bytes | +52 |

## [146] CutsceneGparamTimeParam  (records 4031460..4031462)

| Field | Type | Offset |
|---|---|---|
| disableParam_NT | Binary bit 0 | +0 |
| disableParam_Debug | Binary bit 1 | +0 |
| DstTimezone_Morning | Byte | +4 |
| DstTimezone_Noon | Byte | +5 |
| DstTimezone_AfterNoon | Byte | +6 |
| DstTimezone_Evening | Byte | +7 |
| DstTimezone_Night | Byte | +8 |
| DstTimezone_DeepNightA | Byte | +9 |
| DstTimezone_DeepNightB | Byte | +A |
| PostPlayIngameTime | Float | +C |

## [147] CutsceneTimezoneConvertParam  (records 4031470..4031472)

| Field | Type | Offset |
|---|---|---|
| SrcTimezoneStart | Float | +0 |
| DstCutscenTime | Float | +4 |

## [148] CutsceneWeatherOverrideGparamConvertParam  (records 4031480..4031482)

| Field | Type | Offset |
|---|---|---|
| weatherOverrideGparamId | 4 Bytes | +0 |

## [149] SoundCutsceneParam  (records 4031490..4031492)

| Field | Type | Offset |
|---|---|---|
| disableParam_NT | Binary bit 0 | +0 |
| ReverbType | Byte | +4 |
| BgmBehaviorTypeOnStart | 2 Bytes | +8 |
| OneShotBgmBehaviorOnStart | 2 Bytes | +A |
| PostPlaySeId | 4 Bytes | +C |
| PostPlaySeIdForSkip | 4 Bytes | +10 |
| EnterMapMuteStopTimeOnDrawCutscene | Float | +14 |

## [150] ChrActivateConditionParam  (records 4031500..4031502)

| Field | Type | Offset |
|---|---|---|
| weatherSunny | Binary bit 0 | +0 |
| weatherClearSky | Binary bit 1 | +0 |
| weatherWeakCloudy | Binary bit 2 | +0 |
| weatherCloudy | Binary bit 3 | +0 |
| weatherRain | Binary bit 4 | +0 |
| weatherHeavyRain | Binary bit 5 | +0 |
| weatherStorm | Binary bit 6 | +0 |
| weatherStormForBattle | Binary bit 7 | +0 |
| weatherSnow | Binary bit 0 | +1 |
| weatherHeavySnow | Binary bit 1 | +1 |
| weatherFog | Binary bit 2 | +1 |
| weatherHeavyFog | Binary bit 3 | +1 |
| weatherHeavyFogRain | Binary bit 4 | +1 |
| weatherSandStorm | Binary bit 5 | +1 |
| timeStartHour | Byte | +2 |
| timeStartMin | Byte | +3 |
| timeEndHour | Byte | +4 |
| timeEndMin | Byte | +5 |

## [151] CutsceneMapIdParam  (records 4031510..4031512)

| Field | Type | Offset |
|---|---|---|
| disableParam_NT | Binary bit 0 | +0 |
| disableParam_Debug | Binary bit 1 | +0 |
| PlayMapId | 4 Bytes | +4 |
| RequireMapId0 | 4 Bytes | +8 |
| RequireMapId1 | 4 Bytes | +C |
| RequireMapId2 | 4 Bytes | +10 |
| RefCamPosHitPartsID | 4 Bytes | +14 |
| ClientDisableViewTimeForProgress | 2 Bytes | +24 |
| HitParts_0 | 4 Bytes | +28 |
| HitParts_1 | 4 Bytes | +2C |

## [152] CutSceneTextureLoadParam  (records 4031520..4031522)

| Field | Type | Offset |
|---|---|---|
| disableParam_NT | Binary bit 0 | +0 |
| disableParam_Debug | Binary bit 1 | +0 |
| texName_00 | String | +4 |
| texName_01 | String | +14 |
| texName_02 | String | +24 |
| texName_03 | String | +34 |
| texName_04 | String | +44 |
| texName_05 | String | +54 |
| texName_06 | String | +64 |
| texName_07 | String | +74 |
| texName_08 | String | +84 |
| texName_09 | String | +94 |
| texName_10 | String | +A4 |
| texName_11 | String | +B4 |
| texName_12 | String | +C4 |
| texName_13 | String | +D4 |
| texName_14 | String | +E4 |
| texName_15 | String | +F4 |

## [153] GestureParam  (records 4031530..4031532)

| Field | Type | Offset |
|---|---|---|
| disableParam_NT | Binary bit 0 | +0 |
| itemId | 4 Bytes | +4 |
| msgAnimId | 4 Bytes | +8 |
| cannotUseRiding | Binary bit 0 | +C |

## [154] EquipParamGem  (records 4031540..4031542)

| Field | Type | Offset |
|---|---|---|
| disableParam_NT | Binary bit 0 | +0 |
| iconId | 2 Bytes | +4 |
| rank | Byte | +6 |
| sortGroupId | Byte | +7 |
| spEffectId0 | 4 Bytes | +8 |
| spEffectId1 | 4 Bytes | +C |
| spEffectId2 | 4 Bytes | +10 |
| itemGetTutorialFlagId | 4 Bytes | +14 |
| swordArtsParamId | 4 Bytes | +18 |
| mountValue | 4 Bytes | +1C |
| sellValue | 4 Bytes | +20 |
| saleValue | 4 Bytes | +24 |
| sortId | 4 Bytes | +28 |
| compTrophySedId | 2 Bytes | +2C |
| trophySeqId | 2 Bytes | +2E |
| configurableWepAttr00 | Binary bit 0 | +30 |
| configurableWepAttr01 | Binary bit 1 | +30 |
| configurableWepAttr02 | Binary bit 2 | +30 |
| configurableWepAttr03 | Binary bit 3 | +30 |
| configurableWepAttr04 | Binary bit 4 | +30 |
| configurableWepAttr05 | Binary bit 5 | +30 |
| configurableWepAttr06 | Binary bit 6 | +30 |
| configurableWepAttr07 | Binary bit 7 | +30 |
| configurableWepAttr08 | Binary bit 0 | +31 |
| configurableWepAttr09 | Binary bit 1 | +31 |
| configurableWepAttr10 | Binary bit 2 | +31 |
| configurableWepAttr11 | Binary bit 3 | +31 |
| configurableWepAttr12 | Binary bit 4 | +31 |
| configurableWepAttr13 | Binary bit 5 | +31 |
| configurableWepAttr14 | Binary bit 6 | +31 |
| configurableWepAttr15 | Binary bit 7 | +31 |
| rarity | Byte | +32 |
| configurableWepAttr16 | Binary bit 0 | +33 |
| configurableWepAttr17 | Binary bit 1 | +33 |
| configurableWepAttr18 | Binary bit 2 | +33 |
| configurableWepAttr19 | Binary bit 3 | +33 |
| configurableWepAttr20 | Binary bit 4 | +33 |
| configurableWepAttr21 | Binary bit 5 | +33 |
| configurableWepAttr22 | Binary bit 6 | +33 |
| configurableWepAttr23 | Binary bit 7 | +33 |
| isDiscard | Binary bit 0 | +34 |
| isDrop | Binary bit 1 | +34 |
| isDeposit | Binary bit 2 | +34 |
| disableMultiDropShare | Binary bit 3 | +34 |
| showDialogCondType | Binary bit 4 | +34 |
| showDialogCondType | Binary bit 5 | +34 |
| showLogCondType | Binary bit 6 | +34 |
| defaultWepAttr | Byte | +35 |
| canMountWep_Dagger | Binary bit 0 | +38 |
| canMountWep_SwordNormal | Binary bit 1 | +38 |
| canMountWep_SwordLarge | Binary bit 2 | +38 |
| canMountWep_SwordGigantic | Binary bit 3 | +38 |
| canMountWep_SaberNormal | Binary bit 4 | +38 |
| canMountWep_SaberLarge | Binary bit 5 | +38 |
| canMountWep_katana | Binary bit 6 | +38 |
| canMountWep_SwordDoubleEdge | Binary bit 7 | +38 |
| canMountWep_SwordPierce | Binary bit 0 | +39 |
| canMountWep_RapierHeavy | Binary bit 1 | +39 |
| canMountWep_AxeNormal | Binary bit 2 | +39 |
| canMountWep_AxeLarge | Binary bit 3 | +39 |
| canMountWep_HammerNormal | Binary bit 4 | +39 |
| canMountWep_HammerLarge | Binary bit 5 | +39 |
| canMountWep_Flail | Binary bit 6 | +39 |
| canMountWep_SpearNormal | Binary bit 7 | +39 |
| canMountWep_SpearLarge | Binary bit 0 | +3A |
| canMountWep_SpearHeavy | Binary bit 1 | +3A |
| canMountWep_SpearAxe | Binary bit 2 | +3A |
| canMountWep_Sickle | Binary bit 3 | +3A |
| canMountWep_Knuckle | Binary bit 4 | +3A |
| canMountWep_Claw | Binary bit 5 | +3A |
| canMountWep_Whip | Binary bit 6 | +3A |
| canMountWep_AxhammerLarge | Binary bit 7 | +3A |
| canMountWep_BowSmall | Binary bit 0 | +3B |
| canMountWep_BowNormal | Binary bit 1 | +3B |
| canMountWep_BowLarge | Binary bit 2 | +3B |
| canMountWep_ClossBow | Binary bit 3 | +3B |
| canMountWep_Ballista | Binary bit 4 | +3B |
| canMountWep_Staff | Binary bit 5 | +3B |
| canMountWep_Sorcery | Binary bit 6 | +3B |
| canMountWep_Talisman | Binary bit 7 | +3B |
| canMountWep_ShieldSmall | Binary bit 0 | +3C |
| canMountWep_ShieldNormal | Binary bit 1 | +3C |
| canMountWep_ShieldLarge | Binary bit 2 | +3C |
| canMountWep_Torch | Binary bit 3 | +3C |
| spEffectMsgId0 | 4 Bytes | +40 |
| spEffectMsgId1 | 4 Bytes | +44 |
| spEffectId_forAtk0 | 4 Bytes | +48 |
| spEffectId_forAtk1 | 4 Bytes | +4C |
| spEffectId_forAtk2 | 4 Bytes | +50 |
| mountWepTextId | 4 Bytes | +54 |

## [155] EquipParamCustomWeapon  (records 4031550..4031552)

| Field | Type | Offset |
|---|---|---|
| baseWepId | 4 Bytes | +0 |
| gemId | 4 Bytes | +4 |
| reinforceLv | Byte | +8 |

## [156] GraphicsConfig  (records 4031560..4031562)

| Field | Type | Offset |
|---|---|---|
| m_textureFilterQuality | Byte | +0 |
| m_aaQuality | Byte | +1 |
| m_ssaoQuality | Byte | +2 |
| m_dofQuality | Byte | +3 |
| m_motionBlurQuality | Byte | +4 |
| m_shadowQuality | Byte | +5 |
| m_lightingQuality | Byte | +6 |
| m_effectQuality | Byte | +7 |
| m_decalQuality | Byte | +8 |
| m_reflectionQuality | Byte | +9 |
| m_waterQuality | Byte | +A |
| m_shaderQuality | Byte | +B |
| m_volumetricEffectQuality | Byte | +C |

## [157] SoundChrPhysicsSeParam  (records 4031570..4031572)

| Field | Type | Offset |
|---|---|---|
| disableParam_NT | Binary bit 0 | +0 |
| ContactLandSeId | 4 Bytes | +4 |
| ContactLandAddSeId | 4 Bytes | +8 |
| ContactLandPlayNum | 4 Bytes | +C |
| IsEnablePlayCountPerRigid | Byte | +10 |
| ContactLandMinImpuse | Float | +14 |
| ContactLandMinSpeed | Float | +18 |
| ContactPlayerSeId | 4 Bytes | +1C |
| ContactPlayerMinImpuse | Float | +20 |
| ContactPlayerMinSpeed | Float | +24 |
| ContactCheckRigidIdx0 | Byte | +28 |
| ContactCheckRigidIdx1 | Byte | +29 |
| ContactCheckRigidIdx2 | Byte | +2A |
| ContactCheckRigidIdx3 | Byte | +2B |
| ContactCheckRigidIdx4 | Byte | +2C |
| ContactCheckRigidIdx5 | Byte | +2D |
| ContactCheckRigidIdx6 | Byte | +2E |
| ContactCheckRigidIdx7 | Byte | +2F |
| ContactCheckRigidIdx8 | Byte | +30 |
| ContactCheckRigidIdx9 | Byte | +31 |
| ContactCheckRigidIdx10 | Byte | +32 |
| ContactCheckRigidIdx11 | Byte | +33 |
| ContactCheckRigidIdx12 | Byte | +34 |
| ContactCheckRigidIdx13 | Byte | +35 |
| ContactCheckRigidIdx14 | Byte | +36 |
| ContactCheckRigidIdx15 | Byte | +37 |

## [158] FeTextEffectParam  (records 4031580..4031582)

| Field | Type | Offset |
|---|---|---|
| resId | 2 Bytes | +0 |
| textId | 4 Bytes | +4 |
| seId | 4 Bytes | +8 |
| canMixMapName | Binary bit 0 | +C |

## [159] CoolTimeParam  (records 4031590..4031592)

| Field | Type | Offset |
|---|---|---|
| limitationTime | Float | +0 |
| observeTime | Float | +4 |
| limitationTime | Float | +8 |
| observeTime | Float | +C |
| limitationTime | Float | +10 |
| observeTime | Float | +14 |
| limitationTime | Float | +18 |
| observeTime | Float | +1C |

## [160] WhiteSignCoolTimeParam  (records 4031600..4031602)

| Field | Type | Offset |
|---|---|---|
| limitationTime_Normal | Float | +0 |
| limitationTime_NormalDriedFinger | Float | +4 |
| limitationTime_Guardian | Float | +8 |
| limitationTime_GuardianDriedFinger | Float | +C |

## [161] MapPieceTexParam  (records 4031610..4031612)

| Field | Type | Offset |
|---|---|---|
| disableParam_NT | Binary bit 0 | +0 |
| srcR | Byte | +4 |
| srcG | Byte | +5 |
| srcB | Byte | +6 |
| saveMapNameId | 4 Bytes | +8 |
| multiPlayAreaId | 4 Bytes | +C |

## [162] MapNameTexParam  (records 4031620..4031622)

| Field | Type | Offset |
|---|---|---|
| disableParam_NT | Binary bit 0 | +0 |
| srcR | Byte | +4 |
| srcG | Byte | +5 |
| srcB | Byte | +6 |
| mapNameId | 4 Bytes | +8 |

## [163] WeatherLotTexParam  (records 4031630..4031632)

| Field | Type | Offset |
|---|---|---|
| disableParam_NT | Binary bit 0 | +0 |
| srcR | Byte | +4 |
| srcG | Byte | +5 |
| srcB | Byte | +6 |
| weatherLogId | 4 Bytes | +8 |

## [164] KeyAssignParam_TypeA  (records 4031640..4031642)

| Field | Type | Offset |
|---|---|---|
| padKeyId | 4 Bytes | +0 |
| keyboardModifyKey | 4 Bytes | +4 |
| keyboardKeyId | 4 Bytes | +8 |
| mouseModifyKey | 4 Bytes | +C |
| mouseKeyId | 4 Bytes | +10 |

## [165] KeyAssignParam_TypeB  (records 4031650..4031652)

| Field | Type | Offset |
|---|---|---|
| padKeyId | 4 Bytes | +0 |
| keyboardModifyKey | 4 Bytes | +4 |
| keyboardKeyId | 4 Bytes | +8 |
| mouseModifyKey | 4 Bytes | +C |
| mouseKeyId | 4 Bytes | +10 |

## [166] KeyAssignParam_TypeC  (records 4031660..4031662)

| Field | Type | Offset |
|---|---|---|
| padKeyId | 4 Bytes | +0 |
| keyboardModifyKey | 4 Bytes | +4 |
| keyboardKeyId | 4 Bytes | +8 |
| mouseModifyKey | 4 Bytes | +C |
| mouseKeyId | 4 Bytes | +10 |

## [167] MapGdRegionInfoParam  (records 4031670..4031672)

| Field | Type | Offset |
|---|---|---|
| disableParam_NT | Binary bit 0 | +0 |
| mapRegionId | 4 Bytes | +4 |

## [168] MapGdRegionDrawParam  (records 4031680..4031682)

| Field | Type | Offset |
|---|---|---|
| disableParam_NT | Binary bit 0 | +0 |
| overrideIVLocalLightScale | Float | +4 |

## [169] KeyAssignMenuItemParam  (records 4031690..4031692)

| Field | Type | Offset |
|---|---|---|
| textID | 4 Bytes | +0 |
| key | 4 Bytes | +4 |
| enableUnassign | Byte | +8 |
| enablePadConfig | Byte | +9 |
| enableMouseConfig | Byte | +A |
| group | Byte | +B |
| mappingTextID | 4 Bytes | +C |
| viewPad | Byte | +10 |
| viewKeyboardMouse | Byte | +11 |

## [170] SoundAssetSoundObjEnableDistParam  (records 4031700..4031702)

| Field | Type | Offset |
|---|---|---|
| SoundObjEnableDist | Float | +0 |

## [171] SignPuddleParam  (records 4031710..4031712)

| Field | Type | Offset |
|---|---|---|
| disableParam_NT | Binary bit 0 | +0 |
| matchAreaId | 4 Bytes | +4 |

## [172] AutoCreateEnvSoundParam  (records 4031720..4031722)

| Field | Type | Offset |
|---|---|---|
| RangeMin | Float | +0 |
| RangeMax | Float | +4 |
| LifeTimeMin | Float | +8 |
| LifeTimeMax | Float | +C |
| DeleteDist | Float | +10 |
| NearDist | Float | +14 |
| LimiteRotateMin | Float | +18 |
| LimiteRotateMax | Float | +1C |

## [173] WwiseValueToStrParam_BgmBossChrIdConv  (records 4031730..4031732)

| Field | Type | Offset |
|---|---|---|
| disableParam_NT | Binary bit 0 | +0 |
| ParamStr | String | +4 |

## [174] ResistCorrectParam  (records 4031740..4031742)

| Field | Type | Offset |
|---|---|---|
| addPoint1 | Float | +0 |
| addPoint2 | Float | +4 |
| addPoint3 | Float | +8 |
| addPoint4 | Float | +C |
| addPoint5 | Float | +10 |
| addRate1 | Float | +14 |
| addRate2 | Float | +18 |
| addRate3 | Float | +1C |
| addRate4 | Float | +20 |
| addRate5 | Float | +24 |

## [175] PostureControlParam_WepRight  (records 4031750..4031752)

| Field | Type | Offset |
|---|---|---|
| a000_rightArmFB | 2 Bytes | +0 |
| a000_rightWristFB | 2 Bytes | +2 |
| a000_rightWristIO | 2 Bytes | +4 |
| a000_leftArmFB | 2 Bytes | +6 |
| a000_leftWristFB | 2 Bytes | +8 |
| a000_leftWristIO | 2 Bytes | +A |
| a002_rightArmFB | 2 Bytes | +C |
| a002_rightWristFB | 2 Bytes | +E |
| a002_rightWristIO | 2 Bytes | +10 |
| a002_leftArmFB | 2 Bytes | +12 |
| a002_leftWristFB | 2 Bytes | +14 |
| a002_leftWristIO | 2 Bytes | +16 |
| a003_rightArmFB | 2 Bytes | +18 |
| a003_rightWristFB | 2 Bytes | +1A |
| a003_rightWristIO | 2 Bytes | +1C |
| a003_leftArmFB | 2 Bytes | +1E |
| a003_leftWristFB | 2 Bytes | +20 |
| a003_leftWristIO | 2 Bytes | +22 |
| a010_rightArmFB | 2 Bytes | +24 |
| a010_rightWristFB | 2 Bytes | +26 |
| a010_rightWristIO | 2 Bytes | +28 |
| a010_leftArmFB | 2 Bytes | +2A |
| a010_leftWristFB | 2 Bytes | +2C |
| a010_leftWristIO | 2 Bytes | +2E |
| a012_rightArmFB | 2 Bytes | +30 |
| a012_rightWristFB | 2 Bytes | +32 |
| a012_rightWristIO | 2 Bytes | +34 |
| a012_leftArmFB | 2 Bytes | +36 |
| a012_leftWristFB | 2 Bytes | +38 |
| a012_leftWristIO | 2 Bytes | +3A |
| a013_rightArmFB | 2 Bytes | +3C |
| a013_rightWristFB | 2 Bytes | +3E |
| a013_rightWristIO | 2 Bytes | +40 |
| a013_leftArmFB | 2 Bytes | +42 |
| a013_leftWristFB | 2 Bytes | +44 |
| a013_leftWristIO | 2 Bytes | +46 |
| a014_rightArmFB | 2 Bytes | +48 |
| a014_rightWristFB | 2 Bytes | +4A |
| a014_rightWristIO | 2 Bytes | +4C |
| a014_leftArmFB | 2 Bytes | +4E |
| a014_leftWristFB | 2 Bytes | +50 |
| a014_leftWristIO | 2 Bytes | +52 |
| a015_rightArmFB | 2 Bytes | +54 |
| a015_rightWristFB | 2 Bytes | +56 |
| a015_rightWristIO | 2 Bytes | +58 |
| a015_leftArmFB | 2 Bytes | +5A |
| a015_leftWristFB | 2 Bytes | +5C |
| a015_leftWristIO | 2 Bytes | +5E |
| a016_rightArmFB | 2 Bytes | +60 |
| a016_rightWristFB | 2 Bytes | +62 |
| a016_rightWristIO | 2 Bytes | +64 |
| a016_leftArmFB | 2 Bytes | +66 |
| a016_leftWristFB | 2 Bytes | +68 |
| a016_leftWristIO | 2 Bytes | +6A |

## [176] PostureControlParam_WepLeft  (records 4031760..4031762)

| Field | Type | Offset |
|---|---|---|
| a000_leftArmFB | 2 Bytes | +0 |
| a000_leftWristFB | 2 Bytes | +2 |
| a000_leftWristIO | 2 Bytes | +4 |
| a002_leftArmFB | 2 Bytes | +6 |
| a002_leftWristFB | 2 Bytes | +8 |
| a002_leftWristIO | 2 Bytes | +A |
| a003_leftArmFB | 2 Bytes | +C |
| a003_leftWristFB | 2 Bytes | +E |
| a003_leftWristIO | 2 Bytes | +10 |

## [177] PostureControlParam_Gender  (records 4031770..4031772)

| Field | Type | Offset |
|---|---|---|
| a000_rightElbowIO | 2 Bytes | +0 |
| a000_leftElbowIO | 2 Bytes | +2 |
| a000_bothLegsIO | 2 Bytes | +4 |
| a002_rightElbowIO | 2 Bytes | +6 |
| a002_leftElbowIO | 2 Bytes | +8 |
| a002_bothLegsIO | 2 Bytes | +A |
| a003_rightElbowIO | 2 Bytes | +C |
| a003_leftElbowIO | 2 Bytes | +E |
| a003_bothLegsIO | 2 Bytes | +10 |
| a010_rightElbowIO | 2 Bytes | +12 |
| a010_leftElbowIO | 2 Bytes | +14 |
| a010_bothLegsIO | 2 Bytes | +16 |
| a012_rightElbowIO | 2 Bytes | +18 |
| a012_leftElbowIO | 2 Bytes | +1A |
| a012_bothLegsIO | 2 Bytes | +1C |
| a013_rightElbowIO | 2 Bytes | +1E |
| a013_leftElbowIO | 2 Bytes | +20 |
| a013_bothLegsIO | 2 Bytes | +22 |
| a014_rightElbowIO | 2 Bytes | +24 |
| a014_leftElbowIO | 2 Bytes | +26 |
| a014_bothLegsIO | 2 Bytes | +28 |
| a015_rightElbowIO | 2 Bytes | +2A |
| a015_leftElbowIO | 2 Bytes | +2C |
| a015_bothLegsIO | 2 Bytes | +2E |
| a016_rightElbowIO | 2 Bytes | +30 |
| a016_leftElbowIO | 2 Bytes | +32 |
| a016_bothLegsIO | 2 Bytes | +34 |

## [178] PostureControlParam_Pro  (records 4031780..4031782)

| Field | Type | Offset |
|---|---|---|
| a000_rightArmIO | 2 Bytes | +0 |
| a000_rightArmFB | 2 Bytes | +2 |
| a000_leftArmIO | 2 Bytes | +4 |
| a000_leftArmFB | 2 Bytes | +6 |
| a002_rightArmIO | 2 Bytes | +8 |
| a002_rightArmFB | 2 Bytes | +A |
| a002_leftArmIO | 2 Bytes | +C |
| a002_leftArmFB | 2 Bytes | +E |
| a003_rightArmIO | 2 Bytes | +10 |
| a003_rightArmFB | 2 Bytes | +12 |
| a003_leftArmIO | 2 Bytes | +14 |
| a003_leftArmFB | 2 Bytes | +16 |
| a010_rightArmIO | 2 Bytes | +18 |
| a010_rightArmFB | 2 Bytes | +1A |
| a010_leftArmIO | 2 Bytes | +1C |
| a010_leftArmFB | 2 Bytes | +1E |
| a012_rightArmIO | 2 Bytes | +20 |
| a012_rightArmFB | 2 Bytes | +22 |
| a012_leftArmIO | 2 Bytes | +24 |
| a012_leftArmFB | 2 Bytes | +26 |
| a013_rightArmIO | 2 Bytes | +28 |
| a013_rightArmFB | 2 Bytes | +2A |
| a013_leftArmIO | 2 Bytes | +2C |
| a013_leftArmFB | 2 Bytes | +2E |
| a014_rightArmIO | 2 Bytes | +30 |
| a014_rightArmFB | 2 Bytes | +32 |
| a014_leftArmIO | 2 Bytes | +34 |
| a014_leftArmFB | 2 Bytes | +36 |
| a015_rightArmIO | 2 Bytes | +38 |
| a015_rightArmFB | 2 Bytes | +3A |
| a015_leftArmIO | 2 Bytes | +3C |
| a015_leftArmFB | 2 Bytes | +3E |
| a016_rightArmIO | 2 Bytes | +40 |
| a016_rightArmFB | 2 Bytes | +42 |
| a016_leftArmIO | 2 Bytes | +44 |
| a016_leftArmFB | 2 Bytes | +46 |

## [179] RuntimeBoneControlParam  (records 4031790..4031792)

| Field | Type | Offset |
|---|---|---|
| chrId | 4 Bytes | +0 |
| ctrlType | Byte | +4 |
| applyBone | String | +10 |
| targetBone1 | String | +30 |
| targetBone2 | String | +50 |

## [180] TutorialParam  (records 4031800..4031802)

| Field | Type | Offset |
|---|---|---|
| disableParam_NT | Binary bit 0 | +0 |
| menuType | Byte | +4 |
| triggerType | Byte | +5 |
| repeatType | Byte | +6 |
| imageId | 2 Bytes | +8 |
| unlockEventFlagId | 4 Bytes | +C |
| textId | 4 Bytes | +10 |
| displayMinTime | Float | +14 |
| displayTime | Float | +18 |

## [181] BaseChrSelectMenuParam  (records 4031810..4031812)

| Field | Type | Offset |
|---|---|---|
| disableParam_NT | Binary bit 0 | +0 |
| chrInitParam | 4 Bytes | +4 |
| originChrInitParam | 4 Bytes | +8 |
| imageId | 4 Bytes | +C |
| textId | 4 Bytes | +10 |

## [182] MimicryEstablishmentTexParam  (records 4031820..4031822)

| Field | Type | Offset |
|---|---|---|
| disableParam_NT | Binary bit 0 | +0 |
| srcR | Byte | +4 |
| srcG | Byte | +5 |
| srcB | Byte | +6 |
| mimicryEstablishmentParamId | 4 Bytes | +8 |

## [183] SfxBlockResShareParam  (records 4031830..4031832)

| Field | Type | Offset |
|---|---|---|
| shareBlockRsMapUidVal | 4 Bytes | +0 |

## [184] HitEffectSeParam  (records 4031840..4031842)

| Field | Type | Offset |
|---|---|---|
| Iron_Slash_S | 4 Bytes | +0 |
| Iron_Slash_L | 4 Bytes | +4 |
| Iron_Slash_LL | 4 Bytes | +8 |
| Iron_Thrust_S | 4 Bytes | +C |
| Iron_Thrust_L | 4 Bytes | +10 |
| Iron_Thrust_LL | 4 Bytes | +14 |
| Iron_Blow_S | 4 Bytes | +18 |
| Iron_Blow_L | 4 Bytes | +1C |
| Iron_Blow_LL | 4 Bytes | +20 |
| Fire_Slash_S | 4 Bytes | +24 |
| Fire_Slash_L | 4 Bytes | +28 |
| Fire_Slash_LL | 4 Bytes | +2C |
| Fire_Thrust_S | 4 Bytes | +30 |
| Fire_Thrust_L | 4 Bytes | +34 |
| Fire_Thrust_LL | 4 Bytes | +38 |
| Fire_Blow_S | 4 Bytes | +3C |
| Fire_Blow_L | 4 Bytes | +40 |
| Fire_Blow_LL | 4 Bytes | +44 |
| Wood_Slash_S | 4 Bytes | +48 |
| Wood_Slash_L | 4 Bytes | +4C |
| Wood_Slash_LL | 4 Bytes | +50 |
| Wood_Thrust_S | 4 Bytes | +54 |
| Wood_Thrust_L | 4 Bytes | +58 |
| Wood_Thrust_LL | 4 Bytes | +5C |
| Wood_Blow_S | 4 Bytes | +60 |
| Wood_Blow_L | 4 Bytes | +64 |
| Wood_Blow_LL | 4 Bytes | +68 |
| Body_Slash_S | 4 Bytes | +6C |
| Body_Slash_L | 4 Bytes | +70 |
| Body_Slash_LL | 4 Bytes | +74 |
| Body_Thrust_S | 4 Bytes | +78 |
| Body_Thrust_L | 4 Bytes | +7C |
| Body_Thrust_LL | 4 Bytes | +80 |
| Body_Blow_S | 4 Bytes | +84 |
| Body_Blow_L | 4 Bytes | +88 |
| Body_Blow_LL | 4 Bytes | +8C |
| Eclipse_Slash_S | 4 Bytes | +90 |
| Eclipse_Slash_L | 4 Bytes | +94 |
| Eclipse_Slash_LL | 4 Bytes | +98 |
| Eclipse_Thrust_S | 4 Bytes | +9C |
| Eclipse_Thrust_L | 4 Bytes | +A0 |
| Eclipse_Thrust_LL | 4 Bytes | +A4 |
| Eclipse_Blow_S | 4 Bytes | +A8 |
| Eclipse_Blow_L | 4 Bytes | +AC |
| Eclipse_Blow_LL | 4 Bytes | +B0 |
| Energy_Slash_S | 4 Bytes | +B4 |
| Energy_Slash_L | 4 Bytes | +B8 |
| Energy_Slash_LL | 4 Bytes | +BC |
| Energy_Thrust_S | 4 Bytes | +C0 |
| Energy_Thrust_L | 4 Bytes | +C4 |
| Energy_Thrust_LL | 4 Bytes | +C8 |
| Energy_Blow_S | 4 Bytes | +CC |
| Energy_Blow_L | 4 Bytes | +D0 |
| Energy_Blow_LL | 4 Bytes | +D4 |
| None_Slash_S | 4 Bytes | +D8 |
| None_Slash_L | 4 Bytes | +DC |
| None_Slash_LL | 4 Bytes | +E0 |
| None_Thrust_S | 4 Bytes | +E4 |
| None_Thrust_L | 4 Bytes | +E8 |
| None_Thrust_LL | 4 Bytes | +EC |
| None_Blow_S | 4 Bytes | +F0 |
| None_Blow_L | 4 Bytes | +F4 |
| None_Blow_LL | 4 Bytes | +F8 |
| Dmy1_Slash_S | 4 Bytes | +FC |
| Dmy1_Slash_L | 4 Bytes | +100 |
| Dmy1_Slash_LL | 4 Bytes | +104 |
| Dmy1_Thrust_S | 4 Bytes | +108 |
| Dmy1_Thrust_L | 4 Bytes | +10C |
| Dmy1_Thrust_LL | 4 Bytes | +110 |
| Dmy1_Blow_S | 4 Bytes | +114 |
| Dmy1_Blow_L | 4 Bytes | +118 |
| Dmy1_Blow_LL | 4 Bytes | +11C |
| Dmy2_Slash_S | 4 Bytes | +120 |
| Dmy2_Slash_L | 4 Bytes | +124 |
| Dmy2_Slash_LL | 4 Bytes | +128 |
| Dmy2_Thrust_S | 4 Bytes | +12C |
| Dmy2_Thrust_L | 4 Bytes | +130 |
| Dmy2_Thrust_LL | 4 Bytes | +134 |
| Dmy2_Blow_S | 4 Bytes | +138 |
| Dmy2_Blow_L | 4 Bytes | +13C |
| Dmy2_Blow_LL | 4 Bytes | +140 |
| Dmy3_Slash_S | 4 Bytes | +144 |
| Dmy3_Slash_L | 4 Bytes | +148 |
| Dmy3_Slash_LL | 4 Bytes | +14C |
| Dmy3_Thrust_S | 4 Bytes | +150 |
| Dmy3_Thrust_L | 4 Bytes | +154 |
| Dmy3_Thrust_LL | 4 Bytes | +158 |
| Dmy3_Blow_S | 4 Bytes | +15C |
| Dmy3_Blow_L | 4 Bytes | +160 |
| Dmy3_Blow_LL | 4 Bytes | +164 |
| Maggot_Slash_S | 4 Bytes | +168 |
| Maggot_Slash_L | 4 Bytes | +16C |
| Maggot_Slash_LL | 4 Bytes | +170 |
| Maggot_Thrust_S | 4 Bytes | +174 |
| Maggot_Thrust_L | 4 Bytes | +178 |
| Maggot_Thrust_LL | 4 Bytes | +17C |
| Maggot_Blow_S | 4 Bytes | +180 |
| Maggot_Blow_L | 4 Bytes | +184 |
| Maggot_Blow_LL | 4 Bytes | +188 |
| Wax_Slash_S | 4 Bytes | +18C |
| Wax_Slash_L | 4 Bytes | +190 |
| Wax_Slash_LL | 4 Bytes | +194 |
| Wax_Thrust_S | 4 Bytes | +198 |
| Wax_Thrust_L | 4 Bytes | +19C |
| Wax_Thrust_LL | 4 Bytes | +1A0 |
| Wax_Blow_S | 4 Bytes | +1A4 |
| Wax_Blow_L | 4 Bytes | +1A8 |
| Wax_Blow_LL | 4 Bytes | +1AC |
| FireFlame_Slash_S | 4 Bytes | +1B0 |
| FireFlame_Slash_L | 4 Bytes | +1B4 |
| FireFlame_Slash_LL | 4 Bytes | +1B8 |
| FireFlame_Thrust_S | 4 Bytes | +1BC |
| FireFlame_Thrust_L | 4 Bytes | +1C0 |
| FireFlame_Thrust_LL | 4 Bytes | +1C4 |
| FireFlame_Blow_S | 4 Bytes | +1C8 |
| FireFlame_Blow_L | 4 Bytes | +1CC |
| FireFlame_Blow_LL | 4 Bytes | +1D0 |
| EclipseGas_Slash_S | 4 Bytes | +1D4 |
| EclipseGas_Slash_L | 4 Bytes | +1D8 |
| EclipseGas_Slash_LL | 4 Bytes | +1DC |
| EclipseGas_Thrust_S | 4 Bytes | +1E0 |
| EclipseGas_Thrust_L | 4 Bytes | +1E4 |
| EclipseGas_Thrust_LL | 4 Bytes | +1E8 |
| EclipseGas_Blow_S | 4 Bytes | +1EC |
| EclipseGas_Blow_L | 4 Bytes | +1F0 |
| EclipseGas_Blow_LL | 4 Bytes | +1F4 |
| EnergyStrong_Slash_S | 4 Bytes | +1F8 |
| EnergyStrong_Slash_L | 4 Bytes | +1FC |
| EnergyStrong_Slash_LL | 4 Bytes | +200 |
| EnergyStrong_Thrust_S | 4 Bytes | +204 |
| EnergyStrong_Thrust_L | 4 Bytes | +208 |
| EnergyStrong_Thrust_LL | 4 Bytes | +20C |
| EnergyStrong_Blow_S | 4 Bytes | +210 |
| EnergyStrong_Blow_L | 4 Bytes | +214 |
| EnergyStrong_Blow_LL | 4 Bytes | +218 |
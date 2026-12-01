# Elden Ring CT: World / NPC event flags (byte offset + bit)

Each flag is one bit inside the event-flag array. Address = `[[EventFlagMan]+28]+<hex offset>`, bit = `bit N` (0-7, LSB=0).
Read: `readBytes(addr,1)` then test the bit. Set/clear: read-modify-write the byte (or use a memory record of type Binary with Startbit N, Size 1).
Boss "Revive/Kill" scripts write `dd #0` to the flag offsets to REVIVE (clear); setting the bit = defeated.

Generated from the table (1,668 single-bit flags + extra byte entries).


## Revive Bosses > Main Game > Limgrave

| ID | Flag | Type | Offset chain |
|---|---|---|---|
| 1337309057 | Alabaster Lord (Evergaol) | bit 7 | `[[EventFlagMan]+28]+702D3` |
| 1337212920 | Beastman of Faram Azula (Groveside Cave) | bit 7 | `[[EventFlagMan]+28]+170CC8` |
| 1337214234 | Bell Bearing Hunter (Warmaster's Shack) | bit 7 | `[[EventFlagMan]+28]+A0E25` |
| 1337270364 | Black Knife Assassin (Deathtouched Catacombs) | bit 7 | `[[EventFlagMan]+28]+16AC1A` |
| 1337270365 | Bloodhound Knight Darriwil (Forlorn Hound Evergaol) | bit 7 | `[[EventFlagMan]+28]+B154E` |
| 1337270366 | Crucible Knight (Stormhill Evergaol) | bit 7 | `[[EventFlagMan]+28]+A0AB4` |
| 1337270367 | Deathbird (Limgrave) | bit 7 | `[[EventFlagMan]+28]+A0E1F` |
| 1337270368 | Demi-Human Chiefs (Coastal Cave) | bit 7 | `[[EventFlagMan]+28]+174184` |
| 1337212912 | Erdtree Burial Watchdog (Stormfront Catacombs) | bit 7 | `[[EventFlagMan]+28]+16848D` |
| 1337212935 | Flying Dragon Agheel (Limgrave) | bit 7 | `[[EventFlagMan]+28]+A9001` |
| 1337270377 | Godrick the Grafted | bit 7 | `[[EventFlagMan]+28]+151C33` |
| 1337270369 | Grafted Scion (Chapel of Anticipation) | bit 7 | `[[EventFlagMan]+28]+152098` |
| 1337270370 | Grave Warden Duelist (Murkwater Catacombs) | bit 7 | `[[EventFlagMan]+28]+168D57` |
| 1337270371 | Guardian Golem (Highroad Cave) | bit 7 | `[[EventFlagMan]+28]+1745E9` |
| 1337270372 | Mad Pumpkin Head (Waypoint Ruins) | bit 7 | `[[EventFlagMan]+28]+B18B9` |
| 1337270376 | Margit the Fell Omen | bit 7 | `[[EventFlagMan]+28]+151C39` |
| 1337270373 | Night's Cavalry (Limgrave) | bit 7 | `[[EventFlagMan]+28]+A936C` |
| 1337212960 | Patches (Murkwater Cave) | bit 7 | `[[EventFlagMan]+28]+16FF99` |
| 1337270378 | Soldier of Godrick | bit 7 | `[[EventFlagMan]+28]+15B608` |
| 1337212930 | Stonedigger Troll (Limgrave Tunnels) | bit 7 | `[[EventFlagMan]+28]+1787D4` |
| 1337270374 | Tibia Mariner (Summonwater Village) | bit 7 | `[[EventFlagMan]+28]+BABB2` |
| 1337270375 | Tree Sentinel (Limgrave) | bit 7 | `[[EventFlagMan]+28]+A0749` |
| 1337212886 | Ulcerated Tree Spirit (Fringefolk Hero's Grave) | bit 7 | `[[EventFlagMan]+28]+15B602` |

## Revive Bosses > Main Game > Weeping Weeping Peninsula

| ID | Flag | Type | Offset chain |
|---|---|---|---|
| 1337270392 | Ancient Hero of Zamor (Weeping Evergaol) | bit 7 | `[[EventFlagMan]+28]+9FD08` |
| 1337270393 | Cemetery Shade (Tombsward Catacombs) | bit 7 | `[[EventFlagMan]+28]+167BC3` |
| 1337270394 | Deathbird (Weeping Peninsula) | bit 7 | `[[EventFlagMan]+28]+B0B0D` |
| 1337270401 | Erdtree Avatar | bit 7 | `[[EventFlagMan]+28]+A85C0` |
| 1337270395 | Edtree Burial Watchdog (Impaler's Catacombs) | bit 7 | `[[EventFlagMan]+28]+168028` |
| 1337270396 | Leonine Misbegotten (Morne Moangrave) | bit 7 | `[[EventFlagMan]+28]+A7B7F` |
| 1337270397 | Miranda the Blighted Bloom (Tombsward Cave) | bit 7 | `[[EventFlagMan]+28]+170863` |
| 1337270398 | Night's Cavalry (Weeping Peninsula) | bit 5 | `[[EventFlagMan]+28]+B0B13` |
| 1337270399 | Runebear (Earthbore Cave) | bit 7 | `[[EventFlagMan]+28]+1703FE` |
| 1337270400 | Scaly Misbegotten (Morne Tunnels) | bit 7 | `[[EventFlagMan]+28]+17836F` |

## Revive Bosses > Main Game > Liurnia of the Lakes

| ID | Flag | Type | Offset chain |
|---|---|---|---|
| 1337213498 | Adan, Thief of Fire (Malefactor's Evergaol) | bit 7 | `[[EventFlagMan]+28]+7F580` |
| 1337270402 | Alecto, Black Knife Ringleader (Ringleader's Evergaol) | bit 7 | `[[EventFlagMan]+28]+54D53` |
| 1337214238 | Bell Bearing Hunter (Church of Vows) | bit 7 | `[[EventFlagMan]+28]+77DDF` |
| 1337270403 | Black Knife Assassin (Black Knife Catacombs) | bit 5 | `[[EventFlagMan]+28]+1691C2` |
| 1337213445 | Bloodhound Knight (Lakeside Crystal Cave) | bit 7 | `[[EventFlagMan]+28]+171592` |
| 1337213463 | Bols, Carian Knight (Cuckoo's Evergaol) | bit 7 | `[[EventFlagMan]+28]+55794` |
| 1337270404 | Cemetery Shade (Black Knife Catacombs) | bit 7 | `[[EventFlagMan]+28]+1691BC` |
| 1337213425 | Cleanrot Knight (Stillwater Cave) | bit 7 | `[[EventFlagMan]+28]+17112D` |
| 1337213487 | Crystalian (Raya Lucaria Crystal Tunnel) | bit 7 | `[[EventFlagMan]+28]+178C39` |
| 1337213477 | Crystalian Spear & Crystalian Staff (Academy Crystal Cave) | bit 7 | `[[EventFlagMan]+28]+1719F7` |
| 1337270406 | Death Rite Bird (Liurnia North) | bit 7 | `[[EventFlagMan]+28]+6F1BC` |
| 1337270405 | Deathbird (Liurnia South) | bit 7 | `[[EventFlagMan]+28]+77033` |
| 1337213461 | Erdtree Avatar (Liurnia Northeast) | bit 7 | `[[EventFlagMan]+28]+80D6D` |
| 1337213489 | Erdtree Avatar (Liurnia Southwest) | bit 7 | `[[EventFlagMan]+28]+550BE` |
| 1337213435 | Erdtree Burial Watchdog (Cliffbottom Catacombs) | bit 7 | `[[EventFlagMan]+28]+169621` |
| 1337270407 | Glintstone Dragon Adula (Moonlight Altar) | bit 7 | `[[EventFlagMan]+28]+5D60B` |
| 1337213465 | Glintstone Dragon Smarag (Liurnia) | bit 7 | `[[EventFlagMan]+28]+5E04C` |
| 1337213531 | Magma Wyrm Makar (Ruin-Strewn Precipice) | bit 7 | `[[EventFlagMan]+28]+15DD8F` |
| 1337270408 | Night's Cavalry (Liurnia North) | bit 7 | `[[EventFlagMan]+28]+158146` |
| 1337270409 | Night's Cavalry (Liurnia South) | bit 7 | `[[EventFlagMan]+28]+8850E` |
| 1337213450 | Omenkiller (Village of the Albinaurics) | bit 7 | `[[EventFlagMan]+28]+65EC3` |
| 1337270410 | Onyx Lord (Royal Grave Evergaol) | bit 7 | `[[EventFlagMan]+28]+702D3` |
| 1337213540 | Red Wolf of Radagon (Raya Lucaria) | bit 5 | `[[EventFlagMan]+28]+15814C` |
| 1337213559 | Rennala, Queen of the Full Moon | bit 7 | `[[EventFlagMan]+28]+158146` |
| 1337270411 | Royal Knight Loretta (Caria Manor) | bit 7 | `[[EventFlagMan]+28]+67A1B` |
| 1337213584 | Royal Revenant (Kingsrealm Ruins) | bit 7 | `[[EventFlagMan]+28]+5EA8D` |
| 1337213459 | Spiritcaller Snail (Road's End Catacombs) | bit 7 | `[[EventFlagMan]+28]+1688F2` |
| 1337270412 | Tibia Mariner (East Liurnia) | bit 7 | `[[EventFlagMan]+28]+88879` |

## Revive Bosses > Main Game > Caelid

| ID | Flag | Type | Offset chain |
|---|---|---|---|
| 1337213261 | Cemetery Shade (Caelid Catacombs) | bit 7 | `[[EventFlagMan]+28]+16BDAE` |
| 1337213249 | Commander O'Neil (Swamp of Aeonia) | bit 7 | `[[EventFlagMan]+28]+DCB27` |
| 1337213338 | Crucible Knight & Misbegotten Warrior (Redmane Castle) | bit 7 | `[[EventFlagMan]+28]+ED5C1` |
| 1337213352 | Death Rite Bird (Caelid) | bit 5 | `[[EventFlagMan]+28]+DC7C2` |
| 1337213252 | Decaying Ekzykes (Caelid) | bit 7 | `[[EventFlagMan]+28]+D3F04` |
| 1337309053 | Elder Dragon Greyoll (can apparently spawn invisible) | bit 7 | `[[EventFlagMan]+28]+E5AB5` |
| 1337270383 | Erdtree Burial Watchdogs (Minor Erdtree Catacombs) | bit 7 | `[[EventFlagMan]+28]+16B949` |
| 1337270384 | Fallingstar Beast (Sellia Crystal Tunnel) | bit 7 | `[[EventFlagMan]+28]+17A232` |
| 1337213215 | Frenzied Duelist (Gaol Cave) | bit 7 | `[[EventFlagMan]+28]+17577D` |
| 1337213221 | Mad Pumpkin Heads (Caelem Ruins) | bit 7 | `[[EventFlagMan]+28]+D4945` |
| 1337213204 | Magma Wyrm (Gael Tunnel) | bit 7 | `[[EventFlagMan]+28]+179DCD` |
| 1337213342 | Night's Cavalry (Caelid) | bit 7 | `[[EventFlagMan]+28]+DC7BC` |
| 1337213238 | Nox Swordstress and Nox Priest (Sellia, Town of Sorcery) | bit 7 | `[[EventFlagMan]+28]+DCE92` |
| 1337270387 | Putrid Avatar (Caelid) | bit 7 | `[[EventFlagMan]+28]+CC08D` |
| 1337213327 | Starscourge Radahn | bit 7 | `[[EventFlagMan]+28]+1A1B02` |

## Revive Bosses > Main Game > Dragonbarrow

| ID | Flag | Type | Offset chain |
|---|---|---|---|
| 1337270380 | Battlemage Hugues (Sellia Evergaol) | bit 5 | `[[EventFlagMan]+28]+DCE98` |
| 1337270381 | Beastmen of Faram Azula (Dragonbarrow Cave) | bit 7 | `[[EventFlagMan]+28]+172B8B` |
| 1337214246 | Bell Bearing Hunter (Isolated Merchant's Shack) | bit 7 | `[[EventFlagMan]+28]+D4CB0` |
| 1337270382 | Black Blade Kindred (Bestial Sanctum) | bit 7 | `[[EventFlagMan]+28]+EEDAE` |
| 1337213231 | Cleanrot Knights (Stillwater Cave) | bit 7 | `[[EventFlagMan]+28]+175318` |
| 1337270385 | Flying Dragon Greyll (Greyoll's Dragonbarrow) | bit 7 | `[[EventFlagMan]+28]+F6F90` |
| 1337270386 | Godskin Apostle (Divine Tower of Caelid) | bit 7 | `[[EventFlagMan]+28]+16310E` |
| 1337213347 | Night's Cavalry (Dragonbarrow) | bit 5 | `[[EventFlagMan]+28]+F6F96` |
| 1337270388 | Putrid Avatar (Dragonbarrow) | bit 7 | `[[EventFlagMan]+28]+EE36D` |
| 1337270390 | Putrid Crystalians (Sellia Hideaway) | bit 7 | `[[EventFlagMan]+28]+172FF0` |
| 1337270389 | Putrid Tree Spirit (War-Dead Catacombs) | bit 7 | `[[EventFlagMan]+28]+16C213` |

## Revive Bosses > Main Game > Altus Plateau

| ID | Flag | Type | Offset chain |
|---|---|---|---|
| 1337270415 | Ancient Dragon Lansseax (Altus Plateau) | bit 7 | `[[EventFlagMan]+28]+78EF6` |
| 1337213732 | Ancient Hero of Zamor (Sainted Hero's Grave) | bit 7 | `[[EventFlagMan]+28]+169EEB` |
| 1337213624 | Black Knife Assassin (Sage's Cave) | bit 7 | `[[EventFlagMan]+28]+174EB3` |
| 1337214254 | Black Knife Assassin (Sainted Hero's Grave) | bit 7 | `[[EventFlagMan]+28]+92C89` |
| 1337213741 | Crystalian Spear and Crystalian Ringblade (Altus Tunnel) | bit 7 | `[[EventFlagMan]+28]+179968` |
| 1337213600 | Demi-Human Queen Gilika (Lux Ruins) | bit 7 | `[[EventFlagMan]+28]+817AE` |
| 1337213766 | Elemer of the Briar (The Shaded Castle) | bit 7 | `[[EventFlagMan]+28]+8AAA7` |
| 1337213633 | Erdtree Burial Watchdog (Wyndham Catacombs) | bit 7 | `[[EventFlagMan]+28]+169A86` |
| 1337213915 | Fallingstar Beast (Altus Plateau) | bit 7 | `[[EventFlagMan]+28]+9AE6B` |
| 1337270417 | Godefroy the Grafted (Golden Lineage Evergaol) | bit 7 | `[[EventFlagMan]+28]+89CFB` |
| 1337213771 | Godskin Apostle (Dominula, Windmill Village) | bit 7 | `[[EventFlagMan]+28]+A483A` |
| 1337213612 | Necromancer Garris (Sage's Cave) | bit 5 | `[[EventFlagMan]+28]+174EB9` |
| 1337213873 | Night's Cavalry (Altus Plateau) | bit 7 | `[[EventFlagMan]+28]+8A066` |
| 1337213752 | Omenkiller and Miranda the Blighted Bloom (Perfumer's Grotto) | bit 7 | `[[EventFlagMan]+28]+174A4E` |
| 1337270418 | Perfumer Tricia and Misbegotten Warrior (Unsightly Catacombs) | bit 7 | `[[EventFlagMan]+28]+16B07F` |
| 1337270420 | Sanguine Noble (Writheblood Ruins) | bit 7 | `[[EventFlagMan]+28]+92FF4` |
| 1337213722 | Stonedigger Troll (Old Altus Tunnel) | bit 7 | `[[EventFlagMan]+28]+17909E` |
| 1337270419 | Tibia Mariner (Wyndham Ruins) | bit 7 | `[[EventFlagMan]+28]+81B19` |
| 1337213911 | Tree Sentinels (Altus Plateau) | bit 7 | `[[EventFlagMan]+28]+9B1D6` |
| 1337213774 | Wormface (Altus Plateau) | bit 7 | `[[EventFlagMan]+28]+A483A` |

## Revive Bosses > Main Game > Capital Outskirts 

| ID | Flag | Type | Offset chain |
|---|---|---|---|
| 1337214242 | Bell Bearing Hunter (Hermit Merchant's Shack) | bit 7 | `[[EventFlagMan]+28]+ACA1C` |
| 1337213803 | Crucible Knight & Crucible Knight Ordovis (Auriza Hero Grave) | bit 7 | `[[EventFlagMan]+28]+16A7B5` |
| 1337213875 | Deathbird (Warmaster's Shack) | bit 7 | `[[EventFlagMan]+28]+B52D4` |
| 1337270416 | Draconic Tree Sentinel (Capital Outskirts) | bit 7 | `[[EventFlagMan]+28]+BD821` |
| 1337213844 | Fell Twins (Divine Tower of East Altus) | bit 5 | `[[EventFlagMan]+28]+163579` |
| 1337213794 | Grave Warden Duelist (Auriza Side Tomb) | bit 7 | `[[EventFlagMan]+28]+16B4E4` |
| 1337213784 | Onyx Lord (Sealed Tunnel) | bit 7 | `[[EventFlagMan]+28]+162CA9` |

## Revive Bosses > Main Game > Leyendell, Royal Capital

| ID | Flag | Type | Offset chain |
|---|---|---|---|
| 1337213852 | Esgar, Priest of Blood (Leyndell Catacombs) | bit 5 | `[[EventFlagMan]+28]+15D066` |
| 1337213820 | Godfrey, First Elden Lord (Golden Shade) | bit 5 | `[[EventFlagMan]+28]+152DCD` |
| 1337213869 | Mohg, the Omen (Cathedral of the Forsaken) | bit 7 | `[[EventFlagMan]+28]+15D060` |
| 1337213837 | Morgott, the Omen King | bit 7 | `[[EventFlagMan]+28]+152DC7` |

## Revive Bosses > Main Game > Mt. Gelmir

| ID | Flag | Type | Offset chain |
|---|---|---|---|
| 1337213655 | Abductor Virgins (Mt. Gelmir) | bit 3 | `[[EventFlagMan]+28]+159BAB` |
| 1337270413 | Demi-Human Queen Maggie (Hermit Village) | bit 7 | `[[EventFlagMan]+28]+795CC` |
| 1337213710 | Demi-Human Queen Margot (Volano Cave) | bit 7 | `[[EventFlagMan]+28]+172726` |
| 1337213701 | Full-Grown Fallingstar Beast (Ninth Mt. Gelmir Campsite) | bit 7 | `[[EventFlagMan]+28]+7107F` |
| 1337213685 | God-Devouring Serpent / Rykard, Lord of Blasphemy | bit 7 | `[[EventFlagMan]+28]+159BA4` |
| 1337213665 | Godskin Noble (Temple of Eiglay) | bit 5 | `[[EventFlagMan]+28]+159BAA` |
| 1337213696 | Kindred of Rot (Seethewater Cave) | bit 7 | `[[EventFlagMan]+28]+171E5C` |
| 1337213919 | Magma Wyrm (Mt. Gelmir) | bit 7 | `[[EventFlagMan]+28]+6845C` |
| 1337213643 | Red Wolf of the Champion (Gelmir Hero's Grave) | bit 7 | `[[EventFlagMan]+28]+16A350` |
| 1337213713 | Ulcerated Tree Spirit (Mt. Gelmir) | bit 5 | `[[EventFlagMan]+28]+79938` |

## Revive Bosses > Main Game > Mountaintops of the Giants

| ID | Flag | Type | Offset chain |
|---|---|---|---|
| 1337213962 | Ancient Hero of Zamor (Giant-Conquring Hero's Grave) | bit 7 | `[[EventFlagMan]+28]+16C678` |
| 1337213924 | Borealis the Freezing Fog (Freezing Lake) | bit 7 | `[[EventFlagMan]+28]+1AA7A2` |
| 1337213935 | Commander Niall (Castle Sol) | bit 7 | `[[EventFlagMan]+28]+F1D88` |
| 1337270423 | Death Rite Bird (Mountaintops of the Giants) | bit 7 | `[[EventFlagMan]+28]+E94D0` |
| 1337270424 | Erdtree Avatar (Mountaintops of the Giants) | bit 7 | `[[EventFlagMan]+28]+FA2D5` |
| 1337214034 | Fire Giant | bit 7 | `[[EventFlagMan]+28]+1AAC07` |
| 1337213943 | Godskin Apostle and Godskin Noble  (Spiritcaller Cave) Spiritcaller Snail | bit 7 | `[[EventFlagMan]+28]+175BE2` |
| 1337270429 | Ulcerated Tree Spirit (Giants' Mountaintop Catacombs) | bit 7 | `[[EventFlagMan]+28]+16CADD` |
| 1337270430 | Vyke, Knight of the Roundtable (Lord Contender's Evergaol) | bit 7 | `[[EventFlagMan]+28]+102B8D` |

## Revive Bosses > Main Game > Crumbling Farum Azula

| ID | Flag | Type | Offset chain |
|---|---|---|---|
| 1337214072 | Dragonlord Placidusax | bit 1 | `[[EventFlagMan]+28]+15741A` |
| 1337214098 | Godskin Duo | bit 5 | `[[EventFlagMan]+28]+15741D` |
| 1337214078 | Malekith, the Black Blade | bit 7 | `[[EventFlagMan]+28]+157417` |

## Revive Bosses > Main Game > Forbidden Lands

| ID | Flag | Type | Offset chain |
|---|---|---|---|
| 1337214250 | Black Blade Kindred (Forbidden Lands) | bit 7 | `[[EventFlagMan]+28]+DFB01` |
| 1337270427 | Night's Cavalry (Forbidden Lands) | bit 7 | `[[EventFlagMan]+28]+D6EDE` |
| 1337214112 | Stray Mimic Tear (Hidden Path to the Haligtree) | bit 7 | `[[EventFlagMan]+28]+16D3A7` |

## Revive Bosses > Main Game > Consecrated Snowfields

| ID | Flag | Type | Offset chain |
|---|---|---|---|
| 1337270421 | Astel, Stars of Darkness (Yelough Anix Tunnel) | bit 7 | `[[EventFlagMan]+28]+17A697` |
| 1337270422 | Death Rite Bird (Consecrated Snowfield) | bit 7 | `[[EventFlagMan]+28]+D8360` |
| 1337270425 | Great Wyrm Theodorix (Consecrated Snowfield) | bit 7 | `[[EventFlagMan]+28]+E9165` |
| 1337270426 | Misbegotten Crusader (Cave of the Forlorn) | bit 7 | `[[EventFlagMan]+28]+173455` |
| 1337214013 | Night's Cavalry Duo (Consecrated Snowfield) | bit 7 | `[[EventFlagMan]+28]+1ABD9B` |
| 1337309132 | Putrid Avatar | bit 5 | `[[EventFlagMan]+28]+E94D6` |
| 1337270428 | Putrid Grave Warden Duelist (Consecrated Snowfield Catacombs) | bit 7 | `[[EventFlagMan]+28]+16CF42` |

## Revive Bosses > Main Game > Miquella's Haligtree

| ID | Flag | Type | Offset chain |
|---|---|---|---|
| 1337214036 | Loretta, Knight of the Haligtree | bit 5 | `[[EventFlagMan]+28]+158E7B` |

## Revive Bosses > Main Game > Miquella's Haligtree > Malenia, Goddess of Rot

| ID | Flag | Type | Offset chain |
|---|---|---|---|
| 1337214046 | Is Killed | bit 7 | `[[EventFlagMan]+28]+158E75` |
| 1337270433 | Is Encountered | bit 6 | `[[EventFlagMan]+28]+158E75` |
| 1337270434 | Is First Encounter (affects HP bar before stage 2) | bit 5 | `[[EventFlagMan]+28]+158F70` |
| 1337270435 | Is First Encounter (affects HP bar before stage 2) | bit 4 | `[[EventFlagMan]+28]+158F70` |
| 1337270436 | Is Cocoon present | bit 7 | `[[EventFlagMan]+28]+474` |

## Revive Bosses > Main Game > Siofra River

| ID | Flag | Type | Offset chain |
|---|---|---|---|
| 1337270437 | Ancestor Spirit (Siofra River Bank) | bit 7 | `[[EventFlagMan]+28]+156B4D` |
| 1337214117 | Dragonkin Soldier (Siofra River Bank) | bit 1 | `[[EventFlagMan]+28]+1550F2` |
| 1337270438 | Mohg, Lord of Blood | bit 7 | `[[EventFlagMan]+28]+155E1E` |

## Revive Bosses > Main Game > Ainsel River

| ID | Flag | Type | Offset chain |
|---|---|---|---|
| 1337270440 | Dragonkin Soldier of Nokstella (Ainsel River) | bit 7 | `[[EventFlagMan]+28]+154C8A` |

## Revive Bosses > Main Game > Nokron Eternal City

| ID | Flag | Type | Offset chain |
|---|---|---|---|
| 1337214147 | Mimic Tear (Nokron, Eternal City) | bit 5 | `[[EventFlagMan]+28]+1550F5` |
| 1337214136 | Regal Ancestor Spirit (Ancestral Woods) | bit 7 | `[[EventFlagMan]+28]+156FB2` |
| 1337214162 | Valiant Gargoyles (Siofra Aqueduct) | bit 7 | `[[EventFlagMan]+28]+1550EF` |

## Revive Bosses > Main Game > Deeproot Depths

| ID | Flag | Type | Offset chain |
|---|---|---|---|
| 1337270443 | Crucible Knight Siluria | bit 1 | `[[EventFlagMan]+28]+155520` |
| 1337270444 | Fia's Champions | bit 7 | `[[EventFlagMan]+28]+155554` |
| 1337270445 | Lichdragon Fortissax | bit 5 | `[[EventFlagMan]+28]+15555A` |

## Revive Bosses > Main Game > Lake of Rot

| ID | Flag | Type | Offset chain |
|---|---|---|---|
| 1337270442 | Astel, Naturalborn of the Void | bit 7 | `[[EventFlagMan]+28]+1559B9` |
| 1337270441 | Dragonkin Soldier (Lake of Rot) | bit 5 | `[[EventFlagMan]+28]+154C90` |

## Revive Bosses > Main Game > Leyendell, Ashen Capital

| ID | Flag | Type | Offset chain |
|---|---|---|---|
| 1337213897 | Godfrey, First Elden Lord (Hoarah Loux) | bit 7 | `[[EventFlagMan]+28]+15322C` |
| 1337213886 | Sir Gideon Ofnir, the All-Knowing | bit 5 | `[[EventFlagMan]+28]+153232` |

## Revive Bosses > Main Game > Elden Throne

| ID | Flag | Type | Offset chain |
|---|---|---|---|
| 1337213906 | Radagon of the Golden Order / Elden Beast | bit 7 | `[[EventFlagMan]+28]+15C331` |

## Revive Bosses > DLC > Gravesite Plain

| ID | Flag | Type | Offset chain |
|---|---|---|---|
| 1337314968 | Knight of the Solitary Gaol | bit 7 | `[[EventFlagMan]+28]+16459` |

## Revive Bosses > DLC > Gravesite Plain > Knight of the Solitary Gaol

| ID | Flag | Type | Offset chain |
|---|---|---|---|
| 1337314969 |  | bit 3 | `[[EventFlagMan]+28]+2DCF` |
| 1337314970 |  | bit 3 | `[[EventFlagMan]+28]+164EF` |
| 1337314971 |  | bit 2 | `[[EventFlagMan]+28]+164EF` |
| 1337314972 |  | bit 7 | `[[EventFlagMan]+28]+163DC` |

## Revive Bosses > DLC > Gravesite Plain

| ID | Flag | Type | Offset chain |
|---|---|---|---|
| 1337314905 | Chief Bloodfiend | bit 7 | `[[EventFlagMan]+28]+A0` |

## Revive Bosses > DLC > Gravesite Plain > Chief Bloodfiend

| ID | Flag | Type | Offset chain |
|---|---|---|---|
| 1337314906 |  | bit 6 | `[[EventFlagMan]+28]+184B41` |
| 1337314908 |  | bit 7 | `[[EventFlagMan]+28]+184A2A` |
| 1337314907 |  | bit 5 | `[[EventFlagMan]+28]+184B41` |
| 1337314909 |  | bit 7 | `[[EventFlagMan]+28]+184930` |
| 1337314910 |  | bit 7 | `[[EventFlagMan]+28]+2D50` |
| 1337314913 |  | bit 4 | `[[EventFlagMan]+28]+184A2B` |
| 1337314914 |  | bit 5 | `[[EventFlagMan]+28]+184A2A` |
| 1337314912 |  | bit 7 | `[[EventFlagMan]+28]+488` |
| 1337314911 |  | bit 7 | `[[EventFlagMan]+28]+582` |

## Revive Bosses > DLC > Gravesite Plain

| ID | Flag | Type | Offset chain |
|---|---|---|---|
| 1337314916 | Demi Human Swordsman Onze | bit 4 | `[[EventFlagMan]+28]+9F` |

## Revive Bosses > DLC > Gravesite Plain > Demi Human Swordsman Onze

| ID | Flag | Type | Offset chain |
|---|---|---|---|
| 1337314917 |  | bit 7 | `[[EventFlagMan]+28]+181F53` |
| 1337314918 |  | bit 6 | `[[EventFlagMan]+28]+181F53` |
| 1337314920 |  | bit 1 | `[[EventFlagMan]+28]+2D49` |
| 1337314919 |  | bit 7 | `[[EventFlagMan]+28]+181D3E` |
| 1337314921 |  | bit 4 | `[[EventFlagMan]+28]+581` |
| 1337314922 |  | bit 4 | `[[EventFlagMan]+28]+487` |
| 1337314923 |  | bit 4 | `[[EventFlagMan]+28]+181E39` |
| 1337314924 |  | bit 5 | `[[EventFlagMan]+28]+181E38` |

## Revive Bosses > DLC > Gravesite Plain

| ID | Flag | Type | Offset chain |
|---|---|---|---|
| 1337314926 | Divine Beast Dancing Lion | bit 3 | `[[EventFlagMan]+28]+8E` |

## Revive Bosses > DLC > Gravesite Plain > Divine Beast Dancing Lion

| ID | Flag | Type | Offset chain |
|---|---|---|---|
| 1337314927 |  | bit 7 | `[[EventFlagMan]+28]+17B16E` |
| 1337314928 |  | bit 7 | `[[EventFlagMan]+28]+17B185` |
| 1337314929 |  | bit 6 | `[[EventFlagMan]+28]+17B185` |
| 1337314930 |  | bit 5 | `[[EventFlagMan]+28]+17B185` |
| 1337314931 |  | bit 3 | `[[EventFlagMan]+28]+17B05D` |
| 1337314932 |  | bit 7 | `[[EventFlagMan]+28]+17B05B` |
| 1337314933 |  | bit 7 | `[[EventFlagMan]+28]+17AF61` |
| 1337314934 |  | bit 4 | `[[EventFlagMan]+28]+17AF55` |
| 1337314935 |  | bit 7 | `[[EventFlagMan]+28]+2CA1` |
| 1337314936 |  | bit 3 | `[[EventFlagMan]+28]+570` |
| 1337314937 |  | bit 3 | `[[EventFlagMan]+28]+476` |
| 1337314938 |  | bit 2 | `[[EventFlagMan]+28]+17B060` |
| 1337314939 |  | bit 5 | `[[EventFlagMan]+28]+17B05C` |
| 1337314940 |  | bit 6 | `[[EventFlagMan]+28]+17AF61` |
| 1337314942 |  | bit 7 | `[[EventFlagMan]+28]+113` |
| 1337314943 |  | bit 1 | `[[EventFlagMan]+28]+17B184` |
| 1337314944 |  | bit 2 | `[[EventFlagMan]+28]+17B05B` |
| 1337314945 |  | bit 7 | `[[EventFlagMan]+28]+17AF41` |

## Revive Bosses > DLC > Gravesite Plain

| ID | Flag | Type | Offset chain |
|---|---|---|---|
| 1337314948 | Ghostflame Dragon | bit 3 | `[[EventFlagMan]+28]+2DD4` |

## Revive Bosses > DLC > Gravesite Plain > Ghostflame Dragon

| ID | Flag | Type | Offset chain |
|---|---|---|---|
| 1337314947 |  | bit 6 | `[[EventFlagMan]+28]+12093` |
| 1337314949 |  | bit 2 | `[[EventFlagMan]+28]+2DD4` |
| 1337314950 |  | bit 7 | `[[EventFlagMan]+28]+11F80` |
| 1337314951 |  | bit 7 | `[[EventFlagMan]+28]+12093` |
| 1337314953 |  | bit 4 | `[[EventFlagMan]+28]+11FFE` |
| 1337314954 |  | bit 3 | `[[EventFlagMan]+28]+11FFE` |
| 1337314955 |  | bit 3 | `[[EventFlagMan]+28]+11F82` |
| 1337314956 |  | bit 5 | `[[EventFlagMan]+28]+489` |

## Revive Bosses > DLC > Gravesite Plain

| ID | Flag | Type | Offset chain |
|---|---|---|---|
| 1337314958 | Lamenter | bit 2 | `[[EventFlagMan]+28]+9F` |

## Revive Bosses > DLC > Gravesite Plain > Lamenter

| ID | Flag | Type | Offset chain |
|---|---|---|---|
| 1337314959 |  | bit 7 | `[[EventFlagMan]+28]+18281E` |
| 1337314960 |  | bit 0 | `[[EventFlagMan]+28]+18281D` |
| 1337314961 |  | bit 7 | `[[EventFlagMan]+28]+182702` |
| 1337314962 |  | bit 7 | `[[EventFlagMan]+28]+182608` |
| 1337314963 |  | bit 5 | `[[EventFlagMan]+28]+2D4C` |
| 1337314964 |  | bit 2 | `[[EventFlagMan]+28]+581` |
| 1337314965 |  | bit 2 | `[[EventFlagMan]+28]+487` |

## Revive Bosses > DLC > Gravesite Plain

| ID | Flag | Type | Offset chain |
|---|---|---|---|
| 1337314557 | Renalla Twin Moon Knight Boss | bit 1 | `[[EventFlagMan]+28]+47C` |

## Revive Bosses > DLC > Gravesite Plain > Renalla Twin Moon Knight Boss

| ID | Flag | Type | Offset chain |
|---|---|---|---|
| 1337314558 |  | bit 1 | `[[EventFlagMan]+28]+576` |
| 1337314559 |  | bit 3 | `[[EventFlagMan]+28]+2CDF` |
| 1337314560 |  | bit 4 | `[[EventFlagMan]+28]+20B4C` |
| 1337314561 |  | bit 7 | `[[EventFlagMan]+28]+20B57` |
| 1337314562 |  | bit 0 | `[[EventFlagMan]+28]+20C6D` |
| 1337314563 |  | bit 5 | `[[EventFlagMan]+28]+20C6E` |
| 1337314564 |  | bit 6 | `[[EventFlagMan]+28]+20C6E` |
| 1337314565 |  | bit 1 | `[[EventFlagMan]+28]+2116F` |
| 1337314566 |  | bit 7 | `[[EventFlagMan]+28]+20C6A` |
| 1337314567 |  | bit 1 | `[[EventFlagMan]+28]+94` |

## Revive Bosses > DLC > Gravesite Plain

| ID | Flag | Type | Offset chain |
|---|---|---|---|
| 1337314974 | Red Bear | bit 3 | `[[EventFlagMan]+28]+2DD9` |

## Revive Bosses > DLC > Gravesite Plain > Red Bear 

| ID | Flag | Type | Offset chain |
|---|---|---|---|
| 1337314973 |  | bit 7 | `[[EventFlagMan]+28]+17205` |
| 1337314975 |  | bit 4 | `[[EventFlagMan]+28]+1729E` |
| 1337314976 |  | bit 3 | `[[EventFlagMan]+28]+1729E` |
| 1337314977 |  | bit 7 | `[[EventFlagMan]+28]+17188` |

## Revive Bosses > DLC > Cerulean Coast

| ID | Flag | Type | Offset chain |
|---|---|---|---|
| 1337314979 | Dancer of Ranah | bit 3 | `[[EventFlagMan]+28]+15A18` |

## Revive Bosses > DLC > Cerulean Coast > Dancer of Ranah

| ID | Flag | Type | Offset chain |
|---|---|---|---|
| 1337314980 |  | bit 3 | `[[EventFlagMan]+28]+2DCE` |
| 1337314981 |  | bit 3 | `[[EventFlagMan]+28]+15AAE` |
| 1337314982 |  | bit 3 | `[[EventFlagMan]+28]+15AAE` |
| 1337314983 |  | bit 3 | `[[EventFlagMan]+28]+1599B` |

## Revive Bosses > DLC > Cerulean Coast

| ID | Flag | Type | Offset chain |
|---|---|---|---|
| 1337314985 | Ghostflame Dragon Ruins | bit 3 | `[[EventFlagMan]+28]+25431` |

## Revive Bosses > DLC > Cerulean Coast > Ghostflame Dragon Ruins

| ID | Flag | Type | Offset chain |
|---|---|---|---|
| 1337314986 |  | bit 3 | `[[EventFlagMan]+28]+2DDF` |
| 1337314988 |  | bit 3 | `[[EventFlagMan]+28]+25321` |
| 1337314989 |  | bit 3 | `[[EventFlagMan]+28]+2531E` |
| 1337314990 |  | bit 3 | `[[EventFlagMan]+28]+2535E` |

## Revive Bosses > DLC > Cerulean Coast

| ID | Flag | Type | Offset chain |
|---|---|---|---|
| 1337314992 | Putrescent Knight | bit 3 | `[[EventFlagMan]+28]+8F` |

## Revive Bosses > DLC > Cerulean Coast > Putrescent Knight

| ID | Flag | Type | Offset chain |
|---|---|---|---|
| 1337314993 |  | bit 3 | `[[EventFlagMan]+28]+17D496` |
| 1337314994 |  | bit 3 | `[[EventFlagMan]+28]+17D4A7` |
| 1337314995 |  | bit 3 | `[[EventFlagMan]+28]+17D35A` |
| 1337314996 |  | bit 3 | `[[EventFlagMan]+28]+17D289` |
| 1337314997 |  | bit 3 | `[[EventFlagMan]+28]+2CAB` |
| 1337314998 |  | bit 3 | `[[EventFlagMan]+28]+571` |
| 1337314999 |  | bit 3 | `[[EventFlagMan]+28]+477` |

## Revive Bosses > DLC > Abyssal Woods

| ID | Flag | Type | Offset chain |
|---|---|---|---|
| 1337315002 | Jori, Elder Inquisitor | bit 6 | `[[EventFlagMan]+28]+91` |

## Revive Bosses > DLC > Abyssal Woods > Jori, Elder Inquisitor

| ID | Flag | Type | Offset chain |
|---|---|---|---|
| 1337315003 |  | bit 7 | `[[EventFlagMan]+28]+335C7` |
| 1337315004 |  | bit 2 | `[[EventFlagMan]+28]+335C7` |
| 1337315005 |  | bit 1 | `[[EventFlagMan]+28]+335C7` |
| 1337315006 |  | bit 0 | `[[EventFlagMan]+28]+335C7` |
| 1337315007 |  | bit 7 | `[[EventFlagMan]+28]+33531` |
| 1337315008 |  | bit 7 | `[[EventFlagMan]+28]+334B4` |
| 1337315009 |  | bit 5 | `[[EventFlagMan]+28]+2CBB` |
| 1337315010 |  | bit 6 | `[[EventFlagMan]+28]+573` |
| 1337315011 |  | bit 6 | `[[EventFlagMan]+28]+479` |
| 1337315012 |  | bit 7 | `[[EventFlagMan]+28]+33537` |
| 1337315013 |  | bit 7 | `[[EventFlagMan]+28]+33534` |
| 1337315014 |  | bit 6 | `[[EventFlagMan]+28]+33534` |
| 1337315015 |  | bit 5 | `[[EventFlagMan]+28]+33534` |
| 1337315016 |  | bit 4 | `[[EventFlagMan]+28]+33534` |
| 1337315017 |  | bit 3 | `[[EventFlagMan]+28]+33534` |
| 1337315018 |  | bit 3 | `[[EventFlagMan]+28]+33533` |
| 1337315019 |  | bit 2 | `[[EventFlagMan]+28]+33533` |
| 1337315020 |  | bit 1 | `[[EventFlagMan]+28]+33533` |
| 1337315021 |  | bit 0 | `[[EventFlagMan]+28]+33533` |
| 1337315022 |  | bit 4 | `[[EventFlagMan]+28]+335C7` |
| 1337315023 |  | bit 2 | `[[EventFlagMan]+28]+33531` |
| 1337315024 |  | bit 5 | `[[EventFlagMan]+28]+33532` |
| 1337315025 |  | bit 6 | `[[EventFlagMan]+28]+33531` |

## Revive Bosses > DLC > Abyssal Woods

| ID | Flag | Type | Offset chain |
|---|---|---|---|
| 1337315028 | Midra Lord of Frenzied Flame | bit 3 | `[[EventFlagMan]+28]+90` |

## Revive Bosses > DLC > Abyssal Woods > Midra Lord of Frenzied Flame

| ID | Flag | Type | Offset chain |
|---|---|---|---|
| 1337315029 |  | bit 7 | `[[EventFlagMan]+28]+17F7BE` |
| 1337315030 |  | bit 1 | `[[EventFlagMan]+28]+17F6AE` |
| 1337315031 |  | bit 0 | `[[EventFlagMan]+28]+17F6AC` |
| 1337315032 |  | bit 7 | `[[EventFlagMan]+28]+17F5B1` |
| 1337315033 |  | bit 1 | `[[EventFlagMan]+28]+17F5A4` |
| 1337315034 |  | bit 0 | `[[EventFlagMan]+28]+17F5A4` |
| 1337315035 |  | bit 7 | `[[EventFlagMan]+28]+2CB5` |
| 1337315036 |  | bit 3 | `[[EventFlagMan]+28]+572` |
| 1337315037 |  | bit 3 | `[[EventFlagMan]+28]+478` |
| 1337315038 |  | bit 4 | `[[EventFlagMan]+28]+17F6AC` |
| 1337315039 |  | bit 5 | `[[EventFlagMan]+28]+17F6AB` |
| 1337315041 |  | bit 7 | `[[EventFlagMan]+28]+113` |

## Revive Bosses > DLC > Finger Ruins of Rhia

| ID | Flag | Type | Offset chain |
|---|---|---|---|
| 1337315045 | Jagged Peak Drake | bit 5 | `[[EventFlagMan]+28]+2DD3` |

## Revive Bosses > DLC > Finger Ruins of Rhia > Jagged Peak Drake

| ID | Flag | Type | Offset chain |
|---|---|---|---|
| 1337315044 |  | bit 5 | `[[EventFlagMan]+28]+24D5B` |
| 1337315046 |  | bit 7 | `[[EventFlagMan]+28]+24C48` |
| 1337315047 |  | bit 6 | `[[EventFlagMan]+28]+24D5B` |
| 1337315057 |  | bit 7 | `[[EventFlagMan]+28]+24D5B` |
| 1337315052 |  | bit 7 | `[[EventFlagMan]+28]+24D5B` |

## Revive Bosses > DLC > Scadu Altus

| ID | Flag | Type | Offset chain |
|---|---|---|---|
| 1337315060 | Black Knight Edredd | bit 2 | `[[EventFlagMan]+28]+2DE1` |

## Revive Bosses > DLC > Scadu Altus > Black Knight Edredd

| ID | Flag | Type | Offset chain |
|---|---|---|---|
| 1337315059 |  | bit 5 | `[[EventFlagMan]+28]+25431` |
| 1337315061 |  | bit 0 | `[[EventFlagMan]+28]+7C4` |
| 1337315062 |  | bit 5 | `[[EventFlagMan]+28]+25324` |
| 1337315063 |  | bit 6 | `[[EventFlagMan]+28]+25431` |
| 1337315065 |  | bit 3 | `[[EventFlagMan]+28]+25431` |

## Revive Bosses > DLC > Scadu Altus

| ID | Flag | Type | Offset chain |
|---|---|---|---|
| 1337315068 | Black Knight Garrew | bit 4 | `[[EventFlagMan]+28]+2DE0` |

## Revive Bosses > DLC > Scadu Altus > Black Knight Garrew

| ID | Flag | Type | Offset chain |
|---|---|---|---|
| 1337315067 |  | bit 6 | `[[EventFlagMan]+28]+1C138` |
| 1337315069 |  | bit 7 | `[[EventFlagMan]+28]+1C025` |
| 1337315070 |  | bit 7 | `[[EventFlagMan]+28]+1C138` |
| 1337315071 |  | bit 4 | `[[EventFlagMan]+28]+1C138` |

## Revive Bosses > DLC > Scadu Altus

| ID | Flag | Type | Offset chain |
|---|---|---|---|
| 1337315073 | Commander Gaius | bit 3 | `[[EventFlagMan]+28]+91` |

## Revive Bosses > DLC > Scadu Altus > Commander Gaius

| ID | Flag | Type | Offset chain |
|---|---|---|---|
| 1337315074 |  | bit 7 | `[[EventFlagMan]+28]+26548` |
| 1337315075 |  | bit 3 | `[[EventFlagMan]+28]+26548` |
| 1337315076 |  | bit 2 | `[[EventFlagMan]+28]+26548` |
| 1337315077 |  | bit 1 | `[[EventFlagMan]+28]+26548` |
| 1337315078 |  | bit 7 | `[[EventFlagMan]+28]+264B2` |
| 1337315079 |  | bit 7 | `[[EventFlagMan]+28]+26435` |
| 1337315080 |  | bit 7 | `[[EventFlagMan]+28]+2CBF` |
| 1337315081 |  | bit 3 | `[[EventFlagMan]+28]+573` |
| 1337315082 |  | bit 3 | `[[EventFlagMan]+28]+479` |

## Revive Bosses > DLC > Scadu Altus

| ID | Flag | Type | Offset chain |
|---|---|---|---|
| 1337315085 | Curseblade Labirith | bit 3 | `[[EventFlagMan]+28]+9F` |

## Revive Bosses > DLC > Scadu Altus > Curseblade Labirith

| ID | Flag | Type | Offset chain |
|---|---|---|---|
| 1337315086 |  | bit 1 | `[[EventFlagMan]+28]+1823B7` |
| 1337315087 |  | bit 0 | `[[EventFlagMan]+28]+1823B7` |
| 1337315088 |  | bit 7 | `[[EventFlagMan]+28]+18229D` |
| 1337315089 |  | bit 7 | `[[EventFlagMan]+28]+1821A3` |
| 1337315090 |  | bit 7 | `[[EventFlagMan]+28]+2D4B` |
| 1337315091 |  | bit 3 | `[[EventFlagMan]+28]+581` |
| 1337315092 |  | bit 3 | `[[EventFlagMan]+28]+487` |
| 1337315093 |  | bit 4 | `[[EventFlagMan]+28]+18229E` |
| 1337315094 |  | bit 5 | `[[EventFlagMan]+28]+18229D` |
| 1337315095 |  | bit 3 | `[[EventFlagMan]+28]+1823B7` |
| 1337315096 |  | bit 5 | `[[EventFlagMan]+28]+18229E` |
| 1337315097 |  | bit 2 | `[[EventFlagMan]+28]+18229D` |

## Revive Bosses > DLC > Scadu Altus

| ID | Flag | Type | Offset chain |
|---|---|---|---|
| 1337317040 | Death Knight (Fog Rift Catacombs) | bit 1 | `[[EventFlagMan]+28]+9E` |

## Revive Bosses > DLC > Scadu Altus > Death Knight (Fog Rift Catacombs)

| ID | Flag | Type | Offset chain |
|---|---|---|---|
| 1337317041 |  | bit 4 | `[[EventFlagMan]+28]+1651E7` |
| 1337317042 |  | bit 3 | `[[EventFlagMan]+28]+1651E7` |
| 1337317043 |  | bit 7 | `[[EventFlagMan]+28]+1650CB` |
| 1337317044 |  | bit 7 | `[[EventFlagMan]+28]+164FD1` |
| 1337317045 |  | bit 3 | `[[EventFlagMan]+28]+2D43` |
| 1337317046 |  | bit 1 | `[[EventFlagMan]+28]+580` |
| 1337317002 |  | bit 1 | `[[EventFlagMan]+28]+486` |
| 1337317047 |  | bit 4 | `[[EventFlagMan]+28]+1650CC` |
| 1337317048 |  | bit 5 | `[[EventFlagMan]+28]+1650CB` |
| 1337317049 |  | bit 6 | `[[EventFlagMan]+28]+1651E7` |
| 1337317050 |  | bit 5 | `[[EventFlagMan]+28]+1650CC` |
| 1337317051 |  | bit 2 | `[[EventFlagMan]+28]+1650CB` |

## Revive Bosses > DLC > Scadu Altus

| ID | Flag | Type | Offset chain |
|---|---|---|---|
| 1337315100 | Dryleaf Dane | bit 7 | `[[EventFlagMan]+28]+FA` |

## Revive Bosses > DLC > Scadu Altus > Dryleaf Dane

| ID | Flag | Type | Offset chain |
|---|---|---|---|
| 1337315101 |  | bit 5 | `[[EventFlagMan]+28]+25707` |

## Revive Bosses > DLC > Scadu Altus

| ID | Flag | Type | Offset chain |
|---|---|---|---|
| 1337314716 | Golden Hippopotamus | bit 7 | `[[EventFlagMan]+28]+477` |

## Revive Bosses > DLC > Scadu Altus > Golden Hippopotamus

| ID | Flag | Type | Offset chain |
|---|---|---|---|
| 1337314717 |  | bit 7 | `[[EventFlagMan]+28]+571` |
| 1337314718 |  | bit 7 | `[[EventFlagMan]+28]+2CA6` |
| 1337314719 |  | bit 5 | `[[EventFlagMan]+28]+17C0FB` |
| 1337314720 |  | bit 5 | `[[EventFlagMan]+28]+17C1F5` |
| 1337314721 |  | bit 2 | `[[EventFlagMan]+28]+17C310` |
| 1337314722 |  | bit 3 | `[[EventFlagMan]+28]+17C310` |
| 1337314723 |  | bit 4 | `[[EventFlagMan]+28]+17C310` |
| 1337314724 |  | bit 5 | `[[EventFlagMan]+28]+17C310` |
| 1337314726 |  | bit 7 | `[[EventFlagMan]+28]+8F` |
| 1337314725 |  | bit 7 | `[[EventFlagMan]+28]+17C302` |

## Revive Bosses > DLC > Scadu Altus

| ID | Flag | Type | Offset chain |
|---|---|---|---|
| 1337314690 | Messmer the Impaler | bit 5 | `[[EventFlagMan]+28]+477` |

## Revive Bosses > DLC > Scadu Altus > Messmer the Impaler

| ID | Flag | Type | Offset chain |
|---|---|---|---|
| 1337314691 |  | bit 5 | `[[EventFlagMan]+28]+571` |
| 1337314692 |  | bit 0 | `[[EventFlagMan]+28]+E1C` |
| 1337314693 |  | bit 1 | `[[EventFlagMan]+28]+E1C` |
| 1337314694 |  | bit 2 | `[[EventFlagMan]+28]+E1C` |
| 1337314695 |  | bit 6 | `[[EventFlagMan]+28]+E1D` |
| 1337314696 |  | bit 7 | `[[EventFlagMan]+28]+E1D` |
| 1337314697 |  | bit 3 | `[[EventFlagMan]+28]+2CA8` |
| 1337314698 |  | bit 6 | `[[EventFlagMan]+28]+21168` |
| 1337314699 |  | bit 1 | `[[EventFlagMan]+28]+17C54D` |
| 1337314700 |  | bit 2 | `[[EventFlagMan]+28]+17C54D` |
| 1337314701 |  | bit 7 | `[[EventFlagMan]+28]+17C55A` |
| 1337314702 |  | bit 2 | `[[EventFlagMan]+28]+17C647` |
| 1337314703 |  | bit 7 | `[[EventFlagMan]+28]+17C654` |
| 1337314704 |  | bit 2 | `[[EventFlagMan]+28]+17C659` |
| 1337314705 |  | bit 3 | `[[EventFlagMan]+28]+17C659` |
| 1337314706 |  | bit 4 | `[[EventFlagMan]+28]+17C659` |
| 1337314707 |  | bit 3 | `[[EventFlagMan]+28]+17C77A` |
| 1337314708 |  | bit 4 | `[[EventFlagMan]+28]+17C77A` |
| 1337314709 |  | bit 5 | `[[EventFlagMan]+28]+17C77A` |
| 1337314710 |  | bit 7 | `[[EventFlagMan]+28]+17C767` |
| 1337314711 |  | bit 5 | `[[EventFlagMan]+28]+8F` |
| 1337314712 |  | bit 4 | `[[EventFlagMan]+28]+17C54E` |

## Revive Bosses > DLC > Scadu Altus

| ID | Flag | Type | Offset chain |
|---|---|---|---|
| 1337314729 | Metyr, Mother of Fingers | bit 4 | `[[EventFlagMan]+28]+478` |

## Revive Bosses > DLC > Scadu Altus > Metyr, Mother of Fingers

| ID | Flag | Type | Offset chain |
|---|---|---|---|
| 1337314730 |  | bit 4 | `[[EventFlagMan]+28]+572` |
| 1337314731 |  | bit 1 | `[[EventFlagMan]+28]+2CB3` |
| 1337314732 |  | bit 0 | `[[EventFlagMan]+28]+2F2FB` |
| 1337314733 |  | bit 2 | `[[EventFlagMan]+28]+17DB46` |
| 1337314734 |  | bit 7 | `[[EventFlagMan]+28]+17DB53` |
| 1337314735 |  | bit 7 | `[[EventFlagMan]+28]+17DC4D` |
| 1337314737 |  | bit 7 | `[[EventFlagMan]+28]+17DD60` |
| 1337314736 |  | bit 6 | `[[EventFlagMan]+28]+17DD62` |

## Revive Bosses > DLC > Scadu Altus

| ID | Flag | Type | Offset chain |
|---|---|---|---|
| 1337315103 | Rakshasa | bit 1 | `[[EventFlagMan]+28]+2DD0` |

## Revive Bosses > DLC > Scadu Altus > Rakshasa

| ID | Flag | Type | Offset chain |
|---|---|---|---|
| 1337315102 |  | bit 7 | `[[EventFlagMan]+28]+2ED6A` |
| 1337315104 |  | bit 5 | `[[EventFlagMan]+28]+2EE01` |
| 1337315105 |  | bit 4 | `[[EventFlagMan]+28]+2EE01` |
| 1337315106 |  | bit 7 | `[[EventFlagMan]+28]+2ECED` |
| 1337315107 |  | bit 5 | `[[EventFlagMan]+28]+2ED6B` |

## Revive Bosses > DLC > Scadu Altus

| ID | Flag | Type | Offset chain |
|---|---|---|---|
| 1337315110 | Ralva the Great Red Bear | bit 5 | `[[EventFlagMan]+28]+2DDD` |

## Revive Bosses > DLC > Scadu Altus > Ralva the Great Red Bear

| ID | Flag | Type | Offset chain |
|---|---|---|---|
| 1337315109 |  | bit 6 | `[[EventFlagMan]+28]+25B07` |
| 1337315111 |  | bit 7 | `[[EventFlagMan]+28]+259F4` |
| 1337315112 |  | bit 7 | `[[EventFlagMan]+28]+25B07` |

## Revive Bosses > DLC > Scadu Altus

| ID | Flag | Type | Offset chain |
|---|---|---|---|
| 1337315116 | Tree Sentinel | bit 1 | `[[EventFlagMan]+28]+2DDF` |

## Revive Bosses > DLC > Scadu Altus > Tree Sentinel 

| ID | Flag | Type | Offset chain |
|---|---|---|---|
| 1337315117 |  | bit 3 | `[[EventFlagMan]+28]+2AF6E` |
| 1337315118 |  | bit 4 | `[[EventFlagMan]+28]+2AC7A` |
| 1337315115 |  | bit 1 | `[[EventFlagMan]+28]+2AC7B` |
| 1337315119 |  | bit 7 | `[[EventFlagMan]+28]+2AC79` |

## Revive Bosses > DLC > Charo's Hidden Grave

| ID | Flag | Type | Offset chain |
|---|---|---|---|
| 1337315123 | Demi-Human Queen Marigga | bit 2 | `[[EventFlagMan]+28]+2DD2` |

## Revive Bosses > DLC > Charo's Hidden Grave > Demi-Human Queen Marigga

| ID | Flag | Type | Offset chain |
|---|---|---|---|
| 1337315122 |  | bit 6 | `[[EventFlagMan]+28]+16184` |
| 1337315124 |  | bit 7 | `[[EventFlagMan]+28]+16071` |
| 1337315125 |  | bit 7 | `[[EventFlagMan]+28]+16184` |
| 1337315126 |  | bit 5 | `[[EventFlagMan]+28]+489` |

## Revive Bosses > DLC > Scaduview

| ID | Flag | Type | Offset chain |
|---|---|---|---|
| 1337315129 | Fallingstar Beast | bit 7 | `[[EventFlagMan]+28]+2DE1` |

## Revive Bosses > DLC > Scaduview > Fallingstar Beast

| ID | Flag | Type | Offset chain |
|---|---|---|---|
| 1337315128 |  | bit 6 | `[[EventFlagMan]+28]+346DE` |
| 1337315130 |  | bit 7 | `[[EventFlagMan]+28]+345CB` |
| 1337315131 |  | bit 7 | `[[EventFlagMan]+28]+346DE` |
| 1337315132 |  | bit 7 | `[[EventFlagMan]+28]+345FD` |

## Revive Bosses > DLC > Scaduview

| ID | Flag | Type | Offset chain |
|---|---|---|---|
| 1337315135 | Scadutree Avatar | bit 5 | `[[EventFlagMan]+28]+91` |

## Revive Bosses > DLC > Scaduview > Scadutree Avatar

| ID | Flag | Type | Offset chain |
|---|---|---|---|
| 1337315136 |  | bit 7 | `[[EventFlagMan]+28]+2B07A` |
| 1337315137 |  | bit 4 | `[[EventFlagMan]+28]+2B07A` |
| 1337315138 |  | bit 3 | `[[EventFlagMan]+28]+2B07A` |
| 1337315139 |  | bit 3 | `[[EventFlagMan]+28]+2AFBE` |
| 1337315140 |  | bit 2 | `[[EventFlagMan]+28]+2AFBE` |
| 1337315141 |  | bit 7 | `[[EventFlagMan]+28]+2AF67` |
| 1337315142 |  | bit 3 | `[[EventFlagMan]+28]+2CBC` |
| 1337315143 |  | bit 5 | `[[EventFlagMan]+28]+573` |
| 1337315144 |  | bit 5 | `[[EventFlagMan]+28]+479` |
| 1337315145 |  | bit 6 | `[[EventFlagMan]+28]+2AFE7` |
| 1337315146 |  | bit 1 | `[[EventFlagMan]+28]+2AFE7` |
| 1337315147 |  | bit 3 | `[[EventFlagMan]+28]+2AFE5` |
| 1337315148 |  | bit 5 | `[[EventFlagMan]+28]+2AFE7` |
| 1337315149 |  | bit 4 | `[[EventFlagMan]+28]+2AFE4` |
| 1337315150 |  | bit 0 | `[[EventFlagMan]+28]+2AFE7` |
| 1337315151 |  | bit 4 | `[[EventFlagMan]+28]+2AFE5` |
| 1337315152 |  | bit 4 | `[[EventFlagMan]+28]+2AFE7` |
| 1337315153 |  | bit 5 | `[[EventFlagMan]+28]+2AFE4` |
| 1337315154 |  | bit 7 | `[[EventFlagMan]+28]+2AFE8` |

## Revive Bosses > DLC > Scaduview

| ID | Flag | Type | Offset chain |
|---|---|---|---|
| 1337317077 | Tree Sentinel | bit 1 | `[[EventFlagMan]+28]+2AC7B` |

## Revive Bosses > DLC > Scaduview > Tree Sentinel 

| ID | Flag | Type | Offset chain |
|---|---|---|---|
| 1337317078 |  | bit 1 | `[[EventFlagMan]+28]+2DDF` |
| 1337317079 |  | bit 3 | `[[EventFlagMan]+28]+2AF6E` |
| 1337317080 |  | bit 4 | `[[EventFlagMan]+28]+2AC7A` |
| 1337317081 |  | bit 4 | `[[EventFlagMan]+28]+489` |
| 1337317082 |  | bit 4 | `[[EventFlagMan]+28]+489` |

## Revive Bosses > DLC > Rauh Base

| ID | Flag | Type | Offset chain |
|---|---|---|---|
| 1337317022 | Romina, Saint of the Bud | bit 7 | `[[EventFlagMan]+28]+91` |

## Revive Bosses > DLC > Rauh Base > Romina, Saint of the Bud

| ID | Flag | Type | Offset chain |
|---|---|---|---|
| 1337317065 |  | bit 7 | `[[EventFlagMan]+28]+D561` |
| 1337317066 |  | bit 2 | `[[EventFlagMan]+28]+2592D` |
| 1337317067 |  | bit 5 | `[[EventFlagMan]+28]+D7AD` |
| 1337317068 |  | bit 2 | `[[EventFlagMan]+28]+D562` |
| 1337317027 |  | bit 1 | `[[EventFlagMan]+28]+D562` |
| 1337317028 |  | bit 0 | `[[EventFlagMan]+28]+D562` |
| 1337317029 |  | bit 7 | `[[EventFlagMan]+28]+D44E` |
| 1337317030 |  | bit 7 | `[[EventFlagMan]+28]+2CBA` |
| 1337317031 |  | bit 7 | `[[EventFlagMan]+28]+573` |
| 1337317069 |  | bit 7 | `[[EventFlagMan]+28]+479` |
| 1337317070 |  | bit 2 | `[[EventFlagMan]+28]+D4CD` |
| 1337317071 |  | bit 3 | `[[EventFlagMan]+28]+D4CD` |
| 1337317072 |  | bit 4 | `[[EventFlagMan]+28]+D4CC` |
| 1337317073 |  | bit 5 | `[[EventFlagMan]+28]+D4CB` |
| 1337317074 |  | bit 4 | `[[EventFlagMan]+28]+D562` |
| 1337317075 |  | bit 5 | `[[EventFlagMan]+28]+D4CC` |
| 1337317076 |  | bit 2 | `[[EventFlagMan]+28]+D4CB` |

## Revive Bosses > DLC > Rauh Base

| ID | Flag | Type | Offset chain |
|---|---|---|---|
| 1337317052 | Death Knight (Scorpion River Catacombs) | bit 0 | `[[EventFlagMan]+28]+9E` |

## Revive Bosses > DLC > Rauh Base > Death Knight (Scorpion River Catacombs)

| ID | Flag | Type | Offset chain |
|---|---|---|---|
| 1337317053 |  | bit 5 | `[[EventFlagMan]+28]+180DBE` |
| 1337317054 |  | bit 4 | `[[EventFlagMan]+28]+180DBE` |
| 1337317055 |  | bit 7 | `[[EventFlagMan]+28]+180CA4` |
| 1337317056 |  | bit 7 | `[[EventFlagMan]+28]+180BAA` |
| 1337317057 |  | bit 1 | `[[EventFlagMan]+28]+2D44` |
| 1337317058 |  | bit 0 | `[[EventFlagMan]+28]+2D44` |
| 1337317059 |  | bit 0 | `[[EventFlagMan]+28]+580` |
| 1337317060 |  | bit 0 | `[[EventFlagMan]+28]+486` |
| 1337317061 |  | bit 4 | `[[EventFlagMan]+28]+180CA5` |
| 1337317062 |  | bit 5 | `[[EventFlagMan]+28]+180CA4` |
| 1337317019 |  | bit 7 | `[[EventFlagMan]+28]+180DBE` |
| 1337317063 |  | bit 5 | `[[EventFlagMan]+28]+180CA5` |
| 1337317064 |  | bit 2 | `[[EventFlagMan]+28]+180CA4` |

## Revive Bosses > DLC > Jagged Peak

| ID | Flag | Type | Offset chain |
|---|---|---|---|
| 1337315172 | Ancient Dragon-Man | bit 6 | `[[EventFlagMan]+28]+A0` |

## Revive Bosses > DLC > Jagged Peak > Ancient Dragon-Man

| ID | Flag | Type | Offset chain |
|---|---|---|---|
| 1337315173 |  | bit 1 | `[[EventFlagMan]+28]+184FA4` |
| 1337315174 |  | bit 0 | `[[EventFlagMan]+28]+184FA4` |
| 1337315175 |  | bit 7 | `[[EventFlagMan]+28]+184E8F` |
| 1337315176 |  | bit 3 | `[[EventFlagMan]+28]+184E69` |
| 1337315177 |  | bit 7 | `[[EventFlagMan]+28]+184D95` |
| 1337315178 |  | bit 3 | `[[EventFlagMan]+28]+184D6F` |
| 1337315179 |  | bit 5 | `[[EventFlagMan]+28]+2D51` |
| 1337315180 |  | bit 6 | `[[EventFlagMan]+28]+582` |
| 1337315181 |  | bit 6 | `[[EventFlagMan]+28]+488` |
| 1337315182 |  | bit 4 | `[[EventFlagMan]+28]+184E90` |
| 1337315183 |  | bit 5 | `[[EventFlagMan]+28]+184E8F` |
| 1337315184 |  | bit 3 | `[[EventFlagMan]+28]+184FA4` |

## Revive Bosses > DLC > Jagged Peak

| ID | Flag | Type | Offset chain |
|---|---|---|---|
| 1337315209 | Ancient Dragon Senessax | bit 2 | `[[EventFlagMan]+28]+2DCD` |

## Revive Bosses > DLC > Jagged Peak > Ancient Dragon Senessax

| ID | Flag | Type | Offset chain |
|---|---|---|---|
| 1337315208 |  | bit 7 | `[[EventFlagMan]+28]+C05A4` |
| 1337315210 |  | bit 5 | `[[EventFlagMan]+28]+C0496` |
| 1337315211 |  | bit 0 | `[[EventFlagMan]+28]+C05A3` |
| 1337315212 |  | bit 3 | `[[EventFlagMan]+28]+47` |
| 1337315213 |  | bit 3 | `[[EventFlagMan]+28]+45` |

## Revive Bosses > DLC > Jagged Peak

| ID | Flag | Type | Offset chain |
|---|---|---|---|
| 1337315187 | Bayle the Dread | bit 4 | `[[EventFlagMan]+28]+91` |

## Revive Bosses > DLC > Jagged Peak > Bayle the Dread

| ID | Flag | Type | Offset chain |
|---|---|---|---|
| 1337315186 |  | bit 7 | `[[EventFlagMan]+28]+C050D` |
| 1337315188 |  | bit 7 | `[[EventFlagMan]+28]+40646` |
| 1337315189 |  | bit 1 | `[[EventFlagMan]+28]+C05A4` |
| 1337315190 |  | bit 0 | `[[EventFlagMan]+28]+C05A4` |
| 1337315191 |  | bit 1 | `[[EventFlagMan]+28]+C0500` |
| 1337315192 |  | bit 3 | `[[EventFlagMan]+28]+C04E5` |
| 1337315193 |  | bit 1 | `[[EventFlagMan]+28]+C04E5` |
| 1337315194 |  | bit 7 | `[[EventFlagMan]+28]+C0490` |
| 1337315195 |  | bit 7 | `[[EventFlagMan]+28]+C0484` |
| 1337315196 |  | bit 3 | `[[EventFlagMan]+28]+32D17` |
| 1337315197 |  | bit 2 | `[[EventFlagMan]+28]+32D16` |
| 1337315198 |  | bit 1 | `[[EventFlagMan]+28]+20726` |
| 1337315199 |  | bit 4 | `[[EventFlagMan]+28]+20724` |
| 1337315200 |  | bit 2 | `[[EventFlagMan]+28]+20724` |
| 1337315201 |  | bit 1 | `[[EventFlagMan]+28]+2CBD` |
| 1337315202 |  | bit 4 | `[[EventFlagMan]+28]+573` |
| 1337315203 |  | bit 4 | `[[EventFlagMan]+28]+479` |
| 1337315204 |  | bit 0 | `[[EventFlagMan]+28]+216` |
| 1337315206 |  | bit 3 | `[[EventFlagMan]+28]+215` |

## Revive Bosses > DLC > Jagged Peak

| ID | Flag | Type | Offset chain |
|---|---|---|---|
| 1337317098 | The Jagged Peak Drake | bit 5 | `[[EventFlagMan]+28]+489` |

## Revive Bosses > DLC > Jagged Peak > The Jagged Peak Drake

| ID | Flag | Type | Offset chain |
|---|---|---|---|
| 1337317095 |  | bit 6 | `[[EventFlagMan]+28]+215` |
| 1337317083 |  | bit 7 | `[[EventFlagMan]+28]+32B86` |
| 1337317084 |  | bit 7 | `[[EventFlagMan]+28]+2DCD` |
| 1337317085 |  | bit 7 | `[[EventFlagMan]+28]+32D16` |
| 1337317086 |  | bit 1 | `[[EventFlagMan]+28]+32D16` |
| 1337317087 |  | bit 4 | `[[EventFlagMan]+28]+20726` |
| 1337317088 |  | bit 6 | `[[EventFlagMan]+28]+32AA5` |
| 1337317089 |  | bit 7 | `[[EventFlagMan]+28]+32A73` |
| 1337317090 |  | bit 7 | `[[EventFlagMan]+28]+32A67` |
| 1337317091 |  | bit 3 | `[[EventFlagMan]+28]+32A66` |
| 1337317092 |  | bit 5 | `[[EventFlagMan]+28]+32A28` |
| 1337317093 |  | bit 2 | `[[EventFlagMan]+28]+20724` |
| 1337317094 |  | bit 0 | `[[EventFlagMan]+28]+216` |
| 1337317096 |  | bit 4 | `[[EventFlagMan]+28]+215` |
| 1337317097 |  | bit 7 | `[[EventFlagMan]+28]+32AF0` |

## Revive Bosses > DLC > Enir Ilim

| ID | Flag | Type | Offset chain |
|---|---|---|---|
| 1337315216 | Promised Consort Radahn / Radahn, Consort of Miquella | bit 0 | `[[EventFlagMan]+28]+8E` |

## Revive Bosses > DLC > Enir Ilim > Promised Consort Radahn / Radahn, Consort of Miquella

| ID | Flag | Type | Offset chain |
|---|---|---|---|
| 1337315217 |  | bit 1 | `[[EventFlagMan]+28]+17B5D3` |
| 1337315218 |  | bit 4 | `[[EventFlagMan]+28]+17B5DF` |
| 1337315219 |  | bit 3 | `[[EventFlagMan]+28]+17B5DF` |
| 1337315220 |  | bit 2 | `[[EventFlagMan]+28]+17B5DF` |
| 1337315221 |  | bit 7 | `[[EventFlagMan]+28]+17B4C5` |
| 1337315222 |  | bit 7 | `[[EventFlagMan]+28]+17B4C0` |
| 1337315223 |  | bit 7 | `[[EventFlagMan]+28]+17B3C6` |
| 1337315224 |  | bit 0 | `[[EventFlagMan]+28]+17B3BE` |
| 1337315225 |  | bit 1 | `[[EventFlagMan]+28]+2CA4` |
| 1337315226 |  | bit 0 | `[[EventFlagMan]+28]+570` |
| 1337315227 |  | bit 0 | `[[EventFlagMan]+28]+476` |
| 1337315229 |  | bit 0 | `[[EventFlagMan]+28]+44` |
| 1337315230 |  | bit 4 | `[[EventFlagMan]+28]+17B4C1` |
| 1337315231 |  | bit 5 | `[[EventFlagMan]+28]+17B4C0` |
| 1337315233 |  | bit 0 | `[[EventFlagMan]+28]+44` |
| 1337315236 |  | bit 6 | `[[EventFlagMan]+28]+17B4C5` |
| 1337315237 |  | bit 0 | `[[EventFlagMan]+28]+17B4C5` |
| 1337315238 |  | bit 5 | `[[EventFlagMan]+28]+17B4C1` |
| 1337315239 |  | bit 6 | `[[EventFlagMan]+28]+17B3C6` |
| 1337315242 |  | bit 6 | `[[EventFlagMan]+28]+17B5DF` |
| 1337315243 |  | bit 0 | `[[EventFlagMan]+28]+17B5D5` |
| 1337315244 |  | bit 2 | `[[EventFlagMan]+28]+17B4C0` |

## Revive NPC

| ID | Flag | Type | Offset chain |
|---|---|---|---|
| 1337309129 | Miriel, Pastor of Vows | Byte | `[[EventFlagMan]+28]+1D1` |
| 1337309335 | Preceptor Seluvis | Byte | `[[EventFlagMan]+28]+1BD` |
| 1337309127 | Merchant Kalé | Byte | `[[EventFlagMan]+28]+24B` |
| 1337309147 | Sorceress Sellen | Byte | `[[EventFlagMan]+28]+1B0` |
| 1337214001 | White-Faced Varré | Byte | `[[EventFlagMan]+28]+18D` |
| 1337214002 | Alexander Iron Fist | Byte | `[[EventFlagMan]+28]+1C9` |
| 1337309137 | Devious Commoner | Byte | `[[EventFlagMan]+28]+197` |
| 1337214004 | Kenneth Haight | Byte | `[[EventFlagMan]+28]+1BF` |
| 1337309138 | Fia | Byte | `[[EventFlagMan]+28]+203` |
| 1337214011 | Irina | Byte | `[[EventFlagMan]+28]+1A6` |
| 1337214012 | Edgar | Byte | `[[EventFlagMan]+28]+1A9` |
| 1337308970 | Latenna | Byte | `[[EventFlagMan]+28]+200` |
| 1337309143 | Yura | Byte | `[[EventFlagMan]+28]+1C4` |
| 1337214017 | Tophs | Byte | `[[EventFlagMan]+28]+1DB` |
| 1337214018 | Jar Bairn | Byte | `[[EventFlagMan]+28]+1DD` |
| 1337214019 | Knight Bernahl | Byte | `[[EventFlagMan]+28]+1E5` |
| 1337214020 | Blackguard | Byte | `[[EventFlagMan]+28]+205` |
| 1337214021 | Millicent | Byte | `[[EventFlagMan]+28]+20A` |
| 1337214022 | Nepheli Loux | Byte | `[[EventFlagMan]+28]+20F` |
| 1337309144 | Gatekeeper Gostoc | Byte | `[[EventFlagMan]+28]+197` |
| 1337214023 | Boc | Byte | `[[EventFlagMan]+28]+1EC` |
| 1337309145 | Gurranq | Byte | `[[EventFlagMan]+28]+1C7` |
| 1337309146 | Hyetta | Byte | `[[EventFlagMan]+28]+1A6` |
| 1337309781 | Patches | Byte | `[[EventFlagMan]+28]+1CC` |

## Whetblades

| ID | Flag | Type | Offset chain |
|---|---|---|---|
| 1337212405 | Upgrade - Standard 1 | bit 7 | `[[EventFlagMan]+28]+79E` |

## Whetblades > Main Game

| ID | Flag | Type | Offset chain |
|---|---|---|---|
| 1337212408 | Iron Whetblade (Heavy) | bit 5 | `[[EventFlagMan]+28]+79F` |
| 1337212409 | Iron Whetblade (Keen) | bit 3 | `[[EventFlagMan]+28]+7A0` |
| 1337212410 | Iron Whetblade (Quality) | bit 1 | `[[EventFlagMan]+28]+7A1` |
| 1337212412 | Red-Hot Whetblade (Fire) | bit 7 | `[[EventFlagMan]+28]+7A3` |
| 1337212413 | Red-Hot Whetblade (Flame Art) | bit 5 | `[[EventFlagMan]+28]+7A4` |
| 1337212415 | Sanctified Whetblade (Lightning) | bit 3 | `[[EventFlagMan]+28]+7A5` |
| 1337212416 | Sanctified Whetblade (Sacred) | bit 1 | `[[EventFlagMan]+28]+7A6` |
| 1337212419 | Glintstone Whetblade (Magic) | bit 7 | `[[EventFlagMan]+28]+7A8` |
| 1337212420 | Glintstone Whetblade (Frost) | bit 5 | `[[EventFlagMan]+28]+7A9` |
| 1337212422 | Black Whetblade (Poison) | bit 3 | `[[EventFlagMan]+28]+7AA` |
| 1337212423 | Black Whetblade (Blood) | bit 1 | `[[EventFlagMan]+28]+7AB` |
| 1337212424 | Black Whetblade (Occult) | bit 7 | `[[EventFlagMan]+28]+7AD` |

## Ashes of War > Main Game

| ID | Flag | Type | Offset chain |
|---|---|---|---|
| 1337317122 | Ash of War: No Skill | bit 2 | `[[EventFlagMan]+28]+7C1` |
| 1337317123 | Ash of War: Carian Retaliation | bit 5 | `[[EventFlagMan]+28]+7C2` |
| 1337317124 | Ash of War:  Thop's Barrier | bit 2 | `[[EventFlagMan]+28]+7C2` |
| 1337317125 | Ash of War: Barricade Shield | bit 7 | `[[EventFlagMan]+28]+7C2` |
| 1337317126 | Ash of War: Shield Crash | bit 0 | `[[EventFlagMan]+28]+7C1` |
| 1337317127 | Ash of War: Shield Bash | bit 1 | `[[EventFlagMan]+28]+7C1` |
| 1337317128 | Ash of War: Storm Wall | bit 4 | `[[EventFlagMan]+28]+7C2` |
| 1337317129 | Ash of War: Golden Parry | bit 3 | `[[EventFlagMan]+28]+7C2` |
| 1337317130 | Ash of War: Parry | bit 6 | `[[EventFlagMan]+28]+7C2` |
| 1337317131 | Ash of War: Rain of Arrows | bit 2 | `[[EventFlagMan]+28]+7C3` |
| 1337317132 | Ash of War: Enchanted Shot | bit 3 | `[[EventFlagMan]+28]+7C3` |
| 1337317133 | Ash of War: Sky Shot | bit 5 | `[[EventFlagMan]+28]+7C3` |
| 1337317134 | Ash of War: Barrage | bit 7 | `[[EventFlagMan]+28]+7C3` |
| 1337317135 | Ash of War: Through and Through | bit 4 | `[[EventFlagMan]+28]+7C3` |
| 1337317136 | Ash of War: Mighty Shot | bit 6 | `[[EventFlagMan]+28]+7C3` |
| 1337317137 | Ash of War: Assassin's Gambit | bit 7 | `[[EventFlagMan]+28]+7C1` |
| 1337317138 | Ash of War: White Shadow's Lure | bit 6 | `[[EventFlagMan]+28]+7C0` |
| 1337317139 | Ash of War: Lifesteal Fist | bit 1 | `[[EventFlagMan]+28]+7C0` |
| 1337317140 | Ash of War: Spectral Lance | bit 0 | `[[EventFlagMan]+28]+7BF` |
| 1337317141 | Ash of War: Hoarfrost Stomp | bit 3 | `[[EventFlagMan]+28]+7C1` |
| 1337317142 | Ash of War: Chilling Mist | bit 4 | `[[EventFlagMan]+28]+7C1` |
| 1337317143 | Ash of War: Ice Spear | bit 5 | `[[EventFlagMan]+28]+7C1` |
| 1337317144 | Ash of War: Seppuku | bit 6 | `[[EventFlagMan]+28]+7C1` |
| 1337317145 | Ash of War: Blood Tax | bit 3 | `[[EventFlagMan]+28]+7C0` |
| 1337317146 | Ash of War: Bloody Slash | bit 2 | `[[EventFlagMan]+28]+7C0` |
| 1337317147 | Ash of War: Blood Blade | bit 0 | `[[EventFlagMan]+28]+7C0` |
| 1337317148 | Ash of War: Poison Moth Flight | bit 5 | `[[EventFlagMan]+28]+7C0` |
| 1337317149 | Ash of War: Poisonous Mist | bit 4 | `[[EventFlagMan]+28]+7C0` |
| 1337317150 | Ash of War: Holy Ground | bit 1 | `[[EventFlagMan]+28]+7C2` |
| 1337317151 | Ash of War: Vow of the Indomitable | bit 0 | `[[EventFlagMan]+28]+7C2` |
| 1337317152 | Ash of War: Golden Vow | bit 5 | `[[EventFlagMan]+28]+7BF` |
| 1337317153 | Ash of War: Golden Slam | bit 6 | `[[EventFlagMan]+28]+7BF` |
| 1337317154 | Ash of War: Golden Land | bit 0 | `[[EventFlagMan]+28]+7BE` |
| 1337317155 | Ash of War: Shared Order | bit 3 | `[[EventFlagMan]+28]+7BF` |
| 1337317156 | Ash of War: Sacred Order | bit 4 | `[[EventFlagMan]+28]+7BF` |
| 1337317157 | Ash of War: Sacred Ring of Light | bit 7 | `[[EventFlagMan]+28]+7BF` |
| 1337317158 | Ash of War: Prayerful Strike | bit 1 | `[[EventFlagMan]+28]+7BE` |
| 1337317159 | Ash of War: Sacred Blade | bit 2 | `[[EventFlagMan]+28]+7BE` |
| 1337317160 | Ash of War: Lightning Ram | bit 4 | `[[EventFlagMan]+28]+7BD` |
| 1337317161 | Ash of War: Lightning Slash | bit 5 | `[[EventFlagMan]+28]+7BD` |
| 1337317162 | Ash of War: Thunderbolt | bit 6 | `[[EventFlagMan]+28]+7BD` |
| 1337317163 | Ash of War: Black Flame Tornado | bit 0 | `[[EventFlagMan]+28]+7BC` |
| 1337317164 | Ash of War: Prelate's Charge | bit 3 | `[[EventFlagMan]+28]+7BC` |
| 1337317165 | Ash of War: Eruption | bit 2 | `[[EventFlagMan]+28]+7BC` |
| 1337317166 | Ash of War: Flame of the Redmanes | bit 7 | `[[EventFlagMan]+28]+7BD` |
| 1337317167 | Ash of War: Flaming Strike | bit 1 | `[[EventFlagMan]+28]+7BC` |
| 1337317168 | Ash of War: Waves of Darkness | bit 4 | `[[EventFlagMan]+28]+7BE` |
| 1337317169 | Ash of War: Gravitas | bit 7 | `[[EventFlagMan]+28]+7BE` |
| 1337317170 | Ash of War: Loretta's slash | bit 3 | `[[EventFlagMan]+28]+7BD` |
| 1337317171 | Ash of War: Spinning Weapon | bit 2 | `[[EventFlagMan]+28]+7BD` |
| 1337317172 | Ash of War: Carian Grandeur | bit 6 | `[[EventFlagMan]+28]+7BE` |
| 1337317173 | Ash of War: Carian Greatsword | bit 5 | `[[EventFlagMan]+28]+7BE` |
| 1337317174 | Ash of War: Glintblade Phalanx | bit 1 | `[[EventFlagMan]+28]+7BD` |
| 1337317175 | Ash of War: Glintstone Pebble | bit 0 | `[[EventFlagMan]+28]+7BD` |
| 1337317176 | Ash of War: Royal Knight's Resolve | bit 4 | `[[EventFlagMan]+28]+7BC` |
| 1337317177 | Ash of War: Determination | bit 5 | `[[EventFlagMan]+28]+7BC` |
| 1337317178 | Ash of War: Phantom Slash | bit 1 | `[[EventFlagMan]+28]+7BF` |
| 1337317179 | Ash of War: Vacuum Slice | bit 7 | `[[EventFlagMan]+28]+7BC` |
| 1337317180 | Ash of War: Storm Stomp | bit 6 | `[[EventFlagMan]+28]+7BC` |
| 1337317181 | Ash of War: Stormcaller | bit 1 | `[[EventFlagMan]+28]+7BB` |
| 1337317182 | Ash of War: Storm Assault | bit 2 | `[[EventFlagMan]+28]+7BB` |
| 1337317183 | Ash of War: Storm Blade | bit 0 | `[[EventFlagMan]+28]+7BB` |
| 1337317184 | Ash of War: Giant Hunt | bit 4 | `[[EventFlagMan]+28]+7BB` |
| 1337317185 | Ash of War: Spinning Strikes | bit 3 | `[[EventFlagMan]+28]+7BB` |
| 1337317186 | Ash of War: Charge Forth | bit 6 | `[[EventFlagMan]+28]+7BB` |
| 1337317187 | Ash of War: Square Off | bit 5 | `[[EventFlagMan]+28]+7BB` |
| 1337317188 | Ash of War: Beast's Roar | bit 2 | `[[EventFlagMan]+28]+7BF` |
| 1337317189 | Ash of War: Raptor of the Mists | bit 7 | `[[EventFlagMan]+28]+7C0` |
| 1337317190 | Ash of War: Bloodhound's Step | bit 4 | `[[EventFlagMan]+28]+7B9` |
| 1337317191 | Ash of War: Quickstep | bit 5 | `[[EventFlagMan]+28]+7B9` |
| 1337317192 | Ash of War: Unsheathe | bit 0 | `[[EventFlagMan]+28]+7B8` |
| 1337317193 | Ash of War: Sword Dance | bit 7 | `[[EventFlagMan]+28]+7B9` |
| 1337317194 | Ash of War: Double Slash | bit 1 | `[[EventFlagMan]+28]+7B8` |
| 1337317195 | Ash of War: Repeating Thrust | bit 2 | `[[EventFlagMan]+28]+7B8` |
| 1337317196 | Ash of War: Piercing Fang | bit 4 | `[[EventFlagMan]+28]+7B8` |
| 1337317197 | Ash of War: Impaling Thrust | bit 5 | `[[EventFlagMan]+28]+7B8` |
| 1337317198 | Ash of War: Spinning Slash | bit 3 | `[[EventFlagMan]+28]+7B8` |
| 1337317199 | Ash of War: Troll's Roar | bit 1 | `[[EventFlagMan]+28]+7BA` |
| 1337317200 | Ash of War: Braggart's Roar | bit 0 | `[[EventFlagMan]+28]+7BA` |
| 1337317201 | Ash of War: Barbaric Roar | bit 3 | `[[EventFlagMan]+28]+7BA` |
| 1337317202 | Ash of War: War Cry | bit 2 | `[[EventFlagMan]+28]+7BA` |
| 1337317203 | Ash of War: Hoarah Loux's Earthshaker | bit 4 | `[[EventFlagMan]+28]+7BA` |
| 1337317204 | Ash of War: Earthshaker | bit 7 | `[[EventFlagMan]+28]+7BA` |
| 1337317205 | Ash of War: Ground Slam | bit 5 | `[[EventFlagMan]+28]+7BA` |
| 1337317206 | Ash of War: Endure | bit 7 | `[[EventFlagMan]+28]+7BB` |
| 1337317207 | Ash of War: Kick | bit 6 | `[[EventFlagMan]+28]+7BA` |
| 1337317208 | Ash of War: Cragblade | bit 3 | `[[EventFlagMan]+28]+7BE` |
| 1337317209 | Ash of War: Lion's Claw | bit 3 | `[[EventFlagMan]+28]+7B9` |
| 1337317210 | Ash of War: Wild Strikes | bit 0 | `[[EventFlagMan]+28]+7B9` |
| 1337317211 | Ash of War: Stamp (Sweep) | bit 1 | `[[EventFlagMan]+28]+7B9` |
| 1337317212 | Ash of War: Stamp (Upward Cut) | bit 2 | `[[EventFlagMan]+28]+7B9` |

## Ashes of War > DLC

| ID | Flag | Type | Offset chain |
|---|---|---|---|
| 1337317214 | Ash of War: Shield Strike | bit 1 | `[[EventFlagMan]+28]+7C7` |
| 1337317215 | Ash of War: Igon's Drake Hunt | bit 2 | `[[EventFlagMan]+28]+7C7` |
| 1337317216 | Ash of War: Rolling Sparks | bit 2 | `[[EventFlagMan]+28]+7C5` |
| 1337317217 | Ash of War: Wall of Sparks | bit 3 | `[[EventFlagMan]+28]+7C5` |
| 1337317218 | Ash of War: Dryleaf Whirlwind | bit 1 | `[[EventFlagMan]+28]+7C4` |
| 1337317219 | Ash of War: Palm Blast | bit 6 | `[[EventFlagMan]+28]+7C5` |
| 1337317220 | Ash of War: Shriek of Sorrow | bit 5 | `[[EventFlagMan]+28]+7C7` |
| 1337317221 | Ash of War: Divine Beast Frost Stomp | bit 0 | `[[EventFlagMan]+28]+7C6` |
| 1337317222 | Ash of War: Ghostflame Call | bit 4 | `[[EventFlagMan]+28]+7C7` |
| 1337317223 | Ash of War: The Poison Flower Blooms Twice | bit 3 | `[[EventFlagMan]+28]+7C7` |
| 1337317224 | Ash of War: Aspects of the Crucible: Wings | bit 0 | `[[EventFlagMan]+28]+7C4` |
| 1337317225 | Ash of War: Blinkbolt | bit 3 | `[[EventFlagMan]+28]+7C6` |
| 1337317226 | Ash of War: Flame Spear | bit 7 | `[[EventFlagMan]+28]+7C7` |
| 1337317227 | Ash of War: Flame Skewer | bit 2 | `[[EventFlagMan]+28]+7C6` |
| 1337317228 | Ash of War: Carian Sovereignty | bit 6 | `[[EventFlagMan]+28]+7C7` |
| 1337317229 | Ash of War: Wing Stance | bit 4 | `[[EventFlagMan]+28]+7C6` |
| 1337317230 | Ash of War: Scattershot Throw | bit 4 | `[[EventFlagMan]+28]+7C5` |
| 1337317231 | Ash of War: Piercing Throw | bit 5 | `[[EventFlagMan]+28]+7C5` |
| 1337317232 | Ash of War: Raging Beast | bit 1 | `[[EventFlagMan]+28]+7C5` |
| 1337317233 | Ash of War: Savage Claws | bit 0 | `[[EventFlagMan]+28]+7C5` |
| 1337317234 | Ash of War: Overhead Stance | bit 5 | `[[EventFlagMan]+28]+7C6` |
| 1337317235 | Ash of War: Swift Slash | bit 6 | `[[EventFlagMan]+28]+7C6` |
| 1337317236 | Ash of War: Blind Spot | bit 7 | `[[EventFlagMan]+28]+7C6` |
| 1337317237 | Ash of War: Spinning Gravity Thrust | bit 7 | `[[EventFlagMan]+28]+7C5` |
| 1337317238 | Ash of War: Savage Lion's Claw | bit 1 | `[[EventFlagMan]+28]+7C6` |

## Cookbooks > Main Game

| ID | Flag | Type | Offset chain |
|---|---|---|---|
| 1337208670 | Missionary's Cookbook [1] | bit 5 | `[[EventFlagMan]+28]+899` |
| 1337208671 | Missionary's Cookbook [2] | bit 7 | `[[EventFlagMan]+28]+898` |
| 1337208672 | Missionary's Cookbook [3] | bit 5 | `[[EventFlagMan]+28]+89E` |
| 1337208673 | Missionary's Cookbook [4] | bit 7 | `[[EventFlagMan]+28]+89D` |
| 1337208674 | Missionary's Cookbook [5] | bit 1 | `[[EventFlagMan]+28]+89B` |
| 1337208675 | Missionary's Cookbook [6] | bit 5 | `[[EventFlagMan]+28]+85D` |
| 1337208676 | Missionary's Cookbook [7] | bit 1 | `[[EventFlagMan]+28]+8E6` |
| 1337208677 | Nomadic warrior's Cookbook [1] | bit 7 | `[[EventFlagMan]+28]+84D` |
| 1337208678 | Nomadic warrior's Cookbook [2] | bit 1 | `[[EventFlagMan]+28]+85A` |
| 1337208679 | Nomadic Warrior's Cookbook [3] | bit 5 | `[[EventFlagMan]+28]+84E` |
| 1337208680 | Nomadic Warrior's Cookbook [4] | bit 7 | `[[EventFlagMan]+28]+8B1` |
| 1337208681 | Nomadic Warrior's Cookbook [5] | bit 1 | `[[EventFlagMan]+28]+8B4` |
| 1337208682 | Nomadic Warrior's Cookbook [6] | bit 3 | `[[EventFlagMan]+28]+84F` |
| 1337208683 | Nomadic Warrior's Cookbook [7] | bit 5 | `[[EventFlagMan]+28]+853` |
| 1337208684 | Nomadic Warrior's Cookbook [8] | bit 7 | `[[EventFlagMan]+28]+8BB` |
| 1337208685 | Nomadic Warrior's Cookbook [9] | bit 1 | `[[EventFlagMan]+28]+882` |
| 1337208686 | Nomadic Warrior's Cookbook [10] | bit 1 | `[[EventFlagMan]+28]+850` |
| 1337208687 | Nomadic Warrior's Cookbook [11] | bit 3 | `[[EventFlagMan]+28]+868` |
| 1337208688 | Nomadic Warrior's Cookbook [12] | bit 3 | `[[EventFlagMan]+28]+854` |
| 1337208689 | Nomadic Warrior's Cookbook [13] | bit 7 | `[[EventFlagMan]+28]+857` |
| 1337208690 | Nomadic Warrior's Cookbook [14] | bit 1 | `[[EventFlagMan]+28]+8B9` |
| 1337208691 | Nomadic Warrior's Cookbook [15] | bit 3 | `[[EventFlagMan]+28]+8BD` |
| 1337208692 | Nomadic Warrior's Cookbook [16] | bit 5 | `[[EventFlagMan]+28]+871` |
| 1337208693 | Nomadic Warrior's Cookbook [17] | bit 3 | `[[EventFlagMan]+28]+859` |
| 1337208694 | Nomadic Warrior's Cookbook [18] | bit 1 | `[[EventFlagMan]+28]+86E` |
| 1337208695 | Nomadic Warrior's Cookbook [19] | bit 1 | `[[EventFlagMan]+28]+855` |
| 1337208696 | Nomadic Warrior's Cookbook [20] | bit 1 | `[[EventFlagMan]+28]+869` |
| 1337208697 | Nomadic Warrior's Cookbook [21] | bit 7 | `[[EventFlagMan]+28]+85C` |
| 1337208698 | Nomadic Warrior's Cookbook [22] | bit 5 | `[[EventFlagMan]+28]+8BC` |
| 1337208699 | Nomadic Warrior's Cookbook [23] | bit 5 | `[[EventFlagMan]+28]+858` |
| 1337208700 | Nomadic Warrior's Cookbook [24] | bit 1 | `[[EventFlagMan]+28]+8BE` |
| 1337208701 | Armorer's Cookbook [1] | bit 7 | `[[EventFlagMan]+28]+866` |
| 1337208702 | Armorer's Cookbook [2] | bit 5 | `[[EventFlagMan]+28]+867` |
| 1337208703 | Armorer's Cookbook [3] | bit 7 | `[[EventFlagMan]+28]+870` |
| 1337208704 | Armorer's Cookbook [4] | bit 3 | `[[EventFlagMan]+28]+86D` |
| 1337208705 | Armorer's Cookbook [5] | bit 1 | `[[EventFlagMan]+28]+873` |
| 1337208706 | Armorer's Cookbook [6] | bit 3 | `[[EventFlagMan]+28]+872` |
| 1337208707 | Armorer's Cookbook [7] | bit 5 | `[[EventFlagMan]+28]+86C` |
| 1337208708 | Ancient Dragon Apostle's Cookbook [1] | bit 7 | `[[EventFlagMan]+28]+8CA` |
| 1337208709 | Ancient Dragon Apostle's Cookbook [2] | bit 5 | `[[EventFlagMan]+28]+8CB` |
| 1337208710 | Ancient Dragon Apostle's Cookbook [3] | bit 1 | `[[EventFlagMan]+28]+8CD` |
| 1337208711 | Ancient Dragon Apostle's Cookbook [4] | bit 3 | `[[EventFlagMan]+28]+8CC` |
| 1337208712 | Fevor's Cookbook [1] | bit 7 | `[[EventFlagMan]+28]+8E3` |
| 1337208713 | Fevor's Cookbook [2] | bit 3 | `[[EventFlagMan]+28]+8E5` |
| 1337208714 | Fevor's Cookbook [3] | bit 5 | `[[EventFlagMan]+28]+8E4` |
| 1337208715 | Perfumer's Cookbook [1] | bit 7 | `[[EventFlagMan]+28]+8B6` |
| 1337208716 | Perfumer's Cookbook [2] | bit 5 | `[[EventFlagMan]+28]+8B7` |
| 1337208717 | Perfumer's Cookbook [3] | bit 3 | `[[EventFlagMan]+28]+8B8` |
| 1337208718 | Perfumer's Cookbook [4] | bit 7 | `[[EventFlagMan]+28]+8C0` |
| 1337208719 | Glintstone Craftsman's Cookbook [1] | bit 5 | `[[EventFlagMan]+28]+880` |
| 1337208720 | Glintstone Craftsman's Cookbook [2] | bit 5 | `[[EventFlagMan]+28]+885` |
| 1337208721 | Glintstone Craftsman's Cookbook [3] | bit 7 | `[[EventFlagMan]+28]+889` |
| 1337208722 | Glintstone Craftsman's Cookbook [4] | bit 7 | `[[EventFlagMan]+28]+87F` |
| 1337208723 | Glintstone Craftsman's Cookbook [5] | bit 3 | `[[EventFlagMan]+28]+881` |
| 1337208724 | Glintstone Craftsman's Cookbook [6] | bit 3 | `[[EventFlagMan]+28]+886` |
| 1337208725 | Glintstone Craftsman's Cookbook [7] | bit 1 | `[[EventFlagMan]+28]+887` |
| 1337208726 | Glintstone Craftsman's Cookbook [8] | bit 7 | `[[EventFlagMan]+28]+884` |
| 1337208727 | Frenzied's Cookbook [1] | bit 7 | `[[EventFlagMan]+28]+8FC` |
| 1337208728 | Frenzied's Cookbook [2] | bit 5 | `[[EventFlagMan]+28]+8FD` |

## Cookbooks > DLC

| ID | Flag | Type | Offset chain |
|---|---|---|---|
| 1337316936 | Greater Potentate's Cookbook [1] | bit 1 | `[[EventFlagMan]+28]+913` |
| 1337316937 | Greater Potentate's Cookbook [2] | bit 5 | `[[EventFlagMan]+28]+925` |
| 1337316938 | Greater Potentate's Cookbook [3] | bit 5 | `[[EventFlagMan]+28]+920` |
| 1337316939 | Greater Potentate's Cookbook [4] | bit 7 | `[[EventFlagMan]+28]+915` |
| 1337316940 | Greater Potentate's Cookbook [5] | bit 5 | `[[EventFlagMan]+28]+916` |
| 1337316941 | Greater Potentate's Cookbook [6] | bit 7 | `[[EventFlagMan]+28]+924` |
| 1337316942 | Greater Potentate's Cookbook [7] | bit 1 | `[[EventFlagMan]+28]+918` |
| 1337316943 | Greater Potentate's Cookbook [8] | bit 7 | `[[EventFlagMan]+28]+91F` |
| 1337316944 | Greater Potentate's Cookbook [9] | bit 7 | `[[EventFlagMan]+28]+91A` |
| 1337316945 | Greater Potentate's Cookbook [10] | bit 5 | `[[EventFlagMan]+28]+91B` |
| 1337316946 | Greater Potentate's Cookbook [11] | bit 3 | `[[EventFlagMan]+28]+91C` |
| 1337316947 | Greater Potentate's Cookbook [12] | bit 3 | `[[EventFlagMan]+28]+917` |
| 1337316948 | Greater Potentate's Cookbook [13] | bit 3 | `[[EventFlagMan]+28]+921` |
| 1337316949 | Greater Potentate's Cookbook [14] | bit 1 | `[[EventFlagMan]+28]+922` |
| 1337316950 | Loyal Knight's Cookbook | bit 1 | `[[EventFlagMan]+28]+92C` |
| 1337316951 | Fire Knight's Cookbook [1] | bit 5 | `[[EventFlagMan]+28]+92A` |
| 1337316952 | Fire Knight's Cookbook [2] | bit 3 | `[[EventFlagMan]+28]+93A` |
| 1337316953 | Battlefield Priest's Cookbook [1] | bit 7 | `[[EventFlagMan]+28]+92E` |
| 1337316954 | Battlefield Priest's Cookbook [2] | bit 3 | `[[EventFlagMan]+28]+930` |
| 1337316955 | Battlefield Priest's Cookbook [3] | bit 5 | `[[EventFlagMan]+28]+939` |
| 1337316956 | Battlefield Priest's Cookbook [4] | bit 5 | `[[EventFlagMan]+28]+93E` |
| 1337316957 | Ancient Dragon Knight's Cookbook [1] | bit 3 | `[[EventFlagMan]+28]+926` |
| 1337316958 | Ancient Dragon Knight's Cookbook [2] | bit 3 | `[[EventFlagMan]+28]+92B` |
| 1337316959 | St. Trina Disciple's Cookbook [1] | bit 7 | `[[EventFlagMan]+28]+929` |
| 1337316960 | St. Trina Disciple's Cookbook [2] | bit 1 | `[[EventFlagMan]+28]+940` |
| 1337316961 | St. Trina Disciple's Cookbook [3] | bit 7 | `[[EventFlagMan]+28]+933` |
| 1337316962 | Mad Craftsman's Cookbook [1] | bit 1 | `[[EventFlagMan]+28]+927` |
| 1337316963 | Mad Craftsman's Cookbook [2] | bit 1 | `[[EventFlagMan]+28]+91D` |
| 1337316964 | Mad Craftsman's Cookbook [3] | bit 7 | `[[EventFlagMan]+28]+938` |
| 1337316965 | Grave Keeper's Cookbook [1] | bit 3 | `[[EventFlagMan]+28]+93F` |
| 1337316966 | Grave Keeper's Cookbook [2] | bit 5 | `[[EventFlagMan]+28]+934` |
| 1337316967 | Tibia's Cookbook | bit 1 | `[[EventFlagMan]+28]+936` |
| 1337316968 | Finger-Weaver's Cookbook [1] | bit 7 | `[[EventFlagMan]+28]+93D` |
| 1337316969 | Finger-Weaver's Cookbook [2] | bit 3 | `[[EventFlagMan]+28]+912` |
| 1337316970 | Antiquity Scholar's Cookbook [1] | bit 1 | `[[EventFlagMan]+28]+93B` |
| 1337316971 | Antiquity Scholar's Cookbook [2] | bit 3 | `[[EventFlagMan]+28]+935` |
| 1337316972 | Forager Brood Cookbook [1] | bit 7 | `[[EventFlagMan]+28]+90B` |
| 1337316973 | Forager Brood Cookbook [2] | bit 5 | `[[EventFlagMan]+28]+90C` |
| 1337316974 | Forager Brood Cookbook [3] | bit 3 | `[[EventFlagMan]+28]+90D` |
| 1337316975 | Forager Brood Cookbook [4] | bit 1 | `[[EventFlagMan]+28]+90E` |
| 1337316976 | Forager Brood Cookbook [5] | bit 7 | `[[EventFlagMan]+28]+910` |
| 1337316977 | Forager Brood Cookbook [6] | bit 1 | `[[EventFlagMan]+28]+909` |
| 1337316978 | Forager Brood Cookbook [7] | bit 1 | `[[EventFlagMan]+28]+931` |
| 1337316979 | Igon's Cookbook [1] | bit 5 | `[[EventFlagMan]+28]+92F` |
| 1337316980 | Igon's Cookbook [2] | bit 5 | `[[EventFlagMan]+28]+911` |

## Maps > Double click the Value to change it  > Main Game

| ID | Flag | Type | Offset chain |
|---|---|---|---|
| 1337208340 | Map: N | bit 6 | `[[EventFlagMan]+28]+5DD` |
| 1337208341 | Map: NE | bit 7 | `[[EventFlagMan]+28]+5DD` |
| 1337208333 | Map: SE | bit 0 | `[[EventFlagMan]+28]+5DC` |
| 1337208334 | Map: NW | bit 1 | `[[EventFlagMan]+28]+5DC` |
| 1337208335 | Map: SW | bit 2 | `[[EventFlagMan]+28]+5DC` |
| 1337208336 | Map: Center | bit 3 | `[[EventFlagMan]+28]+5DC` |
| 1337208337 | Map: Limgrave, East | bit 3 | `[[EventFlagMan]+28]+5DD` |
| 1337208338 | Map: Weeping Peninsula | bit 4 | `[[EventFlagMan]+28]+5DD` |
| 1337208339 | Map: Limgrave, West | bit 5 | `[[EventFlagMan]+28]+5DD` |
| 1337208342 | Map: Liurnia, West | bit 1 | `[[EventFlagMan]+28]+5DE` |
| 1337208343 | Map: Liurnia, North | bit 2 | `[[EventFlagMan]+28]+5DE` |
| 1337208344 | Map: Liurnia, East | bit 3 | `[[EventFlagMan]+28]+5DE` |
| 1337208345 | Map: Leyndell, Royal Capital | bit 0 | `[[EventFlagMan]+28]+5DF` |
| 1337208346 | Map: Altus Plateur | bit 1 | `[[EventFlagMan]+28]+5DF` |
| 1337208347 | Map: Mt. Gelmir | bit 7 | `[[EventFlagMan]+28]+5E0` |
| 1337208348 | Map: Dragonbarrow | bit 6 | `[[EventFlagMan]+28]+5E1` |
| 1337208349 | Map: Caelid | bit 7 | `[[EventFlagMan]+28]+5E1` |
| 1337208350 | Map: Mountaintops of the Giants, North | bit 3 | `[[EventFlagMan]+28]+5E2` |
| 1337208351 | Map: Mountaintops of the Giants, East | bit 4 | `[[EventFlagMan]+28]+5E2` |
| 1337208352 | Map: Mountaintops of the Giants, West | bit 5 | `[[EventFlagMan]+28]+5E2` |
| 1337208353 | Map: Siofra River | bit 0 | `[[EventFlagMan]+28]+5E3` |
| 1337208354 | Map: Mohgwyn Palace | bit 1 | `[[EventFlagMan]+28]+5E3` |
| 1337208355 | Map: Lake of Rot | bit 2 | `[[EventFlagMan]+28]+5E3` |
| 1337208356 | Map: Ainsel River | bit 3 | `[[EventFlagMan]+28]+5E3` |
| 1337208357 | Map: Deeprooth Depths | bit 7 | `[[EventFlagMan]+28]+5E4` |
| 1337208358 | Map: Stormfoot Catacombs | bit 0 | `[[EventFlagMan]+28]+5E8` |
| 1337208359 | Map: Fringefolk Hero's Cave | bit 1 | `[[EventFlagMan]+28]+5E8` |
| 1337208361 | Show underground | bit 6 | `[[EventFlagMan]+28]+FA0` |

## Maps > Double click the Value to change it  > DLC

| ID | Flag | Type | Offset chain |
|---|---|---|---|
| 1337314529 | Map Abyss | bit 3 | `[[EventFlagMan]+28]+5E6` |
| 1337314508 | Map Gracesite Plain | bit 7 | `[[EventFlagMan]+28]+5E6` |
| 1337314582 | Map Scada Altus | bit 6 | `[[EventFlagMan]+28]+5E6` |
| 1337314818 | Map Southern Shore | bit 5 | `[[EventFlagMan]+28]+5E6` |
| 1337314607 | Map Rauh Ruins | bit 4 | `[[EventFlagMan]+28]+5E6` |

## Sites of Grace > Main Game

| ID | Flag | Type | Offset chain |
|---|---|---|---|
| 1337208246 | Table of Lost Grace / Roundtable Hold | bit 1 | `[[EventFlagMan]+28]+A58` |

## Sites of Grace > Main Game > Limgrave > Limgrave

| ID | Flag | Type | Offset chain |
|---|---|---|---|
| 1337208250 | The First Step | bit 2 | `[[EventFlagMan]+28]+CBE` |
| 1337208028 | Church of Elleh | bit 3 | `[[EventFlagMan]+28]+CBE` |
| 1337208106 | Gatefront | bit 0 | `[[EventFlagMan]+28]+CBF` |
| 1337208265 | Waypoint Ruins Cellar | bit 7 | `[[EventFlagMan]+28]+CC1` |
| 1337207990 | Artist's Shack (Limgrave) | bit 0 | `[[EventFlagMan]+28]+CBE` |
| 1337208254 | Third Church of Marika | bit 7 | `[[EventFlagMan]+28]+CBF` |
| 1337208096 | Fort Haight West | bit 6 | `[[EventFlagMan]+28]+CBF` |
| 1337207976 | Agheel Lake South | bit 5 | `[[EventFlagMan]+28]+CBF` |
| 1337207975 | Agheel Lake North | bit 3 | `[[EventFlagMan]+28]+CBF` |
| 1337208027 | Church of Dragon Communion | bit 1 | `[[EventFlagMan]+28]+CBF` |
| 1337208214 | Seaside Ruins | bit 6 | `[[EventFlagMan]+28]+CC0` |
| 1337208163 | Mistwood Outskirts | bit 5 | `[[EventFlagMan]+28]+CC0` |
| 1337208169 | Murkwater Coast | bit 3 | `[[EventFlagMan]+28]+CC0` |
| 1337208245 | Summonwater Village Outskirts | bit 0 | `[[EventFlagMan]+28]+CC0` |
| 1337208238 | Stormfoot Catacombs | bit 5 | `[[EventFlagMan]+28]+B3B` |
| 1337208167 | Murkwater Catacombs | bit 3 | `[[EventFlagMan]+28]+B3B` |
| 1337208118 | Groveside Cave | bit 0 | `[[EventFlagMan]+28]+B47` |
| 1337208037 | Coastal Cave | bit 4 | `[[EventFlagMan]+28]+B49` |
| 1337208168 | Murkwater Cave | bit 3 | `[[EventFlagMan]+28]+B47` |
| 1337208128 | Highroad Cave | bit 2 | `[[EventFlagMan]+28]+B49` |
| 1337208146 | Limgrave Tunnels | bit 6 | `[[EventFlagMan]+28]+B54` |

## Sites of Grace > Main Game > Limgrave > Stranded Graveyard

| ID | Flag | Type | Offset chain |
|---|---|---|---|
| 1337208023 | Cave of Knowledge | bit 7 | `[[EventFlagMan]+28]+AA5` |
| 1337208242 | Stranded Graveyard | bit 6 | `[[EventFlagMan]+28]+AA5` |

## Sites of Grace > Main Game > Limgrave > Stormhill

| ID | Flag | Type | Offset chain |
|---|---|---|---|
| 1337208239 | Stormhill Shack | bit 1 | `[[EventFlagMan]+28]+CBE` |
| 1337208019 | Castleward Tunnel | bit 5 | `[[EventFlagMan]+28]+A41` |
| 1337208158 | Margit, the Fell Omen | bit 6 | `[[EventFlagMan]+28]+A41` |
| 1337208264 | Warmaster's Shack | bit 1 | `[[EventFlagMan]+28]+CC0` |
| 1337208210 | Saintsbridge | bit 2 | `[[EventFlagMan]+28]+CC0` |
| 1337208046 | Deathtouched Catacombs | bit 4 | `[[EventFlagMan]+28]+B3C` |
| 1337208145 | Limgrave Tower Bridge | bit 5 | `[[EventFlagMan]+28]+B6E` |
| 1337208053 | Divine Tower of Limgrave | bit 3 | `[[EventFlagMan]+28]+B6E` |

## Sites of Grace > Main Game > Limgrave > Weeping Peninsula

| ID | Flag | Type | Offset chain |
|---|---|---|---|
| 1337208030 | Church of Pilgrimage | bit 1 | `[[EventFlagMan]+28]+CC4` |
| 1337208016 | Castle Morne Rampart | bit 0 | `[[EventFlagMan]+28]+CC4` |
| 1337208255 | Tombsward | bit 7 | `[[EventFlagMan]+28]+CC5` |
| 1337208232 | South of the Lookout Tower | bit 6 | `[[EventFlagMan]+28]+CC5` |
| 1337207977 | Ailing Village Outskirts | bit 5 | `[[EventFlagMan]+28]+CC5` |
| 1337208001 | Beside the Crater-Pocked Glade | bit 4 | `[[EventFlagMan]+28]+CC5` |
| 1337208134 | Isolated Merchant's Shack (Limgrave) | bit 3 | `[[EventFlagMan]+28]+CC5` |
| 1337208097 | Fourth Church of Marika | bit 5 | `[[EventFlagMan]+28]+CC6` |
| 1337208009 | Bridge of Sacrifice | bit 2 | `[[EventFlagMan]+28]+CC5` |
| 1337208015 | Castle Morne Lift | bit 1 | `[[EventFlagMan]+28]+CC5` |
| 1337207998 | Behind The Castle | bit 0 | `[[EventFlagMan]+28]+CC5` |
| 1337208003 | Beside the Rampart Gaol | bit 7 | `[[EventFlagMan]+28]+CC6` |
| 1337208165 | Morne Moangrave | bit 6 | `[[EventFlagMan]+28]+CC6` |
| 1337208129 | Impaler's Catacombs | bit 6 | `[[EventFlagMan]+28]+B3B` |
| 1337208256 | Tombsward Catacombs | bit 7 | `[[EventFlagMan]+28]+B3B` |
| 1337208072 | Earthbore Cave | bit 2 | `[[EventFlagMan]+28]+B47` |
| 1337208257 | Tombsward Cave | bit 1 | `[[EventFlagMan]+28]+B47` |
| 1337208166 | Morne Tunnel | bit 7 | `[[EventFlagMan]+28]+B54` |

## Sites of Grace > Main Game > Stormveil Castle

| ID | Flag | Type | Offset chain |
|---|---|---|---|
| 1337208241 | Stormveil Main Gate | bit 7 | `[[EventFlagMan]+28]+A42` |
| 1337208107 | Gateside Chamber | bit 4 | `[[EventFlagMan]+28]+A41` |
| 1337208240 | Stormveil Cliffside | bit 3 | `[[EventFlagMan]+28]+A41` |
| 1337208187 | Rampart Tower | bit 2 | `[[EventFlagMan]+28]+A41` |
| 1337208144 | Liftside Chamber | bit 1 | `[[EventFlagMan]+28]+A41` |
| 1337208215 | Secluded Cell | bit 0 | `[[EventFlagMan]+28]+A41` |
| 1337208112 | Godrick the Grafted | bit 7 | `[[EventFlagMan]+28]+A41` |

## Sites of Grace > Main Game > Liurnia of the Lakes > Liurnia of the Lakes

| ID | Flag | Type | Offset chain |
|---|---|---|---|
| 1337208138 | Lake-Facing Cliffs | bit 7 | `[[EventFlagMan]+28]+CCB` |
| 1337208140 | Laskyar Ruins | bit 5 | `[[EventFlagMan]+28]+CCB` |
| 1337208149 | Liurnia Lake Shore | bit 6 | `[[EventFlagMan]+28]+CCB` |
| 1337207972 | Academy Gate Town | bit 3 | `[[EventFlagMan]+28]+CCB` |
| 1337207991 | Artist's Shack (Liurnia of the Lakes) | bit 6 | `[[EventFlagMan]+28]+CCD` |
| 1337208076 | Eastern Liurnia Lake Shore | bit 0 | `[[EventFlagMan]+28]+CCD` |
| 1337208104 | Gate Town Bridge | bit 1 | `[[EventFlagMan]+28]+CCD` |
| 1337208147 | Liurnia Highway North | bit 2 | `[[EventFlagMan]+28]+CCD` |
| 1337208148 | Liurnia Highway South | bit 3 | `[[EventFlagMan]+28]+CD0` |
| 1337208152 | Main Academy Gate | bit 1 | `[[EventFlagMan]+28]+CCB` |
| 1337208211 | Scenic Isle | bit 4 | `[[EventFlagMan]+28]+CCB` |
| 1337208233 | South Raya Lucaria Gate | bit 2 | `[[EventFlagMan]+28]+CCB` |
| 1337208206 | Ruined Labyrinth | bit 6 | `[[EventFlagMan]+28]+CCE` |
| 1337208006 | Boilprawn Shack | bit 7 | `[[EventFlagMan]+28]+CCD` |
| 1337208035 | Church of Vows | bit 7 | `[[EventFlagMan]+28]+CCE` |
| 1337208041 | Converted Tower | bit 2 | `[[EventFlagMan]+28]+CCF` |
| 1337208077 | Eastern Tableland | bit 5 | `[[EventFlagMan]+28]+CCF` |
| 1337208082 | Fallen Ruins of the Lake | bit 3 | `[[EventFlagMan]+28]+CCF` |
| 1337208087 | Folly on the Lake | bit 4 | `[[EventFlagMan]+28]+CCD` |
| 1337208136 | Jarburg | bit 2 | `[[EventFlagMan]+28]+CD0` |
| 1337208159 | Mausoleum Compound | bit 5 | `[[EventFlagMan]+28]+CCE` |
| 1337208189 | Ranni's Chamber | bit 0 | `[[EventFlagMan]+28]+CD0` |
| 1337208196 | Revenger's Shack | bit 5 | `[[EventFlagMan]+28]+CCD` |
| 1337208227 | Slumbering Wolf's Shack | bit 0 | `[[EventFlagMan]+28]+CCC` |
| 1337208260 | Village of the Albinaurics | bit 3 | `[[EventFlagMan]+28]+CCD` |
| 1337208045 | Crystalline Woods | bit 4 | `[[EventFlagMan]+28]+CD0` |
| 1337208074 | East Gate Bridge Trestle | bit 5 | `[[EventFlagMan]+28]+CD0` |
| 1337208089 | Foot of the Four Belfries | bit 5 | `[[EventFlagMan]+28]+CCC` |
| 1337208105 | Gate Town North | bit 6 | `[[EventFlagMan]+28]+CCF` |
| 1337208153 | Main Caria Manor Gate | bit 1 | `[[EventFlagMan]+28]+CCC` |
| 1337208156 | Manor Lower Level | bit 0 | `[[EventFlagMan]+28]+CCE` |
| 1337208157 | Manor Upper Level | bit 1 | `[[EventFlagMan]+28]+CCE` |
| 1337208175 | Northern Liurnia Lake Shore | bit 3 | `[[EventFlagMan]+28]+CCC` |
| 1337208199 | Road to the Manor | bit 2 | `[[EventFlagMan]+28]+CCC` |
| 1337208203 | Royal Moongazing Grounds | bit 7 | `[[EventFlagMan]+28]+CCF` |
| 1337208231 | Sorcerer's Isle | bit 4 | `[[EventFlagMan]+28]+CCC` |
| 1337208249 | Temple Quarter | bit 6 | `[[EventFlagMan]+28]+CD0` |
| 1337208251 | The Four Belfries | bit 4 | `[[EventFlagMan]+28]+CCE` |
| 1337207971 | Academy Crystal Cave | bit 5 | `[[EventFlagMan]+28]+B48` |
| 1337207997 | Behind Caria Manor | bit 1 | `[[EventFlagMan]+28]+CCF` |
| 1337208005 | Black Knife Catacombs | bit 2 | `[[EventFlagMan]+28]+B3B` |
| 1337208036 | Cliffbottom Catacombs | bit 1 | `[[EventFlagMan]+28]+B3B` |
| 1337208139 | Lakeside Crystal Cave | bit 6 | `[[EventFlagMan]+28]+B48` |
| 1337208150 | Liurnia Tower Bridge | bit 2 | `[[EventFlagMan]+28]+B6F` |
| 1337208190 | Ranni's Rise | bit 3 | `[[EventFlagMan]+28]+CCE` |
| 1337208191 | Ravine-Veiled Village | bit 2 | `[[EventFlagMan]+28]+CCE` |
| 1337208192 | Raya Lucaria Crystal Tunnel | bit 5 | `[[EventFlagMan]+28]+B54` |
| 1337208200 | Road's End Catacombs | bit 4 | `[[EventFlagMan]+28]+B3B` |
| 1337208237 | Stillwater Cave | bit 7 | `[[EventFlagMan]+28]+B48` |
| 1337208243 | Study Hall Entrance | bit 3 | `[[EventFlagMan]+28]+B6F` |
| 1337208253 | The Ravine | bit 4 | `[[EventFlagMan]+28]+CCF` |
| 1337208054 | Divine Tower of Liurnia | bit 1 | `[[EventFlagMan]+28]+B6F` |

## Sites of Grace > Main Game > Liurnia of the Lakes > Bellum Highway

| ID | Flag | Type | Offset chain |
|---|---|---|---|
| 1337207999 | Bellum Church | bit 7 | `[[EventFlagMan]+28]+CCC` |
| 1337208029 | Church of Inhibition | bit 7 | `[[EventFlagMan]+28]+CD0` |
| 1337208075 | East Raya Lucaria Gate | bit 0 | `[[EventFlagMan]+28]+CCB` |
| 1337208101 | Frenzied Flame Village Outskirts | bit 0 | `[[EventFlagMan]+28]+CCF` |
| 1337208114 | Grand Lift of Dectus | bit 6 | `[[EventFlagMan]+28]+CCC` |

## Sites of Grace > Main Game > Liurnia of the Lakes > Ruin-Strewn Precipice

| ID | Flag | Type | Offset chain |
|---|---|---|---|
| 1337208151 | Magma Wyrm | bit 3 | `[[EventFlagMan]+28]+BAB` |
| 1337208204 | Ruin-Strewn Precipice | bit 2 | `[[EventFlagMan]+28]+BAB` |
| 1337208205 | Ruin-Strewn Precipice Overlook | bit 1 | `[[EventFlagMan]+28]+BAB` |

## Sites of Grace > Main Game > Liurnia of the Lakes > Moonlight Altar

| ID | Flag | Type | Offset chain |
|---|---|---|---|
| 1337207982 | Altar South | bit 3 | `[[EventFlagMan]+28]+CD1` |
| 1337208021 | Cathedral of Manus Celes | bit 4 | `[[EventFlagMan]+28]+CD1` |
| 1337208164 | Moonlight Altar | bit 5 | `[[EventFlagMan]+28]+CD1` |

## Sites of Grace > Main Game > Academy of Raya Lucaria

| ID | Flag | Type | Offset chain |
|---|---|---|---|
| 1337208032 | Church of the Cuckoo | bit 5 | `[[EventFlagMan]+28]+A73` |
| 1337208047 | Debate Parlour | bit 6 | `[[EventFlagMan]+28]+A73` |
| 1337208193 | Raya Lucaria Grand Library | bit 7 | `[[EventFlagMan]+28]+A73` |
| 1337208212 | Schoolhouse Classroom | bit 4 | `[[EventFlagMan]+28]+A73` |

## Sites of Grace > Main Game > Altus Plateau > Altus Plateau

| ID | Flag | Type | Offset chain |
|---|---|---|---|
| 1337207969 | Abandoned Coffin | bit 3 | `[[EventFlagMan]+28]+CD7` |
| 1337207983 | Altus Highway Junction | bit 0 | `[[EventFlagMan]+28]+CD7` |
| 1337207984 | Altus Plateau | bit 2 | `[[EventFlagMan]+28]+CD7` |
| 1337208007 | Bower of Bounty | bit 5 | `[[EventFlagMan]+28]+CD8` |
| 1337208081 | Erdtree-Gazing Hill | bit 1 | `[[EventFlagMan]+28]+CD7` |
| 1337208091 | Forest-Spanning Greatbridge | bit 7 | `[[EventFlagMan]+28]+CD8` |
| 1337208188 | Rampartside Path | bit 6 | `[[EventFlagMan]+28]+CD8` |
| 1337208198 | Road of Iniquity Side Path | bit 4 | `[[EventFlagMan]+28]+CD8` |
| 1337208223 | Shaded Castle Inner Gate | bit 6 | `[[EventFlagMan]+28]+CDA` |
| 1337208224 | Shaded Castle Ramparts | bit 7 | `[[EventFlagMan]+28]+CDA` |
| 1337208267 | Windmill Heights | bit 6 | `[[EventFlagMan]+28]+CD9` |
| 1337208268 | Windmill Village | bit 3 | `[[EventFlagMan]+28]+CD8` |
| 1337207985 | Altus Tunnel | bit 2 | `[[EventFlagMan]+28]+B54` |
| 1337208014 | Castellan's Hall | bit 5 | `[[EventFlagMan]+28]+CDA` |
| 1337208176 | Old Altus Tunnel | bit 3 | `[[EventFlagMan]+28]+B54` |
| 1337208181 | Perfumer's Grotto | bit 1 | `[[EventFlagMan]+28]+B49` |
| 1337208208 | Sage's Cave | bit 0 | `[[EventFlagMan]+28]+B49` |
| 1337208209 | Sainted Hero's Grave | bit 7 | `[[EventFlagMan]+28]+B3C` |
| 1337208259 | Unsightly Catacombs | bit 3 | `[[EventFlagMan]+28]+B3C` |

## Sites of Grace > Main Game > Altus Plateau > Mt. Gelmir

| ID | Flag | Type | Offset chain |
|---|---|---|---|
| 1337208008 | Bridge of Iniquity | bit 1 | `[[EventFlagMan]+28]+CDD` |
| 1337208042 | Craftsman's Shack | bit 3 | `[[EventFlagMan]+28]+CDE` |
| 1337208086 | First Mt. Gelmir Campsite | bit 0 | `[[EventFlagMan]+28]+CDD` |
| 1337208108 | Gelmir Hero's Grave | bit 6 | `[[EventFlagMan]+28]+B3C` |
| 1337208171 | Ninth Mt. Gelmir Campsite | bit 7 | `[[EventFlagMan]+28]+CDE` |
| 1337208183 | Primeval Sorcerer Azur | bit 2 | `[[EventFlagMan]+28]+CDE` |
| 1337208197 | Road of Iniquity | bit 6 | `[[EventFlagMan]+28]+CDE` |
| 1337208216 | Seethewater Cave | bit 4 | `[[EventFlagMan]+28]+B48` |
| 1337208217 | Seethewater River | bit 5 | `[[EventFlagMan]+28]+CDE` |
| 1337208218 | Seethewater Terminus | bit 4 | `[[EventFlagMan]+28]+CDE` |
| 1337208261 | Volcano Cave | bit 2 | `[[EventFlagMan]+28]+B48` |
| 1337208270 | Wyndham Catacombs | bit 0 | `[[EventFlagMan]+28]+B3B` |

## Sites of Grace > Main Game > Altus Plateau > Leyndell, Royal Capital

| ID | Flag | Type | Offset chain |
|---|---|---|---|
| 1337207995 | Auriza Side Tomb | bit 2 | `[[EventFlagMan]+28]+B3C` |
| 1337207996 | Auzira Hero's Grave | bit 5 | `[[EventFlagMan]+28]+B3C` |
| 1337208013 | Capital Rampart | bit 5 | `[[EventFlagMan]+28]+CD9` |
| 1337208057 | Divine Tower of West Altus | bit 1 | `[[EventFlagMan]+28]+B70` |
| 1337208058 | Divine Tower of West Altus: Gate | bit 7 | `[[EventFlagMan]+28]+B71` |
| 1337208126 | Hermit Merchant's Shack | bit 0 | `[[EventFlagMan]+28]+CD8` |
| 1337208162 | Minor Eerdtree Church | bit 1 | `[[EventFlagMan]+28]+CD8` |
| 1337208178 | Outer Wall Battleground | bit 7 | `[[EventFlagMan]+28]+CD9` |
| 1337208179 | Outer Wall Phantom Tree | bit 2 | `[[EventFlagMan]+28]+CD8` |
| 1337208213 | Sealed Tunnel | bit 0 | `[[EventFlagMan]+28]+B70` |

## Sites of Grace > Main Game > Volcano Manor

| ID | Flag | Type | Offset chain |
|---|---|---|---|
| 1337207970 | Abductor Virgin | bit 1 | `[[EventFlagMan]+28]+A8C` |
| 1337207994 | Audience Pathway | bit 2 | `[[EventFlagMan]+28]+A8C` |
| 1337208119 | Guest Hall | bit 3 | `[[EventFlagMan]+28]+A8C` |
| 1337208185 | Prison Town Church | bit 4 | `[[EventFlagMan]+28]+A8C` |
| 1337208207 | Rykard, Lord of Blasphemy | bit 7 | `[[EventFlagMan]+28]+A8C` |
| 1337208244 | Subterranean Inquisition Chamber | bit 0 | `[[EventFlagMan]+28]+A8C` |
| 1337208248 | Temple of Eiglay | bit 6 | `[[EventFlagMan]+28]+A8C` |
| 1337208262 | Volcano Manor | bit 5 | `[[EventFlagMan]+28]+A8C` |

## Sites of Grace > Main Game > Leyndell, Royal Capiral

| ID | Flag | Type | Offset chain |
|---|---|---|---|
| 1337212562 | East Capital Rampart | bit 1 | `[[EventFlagMan]+28]+A4D` |
| 1337212483 | Avenue Balcony | bit 7 | `[[EventFlagMan]+28]+A4E` |
| 1337212643 | Lower Capital Church | bit 0 | `[[EventFlagMan]+28]+A4D` |
| 1337212760 | West Capital Rampart | bit 6 | `[[EventFlagMan]+28]+A4E` |
| 1337212588 | Fortified Manor, First Floor | bit 3 | `[[EventFlagMan]+28]+A4E` |
| 1337212538 | Divine Bridge | bit 2 | `[[EventFlagMan]+28]+A4E` |
| 1337212571 | Erdtree Sanctuary | bit 6 | `[[EventFlagMan]+28]+A4E` |
| 1337212568 | Elden Throne | bit 3 | `[[EventFlagMan]+28]+A4D` |
| 1337212680 | Queen's Bedchamber (Royal Capital) | bit 4 | `[[EventFlagMan]+28]+A4E` |

## Sites of Grace > Main Game > Caelid > Caelid

| ID | Flag | Type | Offset chain |
|---|---|---|---|
| 1337208010 | Caelem Ruins | bit 4 | `[[EventFlagMan]+28]+CE4` |
| 1337208012 | Caelid Highway South | bit 2 | `[[EventFlagMan]+28]+CE4` |
| 1337208020 | Cathedral of Dragon Communion | bit 3 | `[[EventFlagMan]+28]+CE4` |
| 1337208025 | Chair-Crypt of Sellia | bit 0 | `[[EventFlagMan]+28]+CE5` |
| 1337208034 | Church of the Plague | bit 5 | `[[EventFlagMan]+28]+CE6` |
| 1337208095 | Fort Gael North | bit 5 | `[[EventFlagMan]+28]+CE4` |
| 1337208202 | Rotview Balcony | bit 6 | `[[EventFlagMan]+28]+CE4` |
| 1337208219 | Sellia Backstreets | bit 1 | `[[EventFlagMan]+28]+CE5` |
| 1337208222 | Sellia Under-Stair | bit 7 | `[[EventFlagMan]+28]+CE6` |
| 1337208228 | Smoldering Church | bit 7 | `[[EventFlagMan]+28]+CE4` |
| 1337208229 | Smoldering Wall | bit 6 | `[[EventFlagMan]+28]+CE5` |
| 1337208234 | Southern Aeonia Swamp Bank | bit 4 | `[[EventFlagMan]+28]+CE5` |
| 1337207968 | Abandoned Cave | bit 7 | `[[EventFlagMan]+28]+B4A` |
| 1337208011 | Caelid Catacombs | bit 0 | `[[EventFlagMan]+28]+B3C` |
| 1337208026 | Chamber Outside the Plaza | bit 3 | `[[EventFlagMan]+28]+CE6` |
| 1337208048 | Deep Siofra Well | bit 5 | `[[EventFlagMan]+28]+CE5` |
| 1337208102 | Gael Tunnel | bit 0 | `[[EventFlagMan]+28]+B54` |
| 1337208103 | Gaol Cave | bit 6 | `[[EventFlagMan]+28]+B4A` |
| 1337208130 | Impassable Greatbridge | bit 6 | `[[EventFlagMan]+28]+CE6` |
| 1337208161 | Minor Eerdtree Catacombs | bit 1 | `[[EventFlagMan]+28]+B3C` |
| 1337208194 | Rear Gael Tunnel Entrance | bit 6 | `[[EventFlagMan]+28]+B5B` |
| 1337208195 | Redmane Castle Plaza | bit 4 | `[[EventFlagMan]+28]+CE6` |
| 1337208220 | Sellia Crystal Tunnel | bit 7 | `[[EventFlagMan]+28]+B55` |
| 1337208236 | Starscourge Radahn | bit 1 | `[[EventFlagMan]+28]+CE6` |
| 1337208263 | War-Dead Catacombs | bit 7 | `[[EventFlagMan]+28]+B3D` |

## Sites of Grace > Main Game > Caelid > Swamp of Aeonia

| ID | Flag | Type | Offset chain |
|---|---|---|---|
| 1337207974 | Aeonia Swamp Shore | bit 1 | `[[EventFlagMan]+28]+CE4` |
| 1337207993 | Astray from Caelid Highway North | bit 0 | `[[EventFlagMan]+28]+CE4` |
| 1337208125 | Heart of Aenoia | bit 3 | `[[EventFlagMan]+28]+CE5` |
| 1337208131 | Inner Aeonia | bit 2 | `[[EventFlagMan]+28]+CE5` |

## Sites of Grace > Main Game > Caelid > Greyoll's Dragonbarrow

| ID | Flag | Type | Offset chain |
|---|---|---|---|
| 1337208004 | Bestial Sanctum | bit 1 | `[[EventFlagMan]+28]+CEA` |
| 1337208051 | Divine Tower of Caelid: Basement | bit 7 | `[[EventFlagMan]+28]+B72` |
| 1337208052 | Divine Tower of Caelid: Center | bit 6 | `[[EventFlagMan]+28]+B72` |
| 1337208064 | Dragonbarrow Cave | bit 1 | `[[EventFlagMan]+28]+B48` |
| 1337208065 | Dragonbarrow Fork | bit 3 | `[[EventFlagMan]+28]+CEA` |
| 1337208066 | Dragonbarrow West | bit 5 | `[[EventFlagMan]+28]+CEA` |
| 1337208083 | Farum Greatbridge | bit 7 | `[[EventFlagMan]+28]+CEB` |
| 1337208094 | Fort Faroth | bit 2 | `[[EventFlagMan]+28]+CEA` |
| 1337208133 | Isolated Divine Tower | bit 3 | `[[EventFlagMan]+28]+B74` |
| 1337208135 | Isolated Merchant's Shack (Greyoll's Dragonbarrow) | bit 4 | `[[EventFlagMan]+28]+CEA` |
| 1337208141 | Lenne's Rise | bit 0 | `[[EventFlagMan]+28]+CEA` |
| 1337208221 | Sellia Hideaway | bit 0 | `[[EventFlagMan]+28]+B48` |

## Sites of Grace > Main Game > Mountaintops of the Giants > Forbiden Lands

| ID | Flag | Type | Offset chain |
|---|---|---|---|
| 1337208055 | Divine Tower of the East Altus | bit 4 | `[[EventFlagMan]+28]+B73` |
| 1337208056 | Divine Tower of the East Altus: Gate | bit 5 | `[[EventFlagMan]+28]+B73` |
| 1337208090 | Forbidden Lands | bit 3 | `[[EventFlagMan]+28]+CF0` |
| 1337208115 | Grand Lift of Rold | bit 1 | `[[EventFlagMan]+28]+CF0` |
| 1337208127 | Hidden Path to the Haligtree | bit 3 | `[[EventFlagMan]+28]+B3D` |

## Sites of Grace > Main Game > Mountaintops of the Giants > Mountaintops of the Giants

| ID | Flag | Type | Offset chain |
|---|---|---|---|
| 1337207987 | Ancient Snow Valley Ruins | bit 0 | `[[EventFlagMan]+28]+CF0` |
| 1337208017 | Castle Sol Main Gate | bit 5 | `[[EventFlagMan]+28]+CF3` |
| 1337208018 | Castle Sol Rooftop | bit 3 | `[[EventFlagMan]+28]+CF3` |
| 1337208033 | Church of the Eclipse | bit 4 | `[[EventFlagMan]+28]+CF3` |
| 1337208085 | First Church of Marika | bit 6 | `[[EventFlagMan]+28]+CF1` |
| 1337208099 | Freezing Lake | bit 7 | `[[EventFlagMan]+28]+CF1` |
| 1337208230 | Snow Valley Ruins Overlook | bit 6 | `[[EventFlagMan]+28]+CF3` |
| 1337208235 | Spiritcaller's Cave | bit 5 | `[[EventFlagMan]+28]+B4A` |
| 1337208266 | Whiteridge Road | bit 7 | `[[EventFlagMan]+28]+CF3` |
| 1337208272 | Zamor Ruins | bit 2 | `[[EventFlagMan]+28]+CF0` |

## Sites of Grace > Main Game > Mountaintops of the Giants > Flame Peak

| ID | Flag | Type | Offset chain |
|---|---|---|---|
| 1337208031 | Church of Repose | bit 4 | `[[EventFlagMan]+28]+CF1` |
| 1337208084 | Fire Giant | bit 2 | `[[EventFlagMan]+28]+CF1` |
| 1337208088 | Foot of the Forge | bit 3 | `[[EventFlagMan]+28]+CF1` |
| 1337208092 | Forge of the Giants | bit 1 | `[[EventFlagMan]+28]+CF1` |
| 1337208109 | Giant's Gravepost | bit 5 | `[[EventFlagMan]+28]+CF1` |
| 1337208110 | Giant's Mountaintop Catacombs | bit 5 | `[[EventFlagMan]+28]+B3D` |
| 1337208111 | Giant-Conquering Hero's Grave | bit 6 | `[[EventFlagMan]+28]+B3D` |

## Sites of Grace > Main Game > Mountaintops of the Giants > Consecrated Snowfield

| ID | Flag | Type | Offset chain |
|---|---|---|---|
| 1337207988 | Apostate Derelict | bit 2 | `[[EventFlagMan]+28]+D03` |
| 1337208024 | Cave of the Forlorn | bit 7 | `[[EventFlagMan]+28]+B49` |
| 1337208039 | Consecrated Snowfield | bit 1 | `[[EventFlagMan]+28]+CF6` |
| 1337208040 | Consecrated Snowfield Catacombs | bit 4 | `[[EventFlagMan]+28]+B3D` |
| 1337208132 | Inner Consecrated Snowfield | bit 0 | `[[EventFlagMan]+28]+CF6` |
| 1337208177 | Ordina, Liturgical Town | bit 3 | `[[EventFlagMan]+28]+D03` |
| 1337208271 | Yelough Anix Tunnel | bit 4 | `[[EventFlagMan]+28]+B55` |

## Sites of Grace > Main Game > Miquella's Haligtree > Miquella's Haligtree

| ID | Flag | Type | Offset chain |
|---|---|---|---|
| 1337208120 | Haligtree Canopy | bit 5 | `[[EventFlagMan]+28]+A80` |
| 1337208121 | Haligtree Promenade | bit 6 | `[[EventFlagMan]+28]+A80` |
| 1337208123 | Haligtree Town | bit 4 | `[[EventFlagMan]+28]+A80` |
| 1337208124 | Haligtree Town Plaza | bit 3 | `[[EventFlagMan]+28]+A80` |

## Sites of Grace > Main Game > Miquella's Haligtree > Elphael, Brace of the Haligtree

| ID | Flag | Type | Offset chain |
|---|---|---|---|
| 1337208069 | Drainage Channel | bit 0 | `[[EventFlagMan]+28]+A7F` |
| 1337208079 | Elphael Inner Wall | bit 1 | `[[EventFlagMan]+28]+A7F` |
| 1337208122 | Haligtree Roots | bit 7 | `[[EventFlagMan]+28]+A80` |
| 1337208154 | Malenia, Godess of Rot | bit 3 | `[[EventFlagMan]+28]+A7F` |
| 1337208182 | Prayer Room | bit 2 | `[[EventFlagMan]+28]+A7F` |

## Sites of Grace > Main Game > Crumbling Farum Azula

| ID | Flag | Type | Offset chain |
|---|---|---|---|
| 1337208002 | Beside the great Bridge | bit 1 | `[[EventFlagMan]+28]+A67` |
| 1337208043 | Crumbling Beast Grave | bit 0 | `[[EventFlagMan]+28]+A66` |
| 1337208044 | Crumbling Beast Grave Depths | bit 7 | `[[EventFlagMan]+28]+A67` |
| 1337208059 | Dragon Temple | bit 5 | `[[EventFlagMan]+28]+A67` |
| 1337208060 | Dragon Temple Altar | bit 1 | `[[EventFlagMan]+28]+A66` |
| 1337208061 | Dragon Temple Lift | bit 3 | `[[EventFlagMan]+28]+A67` |
| 1337208062 | Dragon Temple Rooftop | bit 2 | `[[EventFlagMan]+28]+A67` |
| 1337208063 | Dragon Temple Transept | bit 4 | `[[EventFlagMan]+28]+A67` |
| 1337208068 | Dragonlord Placidusax | bit 2 | `[[EventFlagMan]+28]+A66` |
| 1337208155 | Maliketh, the Black Blade | bit 3 | `[[EventFlagMan]+28]+A66` |
| 1337208247 | Tempest-Facing Balcony | bit 6 | `[[EventFlagMan]+28]+A67` |

## Sites of Grace > Main Game > Underground > Ainsel River > Ainsel River

| ID | Flag | Type | Offset chain |
|---|---|---|---|
| 1337207978 | Ainsel River Downstream | bit 2 | `[[EventFlagMan]+28]+A5B` |
| 1337207980 | Ainsel River Sluice Gate | bit 3 | `[[EventFlagMan]+28]+A5B` |
| 1337207981 | Ainsel River Well Depths | bit 4 | `[[EventFlagMan]+28]+A5B` |
| 1337207992 | Astel, Naturalborn of the Void | bit 7 | `[[EventFlagMan]+28]+A5F` |
| 1337208067 | Dragonkin Soldier of Nokstella | bit 5 | `[[EventFlagMan]+28]+A5B` |

## Sites of Grace > Main Game > Underground > Ainsel River > Ainsel River Main

| ID | Flag | Type | Offset chain |
|---|---|---|---|
| 1337207979 | Ainsel River Main | bit 1 | `[[EventFlagMan]+28]+A5B` |
| 1337208174 | Nokstella, Eternal City | bit 0 | `[[EventFlagMan]+28]+A5B` |
| 1337208173 | Nokstella Waterfall Basin | bit 4 | `[[EventFlagMan]+28]+A5C` |

## Sites of Grace > Main Game > Underground > Ainsel River > Lake of Rot

| ID | Flag | Type | Offset chain |
|---|---|---|---|
| 1337208113 | Grand Cloister | bit 5 | `[[EventFlagMan]+28]+A5C` |
| 1337208137 | Lake of Rot Shoreside | bit 7 | `[[EventFlagMan]+28]+A5C` |

## Sites of Grace > Main Game > Underground > Nokron, Eternal City > Nokron, Eternal City

| ID | Flag | Type | Offset chain |
|---|---|---|---|
| 1337208172 | Nokron, Eternal City | bit 0 | `[[EventFlagMan]+28]+A62` |
| 1337207986 | Ancestral Woods | bit 7 | `[[EventFlagMan]+28]+A5D` |
| 1337207989 | Aqueduct-Facing Cliffs | bit 6 | `[[EventFlagMan]+28]+A5D` |
| 1337208116 | Great Waterfall Basin | bit 3 | `[[EventFlagMan]+28]+A5C` |
| 1337208160 | Mimic Tear | bit 2 | `[[EventFlagMan]+28]+A5C` |
| 1337208170 | Night's Sacred Ground | bit 5 | `[[EventFlagMan]+28]+A5D` |

## Sites of Grace > Main Game > Underground > Nokron, Eternal City > Siofra River

| ID | Flag | Type | Offset chain |
|---|---|---|---|
| 1337208000 | Below the Well | bit 4 | `[[EventFlagMan]+28]+A5D` |
| 1337208225 | Siofra River Bank | bit 1 | `[[EventFlagMan]+28]+A5C` |
| 1337208226 | Siofra River Well Depths | bit 1 | `[[EventFlagMan]+28]+A62` |
| 1337208269 | Worshippers' Woods | bit 0 | `[[EventFlagMan]+28]+A5C` |

## Sites of Grace > Main Game > Underground > Nokron, Eternal City > Mohgwyn Palace

| ID | Flag | Type | Offset chain |
|---|---|---|---|
| 1337208038 | Cocoon of the Empyrean | bit 5 | `[[EventFlagMan]+28]+A60` |
| 1337208070 | Dynasty Mausoleum Entrance | bit 3 | `[[EventFlagMan]+28]+A60` |
| 1337208071 | Dynasty Mausoleum Midpoint | bit 2 | `[[EventFlagMan]+28]+A60` |
| 1337208180 | Palace Approach Ledge-Road | bit 4 | `[[EventFlagMan]+28]+A60` |

## Sites of Grace > Main Game > Underground > Deeproot Depths

| ID | Flag | Type | Offset chain |
|---|---|---|---|
| 1337207973 | Across the Roots | bit 4 | `[[EventFlagMan]+28]+A5E` |
| 1337208049 | Deeproot Depths | bit 6 | `[[EventFlagMan]+28]+A5E` |
| 1337208117 | Great Waterfall Crest | bit 7 | `[[EventFlagMan]+28]+A5E` |
| 1337208184 | Prince of Death's Throne | bit 1 | `[[EventFlagMan]+28]+A5D` |
| 1337208201 | Root-Facing Cliffs | bit 0 | `[[EventFlagMan]+28]+A5D` |
| 1337208252 | The Nameless Eternal City | bit 5 | `[[EventFlagMan]+28]+A5E` |

## Sites of Grace > Main Game (Ash) > Leyndell, Royal Capital (Ash) > Subterranean Shunning-Grounds

| ID | Flag | Type | Offset chain |
|---|---|---|---|
| 1337208022 | Cathedral of the Forsaken | bit 3 | `[[EventFlagMan]+28]+B79` |
| 1337208093 | Forsaken Depths | bit 1 | `[[EventFlagMan]+28]+B79` |
| 1337208100 | Frenzied Flame Proscription | bit 7 | `[[EventFlagMan]+28]+B7A` |
| 1337208143 | Leyndell Catacombs | bit 0 | `[[EventFlagMan]+28]+B79` |
| 1337208258 | Underground Roadside | bit 2 | `[[EventFlagMan]+28]+B79` |

## Sites of Grace > Main Game (Ash) > Leyndell, Royal Capital (Ash) > Leyndell, Ashen Capital

| ID | Flag | Type | Offset chain |
|---|---|---|---|
| 1337208050 | Divine Bridge | bit 2 | `[[EventFlagMan]+28]+A50` |
| 1337208073 | East Capital Rampart | bit 5 | `[[EventFlagMan]+28]+A50` |
| 1337208078 | Elden Throne | bit 7 | `[[EventFlagMan]+28]+A50` |
| 1337208080 | Erdtree Sanctuary | bit 6 | `[[EventFlagMan]+28]+A50` |
| 1337208142 | Leyendell, Capital of Ash | bit 4 | `[[EventFlagMan]+28]+A50` |
| 1337208186 | Queen's Bedchamber | bit 3 | `[[EventFlagMan]+28]+A50` |

## Sites of Grace > Main Game (Ash) > Leyndell, Royal Capital (Ash) > Stone Platform

| ID | Flag | Type | Offset chain |
|---|---|---|---|
| 1337208098 | Fractured Marika | bit 3 | `[[EventFlagMan]+28]+AB1` |

## Sites of Grace > DLC > Gravesite Plain > Gravesite Plain

| ID | Flag | Type | Offset chain |
|---|---|---|---|
| 1337314505 | Gravesite Plain | bit 7 | `[[EventFlagMan]+28]+D16` |
| 1337314512 | Scorched Ruins | bit 6 | `[[EventFlagMan]+28]+D16` |
| 1337314550 | Three Path Cross | bit 5 | `[[EventFlagMan]+28]+D16` |
| 1337314552 | Greatbridge North | bit 2 | `[[EventFlagMan]+28]+D16` |
| 1337314551 | Main Gate Cross | bit 4 | `[[EventFlagMan]+28]+D16` |
| 1337314513 | Cliffroad Terminus | bit 3 | `[[EventFlagMan]+28]+D16` |
| 1337314554 | Castle Front | bit 2 | `[[EventFlagMan]+28]+D17` |
| 1337314546 | Pillar Path Cross | bit 5 | `[[EventFlagMan]+28]+D17` |
| 1337314547 | Pillar Path Waypoint | bit 4 | `[[EventFlagMan]+28]+D17` |
| 1337314549 | Ellac River Cave | bit 3 | `[[EventFlagMan]+28]+D17` |
| 1337314507 | Ellac River Downstream | bit 1 | `[[EventFlagMan]+28]+D19` |
| 1337314588 | Fog Rift Catacombs | bit 7 | `[[EventFlagMan]+28]+BB8` |
| 1337314593 | Belurat Gaol | bit 3 | `[[EventFlagMan]+28]+BC4` |
| 1337314548 | Ruined Forge Lava Intake | bit 7 | `[[EventFlagMan]+28]+BD1` |
| 1337314514 | Dragon's Pit | bit 2 | `[[EventFlagMan]+28]+BDD` |
| 1337314515 | Dragon's Pit Terminus | bit 0 | `[[EventFlagMan]+28]+BE3` |

## Sites of Grace > DLC > Gravesite Plain > Castle Ensis

| ID | Flag | Type | Offset chain |
|---|---|---|---|
| 1337314570 | Castle Ensis Checkpoint | bit 2 | `[[EventFlagMan]+28]+D18` |
| 1337314556 | Castle Lord's Chamber | bit 1 | `[[EventFlagMan]+28]+D18` |
| 1337314569 | Ensis Moongazing Grounds (Twin Moon Knight) | bit 0 | `[[EventFlagMan]+28]+D18` |

## Sites of Grace > DLC > Gravesite Plain > Cerulean Coast

| ID | Flag | Type | Offset chain |
|---|---|---|---|
| 1337314525 | Cerulean Coast | bit 0 | `[[EventFlagMan]+28]+D19` |
| 1337314526 | Cerulean Coast West | bit 7 | `[[EventFlagMan]+28]+D1A` |
| 1337314819 | Cerulean Coast Cross | bit 4 | `[[EventFlagMan]+28]+D1A` |
| 1337314821 | The Fissure | bit 6 | `[[EventFlagMan]+28]+D1A` |
| 1337314521 | Finger Ruins of Rhia | bit 5 | `[[EventFlagMan]+28]+D1A` |

## Sites of Grace > DLC > Gravesite Plain > Charo's Hidden Grave

| ID | Flag | Type | Offset chain |
|---|---|---|---|
| 1337314524 | Charo's Hidden Grave | bit 6 | `[[EventFlagMan]+28]+D1B` |
| 1337314506 | Lamenter's Goall | bit 1 | `[[EventFlagMan]+28]+BC4` |

## Sites of Grace > DLC > Gravesite Plain > Stone Coffin Fissure

| ID | Flag | Type | Offset chain |
|---|---|---|---|
| 1337314822 | Stone Coffin Fissure | bit 6 | `[[EventFlagMan]+28]+AD7` |
| 1337314823 | Fissure Cross | bit 5 | `[[EventFlagMan]+28]+AD7` |
| 1337314820 | Fissure Waypoint | bit 4 | `[[EventFlagMan]+28]+AD7` |
| 1337314824 | Fissure Depths | bit 3 | `[[EventFlagMan]+28]+AD7` |
| 1337314834 | Garden of Deep Purple | bit 7 | `[[EventFlagMan]+28]+AD7` |

## Sites of Grace > DLC > Gravesite Plain > Foot of the Jagged Peak

| ID | Flag | Type | Offset chain |
|---|---|---|---|
| 1337314520 | Grand Altar of Dragon Communion | bit 7 | `[[EventFlagMan]+28]+D1B` |
| 1337314533 | Foot of the Jagged Peak | bit 5 | `[[EventFlagMan]+28]+D1C` |

## Sites of Grace > DLC > Gravesite Plain > Jagged Peak

| ID | Flag | Type | Offset chain |
|---|---|---|---|
| 1337314535 | Jagged Peak Mountainside | bit 4 | `[[EventFlagMan]+28]+D1C` |
| 1337314536 | Jagged Peak Summit | bit 3 | `[[EventFlagMan]+28]+D1C` |
| 1337314817 | Rest of the Dead Dragon | bit 2 | `[[EventFlagMan]+28]+D1C` |

## Sites of Grace > DLC > Land of the Tower > Belurat, Tower Settlement

| ID | Flag | Type | Offset chain |
|---|---|---|---|
| 1337314591 | Belrat Tower Settlement | bit 6 | `[[EventFlagMan]+28]+ABE` |
| 1337314590 | Small Private Altar | bit 5 | `[[EventFlagMan]+28]+ABE` |
| 1337314594 | Stagefront | bit 4 | `[[EventFlagMan]+28]+ABE` |
| 1337314767 | Theatre of the Divine Beast | bit 7 | `[[EventFlagMan]+28]+ABE` |

## Sites of Grace > DLC > Land of the Tower > Enir Ilim

| ID | Flag | Type | Offset chain |
|---|---|---|---|
| 1337314600 | Enir Ilim Outer Wall | bit 3 | `[[EventFlagMan]+28]+ABF` |
| 1337314598 | First Rise | bit 2 | `[[EventFlagMan]+28]+ABF` |
| 1337314599 | Spiral Rise | bit 1 | `[[EventFlagMan]+28]+ABF` |
| 1337314592 | Cleansing Chamber Anteroom | bit 0 | `[[EventFlagMan]+28]+ABF` |
| 1337314596 | Divine Gate Front Staircase | bit 7 | `[[EventFlagMan]+28]+AC0` |
| 1337314754 | Gate of Divinity | bit 5 | `[[EventFlagMan]+28]+ABF` |

## Sites of Grace > DLC > Land of the Tower > Ancient Ruins of Rauh

| ID | Flag | Type | Offset chain |
|---|---|---|---|
| 1337314613 | Viaduct Minor Tower | bit 3 | `[[EventFlagMan]+28]+D27` |
| 1337314611 | Rauh Ancient Ruins East | bit 2 | `[[EventFlagMan]+28]+D27` |
| 1337314605 | Rauh Ancient Ruins West | bit 1 | `[[EventFlagMan]+28]+D27` |
| 1337314601 | Ancient Ruins Grand Stairway | bit 7 | `[[EventFlagMan]+28]+D28` |
| 1337314603 | Church of the Bud Main Entrance | bit 0 | `[[EventFlagMan]+28]+D27` |
| 1337314739 | Church of the Bud | bit 6 | `[[EventFlagMan]+28]+D28` |
| 1337314589 | Rivermouth Cave | bit 3 | `[[EventFlagMan]+28]+BDD` |

## Sites of Grace > DLC > Land of the Tower > Rauh Base

| ID | Flag | Type | Offset chain |
|---|---|---|---|
| 1337314614 | Ancient Ruins Base | bit 7 | `[[EventFlagMan]+28]+D24` |
| 1337314606 | Temple Town Ruins | bit 6 | `[[EventFlagMan]+28]+D24` |
| 1337314612 | Ravine North | bit 5 | `[[EventFlagMan]+28]+D24` |
| 1337314604 | Scorpion River Catacombs | bit 6 | `[[EventFlagMan]+28]+BB8` |
| 1337314615 | Taylew's Ruined Forge | bit 4 | `[[EventFlagMan]+28]+BD1` |

## Sites of Grace > DLC > Scadu Altus  > Scadu Altus

| ID | Flag | Type | Offset chain |
|---|---|---|---|
| 1337314571 | Highroad Cross | bit 3 | `[[EventFlagMan]+28]+D22` |
| 1337314581 | Scadu Altus West | bit 4 | `[[EventFlagMan]+28]+D23` |
| 1337314572 | Moorth Ruins | bit 1 | `[[EventFlagMan]+28]+D22` |
| 1337314544 | Moorth Highway South | bit 3 | `[[EventFlagMan]+28]+D23` |
| 1337314541 | Fort of Reprimand | bit 2 | `[[EventFlagMan]+28]+D23` |
| 1337314540 | Behind the Fort of Reprimand | bit 1 | `[[EventFlagMan]+28]+D23` |
| 1337314543 | Saduview Cross | bit 0 | `[[EventFlagMan]+28]+D23` |
| 1337314573 | Bonny Village | bit 0 | `[[EventFlagMan]+28]+D22` |
| 1337314575 | Bridge Leading to the Village | bit 7 | `[[EventFlagMan]+28]+D23` |
| 1337314579 | Church District Highroad | bit 6 | `[[EventFlagMan]+28]+D23` |
| 1337314576 | Cathedral of Manus Metyr | bit 5 | `[[EventFlagMan]+28]+D23` |
| 1337314738 | Finger Birthing Grounds | bit 3 | `[[EventFlagMan]+28]+AFC` |
| 1337314580 | Castle Watering Hole | bit 3 | `[[EventFlagMan]+28]+D24` |
| 1337314577 | Recluses River Upstream | bit 2 | `[[EventFlagMan]+28]+D24` |
| 1337314574 | Recluses River Downstream | bit 1 | `[[EventFlagMan]+28]+D24` |
| 1337314539 | Darklight Catacombs | bit 5 | `[[EventFlagMan]+28]+BB8` |
| 1337314542 | Bonny Gaol | bit 2 | `[[EventFlagMan]+28]+BC4` |
| 1337314555 | Ruined Forge of Starfall Past | bit 5 | `[[EventFlagMan]+28]+BD1` |

## Sites of Grace > DLC > Scadu Altus  > Abyssal Woods

| ID | Flag | Type | Offset chain |
|---|---|---|---|
| 1337314527 | Abyssal Woods | bit 3 | `[[EventFlagMan]+28]+D1D` |
| 1337314780 | Forsaken Graveyard | bit 1 | `[[EventFlagMan]+28]+D1D` |
| 1337314528 | Woodland Trail | bit 0 | `[[EventFlagMan]+28]+D1D` |
| 1337314534 | Church Ruins | bit 7 | `[[EventFlagMan]+28]+D1E` |
| 1337314545 | Divided Falls | bit 2 | `[[EventFlagMan]+28]+D1D` |

## Sites of Grace > DLC > Scadu Altus  > Midra's Manse

| ID | Flag | Type | Offset chain |
|---|---|---|---|
| 1337314516 | Manse Hall | bit 6 | `[[EventFlagMan]+28]+B22` |
| 1337314517 | Midra's Library | bit 5 | `[[EventFlagMan]+28]+B22` |
| 1337314518 | Second Floor Chamber | bit 4 | `[[EventFlagMan]+28]+B22` |
| 1337314794 | Discussion Chamber | bit 7 | `[[EventFlagMan]+28]+B22` |

## Sites of Grace > DLC > Shadow Keep > Shadow Keep

| ID | Flag | Type | Offset chain |
|---|---|---|---|
| 1337314617 | Shadow Keep Main Gate | bit 1 | `[[EventFlagMan]+28]+ACA` |
| 1337314727 | Main Gate Plaza | bit 2 | `[[EventFlagMan]+28]+ACA` |

## Sites of Grace > DLC > Shadow Keep > Shadow Keep, Church District 

| ID | Flag | Type | Offset chain |
|---|---|---|---|
| 1337314620 | Church District Entrance | bit 5 | `[[EventFlagMan]+28]+ACB` |
| 1337314619 | Sunken Chapel | bit 4 | `[[EventFlagMan]+28]+ACB` |
| 1337314629 | Tree Worship Passage | bit 3 | `[[EventFlagMan]+28]+ACB` |
| 1337314631 | Tree Worship Sanctum | bit 2 | `[[EventFlagMan]+28]+ACB` |

## Sites of Grace > DLC > Shadow Keep > Specimen Storehouse 

| ID | Flag | Type | Offset chain |
|---|---|---|---|
| 1337314636 | Storehouse First Floor | bit 0 | `[[EventFlagMan]+28]+ACB` |
| 1337314624 | Storehouse Fourth Floor | bit 7 | `[[EventFlagMan]+28]+ACC` |
| 1337314625 | Storehouse Seventh Floor | bit 6 | `[[EventFlagMan]+28]+ACC` |
| 1337314626 | Dark Chamber Entrance | bit 5 | `[[EventFlagMan]+28]+ACC` |
| 1337314622 | Storehouse Back Section | bit 3 | `[[EventFlagMan]+28]+ACC` |
| 1337314621 | Storehouse Loft | bit 2 | `[[EventFlagMan]+28]+ACC` |
| 1337314616 | West Rampart | bit 7 | `[[EventFlagMan]+28]+ACD` |
| 1337314714 | Messmer's Dark Chamber | bit 1 | `[[EventFlagMan]+28]+ACB` |

## Sites of Grace > DLC > Shadow Keep > Scaduview

| ID | Flag | Type | Offset chain |
|---|---|---|---|
| 1337314668 | Scaduview | bit 5 | `[[EventFlagMan]+28]+D26` |
| 1337314628 | Shadow Keep Back Gate | bit 4 | `[[EventFlagMan]+28]+D26` |
| 1337314689 | Scadutree Base | bit 7 | `[[EventFlagMan]+28]+D2A` |
| 1337314630 | Hinterland | bit 0 | `[[EventFlagMan]+28]+D26` |
| 1337314634 | Hinterland Bridge | bit 6 | `[[EventFlagMan]+28]+D27` |
| 1337314635 | Fingerstone Hill | bit 7 | `[[EventFlagMan]+28]+D27` |

## Buildings > Double click the Value to change it  > DLC

| ID | Flag | Type | Offset chain |
|---|---|---|---|
| 1337317101 | Scorpion River Catacombs | bit 4 | `[[EventFlagMan]+28]+64E` |
| 1337317102 | Scadutree Chalice | bit 4 | `[[EventFlagMan]+28]+650` |
| 1337317103 | Albinaurics Shack | bit 3 | `[[EventFlagMan]+28]+650` |
| 1337317104 | Taylews Ruined Forge | bit 2 | `[[EventFlagMan]+28]+64E` |

## Buildings > Double click the Value to change it  > unused?

| ID | Flag | Type | Offset chain |
|---|---|---|---|
| 1337309359 | -- | bit 6 | `[[EventFlagMan]+28]+5F1` |
| 1337309358 | -- | bit 7 | `[[EventFlagMan]+28]+5F1` |
| 1337309364 | -- | bit 4 | `[[EventFlagMan]+28]+5F2` |
| 1337309412 | -- | bit 2 | `[[EventFlagMan]+28]+5EE` |
| 1337309413 | -- | bit 3 | `[[EventFlagMan]+28]+5EE` |
| 1337309414 | -- | bit 4 | `[[EventFlagMan]+28]+5EE` |
| 1337309415 | -- | bit 5 | `[[EventFlagMan]+28]+5EE` |
| 1337309416 | -- | bit 6 | `[[EventFlagMan]+28]+5EE` |
| 1337309417 | -- | bit 7 | `[[EventFlagMan]+28]+5EE` |
| 1337309418 | -- | bit 0 | `[[EventFlagMan]+28]+5EF` |
| 1337309419 | -- | bit 1 | `[[EventFlagMan]+28]+5EF` |
| 1337309420 | -- | bit 2 | `[[EventFlagMan]+28]+5EF` |
| 1337309421 | -- | bit 3 | `[[EventFlagMan]+28]+5EF` |
| 1337309422 | -- | bit 4 | `[[EventFlagMan]+28]+5EF` |
| 1337309430 | -- | bit 4 | `[[EventFlagMan]+28]+610` |
| 1337309431 | -- | bit 5 | `[[EventFlagMan]+28]+610` |
| 1337309434 | -- | bit 0 | `[[EventFlagMan]+28]+611` |
| 1337309442 | -- | bit 0 | `[[EventFlagMan]+28]+612` |
| 1337309443 | -- | bit 1 | `[[EventFlagMan]+28]+612` |
| 1337309448 | -- | bit 6 | `[[EventFlagMan]+28]+612` |
| 1337309456 | -- | bit 6 | `[[EventFlagMan]+28]+60F` |
| 1337309457 | -- | bit 7 | `[[EventFlagMan]+28]+60F` |
| 1337309460 | -- | bit 2 | `[[EventFlagMan]+28]+616` |
| 1337309461 | -- | bit 3 | `[[EventFlagMan]+28]+616` |
| 1337309462 | -- | bit 4 | `[[EventFlagMan]+28]+616` |
| 1337309463 | -- | bit 5 | `[[EventFlagMan]+28]+616` |
| 1337309464 | -- | bit 6 | `[[EventFlagMan]+28]+616` |
| 1337309465 | -- | bit 7 | `[[EventFlagMan]+28]+616` |
| 1337309466 | -- | bit 0 | `[[EventFlagMan]+28]+615` |
| 1337309467 | -- | bit 1 | `[[EventFlagMan]+28]+615` |
| 1337309470 | -- | bit 4 | `[[EventFlagMan]+28]+615` |
| 1337309471 | -- | bit 5 | `[[EventFlagMan]+28]+615` |
| 1337309472 | -- | bit 6 | `[[EventFlagMan]+28]+615` |
| 1337309473 | -- | bit 7 | `[[EventFlagMan]+28]+615` |
| 1337309474 | -- | bit 0 | `[[EventFlagMan]+28]+617` |
| 1337309475 | -- | bit 1 | `[[EventFlagMan]+28]+617` |
| 1337309476 | -- | bit 2 | `[[EventFlagMan]+28]+617` |
| 1337309477 | -- | bit 3 | `[[EventFlagMan]+28]+617` |
| 1337309482 | -- | bit 0 | `[[EventFlagMan]+28]+638` |
| 1337309483 | -- | bit 1 | `[[EventFlagMan]+28]+638` |
| 1337309484 | -- | bit 2 | `[[EventFlagMan]+28]+638` |
| 1337309486 | -- | bit 4 | `[[EventFlagMan]+28]+638` |
| 1337309487 | -- | bit 5 | `[[EventFlagMan]+28]+638` |
| 1337309488 | -- | bit 6 | `[[EventFlagMan]+28]+638` |
| 1337309489 | -- | bit 7 | `[[EventFlagMan]+28]+638` |
| 1337309495 | -- | bit 4 | `[[EventFlagMan]+28]+5F7` |
| 1337309496 | -- | bit 5 | `[[EventFlagMan]+28]+5F7` |
| 1337309497 | -- | bit 6 | `[[EventFlagMan]+28]+5F7` |
| 1337309498 | -- | bit 7 | `[[EventFlagMan]+28]+5F7` |
| 1337309524 | -- | bit 0 | `[[EventFlagMan]+28]+5FF` |
| 1337309525 | -- | bit 1 | `[[EventFlagMan]+28]+5FF` |
| 1337309581 | -- | bit 0 | `[[EventFlagMan]+28]+5F6` |
| 1337309582 | -- | bit 1 | `[[EventFlagMan]+28]+5F6` |
| 1337309583 | -- | bit 2 | `[[EventFlagMan]+28]+5F6` |
| 1337309584 | -- | bit 3 | `[[EventFlagMan]+28]+5F6` |
| 1337309585 | -- | bit 4 | `[[EventFlagMan]+28]+5F6` |
| 1337309586 | -- | bit 5 | `[[EventFlagMan]+28]+5F6` |
| 1337309589 | -- | bit 0 | `[[EventFlagMan]+28]+5FB` |
| 1337309590 | -- | bit 1 | `[[EventFlagMan]+28]+5FB` |
| 1337309591 | -- | bit 2 | `[[EventFlagMan]+28]+5FB` |
| 1337309605 | -- | bit 0 | `[[EventFlagMan]+28]+607` |
| 1337309606 | -- | bit 1 | `[[EventFlagMan]+28]+607` |
| 1337309607 | -- | bit 2 | `[[EventFlagMan]+28]+607` |
| 1337309620 | -- | bit 6 | `[[EventFlagMan]+28]+605` |
| 1337309621 | -- | bit 7 | `[[EventFlagMan]+28]+605` |
| 1337309622 | -- | bit 0 | `[[EventFlagMan]+28]+604` |
| 1337309623 | -- | bit 1 | `[[EventFlagMan]+28]+604` |
| 1337309630 | -- | bit 0 | `[[EventFlagMan]+28]+60C` |
| 1337309631 | -- | bit 1 | `[[EventFlagMan]+28]+60C` |
| 1337309633 | -- | bit 3 | `[[EventFlagMan]+28]+60C` |
| 1337309634 | -- | bit 4 | `[[EventFlagMan]+28]+60C` |
| 1337309642 | -- | bit 4 | `[[EventFlagMan]+28]+60B` |
| 1337309643 | -- | bit 5 | `[[EventFlagMan]+28]+60B` |
| 1337309644 | -- | bit 6 | `[[EventFlagMan]+28]+60B` |
| 1337309645 | -- | bit 7 | `[[EventFlagMan]+28]+60B` |
| 1337309646 | -- | bit 0 | `[[EventFlagMan]+28]+609` |
| 1337309647 | -- | bit 1 | `[[EventFlagMan]+28]+609` |
| 1337309648 | -- | bit 2 | `[[EventFlagMan]+28]+609` |
| 1337309649 | -- | bit 3 | `[[EventFlagMan]+28]+609` |
| 1337309650 | -- | bit 4 | `[[EventFlagMan]+28]+609` |
| 1337309651 | -- | bit 5 | `[[EventFlagMan]+28]+609` |
| 1337309652 | -- | bit 6 | `[[EventFlagMan]+28]+609` |
| 1337309664 | -- | bit 2 | `[[EventFlagMan]+28]+602` |
| 1337309665 | -- | bit 3 | `[[EventFlagMan]+28]+602` |
| 1337309666 | -- | bit 4 | `[[EventFlagMan]+28]+602` |
| 1337309667 | -- | bit 5 | `[[EventFlagMan]+28]+602` |
| 1337309668 | -- | bit 6 | `[[EventFlagMan]+28]+602` |
| 1337309669 | -- | bit 7 | `[[EventFlagMan]+28]+602` |
| 1337309678 | -- | bit 0 | `[[EventFlagMan]+28]+5EB` |
| 1337309679 | -- | bit 1 | `[[EventFlagMan]+28]+5EB` |
| 1337309680 | -- | bit 2 | `[[EventFlagMan]+28]+5EB` |
| 1337309681 | -- | bit 3 | `[[EventFlagMan]+28]+5EB` |
| 1337309682 | -- | bit 4 | `[[EventFlagMan]+28]+5EB` |
| 1337309683 | -- | bit 5 | `[[EventFlagMan]+28]+5EB` |
| 1337309684 | -- | bit 6 | `[[EventFlagMan]+28]+5EB` |
| 1337309687 | -- | bit 0 | `[[EventFlagMan]+28]+61E` |
| 1337309688 | -- | bit 1 | `[[EventFlagMan]+28]+61E` |
| 1337309689 | -- | bit 2 | `[[EventFlagMan]+28]+61E` |
| 1337309690 | -- | bit 3 | `[[EventFlagMan]+28]+61E` |
| 1337309705 | -- | bit 2 | `[[EventFlagMan]+28]+61B` |
| 1337309706 | -- | bit 3 | `[[EventFlagMan]+28]+61B` |
| 1337309707 | -- | bit 4 | `[[EventFlagMan]+28]+61B` |
| 1337309708 | -- | bit 5 | `[[EventFlagMan]+28]+61B` |
| 1337309709 | -- | bit 6 | `[[EventFlagMan]+28]+61B` |
| 1337309710 | -- | bit 7 | `[[EventFlagMan]+28]+61B` |
| 1337309711 | -- | bit 0 | `[[EventFlagMan]+28]+61C` |
| 1337309712 | -- | bit 1 | `[[EventFlagMan]+28]+61C` |
| 1337309713 | -- | bit 2 | `[[EventFlagMan]+28]+61C` |
| 1337309714 | -- | bit 3 | `[[EventFlagMan]+28]+61C` |
| 1337309719 | -- | bit 0 | `[[EventFlagMan]+28]+623` |
| 1337309725 | -- | bit 6 | `[[EventFlagMan]+28]+623` |
| 1337309726 | -- | bit 7 | `[[EventFlagMan]+28]+623` |
| 1337309727 | -- | bit 0 | `[[EventFlagMan]+28]+622` |
| 1337309728 | -- | bit 1 | `[[EventFlagMan]+28]+622` |
| 1337309729 | -- | bit 2 | `[[EventFlagMan]+28]+622` |
| 1337309730 | -- | bit 3 | `[[EventFlagMan]+28]+622` |
| 1337309731 | -- | bit 4 | `[[EventFlagMan]+28]+622` |
| 1337309732 | -- | bit 5 | `[[EventFlagMan]+28]+622` |
| 1337309733 | -- | bit 6 | `[[EventFlagMan]+28]+622` |
| 1337309735 | -- | bit 0 | `[[EventFlagMan]+28]+628` |
| 1337309736 | -- | bit 1 | `[[EventFlagMan]+28]+628` |
| 1337309737 | -- | bit 2 | `[[EventFlagMan]+28]+628` |
| 1337309738 | -- | bit 3 | `[[EventFlagMan]+28]+628` |
| 1337309739 | -- | bit 4 | `[[EventFlagMan]+28]+628` |
| 1337309741 | -- | bit 6 | `[[EventFlagMan]+28]+628` |
| 1337309742 | -- | bit 7 | `[[EventFlagMan]+28]+628` |
| 1337309747 | -- | bit 0 | `[[EventFlagMan]+28]+629` |
| 1337309751 | -- | bit 4 | `[[EventFlagMan]+28]+629` |
| 1337309752 | -- | bit 5 | `[[EventFlagMan]+28]+629` |
| 1337309753 | -- | bit 6 | `[[EventFlagMan]+28]+629` |
| 1337309754 | -- | bit 7 | `[[EventFlagMan]+28]+629` |
| 1337309755 | -- | bit 0 | `[[EventFlagMan]+28]+62C` |
| 1337309756 | -- | bit 1 | `[[EventFlagMan]+28]+62C` |
| 1337309757 | -- | bit 2 | `[[EventFlagMan]+28]+62C` |
| 1337309758 | -- | bit 3 | `[[EventFlagMan]+28]+62C` |
| 1337309759 | -- | bit 4 | `[[EventFlagMan]+28]+62C` |
| 1337309760 | -- | bit 5 | `[[EventFlagMan]+28]+62C` |
| 1337309761 | -- | bit 6 | `[[EventFlagMan]+28]+62C` |
| 1337309763 | -- | bit 0 | `[[EventFlagMan]+28]+62B` |
| 1337309764 | -- | bit 1 | `[[EventFlagMan]+28]+62B` |
| 1337309765 | -- | bit 2 | `[[EventFlagMan]+28]+62B` |
| 1337309766 | -- | bit 3 | `[[EventFlagMan]+28]+62B` |
| 1337309767 | -- | bit 4 | `[[EventFlagMan]+28]+62B` |
| 1337309773 | -- | bit 2 | `[[EventFlagMan]+28]+62A` |
| 1337309774 | -- | bit 3 | `[[EventFlagMan]+28]+62A` |
| 1337309775 | -- | bit 4 | `[[EventFlagMan]+28]+62A` |
| 1337309776 | -- | bit 5 | `[[EventFlagMan]+28]+62A` |
| 1337309777 | -- | bit 6 | `[[EventFlagMan]+28]+62A` |
| 1337309778 | -- | bit 7 | `[[EventFlagMan]+28]+62A` |

## Buildings > Main Game > Limgrave 

| ID | Flag | Type | Offset chain |
|---|---|---|---|
| 1337309346 | Siofra River Well | bit 1 | `[[EventFlagMan]+28]+5EC` |
| 1337309347 | Stormhill Evergaol | bit 3 | `[[EventFlagMan]+28]+5EC` |
| 1337309345 | Forlorn Hound Evergaol | bit 4 | `[[EventFlagMan]+28]+5EC` |
| 1337309207 | Stormhill Shack | bit 5 | `[[EventFlagMan]+28]+5EC` |
| 1337309348 | Warmaster´s Shack | bit 6 | `[[EventFlagMan]+28]+5EC` |
| 1337309349 | Artist´s Shack | bit 7 | `[[EventFlagMan]+28]+5EC` |
| 1337309376 | Divine Tower of Limgrave | bit 0 | `[[EventFlagMan]+28]+5E9` |
| 1337309375 | Limgrave Tunnels | bit 1 | `[[EventFlagMan]+28]+5E9` |
| 1337309374 | Highroad Cave | bit 2 | `[[EventFlagMan]+28]+5E9` |
| 1337309373 | Coastal Cave | bit 3 | `[[EventFlagMan]+28]+5E9` |
| 1337309372 | Groveside Cave | bit 4 | `[[EventFlagMan]+28]+5E9` |
| 1337309370 | Murkwater Catacombs | bit 6 | `[[EventFlagMan]+28]+5E9` |
| 1337309369 | Deathtouched Catacombs | bit 7 | `[[EventFlagMan]+28]+5E9` |
| 1337309425 | Murkwater Cave | bit 7 | `[[EventFlagMan]+28]+5EF` |
| 1337309402 | Summonwater Village | bit 0 | `[[EventFlagMan]+28]+5EB` |
| 1337309403 | Gatefront Ruins | bit 1 | `[[EventFlagMan]+28]+5EB` |
| 1337309404 | Dragon-Burnt Ruins | bit 2 | `[[EventFlagMan]+28]+5EB` |
| 1337309405 | Waypoint Ruins | bit 3 | `[[EventFlagMan]+28]+5EB` |
| 1337309406 | Mistwood Ruins | bit 4 | `[[EventFlagMan]+28]+5EB` |
| 1337309407 | Third Chuch of Marika | bit 5 | `[[EventFlagMan]+28]+5EB` |
| 1337309408 | Church of Dragon Communion | bit 6 | `[[EventFlagMan]+28]+5EB` |
| 1337309409 | Church of Elleh | bit 7 | `[[EventFlagMan]+28]+5EB` |
| 1337309490 | Limgrave Colloseum | bit 5 | `[[EventFlagMan]+28]+637` |

## Buildings > Main Game > Weeping  Peninsula 

| ID | Flag | Type | Offset chain |
|---|---|---|---|
| 1337309344 | Fort Haight | bit 0 | `[[EventFlagMan]+28]+5EC` |
| 1337309343 | Bridge of Sacrifice | bit 2 | `[[EventFlagMan]+28]+5EC` |
| 1337309352 | Oridys´s Rise | bit 0 | `[[EventFlagMan]+28]+5F1` |
| 1337309354 | Ailing Village | bit 1 | `[[EventFlagMan]+28]+5F1` |
| 1337309357 | Isolated Mechant´s Shack | bit 2 | `[[EventFlagMan]+28]+5F1` |
| 1337309356 | Callu Baptismal Church | bit 3 | `[[EventFlagMan]+28]+5F1` |
| 1337309355 | Church of Pilgrimage | bit 4 | `[[EventFlagMan]+28]+5F1` |
| 1337309353 | Fourth Church of Marika | bit 5 | `[[EventFlagMan]+28]+5F1` |
| 1337309368 | Castle Morne | bit 0 | `[[EventFlagMan]+28]+5F2` |
| 1337309367 | Demi-Human Forest Ruins | bit 1 | `[[EventFlagMan]+28]+5F2` |
| 1337309366 | Tombsward Ruins | bit 2 | `[[EventFlagMan]+28]+5F2` |
| 1337309365 | Witchbane Ruins | bit 3 | `[[EventFlagMan]+28]+5F2` |
| 1337309363 | Weeping Evergaol | bit 5 | `[[EventFlagMan]+28]+5F2` |
| 1337309362 | Tower of Return | bit 6 | `[[EventFlagMan]+28]+5F2` |
| 1337309361 | Forest Lookout Tower | bit 7 | `[[EventFlagMan]+28]+5F2` |
| 1337309371 | Tombsward Cave | bit 5 | `[[EventFlagMan]+28]+5E9` |
| 1337309423 | Morne Tunnel | bit 5 | `[[EventFlagMan]+28]+5EF` |
| 1337309424 | Earthbone Cave | bit 6 | `[[EventFlagMan]+28]+5EF` |
| 1337309410 | Impaler´s Catacombs | bit 0 | `[[EventFlagMan]+28]+5EE` |
| 1337309411 | Tombsward Catacombs | bit 1 | `[[EventFlagMan]+28]+5EE` |

## Buildings > Main Game > Caelid 

| ID | Flag | Type | Offset chain |
|---|---|---|---|
| 1337309426 | Forsaken Ruins | bit 0 | `[[EventFlagMan]+28]+610` |
| 1337309427 | Church of the Plague | bit 1 | `[[EventFlagMan]+28]+610` |
| 1337309428 | Cathedral of Dragon Communion | bit 2 | `[[EventFlagMan]+28]+610` |
| 1337309429 | Smoldering Church | bit 3 | `[[EventFlagMan]+28]+610` |
| 1337309432 | Sellia Crystal Tunnel | bit 6 | `[[EventFlagMan]+28]+610` |
| 1337309433 | Gael Tunnel | bit 7 | `[[EventFlagMan]+28]+610` |
| 1337309435 | Swamp Lookout Tower | bit 1 | `[[EventFlagMan]+28]+611` |
| 1337309436 | Fort Gael | bit 2 | `[[EventFlagMan]+28]+611` |
| 1337309437 | Gowry´s Shack | bit 3 | `[[EventFlagMan]+28]+611` |
| 1337309438 | Shack of the Rotting | bit 4 | `[[EventFlagMan]+28]+611` |
| 1337309439 | Caelem Ruins | bit 5 | `[[EventFlagMan]+28]+611` |
| 1337309440 | Street of Sages Ruins | bit 6 | `[[EventFlagMan]+28]+611` |
| 1337309441 | Caelid Waypoint Ruins | bit 7 | `[[EventFlagMan]+28]+611` |
| 1337309444 | Minor Erdtree Caelid | bit 2 | `[[EventFlagMan]+28]+612` |
| 1337309445 | Redmane Castle | bit 3 | `[[EventFlagMan]+28]+612` |
| 1337309446 | Sellia, town of Sorcery | bit 4 | `[[EventFlagMan]+28]+612` |
| 1337309447 | Deep Siofra Well | bit 5 | `[[EventFlagMan]+28]+612` |
| 1337309449 | Sellia Gateway | bit 7 | `[[EventFlagMan]+28]+612` |
| 1337309450 | Gaol Cave | bit 0 | `[[EventFlagMan]+28]+60F` |
| 1337309451 | Abandoned Cave | bit 1 | `[[EventFlagMan]+28]+60F` |
| 1337309452 | Dragonbarrow Cave | bit 2 | `[[EventFlagMan]+28]+60F` |
| 1337309453 | War-Dead Catacombs | bit 3 | `[[EventFlagMan]+28]+60F` |
| 1337309454 | Caelid Catacombs | bit 4 | `[[EventFlagMan]+28]+60F` |
| 1337309455 | Minor Erdtree Catacombs | bit 5 | `[[EventFlagMan]+28]+60F` |
| 1337309458 | Sellia Evergaol | bit 0 | `[[EventFlagMan]+28]+616` |
| 1337309459 | Isolated Merchant´s Shack | bit 1 | `[[EventFlagMan]+28]+616` |
| 1337309468 | Divine Tower of Caelid | bit 2 | `[[EventFlagMan]+28]+615` |
| 1337309469 | Sellia Hideaway | bit 3 | `[[EventFlagMan]+28]+615` |
| 1337309478 | Bestial Sanctum | bit 4 | `[[EventFlagMan]+28]+617` |
| 1337309479 | Minor Erdtree Dragonbarrow | bit 5 | `[[EventFlagMan]+28]+617` |
| 1337309480 | Fort Faroth | bit 6 | `[[EventFlagMan]+28]+617` |
| 1337309481 | Lennes´ Rise | bit 7 | `[[EventFlagMan]+28]+617` |
| 1337309485 | Caelid Colosseum | bit 3 | `[[EventFlagMan]+28]+638` |

## Buildings > Main Game > Liurnia of the Lakes 

| ID | Flag | Type | Offset chain |
|---|---|---|---|
| 1337309491 | Bellum Church | bit 0 | `[[EventFlagMan]+28]+5F7` |
| 1337309492 | Rose Church | bit 1 | `[[EventFlagMan]+28]+5F7` |
| 1337309493 | Church of Vows | bit 2 | `[[EventFlagMan]+28]+5F7` |
| 1337309494 | Church of Irith | bit 3 | `[[EventFlagMan]+28]+5F7` |
| 1337309500 | Raya Lucaria Crystal Tunnel | bit 0 | `[[EventFlagMan]+28]+5F5` |
| 1337309501 | Academy Crystal Cave | bit 1 | `[[EventFlagMan]+28]+5F5` |
| 1337309502 | Lakeside Crystal Cave | bit 2 | `[[EventFlagMan]+28]+5F5` |
| 1337309503 | Stillwater Cave | bit 3 | `[[EventFlagMan]+28]+5F5` |
| 1337309504 | Cliffbottom Catacombs | bit 4 | `[[EventFlagMan]+28]+5F5` |
| 1337309505 | Road´s End Catacombs | bit 5 | `[[EventFlagMan]+28]+5F5` |
| 1337309506 | Black Knife Catacombs | bit 6 | `[[EventFlagMan]+28]+5F5` |
| 1337309507 | Academy of Raya Lucaria | bit 7 | `[[EventFlagMan]+28]+5F5` |
| 1337309508 | Revenger´s Shack | bit 0 | `[[EventFlagMan]+28]+5F8` |
| 1337309509 | Artist´s Shack | bit 1 | `[[EventFlagMan]+28]+5F8` |
| 1337309510 | Biolprawn Shack | bit 2 | `[[EventFlagMan]+28]+5F8` |
| 1337309511 | Slumbering Wolf´s Shack | bit 3 | `[[EventFlagMan]+28]+5F8` |
| 1337309512 | Laskyar Ruins | bit 4 | `[[EventFlagMan]+28]+5F8` |
| 1337309513 | Kingsreal Ruins | bit 5 | `[[EventFlagMan]+28]+5F8` |
| 1337309514 | Purified Ruins | bit 6 | `[[EventFlagMan]+28]+5F8` |
| 1337309515 | Church of Inhibition | bit 7 | `[[EventFlagMan]+28]+5F8` |
| 1337309516 | Royal Grave Evergaol | bit 0 | `[[EventFlagMan]+28]+5F9` |
| 1337309517 | Cuckoo´s Evergaol | bit 1 | `[[EventFlagMan]+28]+5F9` |
| 1337309518 | Malefactor´s Evergaol | bit 2 | `[[EventFlagMan]+28]+5F9` |
| 1337309519 | Frenzy-Flaming Tower | bit 3 | `[[EventFlagMan]+28]+5F9` |
| 1337309520 | Highway Lookout Tower | bit 4 | `[[EventFlagMan]+28]+5F9` |
| 1337309521 | Jarburg | bit 5 | `[[EventFlagMan]+28]+5F9` |
| 1337309522 | Frenzied Flame Village | bit 6 | `[[EventFlagMan]+28]+5F9` |
| 1337309523 | Village of the Albinaurics | bit 7 | `[[EventFlagMan]+28]+5F9` |
| 1337309526 | Lunar Estate Ruins | bit 2 | `[[EventFlagMan]+28]+5FF` |
| 1337309527 | Moonfolk Ruins | bit 3 | `[[EventFlagMan]+28]+5FF` |
| 1337309528 | Chelona´s Rise | bit 4 | `[[EventFlagMan]+28]+5FF` |
| 1337309529 | Deep Ainsel Well | bit 5 | `[[EventFlagMan]+28]+5FF` |
| 1337309530 | Ringleader´s Evergaol | bit 6 | `[[EventFlagMan]+28]+5FF` |
| 1337309531 | Cathedral of Manus Celes | bit 7 | `[[EventFlagMan]+28]+5FF` |
| 1337309587 | Divine Tower of Liurnia | bit 6 | `[[EventFlagMan]+28]+5F6` |
| 1337309588 | Carian Study Hall | bit 7 | `[[EventFlagMan]+28]+5F6` |
| 1337309592 | The Four Belfries | bit 3 | `[[EventFlagMan]+28]+5FB` |
| 1337309593 | Temple Quarter | bit 4 | `[[EventFlagMan]+28]+5FB` |
| 1337309594 | Academy Gate Town | bit 5 | `[[EventFlagMan]+28]+5FB` |
| 1337309595 | Minor Erdtree NE | bit 6 | `[[EventFlagMan]+28]+5FB` |
| 1337309596 | Minor Erdtree SW | bit 7 | `[[EventFlagMan]+28]+5FB` |
| 1337309597 | Caria Manor | bit 0 | `[[EventFlagMan]+28]+5FA` |
| 1337309598 | Converted Fringe Tower | bit 1 | `[[EventFlagMan]+28]+5FA` |
| 1337309599 | Renna´s Rise | bit 2 | `[[EventFlagMan]+28]+5FA` |
| 1337309600 | Ranni´s Rise | bit 3 | `[[EventFlagMan]+28]+5FA` |
| 1337309601 | Seluvis´s Rise | bit 4 | `[[EventFlagMan]+28]+5FA` |
| 1337309602 | Testu´s Rise | bit 5 | `[[EventFlagMan]+28]+5FA` |
| 1337309603 | Converted Tower | bit 6 | `[[EventFlagMan]+28]+5FA` |
| 1337309604 | Ainsel River Well | bit 7 | `[[EventFlagMan]+28]+5FA` |

## Buildings > Main Game > Altus 

| ID | Flag | Type | Offset chain |
|---|---|---|---|
| 1337309608 | Perfumer´s Ruins | bit 3 | `[[EventFlagMan]+28]+607` |
| 1337309609 | Minor Erdtree E | bit 4 | `[[EventFlagMan]+28]+607` |
| 1337309610 | Minor Erdtree N | bit 5 | `[[EventFlagMan]+28]+607` |
| 1337309611 | The Shaded Castle | bit 6 | `[[EventFlagMan]+28]+607` |
| 1337309612 | Golden Lineage Evergaol | bit 7 | `[[EventFlagMan]+28]+607` |
| 1337309614 | Öux Ruins | bit 0 | `[[EventFlagMan]+28]+605` |
| 1337309615 | Woodfolk Ruins | bit 1 | `[[EventFlagMan]+28]+605` |
| 1337309616 | Minor Erdtree Church | bit 2 | `[[EventFlagMan]+28]+605` |
| 1337309617 | Second Church of Marika | bit 3 | `[[EventFlagMan]+28]+605` |
| 1337309618 | Stormcaller Church | bit 4 | `[[EventFlagMan]+28]+605` |
| 1337309619 | Grand Lift of Dectus | bit 5 | `[[EventFlagMan]+28]+605` |
| 1337309624 | Ruin-Strewn Precipice | bit 2 | `[[EventFlagMan]+28]+604` |
| 1337309625 | Subterranean Shunning-Grounds | bit 3 | `[[EventFlagMan]+28]+604` |
| 1337309626 | Divine Tower of West Altus | bit 4 | `[[EventFlagMan]+28]+604` |
| 1337309627 | Altus Tunnel | bit 5 | `[[EventFlagMan]+28]+604` |
| 1337309628 | Sealed Tunnel | bit 6 | `[[EventFlagMan]+28]+604` |
| 1337309629 | Old Altus Tunnel | bit 7 | `[[EventFlagMan]+28]+604` |
| 1337309632 | Craftman´s Shack | bit 2 | `[[EventFlagMan]+28]+60C` |
| 1337309635 | Hermit´s Shack | bit 5 | `[[EventFlagMan]+28]+60C` |
| 1337309636 | Wyndham Ruins | bit 6 | `[[EventFlagMan]+28]+60C` |
| 1337309637 | Minor Erdtree W | bit 7 | `[[EventFlagMan]+28]+60C` |
| 1337309638 | Fort Laiedd | bit 0 | `[[EventFlagMan]+28]+60B` |
| 1337309639 | Hermit Village | bit 1 | `[[EventFlagMan]+28]+60B` |
| 1337309640 | Corpse-Stench Shack | bit 2 | `[[EventFlagMan]+28]+60B` |
| 1337309641 | Writheblood Ruins | bit 3 | `[[EventFlagMan]+28]+60B` |
| 1337309653 | Volcano Manor | bit 7 | `[[EventFlagMan]+28]+609` |
| 1337309654 | Sage´s Cave | bit 0 | `[[EventFlagMan]+28]+603` |
| 1337309655 | Perfumer´s Grotto | bit 1 | `[[EventFlagMan]+28]+603` |
| 1337309656 | Volcano Cave | bit 2 | `[[EventFlagMan]+28]+603` |
| 1337309657 | Seethewater Cave | bit 3 | `[[EventFlagMan]+28]+603` |
| 1337309658 | Auriza Side Tomb | bit 4 | `[[EventFlagMan]+28]+603` |
| 1337309659 | Wyndham Catacombs | bit 5 | `[[EventFlagMan]+28]+603` |
| 1337309660 | Unsightly Catacombs | bit 6 | `[[EventFlagMan]+28]+603` |
| 1337309661 | Auriza Hero´s Grave | bit 7 | `[[EventFlagMan]+28]+603` |
| 1337309662 | Gelmir Hero´s Grave | bit 0 | `[[EventFlagMan]+28]+602` |
| 1337309663 | Sainted Hero´s Grave | bit 1 | `[[EventFlagMan]+28]+602` |
| 1337309670 | Highway Lookout Tower | bit 0 | `[[EventFlagMan]+28]+606` |
| 1337309671 | Mirage Rise | bit 1 | `[[EventFlagMan]+28]+606` |
| 1337309672 | Dominula, Windmill Village | bit 2 | `[[EventFlagMan]+28]+606` |
| 1337309673 | Village Windmill Pasture | bit 3 | `[[EventFlagMan]+28]+606` |
| 1337309674 | East Windmill Pasture | bit 4 | `[[EventFlagMan]+28]+606` |
| 1337309675 | West Windmill Pasture | bit 5 | `[[EventFlagMan]+28]+606` |
| 1337309676 | Hermit Merchant´s Shack | bit 6 | `[[EventFlagMan]+28]+606` |
| 1337309677 | St. Trina´s Hideaway | bit 7 | `[[EventFlagMan]+28]+606` |
| 1337309685 | Leyendell Colosseum | bit 7 | `[[EventFlagMan]+28]+636` |

## Buildings > Main Game > Mountaintops of the Giants 

| ID | Flag | Type | Offset chain |
|---|---|---|---|
| 1337309691 | Forge of the Giants | bit 4 | `[[EventFlagMan]+28]+61E` |
| 1337309692 | Minor Erdtree NE | bit 5 | `[[EventFlagMan]+28]+61E` |
| 1337309693 | Castle Sol | bit 6 | `[[EventFlagMan]+28]+61E` |
| 1337309694 | Grand Lift of Rold | bit 7 | `[[EventFlagMan]+28]+61E` |
| 1337309695 | Guardian´s Garrison | bit 0 | `[[EventFlagMan]+28]+61D` |
| 1337309696 | Heretical Rise | bit 1 | `[[EventFlagMan]+28]+61D` |
| 1337309697 | Lord Contender´s Evergaol | bit 2 | `[[EventFlagMan]+28]+61D` |
| 1337309698 | Shack of the Lofty | bit 3 | `[[EventFlagMan]+28]+61D` |
| 1337309699 | Stargazer´s Ruins | bit 4 | `[[EventFlagMan]+28]+61D` |
| 1337309700 | Zamor Ruins | bit 5 | `[[EventFlagMan]+28]+61D` |
| 1337309701 | Church of Repose | bit 6 | `[[EventFlagMan]+28]+61D` |
| 1337309702 | First Church of Marika | bit 7 | `[[EventFlagMan]+28]+61D` |
| 1337309703 | Giants´ Mountaintop Catacombs | bit 0 | `[[EventFlagMan]+28]+61B` |
| 1337309704 | Giant-Conquering Hero´s Grave | bit 1 | `[[EventFlagMan]+28]+61B` |
| 1337309715 | Yelough Anix Tunnel | bit 4 | `[[EventFlagMan]+28]+61C` |
| 1337309716 | Spiritcaller Cave | bit 5 | `[[EventFlagMan]+28]+61C` |
| 1337309717 | Cave of the Forlorn | bit 6 | `[[EventFlagMan]+28]+61C` |
| 1337309718 | Consecrated Snowfield Catacombs | bit 7 | `[[EventFlagMan]+28]+61C` |
| 1337309720 | Minor Erdtree NW | bit 1 | `[[EventFlagMan]+28]+623` |
| 1337309721 | Albinauric Rise | bit 2 | `[[EventFlagMan]+28]+623` |
| 1337309722 | Ordina, Liturgical Town | bit 3 | `[[EventFlagMan]+28]+623` |
| 1337309723 | Yelough Anix Ruins | bit 4 | `[[EventFlagMan]+28]+623` |
| 1337309724 | Apostate Dereclict | bit 5 | `[[EventFlagMan]+28]+623` |
| 1337309734 | Hidden Path to the Haligtree | bit 7 | `[[EventFlagMan]+28]+622` |

## Buildings > Main Game > Underground > Ainsel River 

| ID | Flag | Type | Offset chain |
|---|---|---|---|
| 1337309740 | Uhl Palace Ruins | bit 5 | `[[EventFlagMan]+28]+628` |
| 1337309750 | Uhl Palace Ruins | bit 3 | `[[EventFlagMan]+28]+629` |
| 1337309749 | Nokstella Eternal City | bit 2 | `[[EventFlagMan]+28]+629` |
| 1337309748 | Grand Cloister | bit 1 | `[[EventFlagMan]+28]+629` |

## Buildings > Main Game > Underground > Siofra River

| ID | Flag | Type | Offset chain |
|---|---|---|---|
| 1337309762 | Mohgwyn Dynasty Mausoleum | bit 7 | `[[EventFlagMan]+28]+62C` |
| 1337309768 | Hallowhorn Grounds | bit 5 | `[[EventFlagMan]+28]+62B` |
| 1337309769 | Hollowhorn Grounds | bit 6 | `[[EventFlagMan]+28]+62B` |
| 1337309770 | Siofra Aqueduct | bit 7 | `[[EventFlagMan]+28]+62B` |
| 1337309771 | Night´s Sacred Ground | bit 0 | `[[EventFlagMan]+28]+62A` |
| 1337309772 | Nokron Eternal City | bit 1 | `[[EventFlagMan]+28]+62A` |

## Twin Maiden Husk

| ID | Flag | Type | Offset chain |
|---|---|---|---|
| 1337309267 | Pidia's Bell Bearing | bit 1 | `[[EventFlagMan]+28]+153A6D` |
| 1337309268 | Seluvis's Bell Bearing | bit 0 | `[[EventFlagMan]+28]+153A6D` |
| 1337309269 | Patches's Bell Bearing | bit 7 | `[[EventFlagMan]+28]+153A6E` |
| 1337309270 | Sellen's Bell Bearing | bit 6 | `[[EventFlagMan]+28]+153A6E` |
| 1337309271 | D's Bell Bearing | bit 4 | `[[EventFlagMan]+28]+153A6E` |
| 1337309272 | Bernahl's Bell Bearing | bit 3 | `[[EventFlagMan]+28]+153A6E` |
| 1337309273 | Miriel's Bell Bearing | bit 2 | `[[EventFlagMan]+28]+153A6E` |
| 1337309274 | Gostoc's Bell Bearing | bit 1 | `[[EventFlagMan]+28]+153A6E` |
| 1337309275 | Thops's Bell Bearing | bit 0 | `[[EventFlagMan]+28]+153A6E` |
| 1337309276 | Kalé's Bell Bearing | bit 7 | `[[EventFlagMan]+28]+153A6F` |
| 1337309277 | Nomadic Merchant's Bell Bearing [1] | bit 6 | `[[EventFlagMan]+28]+153A6F` |
| 1337309278 | Nomadic Merchant's Bell Bearing [2] | bit 5 | `[[EventFlagMan]+28]+153A6F` |
| 1337309279 | Nomadic Merchant's Bell Bearing [3] | bit 4 | `[[EventFlagMan]+28]+153A6F` |
| 1337309280 | Nomadic Merchant's Bell Bearing [4] | bit 3 | `[[EventFlagMan]+28]+153A6F` |
| 1337309281 | Nomadic Merchant's Bell Bearing [5] | bit 2 | `[[EventFlagMan]+28]+153A6F` |
| 1337309282 | Isolated Merchant's Bell Bearing [1] | bit 1 | `[[EventFlagMan]+28]+153A6F` |
| 1337309283 | Isolated Merchant's Bell Bearing [2] | bit 0 | `[[EventFlagMan]+28]+153A6F` |
| 1337309291 | Isolated Merchant's Bell Bearing [3] | bit 0 | `[[EventFlagMan]+28]+153A70` |
| 1337309284 | Nomadic Merchant's Bell Bearing [1] | bit 7 | `[[EventFlagMan]+28]+153A70` |
| 1337309286 | Nomadic Merchant's Bell Bearing [2] | bit 5 | `[[EventFlagMan]+28]+153A70` |
| 1337309287 | Nomadic Merchant's Bell Bearing [3] | bit 4 | `[[EventFlagMan]+28]+153A70` |
| 1337309288 | Nomadic Merchant's Bell Bearing [4] | bit 3 | `[[EventFlagMan]+28]+153A70` |
| 1337309289 | Nomadic Merchant's Bell Bearing [5] | bit 2 | `[[EventFlagMan]+28]+153A70` |
| 1337309290 | Nomadic Merchant's Bell Bearing [6] | bit 1 | `[[EventFlagMan]+28]+153A70` |
| 1337309285 | Hermit Merchant's Bell Bearing [1] | bit 6 | `[[EventFlagMan]+28]+153A70` |
| 1337309292 | Hermit Merchant's Bell Bearing [2] | bit 7 | `[[EventFlagMan]+28]+153A71` |
| 1337309294 | Hermit Merchant's Bell Bearing [3] | bit 5 | `[[EventFlagMan]+28]+153A71` |
| 1337309293 | Abandoned Merchant's Bell Bearing | bit 6 | `[[EventFlagMan]+28]+153A71` |
| 1337309295 | Imprisoned Merchant's Bell Bearing | bit 4 | `[[EventFlagMan]+28]+153A71` |
| 1337309296 | Iji's Bell Bearing | bit 3 | `[[EventFlagMan]+28]+153A71` |
| 1337309297 | Rogier's Bell Bearing | bit 2 | `[[EventFlagMan]+28]+153A71` |
| 1337309298 | Blackguard's Bell Bearing | bit 1 | `[[EventFlagMan]+28]+153A71` |
| 1337309299 | Corhyn's Bell Bearing | bit 0 | `[[EventFlagMan]+28]+153A71` |
| 1337309300 | Gowry's Bell Bearing | bit 7 | `[[EventFlagMan]+28]+153A72` |
| 1337309301 | Bone Peddler's Bell Bearing | bit 6 | `[[EventFlagMan]+28]+153A72` |
| 1337309302 | Meat Peddler's Bell Bearing | bit 5 | `[[EventFlagMan]+28]+153A72` |
| 1337309303 | Medicine Peddler's Bell Bearing | bit 4 | `[[EventFlagMan]+28]+153A72` |
| 1337309304 | Gravity Stone Peddler's Bell Bearing | bit 3 | `[[EventFlagMan]+28]+153A72` |
| 1337309305 | Smithing-Stone Miner's Bell Bearing [1] | bit 0 | `[[EventFlagMan]+28]+153A72` |
| 1337309306 | Smithing-Stone Miner's Bell Bearing [2] | bit 7 | `[[EventFlagMan]+28]+153A73` |
| 1337309307 | Smithing-Stone Miner's Bell Bearing [3] | bit 6 | `[[EventFlagMan]+28]+153A73` |
| 1337309308 | Smithing-Stone Miner's Bell Bearing [4] | bit 5 | `[[EventFlagMan]+28]+153A73` |
| 1337309309 | Somberstone Miner's Bell Bearing [1] | bit 4 | `[[EventFlagMan]+28]+153A73` |
| 1337309310 | Somberstone Miner's Bell Bearing [2] | bit 3 | `[[EventFlagMan]+28]+153A73` |
| 1337309311 | Somberstone Miner's Bell Bearing [3] | bit 2 | `[[EventFlagMan]+28]+153A73` |
| 1337309312 | Somberstone Miner's Bell Bearing [4] | bit 1 | `[[EventFlagMan]+28]+153A73` |
| 1337309313 | Somberstone Miner's Bell Bearing [5] | bit 0 | `[[EventFlagMan]+28]+153A73` |
| 1337309314 | Glovewort Picker's Bell Bearing [1] | bit 7 | `[[EventFlagMan]+28]+153A74` |
| 1337309315 | Glovewort Picker's Bell Bearing [2] | bit 6 | `[[EventFlagMan]+28]+153A74` |
| 1337309316 | Glovewort Picker's Bell Bearing [3] | bit 5 | `[[EventFlagMan]+28]+153A74` |
| 1337309317 | Ghost-Glovewort Picker's Bell Bearing [1] | bit 4 | `[[EventFlagMan]+28]+153A74` |
| 1337309318 | Ghost-Glovewort Picker's Bell Bearing [2] | bit 3 | `[[EventFlagMan]+28]+153A74` |
| 1337309319 | Ghost-Glovewort Picker's Bell Bearing [3] | bit 2 | `[[EventFlagMan]+28]+153A74` |

## Events

| ID | Flag | Type | Offset chain |
|---|---|---|---|
| 1337208730 | Epilogue ( 0 > 1 > 0 or it will keep repeating) | Byte | `[[EventFlagMan]+28]+2` |
| 1337264698 | Burning ashes floating | bit 2 | `[[EventFlagMan]+28]+25` |
| 1337317245 | Fire in Roundtable Hold (Slight) | bit 1 | `[[EventFlagMan]+28]+25` |

## Misc

| ID | Flag | Type | Offset chain |
|---|---|---|---|
| 1337213571 | In cut-scene/loading screen | Byte | `[[EventFlagMan]+28]+113` |
| 1337309782 | Ability to Summon/ Summon Available Icon | Byte | `[[EventFlagMan]+28]+4EF` |

## Unlock Arena(s)

| ID | Flag | Type | Offset chain |
|---|---|---|---|
| 1337309794 | Limgrave Arena | bit 7 | `[[EventFlagMan]+28]+50F` |
| 1337309797 | Leyndell | bit 1 | `[[EventFlagMan]+28]+50D` |
| 1337309799 | Caelid Arena | bit 5 | `[[EventFlagMan]+28]+510` |

## Endings 

| ID | Flag | Type | Offset chain |
|---|---|---|---|
| 1337317105 | Game Finished | bit 7 | `[[EventFlagMan]+28]+F` |
| 1337317106 | Lord of The Frenzied Flame | bit 1 | `[[EventFlagMan]+28]+497` |
| 1337317107 | Age of the Stars | bit 3 | `[[EventFlagMan]+28]+497` |
| 1337317108 | Blessing of Despair | bit 4 | `[[EventFlagMan]+28]+497` |
| 1337317109 | Age of Duskborn | bit 5 | `[[EventFlagMan]+28]+497` |
| 1337317111 | Age of Duskborn | bit 6 | `[[EventFlagMan]+28]+497` |
| 1337317110 | Age of Fracture | bit 7 | `[[EventFlagMan]+28]+497` |
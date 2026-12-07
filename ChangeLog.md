# ChangeLog

This file lists all the changes made to the mods released in this repository.

They are grouped by Release. Releases follows CalVer formatted as `YYYY.MM.DD` or `YYYY.MM.DD+N`
if multiple releases were made in the same day.

Each mod has its own version which follows SemVer.


## Unreleased

## v2026.12.07

### YotanModCore v2.6.2
- Detection for v.6.0.{12,13,14,15}

### HFramework v1.3.5
- Align with new fixeese from v0.6.0.{12,13,14,15}
  - CommonSexPlayer on bed now get a slight offset for better alignment
  - **Technical:** `MakeSexPrefab` offset config will now only apply for SexPlaces (e.g. beds)

## v2026.12.01

### YotanModCore v2.6.1
- Detection for v0.6.0.{8,9,10,11}
- Detection for mermaid_bench (v0.6.0.10+)

### YoUnnoficialPatches v0.6.0
- Fix uncensor for Takumi x Female Native (Forced) (v0.6.0.10+ content)

### HFramework v1.3.4
- Support for v0.6.0.{10,11} content (Legacy, modern is partial)
  - Modern mode will intentionally be missing some content until all scenes are ported,
    then all NPC combination will be added


## v2026.11.20

### YotanModCore v2.6.0
- Detection for v0.6.0.{3,4,5,6,7}
- Adds bench_cassie and machine_cassie to craft extension
- Add Category to recipes
- Change how we detect current player to also work with Takumi/Reika
- (Potential breaking) Opening a new prop panel will no longer close the previous one -- scripts should properly close the previous one first.


### Enhanced Island v1.3.0
- Adds config for Stack Nearby key
- Allow user customization of disassemble items table via a XML file (see docs site)
- Fixed requirements highlight not working for some new benches after recent updates


### HFramework v1.3.3
- Fix crash when NPCs tries to sex but has no bed (Modern)
- Fix condition for one Nami x Man scene (Legacy / Modern was fixed already)
- Modern mode support for v0.6.0.x (No Co-op support yet)
	- Now prevents CommonSexNPC from starting if any NPC is controlled by player (this is a global rule in the script)
	- `WhileNpcsWaiting` now can also fail when a NPC becomes controlled (on by default)
	- `Teardown` adjusted to take player control into consideration
	- Added Reika and Takumi controlled scenes
	- Fixed Delivery scenes to fail in case of player control or NPC stops waiting
- Modern mode fixes
  - Menu is no longer lost if another NPC starts sexing nearby
  - Female-female sex scenes now use correct appearance


## v2026.11.15

### YotanModCore
- Detection for v0.6.0.x and constants
- Some Coop helpers (Still experimental)
- Adjustments to work on v0.6.0.x

### EnhancedIsland
- v0.6.0.x support
- BetterWorkplaces: custom work rewards are skipped in co-op (vanilla `DeferWorkResult` path runs)
- NpcStats: stat redistribution restricted to host/single-player in co-op
- StackNearby: disabled in co-op network scenes; `V` hotkey respects `FreeSaveSession.BlocksInput`
- WarpBody: disabled in co-op network scenes
- Fixes version gate (`6.0.0` → `0.6.0`) for the StackNearby input block

### HFramework / HFrameworkLoader
- v0.6.0.x support: all sex-scene bridge entry points defer to the game's native co-op flow inside network scenes
- Note: Modern mode is not tested yet.

### YoUnnoficialPatches
- v0.6.0.x support: `BossBattleCheck` patch split into versioned variants (`CommonStates[]` signature on v0.6+)

### Gallery / HExtensions
- v0.6.0.x support (no behavioral changes; sex tracking inherits HFramework co-op gating)

**Known co-op limitations:** Coop is still barely supported. Many features were coded to not run in Coop.
I still have to figure out a way to make run coop locally.


## 2026.08.01

### YotanModCore v2.5.1
- Adds v0.5.11.3,4 detection
- Adds v0.5.12.0,1,2 detection and constants
- Adds "EnableDLCSex" in GameInfo to replicate official check

### HFramework v1.3.1
- Adds v0.5.12 support
  - New scenes
  - Respects "DLC Sex" option
  - Child now copies mother's house id (official fix)

### Gallery v1.0.15
- Updates to support v0.5.12.x

### YoUnnoficialPatches v0.5.1
- Support v0.5.12.x (Keeping backwards compatibility for older versions for now)


## 2026.06.24

### YotanModCore v2.5.0

- Adds v0.5.10.2, v0.5.11.0,1,2 detection

**Technical/For modders:**

- **[Experimental]** Expose `BundleLoader` class to load asset bundles from the `CustomBundles` folder
- We now ship FixPluginTypesSerialization patcher together with it. This allows mods to properly load nested custom types


### HFramework v1.3.0

This release has some updates to the current way HFramework works but is starting to introduce the new HFramework system that will make it way easier for modders to create new content.

It is still in experimental phase and disabled by default, please if you are willing to, enable it and help us test for bugs. If you are a modder, experiment with it and bring feedback!

For end-users, enable it by changing `BepInEx/config/HFramework.cfg`, edit `RunMode` from `Legacy` to `Compatibility`

> [!NOTE]
> Gallery and HExtensions won't work in Compatibility/Modern mode for now (I will look into that later)

- v0.5.11.x content support
- Bug fixes:
	- **(Legacy)** Fixed Delivery teleporting NPCs to bed instead of walking there
	- **(Legacy)** Fixed BossNative Forced scene on Legacy mode (Fixes #22)

**Technical/For modders:**

- **[Experimental]** Modern HFramework work continues:
	- Adds support for `AssWall`, `Delivery`, `PlayerRaped` scripts in modern mode
	- Adds compatibility mode that allows running new scripts alongside old performers/scenes
	- Adds version/DLC check to Sex Scripts (needed to support multiple game versions)
	- Add SexScript Engine version, to enable HFramework to ship fixes that will automatically fix everybody, while keeping potential backwards compatibility for older versions
	- Editor experience improved
		- Most inputs that required magical numbers (Npc IDs, Actor Index, etc) now show a dropdown for you to select
		- Ctrl C / Ctrl V / Ctrl Z / Ctrl Y now works in the script editor
		- Nodes are now created where your cursor was
		- Double clicking a script now opens the script editor
		- Nodes are now grouped by their purpose
		- Added support for [script templates](https://yotan-dev.github.io/mad-island-mods/guide-hf/core-concepts/templates.html) (saves a SexScript so you can create a new one like it)
		- Added support for [script generators](https://yotan-dev.github.io/mad-island-mods/guide-hf/core-concepts/generators.html) (create a simple code to generate many SexScripts)
	- SexScript improvements
		- Many new node types added
		- Some nodes were renamed for better clarity
		- Some functionality was merged into a single node, or some nodes expanded to also support other functionality, reducing the need to create more nodes. Some examples:
			- When setting the menu items, you can immediately open it
			- MenuChoice handler is now a sequence, so you don't need to add a Sequence node to it to have multiple child nodes
			- Many more that I forgot already...
		- New script variable `actors[{index}].npcId` added
	- Script loading improved: We now use YotanModCore bundle loader - just throw your asset bundle in BepInEx/CustomBundles. If it has a SexScript, it will get loaded.

- **Part 2 (after first preview release)**
	- SexScript nodes with Errors/Warnings are now highlighted in Red/Yellow

	- `EmitEvent` / Event system changes:
		- `EmitEvent` node can now emit multiple events
			- This allows for easier customization by other mods (e.g. you can just insert another event where one exists)
			- This saves some nodes from scripts (mostly the combo of Orgasm + Cum)
		- ⚠️ Many events were renamed and parameter types changed (This is not backwards compatible, so scripts will break):
			- This aims at making their names more generic while at the same time groupable.
			- Changed events:

				| Old Name                  | New Name                       |
				| ------------------------- | ------------------------------ |
				| `HF.perform.scissoring`   | `HF.interact.vagina2vagina`    |
				| `HF.perform.titfuck`      | `HF.interact.penis2tits`       |
				| `HF.perform.handjob`      | `HF.interact.penis2hand`       |
				| `HF.penetrate.vagina`     | `HF.interact.penis2vagina`     |
				| `HF.penetrate.ass`        | `HF.interact.penis2ass`        |
				| `HF.penetrate.mouth`      | `HF.interact.penis2mouth`      |
				| `HF.lick.vagina`          | `HF.interact.tongue2vagina`    |
				| `HF.perform.masturbation` | `HF.self-interact.hand2vagina` |

			- Changed parameters:
				- `OnOrgasm` now uses `SelfEventArgs` instead of `FromToEventArgs`

		- `SelfEventArgs`'s `FromNpcIdx` is now deprecated, replaced by `ActorsIdx`.
			- This better represents that "this is something happening on the actor", and you can have multiple actors.
			- This goes as the opposite of a `FromToEventArgs` (where `From` does something to `To`)

	- Simplification of "Skip" functionality:
		- `SkippableSection` is now a Sequence node that handles the entire "Skip" flow internally.
			- It will show the Skip button once the script enters it
			- It will take care of hiding the button when the script exits it
			- When skipping, it will skip each children, except for the new `DontSkipSequence` node
		- ⚠️ `ToggleSkipButton` is now obsolete and should not be used. Migrate to `SkippableSection` instead.
		- New `DontSkipSequence` node added, it is a Sequece node to be used as direct child of `SkippableSection`, childrens of this node will be executed regardless of the user having skipped. For example, if you have an event that must happen, regardless of the animation being skipped, this is where it goes.

	- Many nodes were renamed/moved around. The menus, namespaces and node names should be more consistent now.
		- ⚠️ I have marked them all for automated migration, so existing scripts should not have issues as long as they are reloaded using this new version once.
		- ⚠️ I will eventually remove the automated conversion, so please update scripts soon.

	- Added support for animation duration modification, for now only usable by `LoopAnimationForTime`
		- This is introduced in order to align with needs of v0.5.11.0 update


### YoUnnoficialPatches v0.5.0
- Reworked mosaic fixer
	- It now fixes both in-game and Preview window
	- It should now be more reliable, as the previous version was no longer working correctly
	- It should now be a bit more optmized (not that the previous version had any noticeable performance impact)
- Fixed existing mosaic fixes so they work again:
	- Yona x Male Native (Normal / 2-4)
	- Yona "downed" after defeat
	- Female Native masturbation (9-1)
- New mosaic fixes
	- Takumi "in world"
	- Takumi x Yona (Forced / 6-1)
- Added config to turn off translation fixes (It is enabled by default)
- Fixed Herb Village sex not working when "Don't Start Invalid Sex" patch is enabled


## v2026.05.09

### YotanModCore v2.4.0
- v0.5.10.0 content support (version detection, constant updates)

**⚠️ For mod developers**
- `NpcID` constant changes/deprecation
	- `UnderGroundWoman` was renamed to `UndergroundWoman`
	- `UnderGroundGirl` was renamed to `UndergroundGirl`
	- The old constants still exists but will eventually be removed

- `AudioSE` constant removal/deprecation
	- `HitSaw03` (`hit_saw_03.ogg`) was removed from the game.
		- It was replaced by `HitSaw04` (`hit_saw_04.ogg`) in v0.5.10.0
		- Both will play the same sound index, but different files depending on the game version.
		- `HitSaw03` is now marked as deprecated for easier transition, but will eventually be removed


### HFramework v1.2.1
- Add support for v0.5.10.0 content

### EnhancedIsland v1.2.0

> [!WARNING]
> This release will not work in older versions of the game, if you are on a older version, just use v1.1.0.
>
> Since this mod is not getting updates, I won't be releasing new versions with support for < 0.5.10 for now.
> You can safely stay on v1.1.0 if you are not in latest beta.

- Update for v0.5.10.0.


## v2026.04.19

> [!WARNING]
> This release is changing the way plugin zips are distributted:
>
> - All zips will now contain the BepInEx folder, so just throw it on your Mad Island root and let it replace the files
> - We now have an "AllInOne" zip too containing all my plugins together.

### YotanModCore v2.3.0

**Technical/Mod utiltities:**

- Adds accessors for more managers via `Managers.` class


### HFramework v1.2.0
- **Fix**: Include missing Delivery scenes from v0.5.9 update, you should now be able to "Give Birth" for them: Daughter, UnderGround Girl, Large Native Girl
- **Fix**: Fix positioning of NPCs over bed in CommonSexNPC, they will no longer clip through beds
- **Fix**: Fix CommonSexNPC scenes not checking for bed type, causing some scenes to not be triggered (specially Young Boy x Daughter)
- Splits HFramework into 2 DLLs:
	- `HFramework.dll` - contains the main framework code
	- `HFrameworkLoader.dll` - contains the BepInEx interface/loader code
	- This is in preparation for the next version of HFramework, where modders will need to load it into Unity.

**Technical/For modders:**

- Adds the early release of the new HFramework approach (called `Modern` for now on). It is still an early and incomplete version.
  It is disabled by default, to enable it, set the `RunMode` field in the `HFrameworkConfig` to `Modern` or `Compatibility`.
  The API is like to change, so don't build production mods with it for now.


### Gallery v1.0.14
- Update HFramework access to match HFramework v1.2.0


## v2026.04.08

### YotanModCore v2.2.7
- Adds support for v0.5.9.{0,1} content

	- Version detection
	- Fixed a NPC ID Constant name

- Adds detection for missing official craft station and prevent game from breaking when we don't have it mapped

### HFramework v1.1.4
- Adds support for v0.5.9.{0,1} content

	- Scene: {Young Lady, Yona} x Son (DLC/Normal)
	- Scene: Young Lady x Man (Forced)


## 2026.02.24

### YotanModCore v2.2.6

- Added support for v0.5.8.0 content


### HFramework v1.1.3
- Adds support for v0.5.8.0 content

	- Scenes: Man x Cyborg (TypeB, TypeC, built in base)
	- Scenes: Man x Daughter
	- Scenes: Young Man x Cyborg (TypeB, TypeC, built in base)
	- Scenes: Young Man x Daughter
	- New sex events: 'OnPenetrate:Android' , 'OnCumOnAndroid' -- used by Cyborg scenes.

### Gallery v1.0.13
- Added support for v0.5.8 content


## 2026.01.31

### YotanModCore v2.2.5

- Added detection of v0.5.7


### EnhancedIsland v1.1.0

#### Disassemble Items
- Disassemble table is update to resemble current content
	- We now generate the disassembly table from the game data instead of from provided file
	- From my tests, there are no meaningful difference in time (~1ms to generate) and we automatically get it updated
- Made DisassembleItems mod console messages less noisy (More details can be enabled by toggling verbose logs in its config)


## 2026.01.18

### YotanModCore v2.2.4

- Added support for v0.5.{5,6}

### HFramework v1.1.2

- Added support for v0.5.{5,6}
- Added config to show more debug details of conditions
- Fixed a wrong condition for Nami x Man
- Fixed IsDueDate condition check


## 2026.01.12 (wrongly tagged as 2026.12.01)

### YotanModCore v2.2.3
- Support for v0.5.{0,1,2,3,4}
	- New constants
	- Accessor for check for quest skip for sex scenes

### HFramework v1.1.1
- Support for v0.5.{0,1,2,3,4} content
	- New scenes
	- Support to hide male character in some scenes (aligned with official code)
	- Allow use of "Sex quest lock" debug option (from game menu)
- Fixed some invalid scenes in definition files (they were not triggered anyway)

### Gallery v1.0.12
- Removed invalid scenes from definition files

### Enhanced Island v1.0.3
- Fixed chest being emptied if open when trigger quick stack.


## 2025.11.07

### YotanModCore v2.2.2

- Added support for v0.4.5.{4,5,6}


## 2025.11.02

### YotanModCore v2.2.1

- Added v0.4.5.3 detection

### EnhancedIsland v1.0.2

- Fix NPC Stats compatibility with versions prior to v0.4.4.3


## 2025.11.01

### YotanModCore v2.2.0

> [!WARNING]
> This update is changing how YotanModCore is installed, the ZIP file must be extracted in the root folder of Mad Island, as it now contains BepInEx/patchers and BepInEx/plugins.

- **(For developers)** Added experimental support for DataStore

**For end users:** This update is not really needed for now, unless you are using mods that needs this new functionality.


## 2025.10.26

### YotanModCore v2.1.0

> [!WARNING]
> This update is changing how YotanModCore is installed, please delete the existing folder and download the new one, it now includes 2 DLLs + 1 asset bundle, they should be placed together.

- Added v0.4.5 content support -- NPC IDs, constants, etc
- **(For developers)** Added many new constants (see src/Consts)
- **(For developers)** Added experimental support for creating some custom items. Incomplete docs may be found here: https://github.com/yotan-dev/mi-anim-docs/blob/new-core/README.md . Soon a new docs site will be available.
	- This new system allows creation of static items, custom "defence" objects (like walls, objects that cause damage, or other damageable objects), and crafting stations and recipes.
	- These APIs are considered experimental (they have the `Experimental` attribute, and may change without a new Major version -- stay tuned in updates)
- **(For developers)** Deprecated Audio3D consts in favor of AudioSE -- Audio3D will be removed on v3.0 (no release date planned yet)


### HFramework v1.1.0
- Added v0.4.5 content
- Added new condition for QuestProgress ("nin"/Not In)


### Gallery v1.0.11
- Added new scenes for v0.4.5


### Others
- Story flags for new content added to docs_internal
- New scripts to automatically extract constants added to scripts
- New script to watch and copy mod data added to scripts folder


## 2025.08.12

All plugins rebuilt to target Beta v0.4.4.5

### YotanModCore v2.0.2
- **(For developers)** Add v0.4.4.4 ~ v0.4.4.5 detection


### HFramework v1.0.11
- Added additional content of v0.4.4.x


## 2025.08.09

All plugins rebuilt to target Beta v0.4.4.3

### YotanModCore v2.0.1
- **(For developers)** Add v0.4.4.1 ~ v0.4.4.3 detection
- **(For developers)** Add new Gender "Unknown" (2) constant


### HFramework v1.0.10
- Added content of v0.4.4.x


#### Gallery v1.0.4
- Added content of v0.4.4.x

#### YoUnnoficialPatches v0.4.1
- Updated for v0.4.4.x


## 2025.06.08

> [!WARNING]
> This update is changing how YotanModCore exposes game versions.
>
> Mods dependending on this feature will BREAK until they move to YotanModCore v2.
>
> Mod authors can refer to this upgrade guide: [YotanModCore v2](./YotanModCore/docs/upgrade/v2.md)

All plugins rebuilt to target Beta v0.4.3.2

### YotanModCore v2.0.0

- **(For developers)** **[BREAKING]** Change `GameVersion` type to `System.Version`
- **(For developers)** **[BREAKING]** Removed `ConstMenuItem` class
- **(For developers)** Add v0.4.3.1 ~ v0.4.3.2 detection


### HFramework v1.0.9

- Upgraded to use YotanModCore v2


#### Gallery v1.0.3

- Upgraded to use YotanModCore v2

#### Enhanced Island v1.0.1

- Upgraded to use YotanModCore v2


#### YoUnnoficialPatches v0.4.1

- Upgraded to use YotanModCore v2


## 2025.06.07

All plugins rebuilt to target Beta v0.4.3.

### YotanModCore v1.8.2

- **(For developers)** Add v0.4.1 ~ v0.4.3 detection
- **(For developers)** Add v0.4.2 new NPC IDs


### HFramework v1.0.8

- Adds new v0.4.2 content
  - Adds Pregnant NativeGirl x Man/YoungMan
  - Adds Yona x NativeBoy
  - Adds (NEW) LargeNativeGirl x Man/YoungMan
  - Adds Delivery for LargeNativeFemale and UndergroundWoman


#### Gallery v1.0.2

- Added detection of new v0.4.2 content
  - Adds Pregnant NativeGirl x Man/YoungMan
  - Adds Yona x NativeBoy
  - Adds (NEW) LargeNativeGirl x Man/YoungMan
  - Adds Delivery for LargeNativeFemale and UndergroundWoman


## 2025.04.19

All plugins rebuilt to target Beta v0.4.0.

### YotanModCore v1.8.1

- **(For developers)** Add v0.4.0 detection


### HFramework v1.0.7

- Updates to match official version
  - Added Nami's sex scenes
  - Updated some checks in ManRapes, ManRapesSleep and PlayerRaped
- **Note:** HFramework slightly deviates from the official code,
  as the official version counts Yona x Nami orgasm as a Creampie,
  which seems wrong...


#### Gallery v1.0.1

- Added detection of new Nami's sex scenes
  - Note: Due to an old bug that was found today, the scenes are likely to
  not play in Gallery, this will eventually be fixed.
  But this version tracks and unlocks the scenes.


## 2025.03.12

> [!WARNING]
> On this version, the following mods merged into the new "EnhancedIsland" mod:
>
> - EnhanceWorkplaces (now named Better Workplaces)
> - DisassembleItems
> - IncreaseZoom
> - ItemSlotColor (now named Item Color in Slot)
> - NpcStats
> - CraftColors (now named Requirement Checker)
> - StackNearby
> - WarpBody
>
> All of them are enabled by default, but you can disable each one separately in order to go back to your previous setup.
>
> When EnhancedIsland detects any of those installed, it won't load the one from EnhancedIsland,
> but this safety check will be removed in the near feature.
>
> Please take a few minutes to do that and delete the old ones.
>
> Check the main README of the repository for details.

### ⭐ EnhancedIsland v1.0.0 [NEW]

Packs all the enhancements mods listed above. This initial release does not contain any
new change other than the configuration to enable/disable each change.


### ❌ EnhanceWorkplaces [Replaced/Discontinued]
Replaced by Enhanced Island. Move to it.

### ❌ DisassembleItems [Replaced/Discontinued]
Replaced by Enhanced Island. Move to it.

### ❌ IncreaseZoom [Replaced/Discontinued]
Replaced by Enhanced Island. Move to it.

### ❌ ItemSlotColor [Replaced/Discontinued]
Replaced by Enhanced Island. Move to it.

### ❌ NpcStats [Replaced/Discontinued]
Replaced by Enhanced Island. Move to it.

### ❌ CraftColors [Replaced/Discontinued]
Replaced by Enhanced Island. Move to it.

### ❌ StackNearby [Replaced/Discontinued]
Replaced by Enhanced Island. Move to it.

### ❌ WarpBody [Replaced/Discontinued]
Replaced by Enhanced Island. Move to it.


## 2025.03.11+1

### HFramework v1.0.6

- Fixed Man Rapes (R) not working


## 2025.03.11

### YotanModCore v1.8.0

- Added v0.3.2, v0.3.3 and v0.3.4 detection

### HFramework v1.0.5

- Add faint check on ManRapes - based on official game fix.


## 2025.03.01+1

### ItemSlotColor v1.0.2

- Fix issues when playing EntKing story and add more safety checks to prevet similar issues


## 2025.03.01

### YotanModCore v1.7.0

- Added v0.3.0 and v0.3.1 detection

### HFramework v1.0.4

- Fix ManRapes duplicating characters when grappling a girl that is in another sex scene
  (based on the official fix added in v0.3.0)


## 2025.02.27

### EnhanceWorkplaces v0.2.1

- Fix Harvest not working


## 2025.02.19

### HFramework v1.0.3

- Fix Female Native sex with Man in Pose 2 failing due to an animation name typo
- Delay HFramework startup to give time for mods that depends on it to register for the
  start up events (such as RegisterScene or RegisterPerformers)
- Add a debug log when OnCreampie event runs, as there were reports of it crashing
  which I couldn't reproduce.


## 2025.02.18

### HFramework v1.0.2

- Fix Yona ManRapes not working when Yona is killed instead of stunned


## 2025.02.17

### HFramework v1.0.1

- Fix Yona ManRapes not working
- Fix Female Large Native ManRapes not working


## 2025.02.15

> [!WARNING]
> ExtendedHSystem has been discontinued in favor of the new HFramework and HExtensions mods,
> please remove it from your game and install the other 2 mods.
>

### YotanModCore v1.6.0

Adds more functionalities, game infos and new console commands.

While most of the changes here are focused on mod developers, there is one for players:

- New console commands were added: `/heal`, `/healhp`, `/healst`, `/healfood`, `/healwater`, `/faint`, `/makevirgin`, `/moral`, `/stun`. Check the repo README for details.

Now for changes for Mod developers

- `GameInfo` now provides:
  - whether `JokeMode` is enabled/disabled
  - `CensorType` being applied to the game
  - `CensorBlockSize` being applied to the game
- It now provides an interface to create new Console Commands. See [README](./YotanModCore/README.md) for details
- New constants are now available: `AssWallState`, `BossBattleState`, `CommonSexPlayerState`, `ManRapesState`, `SexInfoIndex`, `ToiletState`.
- `GameLifecycleEvents` were added (See `Events.GameLifecycleEvents`)
- It now provides an interface to create custom buttons in the "Talk" area of NPC chat. See [README](./YotanModCore/README.md) for details
- PropPanels were improved. It now provides a better interface with `MenuItem` class. Please migrate existing menus.


### YoUnnoficialPatches v0.4.0 (and v0.3.0)

1. It now fixes some mosaics that the original decensoring did not clean up properly.
	The censor configuration of the original game is followed when defining how to clear.
	(Config: `FixMosaic` / default: true)
2. It now fixes NPCs trying to start a sex scene when they don't have an animation for it,
	in the vanilla game, this would make them walk to each other and stop.
	(Config: `DontStartInvalidSex` / default: true)

This requires YotanModCore v1.6.0 or newer


### [NEW] HFramework v1.0.0

This is the first release of the HFramework, a rewrite of how H-Scenes are
played in the game, making it pluggable for modders to customize and
play scenes as with more control over it.

This plugin does not do much by itself, but it will be required by other plugins
that touch the H-System of the game.

It requires YotanModCore v1.6.0.

Modders may check the "HFramework" folder README for details on how to use it.


### [NEW] HExtensions v0.1.0

This is the first version of HExtensions, this plugin aims at making some customization
over game's sex scenes. Most of the changes are toggleable.

It serves both as a mod with some cool contents but also as a showcase of the power of
HFramework.

It requires HFramework to work.

For this first release, the following is supported:

1. **Require Foreplay:** Characters refuses insertion if sex meter is not at least at some point.
2. **Dick painter:** Paints characters dick in red if female is virgin or applies a purpleish
	color if using a condom.

There is more to come in future versions!


### Gallery v1.0.0

> [!WARNING]
> 1. This release will reset your gallery progression, unfortunately I could not convert it.
> 2. It now requires HFramework v1.0.0
>

Rework the entire gallery system internals to use HFramework.

This release overhauls how we store your gallery progression, thus existing progression is lost.


## 2025.02.01

### NpcStats v3.0.0

This version overhauls how stats are calculated, bringing several options
and fixing a bug that was giving way more stats than it was supposed to.

In this new version, you can now configure how status are distributed for NPCs
in 3 different categories:

- Enemies
- Tamed NPCs
- Newborn NPCs

Also, this fixes an issue found in the old version: NPCs were gaining stats "twice".
In the original game, NPCs initial stats are done as if they had all stats = to their level.
With NPC Stats v1 and v2, we were still giving this bonus and additionally distributing stats
points over it. Making NPCs both friend and enemy much stronger than they should be.

In case you still want to use the old version, you can enable `ExtraStrong<Type>` options,
and combine it with `Random` for Distribution configs. This will make the base NPC use the mentioned formula.

See the description at the README for more details of how everything works now.

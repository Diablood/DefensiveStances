# Functional checklist for 1.0.8-dev

## Load and save

- [ ] The mod loads after Harmony with no red errors.
- [ ] The startup log reports `Version 1.0.8.0 loaded. Harmony patches applied.`
- [ ] The RimWorld log no longer warns that `DefensiveHostilityResponseUI` needs `StaticConstructorOnStartup`.
- [ ] A new game can be created.
- [ ] An existing 0.1.x save can be loaded with the mod enabled.
- [ ] Pawn doctrines persist after save and reload.
- [ ] Painted safe-area cells persist after save and reload.
- [ ] A map-wide emergency alarm remains active after save and reload, and its pawns are sheltered again after loading.
- [ ] A legacy configured allowed area is copied into the dedicated safe-area layer when first used.

## Existing hostility-response dropdown

- [ ] No extra **Defensive stance** gizmo appears when selecting a pawn.
- [ ] No extra per-pawn **Safe area** gizmo appears when selecting a pawn.
- [ ] The existing hostility-response dropdown contains `Ignore`, `Attack`, `Flee`, `Flee to safe area` and `Self-defense only`.
- [ ] `Attack` and `Self-defense only` are absent for pawns incapable of violence.
- [ ] Dropdown painting across multiple pawn rows still works.
- [ ] Returning to a vanilla choice clears the custom doctrine cleanly.

## Dedicated global safe area

- [ ] **Architect** → **Zone** contains **Expand safe area** and **Clear safe area**, without a view-only designator.
- [ ] **Expand safe area** uses the dedicated cyan shield-and-grid icon.
- [ ] **Clear safe area** uses the matching icon with a red diagonal removal ribbon.
- [ ] The bottom-right controls contain a dedicated safe-area visibility toggle.
- [ ] Enabling the toggle displays the shelter overlay without opening Architect or selecting a designator.
- [ ] Disabling the toggle hides the shelter overlay when no safe-area editing tool is active.
- [ ] With the safe-area toggle enabled, switching to the world view hides the shelter overlay completely.
- [ ] Panning the world map does not leave a screen-fixed shelter overlay behind.
- [ ] Returning from the world view to the local map displays the shelter overlay again when the toggle is still enabled.
- [ ] Switching to the world view also hides the shelter overlay while the global emergency alarm is active.
- [ ] The safe-area overlay still appears while either painting tool is active.
- [ ] Safe cells can overlap a growing zone.
- [ ] Safe cells can overlap a stockpile.
- [ ] Safe cells can overlap an ordinary allowed area.
- [ ] Several disconnected shelters can be painted on one map.
- [ ] Multiple maps keep separate safe-area layers.

## Flee to safe area

- [ ] A pawn in danger moves toward a reachable cell inside the global safe area.
- [ ] A pawn performing an ordinary automatic hauling or equipping job interrupts that job promptly when a nearby danger locally requires evacuation.
- [ ] A pawn performing an ordinary automatic job immediately heads toward shelter when a hostile ranged shot is directly aimed at them but misses.
- [ ] A pawn switched into **Flee to safe area** while a nearby danger is already active interrupts ordinary automatic work and heads toward shelter.
- [ ] Drafted pawns and explicit player-forced jobs are still not interrupted by the immediate-evacuation path.
- [ ] While moving toward shelter, the pawn activity report explicitly says that the pawn is fleeing to a safe area.
- [ ] A pawn chooses a reachable shelter when another painted shelter is inaccessible.
- [ ] The pawn's previous allowed area is restored after the grace period.
- [ ] A manual allowed-area change made during evacuation is not overwritten later.
- [ ] If no safe cell exists, vanilla flee behavior remains available as fallback.
- [ ] An empty or unreachable safe layer does not cause an exception.
- [ ] A pawn facing an empty safe layer receives a focused in-game warning and falls back to vanilla fleeing.
- [ ] A pawn facing an unreachable safe layer receives a focused in-game warning and falls back to vanilla fleeing.
- [ ] Failure warnings use the colored `[Defensive Stances]` prefix in the RimWorld log.
- [ ] Repeated evacuation failures are throttled instead of flooding messages every think cycle.
- [ ] A failed evacuation attempt does not leave the pawn restricted to an empty or unreachable safe-area layer.
- [ ] After reaching shelter, a pawn remains restricted to the safe-area layer while danger persists.
- [ ] After reaching shelter, a pawn remains restricted beyond the grace period while any active hostile threat still exists on the map.
- [ ] A distant active pirate does not trigger evacuation for a pawn who never had a local reason to flee.
- [ ] After danger clears, the previous allowed area is restored only after the grace period.
- [ ] If a non-forced automatic job carries an evacuated pawn outside shelter, the pawn is redirected to a reachable safe cell.
- [ ] If an automatic movement job would leave shelter, it is interrupted while evacuation remains active.
- [ ] Containment-recovery logs are throttled instead of flooding the RimWorld log.
- [ ] A player-forced priority job outside shelter temporarily wins over containment and is not cancelled.
- [ ] After a player-forced priority job ends outside shelter, containment resumes and redirects the pawn.
- [ ] Drafting temporarily wins over containment; after undrafting outside shelter, the pawn is redirected into the safe area.
- [ ] Clearing every safe cell during an active evacuation immediately interrupts an in-progress shelter `Goto`, restores the pawn's previous allowed area and emits the existing throttled warning.

## Global emergency evacuation

- [ ] The bottom-right controls contain a dedicated siren toggle next to the safe-area visibility control.
- [ ] Clicking the siren with no painted safe cell leaves the toggle disabled and displays a warning message.
- [ ] Clicking the siren with at least one painted safe cell enables the global alarm for the current map.
- [ ] Enabling the global alarm immediately interrupts ordinary and player-forced jobs for undrafted controllable pawns and sends them toward a reachable shelter.
- [ ] Individual pawn doctrines are temporarily ignored while the global alarm is active.
- [ ] Drafted pawns remain drafted and are not redirected by the global alarm.
- [ ] Undrafting a pawn while the global alarm remains active immediately sends that pawn toward a reachable shelter.
- [ ] A pawn that cannot reach any painted safe cell produces a clickable warning message targeting that pawn.
- [ ] Reachable pawns still evacuate when another pawn is unreachable.
- [ ] The safe-area overlay stays visible while the global alarm is active.
- [ ] Clicking the siren again lifts the alarm and restores previous allowed areas for pawns sheltered only by the global alarm.
- [ ] A pawn that still has an individual local-danger evacuation reason remains sheltered after the global alarm is lifted.
- [ ] Each map keeps an independent alarm state.
- [ ] Save and reload preserves the alarm state independently for each map.
- [ ] Clearing every safe cell while the alarm is active keeps the alarm enabled, restores unusable restrictions and shows the existing safe-area warnings.
- [ ] Painting a usable refuge again while the alarm remains active automatically resumes sheltering.
- [ ] A pawn assigned to a vanilla allowed area that excludes the safe area stays sheltered during the alarm and recovers the previous vanilla area when the alarm is disabled.

## Alerts

- [ ] **No safe area configured** appears when at least one spawned controllable pawn uses **Flee to safe area** and their map contains no safe cells.
- [ ] Clicking the alert jumps to one of the affected colonists.
- [ ] The alert disappears after painting at least one safe cell on the affected map.
- [ ] The alert does not appear when no colonist uses **Flee to safe area**.
- [ ] **Safe area unreachable** appears when painted safe cells exist but none is reachable for a configured colonist.
- [ ] Clicking **Safe area unreachable** jumps to one of the affected colonists.
- [ ] **Safe area unreachable** disappears after opening a path or painting a reachable safe cell.
- [ ] The empty-layer and unreachable-layer alerts do not report the same pawn at the same time.
- [ ] Multiple maps evaluate their safe-area layers independently.

## Self-defense only

- [ ] A pawn ignores nearby hostiles before being damaged.
- [ ] A pawn retaliates against the direct hostile instigator after damage.
- [ ] A pawn retaliates when a hostile ranged shot is directly aimed at them but misses.
- [ ] A pawn retaliates when a hostile ranged shot aimed at them strikes cover instead.
- [ ] A pawn retaliates when a hostile melee attack misses or is dodged.
- [ ] An unarmed pawn retaliates in melee without repeatedly starting a static shooting job.
- [ ] A pawn does not choose an arbitrary nearby enemy.
- [ ] A pawn incapable of violence does not retaliate.
- [ ] Retaliation expires after the aggressor is gone, non-hostile or stale.

## Regression passes

- [ ] Vanilla hostility responses still behave exactly as before.
- [ ] Drafted pawns remain under player control.
- [ ] Forced jobs are not replaced.

## Mod settings

- [ ] **Options** → **Mod settings** contains a **Defensive Stances** entry.
- [ ] The default restoration grace period is 10 seconds.
- [ ] The default containment check interval is 1 second.
- [ ] Changing the restoration grace period changes how long an evacuated pawn remains restricted after danger clears.
- [ ] Changing the containment interval changes how quickly an undrafted pawn outside shelter is redirected back into the safe area.
- [ ] Disabling transient safe-area warning messages hides focused in-game messages while persistent alerts and colored log warnings remain active.
- [ ] Disabling vanilla fleeing fallback prevents the vanilla flee job when the safe-area layer is empty or unreachable.
- [ ] Re-enabling vanilla fleeing fallback restores the previously validated fallback behavior.
- [ ] **Reset to defaults** restores 10 seconds, 1 second and both enabled checkboxes.
- [ ] Settings survive a full RimWorld restart.

## Translation audit

- [ ] Run `./tools/validate-translations.ps1` and confirm that all mod-owned keyed translations pass validation.
- [ ] Confirm that `build.ps1` runs the same validator before compilation.
- [x] Generate RimWorld's French `TranslationReport.txt` and attribute the warning observed during development to Core language data in the no-DLC test configuration.
- [ ] Use `./tools/find-translation-report.ps1` to locate the generated report before the stable release.

## Release packaging

- [ ] `About/About.xml` contains the intended `modVersion`, GitHub `url`, supported RimWorld version and Harmony dependency.
- [ ] `About/Preview.png` renders correctly in the RimWorld mod manager.
- [ ] `About/ModIcon.png` renders correctly where RimWorld displays the compact mod icon.
- [ ] `./tools/package-release.ps1 -SkipBuild` creates `dist/DefensiveStances-<version>.zip` after a successful local build.
- [ ] The distribution ZIP contains `About/`, `1.6/`, `LoadFolders.xml`, `LICENSE` and `README.md` under one top-level `DefensiveStances/` folder.
- [ ] The distribution ZIP excludes `Source/`, `tools/`, `docs/`, `.git/`, PDB files and intermediate build folders.
- [ ] Extracting the distribution ZIP into a temporary local `Mods` folder passes a final startup smoke test.

## Vanilla drafted combat regression (1.0.13)

- [x] User confirmed drafted pawns automatically attack enemies in range as in vanilla.

Prepared `dist/DefensiveStances-1.0.13.zip`. Forced Release rebuild against cached RimWorld 1.6.4871 references passed with zero warnings/errors; XML parsing, translations, DLL version 1.0.13.0 and packaged/runtime file hashes passed. Inspected the compiled assembly to confirm the drafted auto-attack patch and helper are absent and both custom hostility-response and aggression-recording entry points check `Drafted`. The user confirmed that drafted pawns again attack enemies in range as in vanilla. Installed the test package in `D:\SteamLibrary\steamapps\common\RimWorld\Mods\DefensiveStances` using `tools/package-release.ps1 -SkipBuild -CopyToMods`. The previous installation was backed up and hash-verified in `dist/deployment-backup-before-1.0.13/`. Verified installed files against the ZIP, DLL version 1.0.13.0, preserved Workshop ID 3736956609 and absence of the old drafted auto-attack patch in the deployed DLL. The reported regression passed user testing; additional scenarios below remain separate checks. No Workshop upload has been performed by the agent.

- [ ] Select **Self-defense only**, draft a ranged pawn with fire-at-will enabled and place a valid enemy in range/line of sight: vanilla automatic fire starts without requiring the enemy to attack first.
- [ ] Repeat with **Flee to safe area** selected: drafted combat remains vanilla and the pawn does not shelter automatically.
- [ ] Disable fire-at-will: automatic ranged fire respects that setting; explicit attack/move orders remain effective. Adjacent melee behavior matches vanilla.
- [ ] Repeat the berserk-prisoner scenario with a drafted colonist: vanilla combat handles attacks, without the mod filtering targets to a remembered aggressor.
- [ ] Undraft: selected doctrine resumes, with no remembered-aggressor pursuit across the transition. A new direct attack can trigger undrafted self-defense.
- [ ] Confirm escaping/rebelling slaves and mental-state pawns still do not enter shelter jobs; global alarm still leaves drafted combat under vanilla control.
- [ ] Save/reload an existing 1.0.12 save: selected doctrines remain and drafted automatic targeting is vanilla.

## Drafted self-defense regression (1.0.12, superseded by 1.0.13)

After the user's successful reported-case test, updated `About/Preview.png` to show only `1.7`, as requested. Visually checked the final 960 x 600 PNG (612,618 bytes), refreshed the ZIP and installed preview, and verified their SHA256 hashes match. Preserved the installed Workshop identity and backed up the prior preview in `dist/preview-backup-1.0.12/`. Packaging now rejects previews at or above 1,000,000 bytes; the rejection path was checked with a simulated oversized image. No Workshop upload has been performed.

Prepared `dist/DefensiveStances-1.0.12.zip`. Forced Release rebuild against cached RimWorld 1.6.4871 reference assemblies passed with zero warnings/errors; XML parsing, translations, DLL version 1.0.12.0 and ZIP/runtime file hashes passed. Verified the new `JobDriver_Wait.CheckForAutoAttack` Harmony target signature against both the 1.6 reference assembly and the installed game assembly. Installed the test package in `D:\SteamLibrary\steamapps\common\RimWorld\Mods\DefensiveStances` using `tools/package-release.ps1 -SkipBuild -CopyToMods`. There was no existing installation at that path to back up, and the game was not running. Installed files match the ZIP, DLL version is 1.0.12.0, and the existing repository Workshop ID was preserved. The user confirmed that the drafted colonist defends itself against the berserk prisoner. Additional regressions below remain separate checks; no Workshop upload has been performed by the agent. Final verification confirmed the installed mod, ZIP and repository runtime files match, with no development or unexpected files in the installed copy. This local version is ready for the user to upload to the existing Workshop item.

- [x] User confirmed the reported case: the drafted colonist retaliates against the berserk prisoner.

Mandatory reported-case test:

- [ ] Select **Self-defense only**, draft a colonist, place it next to a berserk prisoner and let the prisoner attack: the colonist retaliates in melee while remaining at its assigned position. Repeat unarmed and with a melee weapon.

Additional regressions:

- [ ] Before receiving a direct attack, the drafted pawn does not autonomously attack that prisoner or another nearby hostile.
- [ ] Ranged retaliation targets only the recent direct aggressor, from the current position with fire-at-will enabled; disabling fire-at-will blocks ranged retaliation but still allows adjacent melee retaliation.
- [ ] If the aggressor leaves melee reach or ranged line of sight/range, the pawn holds position without pursuing.
- [ ] Manual move and attack orders remain effective, including manual attacks against a different target.
- [ ] Downing the aggressor or ending its hostility stops retaliation; standing up later without a new attack does not restart the cleared incident.
- [ ] Undraft after receiving attacks while drafted: ordinary work resumes without chasing the remembered aggressor. A new attack after undrafting can trigger normal self-defense.
- [ ] Save/reload while holding a drafted position: only a valid recent direct aggressor can trigger retaliation.
- [ ] Vanilla **Attack**, **Ignore** and **Flee** behavior remains unchanged; escaping slaves and pawns in mental states remain outside automatic doctrines.

## Slave escape/rebellion regression (1.0.11)

- [x] User confirmed the slave escape/rebellion fix passes in-game testing (2026-11-02).

Prepared test ZIP `dist/DefensiveStances-1.0.11.zip`. Forced Release rebuild using the cached RimWorld 1.6.4871 reference assemblies passed with zero warnings/errors; XML parsing, translations and ZIP/runtime file hashes passed. Game API inspection confirmed `SlaveIsSecure` covers mental states, released/escaping slaves and lord-driven slave rebellions. User reported successful in-game tests of version 1.0.11 on 2026-11-02. Validated source is prepared for Git tag v1.0.11; no Workshop upload has been performed by the agent.

- [ ] With an enslaved pawn configured to **Flee to safe area**, reproduce its escape/rebellion and order colonists to attack it: the slave never switches to the mod's shelter job, including after repeated hits.
- [ ] Repeat with the global alarm active and with a slave already sheltered before the rebellion: its previous allowed area is restored and the alarm continues to shelter other controllable pawns.
- [ ] Save/reload during the rebellion: no shelter redirection or safe-area reachability warnings target the rebel.
- [ ] Subdue and recover/recapture the slave: its doctrine remains configured; normal sheltering resumes when it is back under player control and danger or the global alarm warrants it.
- [ ] Confirm ordinary slaves and colonists still shelter normally, while mental-state jobs retain control.

## RimWorld 1.7 unstable compatibility

Preparation for 1.0.10: XML parsing, version-to-content mappings and translations pass validation. Build succeeded without warnings or errors using cached RimWorld 1.6 reference assemblies from `C:\Users\diabl\.nuget\packages\krafs.rimworld.ref\1.6.4871\ref\net472`. Created `dist/DefensiveStances-1.0.10.zip` and installed runtime files in `D:\SteamLibrary\steamapps\common\RimWorld\Mods\DefensiveStances`. ZIP contents match the installed files; mod version 1.0.10, DLL version 1.0.10.0, both game-version mappings and Workshop ID 3736956609 were verified. User confirmed the rebuilt 1.0.10 package passed in-game testing on RimWorld 1.7 unstable on 2026-10-14. No Workshop upload was performed by the agent.

- [x] User reports that the existing mod works in-game on RimWorld 1.7 unstable.
- [x] User confirmed the installed 1.0.10 package passes in-game testing on RimWorld 1.7 unstable.
- [ ] Confirm startup and the same features on RimWorld 1.6 with the shared runtime assembly.

## Downed pawn shelter regression

- [x] User validated in-game on version 1.0.9: an unconscious pawn outside the safe area triggers a warning; extending the safe area to include the pawn stops the warning.
- [ ] With an unconscious pawn in a bed inside the safe area, enable the global alarm and wait through several warning intervals: no evacuation failure message or unreachable-safe-area alert appears for that pawn, and bed rest is preserved.
- [ ] With a downed pawn outside the safe area, enable the alarm: the failure message and persistent alert still identify that pawn.
- [ ] Rescue that pawn into a bed inside the safe area while the alarm remains active: the alert clears and repeated failure messages stop.
- [ ] Remove the downed pawn's cell from the safe area while the alarm is active: warnings resume; add it back and they stop.
- [ ] Once the pawn recovers outside shelter with the alarm still active, normal evacuation resumes.

## Self-defense downed-target regression

- [ ] When the recorded aggressor is downed, the pawn stops retaliating automatically and resumes ordinary work without alternating attack jobs.
- [ ] If the downed aggressor later stands up, no automatic retaliation resumes until a new direct attack occurs.

## Self-defense drafted-disengagement regression

- [ ] Put a pawn in **Self-defense only**, let an enemy attack it and confirm that the pawn retaliates.
- [ ] Draft the pawn, move it away and wait until the enemy stops pursuing it.
- [ ] Undraft the pawn: it resumes ordinary work and does not return to combat automatically.
- [ ] If the same enemy directly attacks again, retaliation starts again.
- [ ] Undrafting during a global emergency evacuation still sends the pawn to a reachable safe area.

## Safe-area assigned-zone regression

- [ ] Assign a pawn to a vanilla allowed area that excludes the configured safe area.
- [ ] Enable the global emergency alarm: the pawn reaches the safe area and does not loop back toward the vanilla allowed area.
- [ ] Add work, recreation or rest opportunities inside the safe area while the alarm is active: the pawn can use them instead of standing idle indefinitely.
- [ ] Disable the global emergency alarm: the pawn's previous vanilla allowed area is restored.
- [ ] Change a pawn's vanilla allowed area while the global emergency alarm is active: the new vanilla area is remembered and restored when the alarm ends.
- [ ] Verify that local **Flee to safe area** still allows player-forced jobs according to the pawn's real vanilla allowed area.
## Self-defense allowed-area regression

- [ ] Assign a **Self-defense only** pawn to a vanilla allowed area and place a hostile ranged attacker outside that area.
- [ ] With a melee-only or unarmed defender, let the outside attacker directly attack the pawn: the defender records the aggression but does not leave the vanilla allowed area to pursue in melee.
- [ ] Move the aggressor inside the pawn's vanilla allowed area while the self-defense incident is still recent: melee retaliation can start normally.
- [ ] Give the defender a ranged weapon and place the aggressor outside the vanilla allowed area but inside weapon range and line of sight: the defender may retaliate from its current position without crossing the area boundary.
- [ ] Put the ranged aggressor outside weapon range or behind cover that prevents shooting from the current position: the defender does not move outside the allowed area to obtain a firing position.
- [ ] Remove the pawn's vanilla allowed-area restriction: self-defense retaliation keeps the previously validated unrestricted behavior.
- [ ] Drafting the pawn still takes manual control and clears automatic self-defense aggression as previously validated.

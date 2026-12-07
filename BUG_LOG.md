# Bug Log / Fix Status

Date: 2026-12-06
Status: all functional defects fixed; crouch removed.

Verification:
- `dotnet build`: success.
- Unity batch-mode import/compile: exit 0.
- Gamepad playback and live audio output could not be hardware-tested in headless batch mode; both systems compile, and all eleven SFX resource folders were verified to load the expected clips.
- `GAME_VALIDATION_OK`: combat, stun, pause/resume, game over, result text, confirmations, menu focus, rebind conflicts, camera framing, crouch removal, interpolation, and sorting checks.
- `LAYOUTCHECK` passed: health bars stay inside the screen; pause key guide and buttons do not overlap; result text does not overlap the game-over instructions.

## Crouch Removal

Removed from:
- Input actions (`Player1`/`Player2` `Crouch` actions and bindings).
- Regenerated `GameControls.cs`.
- `GameInput`, `PlayerInputState`, `PlayerMovementBase`, `Player1Movement`, `Player2Movement`, `CharacterMotorBase`.
- Rebind menu and pause key guide (`BindingCatalog`).
- Scene CharacterController serialized fields, `OnCrouchEvent`, and both `Ceiling Check` objects.
- Legacy Input Manager axes `Crouch` / `Crouch2`.
- No `Crouch`/`Ceiling` references remain in runtime assets, scripts, or project input settings.

## Fixed Defects

### High

- **H-01 Stun timer never reset** — replaced with a victim-side stun timer set on every hit from that fighter's serialized `StunDuration`.
- **H-02 Unconditional opponent re-enable** — removed the old `UpdateStatusEffects` behavior. Attack and stun are explicit state flags; no fighter force-enables the other.
- **H-03 Pause/resume cleared locks** — pause now only disables components. Attack/stun state is retained, so resuming does not cancel an attack or hitstun.
- **H-04 Sliding during locks** — `CharacterMotorBase.StopHorizontal()` is called when an attack or hit starts and every FixedUpdate while locked. Horizontal velocity is cleared immediately.

### Medium

- **M-01 Stale attack facing** — facing is updated from input before an attack starts, so turn + fire in one frame attacks in the new direction.
- **M-02 Post-game-over damage** — attack events and damage application now check the timer's match-over state and ignore hits after Game Over.
- **M-03 Crouch bug** — resolved by removing crouch entirely.
- **M-04 Camera cropping at non-16:9 aspects** — `CameraFraming` now frames the arena closer (`3.1` half-width, `1.55` minimum half-height), so the camera no longer shows the left background edge.
- **Arena boundaries** — narrowed the collision walls to visible generated tree-trunk barriers, aligned the wall colliders to the visible inner edges, and prevented vertical walls from counting as grounded (no wall jumping out of the map).
- **M-05 Rebind conflicts** — conflicting bindings are rejected and restored to their previous value. The rebind overlay shows which action already owns the key. Gameplay conflicts are blocked; menu controls are disabled during play and selection is cleared, so UI action keys do not affect gameplay.
- **M-06 Menu keyboard/gamepad focus** — opening pause selects Continue (or Restart during Game Over); opening rebind selects the first control; resuming/game start clears selection. Menu navigation now works without a mouse.
- **M-08 No winner/draw result** — added `Result Text` to the Game Over screen; it shows `PLAYER 1 WINS`, `PLAYER 2 WINS`, or `DRAW`.
- **M-09 Attack-tail stuck state** — attack events now end at the clip end, `IsAttacking` blocks input until then, and `StartAttack` also checks the current Animator state.

### Low / UX / Visual

- **L-01 P2 health fill direction** — `Fill2` now uses `Right` fill origin.
- **L-02 Dead `Restart Instructions`** — removed the unused field and scene object.
- **L-03 State booleans** — replaced with a private `Phase` enum (`Start`, `Countdown`, `Playing`, `Paused`, `GameOver`) plus read-only state properties.
- **L-04 Countdown auto-restart after pause** — resuming from Start/Countdown returns to the start screen and requires Fire to be released before it can start again.
- **L-05 Continue during Game Over** — Continue is hidden when pausing on the Game Over screen; Restart/Exit/Rebind remain available.
- **L-06 Rebind menu Escape** — Escape cancels an active rebind and closes the rebind menu back to the pause menu.
- **L-07 No confirmations** — Restart, Exit, and Reset All are now two-step actions with a 3-second confirmation window and visible `Confirm?` label.
- **L-08 Rigidbody interpolation** — both players now use `Interpolate`.
- **L-09 Sprite sorting** — deterministic sorting order (Player 1 = 1, Player 2 = 0).
- **L-10 Multiple landing events** — `OnLandEvent` is now fired once per landing.
- **L-11 Inactive screen lookup** — timer uses an active/inactive scene-object lookup fallback, so inactive screens no longer become null.
- **L-12 Countdown timing** — now a true 3-second countdown using `CeilToInt`, with 3, 2, 1 each shown for a second.
- **L-13 Gamepad gameplay** — added fixed gamepad bindings: first connected gamepad controls Player 1, second controls Player 2 (left stick, south = jump, west = fire). Menus use the existing Input System UI navigation.
- **L-14 Audio** — added a pooled `GameAudio` player with Kenney CC0 SFX for jump, landing, footsteps, attack swing, hit, KO, UI click, countdown tick, confirm, and game over. Every shot gets randomized pitch and volume. The knife swing was replaced with a higher-quality Sonniss GDC whoosh; Player 2 now has a separate double-whoosh clip timed to the two-hit attack.
- **L-15 Rebind cosmetics** — single-space labels, unused `buttonBackground` removed, overlay identifies Player 1/Player 2, and rebind rows use the wider label field.

## UI Responsive Fixes (previous pass, still active)

- `CanvasScaler` uses `Expand` so text/UI scale consistently across aspect ratios.
- Health bars anchored to top-left/top-right with normalized sizes and no nested double scaling.
- Health-bar icons kept inside the screen.
- Pause menu split into key-guide (top) and buttons (bottom) regions.
- Pause button fonts and key-guide header heights fit their boxes.
- Rebind-row labels fit their text boxes.

## Remaining Feature Gap (not a functional defect)

- **M-07 Jump/fall animation states** — no jump or fall sprite clips exist. Crouch was removed; dedicated jump/fall art is still required for distinct states.

Audio is now implemented from Kenney CC0 packs plus one Sonniss GDC whoosh for
the attack swing. Source/license tracking is in
`Assets/ThirdPartyNotices/KenneyAudio.txt` and
`Assets/ThirdPartyNotices/SonnissAudio.txt`. No music was added.

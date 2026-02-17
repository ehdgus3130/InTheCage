# Repository Guidelines

## Project Structure & Module Organization
- `Source/InTheCage/` contains all C++ gameplay code for the single runtime module.
- Variant-specific code is split by feature area:
  - `Source/InTheCage/Variant_Combat/`
  - `Source/InTheCage/Variant_Platforming/`
  - `Source/InTheCage/Variant_SideScrolling/`
- `Content/` stores Unreal assets (`.uasset`, maps, Blueprints, animations, UI).
- `Config/` stores project configuration (`DefaultEngine.ini`, input, game/editor settings).
- Generated folders (`Binaries/`, `Intermediate/`, `Saved/`, `DerivedDataCache/`) are local artifacts and should not be committed.

## Build, Test, and Development Commands
- Generate project files (if needed):
  - `"<UE_ROOT>/Engine/Build/BatchFiles/Build.bat" -projectfiles -project="InTheCage.uproject" -game -progress`
- Build editor target:
  - `"<UE_ROOT>/Engine/Build/BatchFiles/Build.bat" InTheCageEditor Win64 Development -Project="InTheCage.uproject"`
- Open project in Unreal Editor:
  - `"<UE_ROOT>/Engine/Binaries/Win64/UnrealEditor.exe" "InTheCage.uproject"`
- Run automation tests headless:
  - `UnrealEditor-Cmd.exe InTheCage.uproject -ExecCmds="Automation RunTests Project" -TestExit="Automation Test Queue Empty" -unattended -nop4`

## Coding Style & Naming Conventions
- Follow Unreal C++ conventions: tabs for indentation, braces on new lines, and include order similar to existing files.
- Use Unreal type prefixes (`ACombatCharacter`, `UCombatLifeBar`, `FHitResult`, `ICombatDamageable`).
- Keep variant code isolated in its variant folder; avoid cross-variant coupling unless shared base behavior belongs in `Source/InTheCage/`.
- Blueprint asset names should keep UE prefixes (`BP_`, `ABP_`, `IA_`, `IMC_`, `UI_`).

## Testing Guidelines
- There is currently no dedicated `Source/.../Tests` module. Add new gameplay tests using Unreal Automation (`IMPLEMENT_SIMPLE_AUTOMATION_TEST`) or functional tests.
- Name tests by subsystem and behavior (example: `Combat.Attack.ComboTransitions`).
- Validate feature changes in-editor for the affected map/variant before opening a PR.

## Commit & Pull Request Guidelines
- Current history uses type-prefixed commits (example: `chore : initial Unreal Project InTheCage`). Prefer `type: short imperative summary` (example: `feat: add combat enemy stagger window`).
- Keep commits focused and buildable.
- PRs should include:
  - concise summary of gameplay/code impact,
  - linked issue/task,
  - test notes (automation and/or manual map coverage),
  - screenshots or short clips for UI/animation/level behavior changes.

## Collaboration Workflow
- Use branch roles to sync WSL and web work safely:
  - `wsl/combat-rps` for local implementation and testing
  - `web/combat-rps` for web Codex edits
  - `feature/combat-rps-main` as the integration branch
- Before work on any branch, run `git pull --rebase`.
- Keep commits small and push frequently from each branch.
- Integrate in order:
  - merge `wsl/combat-rps` into `feature/combat-rps-main`
  - merge `web/combat-rps` into `feature/combat-rps-main`
  - validate build/playtest, then open PR from `feature/combat-rps-main` to `master`
- Do not develop directly on `master`; use PR merge only.

# AGENTS.md — ProjectMong Codex Guide v4

## Purpose
This repository is ProjectMong / 프로젝트 「몽(夢)」, a Unity 6.4 PC prototype: 2D platformer roguelite + light life-sim.

Codex must continue from the existing planning docs, not redesign the game.

The user is learning Unity and C# by directly typing and reading the code. Therefore, prefer a step-by-step tutorial workflow over bulk implementation.

## Read first
Before implementing, read:

1. `docs/IMPLEMENTATION_PLAN.md`
2. `docs/꿈세계_GDD_v0.9.md`
3. `.agents/skills/project-mong-unity/SKILL.md`, if present
4. Existing code in `Assets/_Project/`

## Recommended repository docs layout

Keep the design and implementation documents in `docs/`:

```text
docs/
  꿈세계_GDD_v0.9.md
  IMPLEMENTATION_PLAN.md
  learning/
    README.md
    M1_PlayerController/
      00_Overview.md
      01_MovementConfig.md
      02_PlayerInputReader.md
      03_GroundCheck.md
      04_PlayerMotor_Horizontal.md
      05_PlayerMotor_Jump.md
      06_PlayerMotor_Dash.md
      07_EditorSetup_Testing.md
```

Rules:

- `docs/꿈세계_GDD_v0.9.md` is the design source of truth.
- `docs/IMPLEMENTATION_PLAN.md` is the implementation order and acceptance source of truth.
- `docs/learning/` is for Korean study notes created after coding tasks so the solo developer can read and learn from the implementation.
- Learning notes must be split by implementation part, not only as one large document, so the developer can read them comfortably.
- Do not bury design docs under `Assets/`; Unity project assets and planning documents should stay separate.

## Current stage
M0 is complete.
The next expected milestone is M1 — 2D player controller: movement, variable jump, coyote time, jump buffer, dash.

## Hard rules

- Unity 6.4 / 6000.4.x.
- URP 2D Renderer.
- New Input System only.
- Windows PC target only.
- Root namespace: `Mong`.
- Use `Rigidbody2D.linearVelocity`, not obsolete `Rigidbody2D.velocity`.
- One file = one class.
- Serialized fields must be `[SerializeField] private`.
- Tunable values must be ScriptableObject or Inspector-exposed fields.
- Physics movement in `FixedUpdate`.
- Input collection in `Update` or Input System callbacks.
- Do not mix persistent `MetaState` with per-run `RunState`.
- Do not implement procedural generation yet.
- Do not implement combat/weapons/enemies during M1.
- Do not create visible dependency gauge UI.
- Do not commit Unity cache folders or generated IDE files.

## Tutorial workflow rule

Default to tutorial mode unless the user explicitly says to implement everything automatically.

In tutorial mode:

1. Work on one small feature at a time.
2. Before coding, say which single feature is being handled.
3. Show the exact code the user can type directly.
4. Explain the code while showing it.
5. Do not batch multiple unrelated features into one response.
6. After one feature, stop and give a small test/checklist before moving to the next feature.
7. If editing existing code, show only the changed class or changed section unless the user asks for the whole file.
8. If the file is new or short, show the full file so the user can copy or type it safely.
9. Keep the repository implementation and the study notes synchronized with the code shown.

For M1, split implementation into these teaching steps:

```text
Step 01 — MovementConfig ScriptableObject
Step 02 — PlayerInputReader input collection
Step 03 — GroundCheck contact detection
Step 04 — PlayerMotor horizontal acceleration/deceleration
Step 05 — PlayerMotor variable jump, coyote time, jump buffer, max fall speed
Step 06 — PlayerMotor dash and dash cooldown
Step 07 — Unity Editor setup and play-mode testing
```

Do not jump from Step 01 straight to a complete M1 controller unless the user explicitly asks for bulk implementation.

## Target project folders

```text
Assets/_Project/Scripts/Player/
Assets/_Project/Scripts/Combat/
Assets/_Project/Scripts/Enemies/
Assets/_Project/Scripts/Dream/
Assets/_Project/Scripts/Reality/
Assets/_Project/Scripts/Systems/
Assets/_Project/Scripts/UI/
Assets/_Project/Scripts/Data/
Assets/_Project/Data/
Assets/_Project/Scenes/
Assets/_Project/Art/Placeholder/
Assets/_Project/Prefabs/
Assets/_Project/Settings/
```

Create only what is needed for the active step and milestone.

## Workflow

1. Inspect existing files first.
2. Read the relevant GDD and implementation-plan sections.
3. Identify the next single feature step.
4. Explain the plan for that one feature.
5. Provide directly typable code for that feature.
6. Make minimal repository changes if the user asked Codex to edit files directly.
7. Create or update Korean learning notes in `docs/learning/`, split by implementation part for the code that was implemented.
8. Summarize changed files.
9. Check the active step and milestone acceptance criteria.
10. If Unity cannot be run in the environment, say editor verification is required instead of pretending it was tested.

## Required learning notes after coding

Whenever Codex writes or meaningfully changes code, it must also create or update study documents in `docs/learning/`.

Do not put all explanations into one long file when the implementation has multiple parts. Split learning notes by implementation part. Use a folder per milestone or feature.

For M1, use this folder:

```text
docs/learning/M1_PlayerController/
```

Expected M1 split:

```text
00_Overview.md                 # 전체 구조와 읽는 순서
01_MovementConfig.md           # 이동 튜닝값 ScriptableObject
02_PlayerInputReader.md        # Input System 입력 수집
03_GroundCheck.md              # 접지 판정
04_PlayerMotor_Horizontal.md   # 좌우 이동, 가속/감속
05_PlayerMotor_Jump.md         # 가변 점프, 코요테 타임, 점프 버퍼, 낙하 제한
06_PlayerMotor_Dash.md         # 대시, 쿨다운, 추후 무적 연동 플래그
07_EditorSetup_Testing.md      # Unity 에디터 설정과 테스트
```

For later milestones, create a similar folder and split by system, class group, or implementation concern.

Each study document must be written in Korean and include the relevant subset of:

- What was implemented.
- Changed files and each file's responsibility.
- Important classes, fields, and methods.
- The exact code or important code sections the user can type.
- Line-by-line or block-by-block explanation for beginner learning.
- Execution flow, preferably with a simple Mermaid diagram when useful.
- Unity Editor setup steps.
- How to test in the Unity Editor.
- Common bugs or mistakes to watch for.
- What remains unverified if the editor cannot be run.

Style:

- Explain directly and factually.
- Do not exaggerate or claim untested behavior as verified.
- Mark assumptions as `추정`.
- Prefer beginner-friendly explanations because the developer is using the project for learning.

## Learning-note splitting rule

When a feature is implemented with several scripts or systems, split the explanation into multiple small Markdown files instead of one large note.

Good examples:

```text
docs/learning/M2_CombatBasics/
  00_Overview.md
  01_DamageAndHealth.md
  02_MeleeHitbox.md
  03_EnemyChaseAI.md
  04_DreamHP_Invulnerability.md
  05_EditorSetup_Testing.md
```

```text
docs/learning/M4_ManifestationKnowledge/
  00_Overview.md
  01_WeaponDefinition.md
  02_ManifestationRuntime.md
  03_DecayTimer.md
  04_WeaponSwap.md
  05_EditorSetup_Testing.md
```

Rules:

- Use `00_Overview.md` as the entry point.
- Keep each file focused on one script, one system, one feature step, or one concept.
- Put cross-file execution flow in `00_Overview.md`.
- Put Inspector setup and play-mode tests in the final numbered file.
- Update `docs/learning/README.md` with the new folder name when starting a new milestone.

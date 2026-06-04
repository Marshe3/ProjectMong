# Codex M1 Start Prompt v4 — ProjectMong Step-by-Step Tutorial Mode

Use the `project-mong-unity` skill.

Continue ProjectMong from M0 into M1, but do **not** implement the whole M1 controller at once.

I am learning Unity/C# and want to type the code myself. Work in tutorial mode:

1. One small feature at a time.
2. Show the exact code I can type.
3. Explain the code while teaching.
4. Create or update the matching Korean study note.
5. Stop after the current step and give me a small checklist.

Read first:

- `AGENTS.md`
- `docs/IMPLEMENTATION_PLAN.md`
- `docs/꿈세계_GDD_v0.9.md`
- `.agents/skills/project-mong-unity/SKILL.md`

Current task:

Start M1 with **Step 01 only — MovementConfig ScriptableObject**.

Create or explain this file only:

```text
Assets/_Project/Scripts/Data/MovementConfig.cs
```

Requirements for Step 01:

- Namespace: `Mong.Data`
- Use `ScriptableObject`
- Use `[CreateAssetMenu]`
- Use `[SerializeField] private` fields
- Expose safe public properties
- Include movement tunables for:
  - move speed
  - acceleration
  - deceleration
  - jump force
  - max fall speed
  - coyote time
  - jump buffer time
  - dash speed
  - dash duration
  - dash cooldown
  - dash invulnerability bool for later M2 integration
- Do not create `PlayerInputReader`, `GroundCheck`, or `PlayerMotor` yet.
- Do not implement combat, enemies, weapons, UI, rooms, or dream/reality loop.

Also create or update this study document:

```text
docs/learning/M1_PlayerController/01_MovementConfig.md
```

The study document must explain in Korean:

1. What `MovementConfig` does.
2. The full code I can type.
3. Why it uses `ScriptableObject`.
4. Why fields are `[SerializeField] private` with public properties.
5. What each tuning value means.
6. How to create the asset in Unity Editor.
7. What cannot be fully tested until later steps.

After Step 01, stop and report in Korean:

1. Changed/created files.
2. The code I should type.
3. The explanation summary.
4. A small Step 01 checklist.
5. The next step name: `Step 02 — PlayerInputReader`, but do not implement it yet.

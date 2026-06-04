# M1_PlayerController — Overview

## 읽는 순서

1. `01_MovementConfig.md`
2. `02_PlayerInputReader.md`
3. `03_GroundCheck.md`
4. `04_PlayerMotor_Horizontal.md`
5. `05_PlayerMotor_Jump.md`
6. `06_PlayerMotor_Dash.md`
7. `07_EditorSetup_Testing.md`

학원이나 새 대화에서 이어서 진행할 때는 `99_ContinuePrompt.md`의 프롬프트를 사용한다.

## 학습 방식

M1은 한 번에 완성하지 않는다. 아래 순서로 한 기능씩 만든다.

```text
MovementConfig → PlayerInputReader → GroundCheck → Horizontal Movement → Jump → Dash → Editor Setup/Test
```

## 원칙

- 코드는 직접 따라칠 수 있게 문서에 남긴다.
- 각 문서는 한 구현 파트만 설명한다.
- Unity Editor에서 테스트하지 못한 내용은 검증하지 못했다고 표시한다.

## 현재 진행 상태

2026-06-05 기준으로 Step 03 `GroundCheck`까지 진행했다.

- Step 01 `MovementConfig`: 코드 작성 완료, 학습 문서 작성 완료.
- Step 02 `PlayerInputReader`: 코드 작성 완료, 학습 문서 작성 완료.
- Step 03 `GroundCheck`: 코드 작성 완료, 학습 문서 작성 완료.
- Unity Editor에서는 테스트용 Player와 Ground를 배치하기 시작했다.
- 현재 확인된 이슈: Player에 `SpriteRenderer`가 없으면 Play/Game 뷰에서 실제 모습이 보이지 않고, Collider/Gizmo만 보일 수 있다.

다음에 이어서 할 일:

1. Player가 Game 뷰에서 보이도록 `SpriteRenderer` 또는 2D Sprite를 붙인다.
2. Main Camera가 Player와 Ground를 보고 있는지 확인한다.
3. `GroundCheck`의 검사 원이 발밑에 맞는지 확인한다.
4. 문제가 없으면 Step 04 `PlayerMotor` 수평 이동으로 넘어간다.

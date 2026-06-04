# 99_ContinuePrompt

아래 프롬프트는 다른 자리나 새 대화에서 ProjectMong M1을 이어서 진행할 때 사용한다.

## 이어가기 프롬프트

```text
ProjectMong 이어서 진행하자.

반드시 먼저 아래 문서를 읽어줘.

1. AGENTS.md
2. docs/IMPLEMENTATION_PLAN.md
3. docs/learning/M1_PlayerController/00_Overview.md
4. docs/learning/M1_PlayerController/01_MovementConfig.md
5. docs/learning/M1_PlayerController/02_PlayerInputReader.md
6. docs/learning/M1_PlayerController/03_GroundCheck.md
7. Assets/_Project/Scripts/Data/MovementConfig.cs
8. Assets/_Project/Scripts/Player/PlayerInputReader.cs
9. Assets/_Project/Scripts/Player/GroundCheck.cs

현재 진행 상태:

- M0은 완료.
- M1 Step 01 MovementConfig 완료.
- M1 Step 02 PlayerInputReader 완료.
- M1 Step 03 GroundCheck 코드 작성 완료.
- GroundCheck.cs는 Physics2D.OverlapCircle(CheckPosition, checkRadius, groundLayers.value)를 사용한다.
- Step 03 학습 문서도 업데이트되어 있다.
- Unity Editor에서 테스트용 Player와 Ground를 배치하는 중이었다.
- Player가 Play/Game 뷰에서 안 보이는 문제가 있었고, 원인은 Player에 SpriteRenderer/Sprite가 없기 때문일 가능성이 높다.

먼저 해야 할 일:

1. Step 03 Unity 테스트를 마저 도와줘.
2. Player에 SpriteRenderer 또는 2D Sprite가 붙어 있는지 확인하는 방법을 안내해줘.
3. Main Camera가 Player와 Ground를 보고 있는지 확인하는 방법을 안내해줘.
4. GroundCheck 검사 원이 발밑에 맞는지 확인하는 체크리스트를 줘.

중요한 진행 방식:

- 튜토리얼 모드로 진행해줘.
- 나는 파일 생성과 코드를 직접 타이핑할 거야.
- 한 번에 여러 기능을 구현하지 말고, 한 단계씩 진행해줘.
- Step 03 테스트가 충분히 끝난 뒤에만 Step 04 — PlayerMotor horizontal acceleration/deceleration으로 넘어가자.
- Step 04로 넘어가면 PlayerMotor 수평 이동만 다루고, 점프와 대시는 아직 구현하지 마.
- 코드 작성이 끝난 스텝은 docs/learning/M1_PlayerController/ 안의 해당 학습 문서를 업데이트해줘.
```

## 다음 단계 이름

Step 03 테스트가 끝나면 다음은 다음 단계다.

```text
Step 04 — PlayerMotor horizontal acceleration/deceleration
```

Step 04에서 만들 파일:

```text
Assets/_Project/Scripts/Player/PlayerMotor.cs
```

Step 04의 범위:

- `Rigidbody2D.linearVelocity` 사용.
- `PlayerInputReader.MoveInput.x` 읽기.
- `MovementConfig.MoveSpeed`, `Acceleration`, `Deceleration` 사용.
- 물리 이동은 `FixedUpdate`에서 처리.
- 점프, 코요테 타임, 점프 버퍼, 대시는 아직 구현하지 않음.

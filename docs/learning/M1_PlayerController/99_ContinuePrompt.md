# 99_ContinuePrompt

아래 프롬프트는 다른 자리나 새 대화에서 ProjectMong M1을 이어서 진행할 때 사용한다.

## Git으로 집에서 이어가기

학원 PC에서 작업을 마치기 전에 변경사항을 커밋하고 푸시한다.

```powershell
git status
git add Assets/_Project/Scripts/Data/MovementConfig.cs Assets/_Project/Scripts/Player docs/learning/M1_PlayerController/03_GroundCheck.md docs/learning/M1_PlayerController/99_ContinuePrompt.md
git commit -m "feat: continue M1 player controller setup"
git push origin main
```

집 PC에서는 이미 클론된 프로젝트가 있으면 다음처럼 받는다.

```powershell
cd C:\UnityProject\ProjectMong
git pull origin main
```

처음 받는 경우에는 다음처럼 클론한다.

```powershell
cd C:\UnityProject
git clone https://github.com/Marshe3/ProjectMong.git
cd ProjectMong
```

주의:

- `Library/`, `Temp/`, `Logs/` 같은 Unity 캐시 폴더는 커밋하지 않는다.
- `Assets/Map/TestMap.unity` 같은 씬 변경은 Unity Editor 배치 상태를 보존하려면 함께 커밋해야 한다.
- 집에서 Unity를 열면 메타/캐시가 다시 생성될 수 있다.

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
7. docs/learning/M1_PlayerController/04_PlayerMotor_Horizontal.md
8. docs/learning/M1_PlayerController/99_ContinuePrompt.md
9. Assets/_Project/Scripts/Data/MovementConfig.cs
10. Assets/_Project/Scripts/Player/PlayerInputReader.cs
11. Assets/_Project/Scripts/Player/GroundCheck.cs
12. Assets/_Project/Scripts/Player/PlayerMotor.cs

현재 진행 상태:

- M0은 완료.
- M1 Step 01 MovementConfig 완료.
- M1 Step 02 PlayerInputReader 완료.
- M1 Step 03 GroundCheck 코드 작성 완료 및 Unity 테스트 통과.
- GroundCheck.cs는 Physics2D.OverlapCircle(CheckPosition, checkRadius, groundLayers.value)를 사용한다.
- Step 03 학습 문서도 업데이트되어 있다.
- Unity Editor에서 테스트용 Player와 Ground를 배치했다.
- Player에 필요한 렌더링/물리 컴포넌트가 있고, Game 뷰에서 보이며, 중력 영향을 받고, Ground와 접촉되는 것을 확인했다.
- GroundCheck 검사 원도 발밑에서 바닥과 닿는 상태로 확인했다.
- M1 Step 04 PlayerMotor horizontal movement를 진행 중이다.
- PlayerMotor.cs 파일은 생성했고, Rigidbody2D / PlayerInputReader / MovementConfig 참조 필드와 Reset(), FixedUpdate() 수평 이동 코드까지 작성했다.
- MovementConfig.cs에는 각 튜닝값이 무슨 용도인지 주석을 추가했다.

먼저 해야 할 일:

1. Step 04-6부터 이어서 진행해줘.
2. Player GameObject에 PlayerMotor가 붙어 있는지 확인하는 체크리스트를 줘.
3. PlayerMotor의 Body, Input Reader, Movement Config Inspector 참조 연결을 확인하게 도와줘.
4. Rigidbody2D 설정이 M1 수평 이동 테스트에 맞는지 확인해줘.
5. PlayerInputReader의 Move 입력이 실제로 들어오는지 확인하는 방법을 안내해줘.
6. Play Mode에서 좌우 이동이 되는지 테스트하고, 움직임이 너무 튀거나 안 움직이면 원인을 하나씩 좁혀줘.

중요한 진행 방식:

- 튜토리얼 모드로 진행해줘.
- 나는 파일 생성과 코드를 직접 타이핑할 거야.
- 한 번에 여러 기능을 구현하지 말고, 한 단계씩 진행해줘.
- 사소한 공백, 들여쓰기, 명백한 오타는 검토 중 Codex가 직접 고쳐도 된다.
- 주석 문구는 내가 공부용으로 바꿀 수 있으니, 동작을 잘못 설명하는 경우가 아니면 엄격하게 검사하지 마.
- Step 04에서는 PlayerMotor 수평 이동만 다루고, 점프와 대시는 아직 구현하지 마.
- Step 04 테스트가 끝난 뒤에만 Step 05 — PlayerMotor jump로 넘어가자.
- 코드 작성이 끝난 스텝은 docs/learning/M1_PlayerController/ 안의 해당 학습 문서를 업데이트해줘.
```

## 다음 단계 이름

현재 이어서 할 단계는 다음이다.

```text
Step 04-6 — PlayerMotor Inspector 연결 및 수평 이동 테스트
```

현재 Step 04 파일:

```text
Assets/_Project/Scripts/Player/PlayerMotor.cs
```

Step 04의 범위:

- `Rigidbody2D.linearVelocity` 사용.
- `PlayerInputReader.MoveInput.x` 읽기.
- `MovementConfig.MoveSpeed`, `Acceleration`, `Deceleration` 사용.
- 물리 이동은 `FixedUpdate`에서 처리.
- 점프, 코요테 타임, 점프 버퍼, 대시는 아직 구현하지 않음.

## 현재 PlayerMotor 코드 요약

현재 `PlayerMotor`는 다음 흐름으로 동작한다.

```text
MoveInput.x 읽기
→ 목표 수평 속도 계산
→ 현재 linearVelocity.x와 목표 속도의 차이 계산
→ 입력이 있으면 Acceleration, 없으면 Deceleration 사용
→ Rigidbody2D.linearVelocity.x 갱신
```

아직 구현하지 않은 것:

- 점프
- 가변 점프
- 코요테 타임
- 점프 버퍼
- 낙하 속도 제한
- 대시

## 집에서 첫 확인 체크리스트

Unity Editor를 열고 다음 순서로 확인한다.

1. Console에 C# 컴파일 에러가 없는지 확인한다.
2. `Player` GameObject에 `PlayerMotor` 컴포넌트가 붙어 있는지 확인한다.
3. `PlayerMotor > Body`에 Player의 `Rigidbody2D`가 연결되어 있는지 확인한다.
4. `PlayerMotor > Input Reader`에 Player의 `PlayerInputReader`가 연결되어 있는지 확인한다.
5. `PlayerMotor > Movement Config`에 `DefaultMovementConfig` 같은 `MovementConfig` 에셋이 연결되어 있는지 확인한다.
6. `PlayerInput`의 Move 액션이 `PlayerInputReader.OnMove`로 연결되어 있는지 확인한다.
7. Play Mode에서 A/D 또는 방향키를 눌러 좌우 이동이 되는지 확인한다.

문제가 생기면 다음 순서로 좁힌다.

1. Console 에러.
2. Inspector 참조 누락.
3. Input Actions 연결 누락.
4. Rigidbody2D 설정 문제.
5. MovementConfig 수치가 0이거나 너무 작은 문제.

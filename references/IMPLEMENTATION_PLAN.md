# IMPLEMENTATION PLAN — 프로젝트 「몽(夢)」

**대상:** 1스테이지 수직 슬라이스 프로토타입
**설계 출처:** `docs/꿈세계_GDD.md` (v0.9) — 본 문서는 그 GDD의 *기술/구현* 레이어다.
**전제:** M0(Unity 6.4 / Universal 2D / Git+LFS / VS Code) 완료.

> 모든 수치는 GDD와 동일하게 **[튜닝값]** — ScriptableObject/인스펙터로 노출, 테스트하며 조정.

---

## 1. 폴더 구조 (Assets/)

```
Assets/
  _Project/                 # 우리 작업물 (언더스코어로 최상단 정렬, 패키지와 분리)
    Scripts/
      Player/               # 캐릭터 컨트롤러, 입력
      Combat/               # 무기, 히트박스, 발현, 감쇠 타이머
      Enemies/              # 적 AI
      Dream/                # 꿈 런: 방, 방 전환, 지속시간, 꿈HP, 보상
      Reality/              # 현실 허브: 턴, 행동 노드, 붕괴, 약속
      Systems/              # GameManager, MetaState, RunState, 저장, 통화
      UI/                   # HUD(체력 게이지, 타이머, 통화, 슬롯)
      Data/                 # ScriptableObject 정의 클래스
    Data/                   # SO 에셋 인스턴스(.asset) — 무기/능력/적/설정
    Scenes/                 # Reality.unity, Dream.unity, Bootstrap.unity
    Art/Placeholder/        # 단색 스프라이트 등 임시 에셋
    Prefabs/
    Settings/               # URP 렌더 에셋, Input Actions
```

---

## 2. 핵심 데이터 모델

### 2.1 ScriptableObject 정의 (Mong.Data)
- **`MovementConfig`** — moveSpeed, accel, decel, jumpForce, maxFallSpeed, coyoteTime, jumpBufferTime, dashSpeed, dashDuration, dashCooldown, dashInvuln(bool).
- **`WeaponDefinition`** — id, displayName, source(Everyday/Learned/Alien), category(Melee/Ranged/Magic), themeTag(enum), startKnowledge, ceilingTier, 단계별 배열{ tier, decaySeconds, powerPercent }, t3UniqueEffect(ref).
- **`AbilityDefinition`** — id, name, kind(Active/Passive), themeTag, effect 파라미터.
- **`EnemyDefinition`** — id, maxHP, contactDamage, moveSpeed, behavior(enum).
- **`ThemeTag`** (enum) — 프로토는 Impact·Fire·Bleed 정도.

### 2.2 런타임 상태 (Mong.Systems) — *SO 아님*
- **`MetaState`** (직렬화/저장):
  `Dictionary<weaponId, {knowledge, mastery}>`, `unlockedWeapons`, `beddingLevel`, `dependency`, `affinityReal`, `affinityDream`, `money`, `knowledge`.
- **`RunState`** (인메모리, 런 시작 시 생성·기상 시 폐기):
  `loadout(무기2)`, `abilitiesThisRun`, `passivesThisRun`, `shards(몽편)`, `dreamHP`, `durationGauge`, `manifestedTemp`.
- **저장:** 프로토는 JSON 직렬화(`MetaState`만). 런 데이터는 저장하지 않는다.

---

## 3. 마일스톤 빌드 순서

각 마일스톤은 **완료 기준(Acceptance)**을 만족해야 다음으로 넘어간다. 순서는 "조작감 → 전투 → 공간 → 시스템 → 루프"로, 재미의 핵심부터 검증한다.

### M1 — 2D 캐릭터 컨트롤러  ← **지금 여기**
이동/점프/대시. 플랫포머는 움직이는 느낌이 8할. (상세 스펙 §4)
**완료 기준:** 플레이스홀더 캡슐이 좌우 이동·가변 점프·대시로 움직이고, 모든 수치가 인스펙터에서 조정되며, 프레임레이트와 무관하게 일관된 물리.

### M2 — 전투 기초
근접(배트) 공격 히트박스 + 적 1종(단순 추격 AI) + 꿈 HP/피격·무적시간.
**완료 기준:** 배트로 적을 때려 처치, 적 접촉 시 꿈 HP 감소, 꿈 HP 0이면 사망 처리(임시 로그).

### M3 — 방 & 전환
손배치 방 1~2개 + 출구로 방 전환 + 시작/전투/보스 최소 연결.
**완료 기준:** 방을 클리어하고 출구로 다음 방에 진입, 방 사이 **탈출** 가능.

### M4 — 발현 & 이해도
무기 발현 + 감쇠 타이머(T0~T3) + 무기 2종(배트 근접 + 원거리). 친숙도 시작 이해도.
**완료 기준:** 이해도 낮은 무기는 감쇠 타이머 후 소멸, 높은 무기는 안정 유지. 무기 스왑 동작. 수치는 `WeaponDefinition`에서.

### M5 — 현실 허브
4턴, 행동 노드(알바·공부·운동·휴식·취침), 체력 게이지, 통화 3종(지식·돈·몽편) 정산.
**완료 기준:** 4턴 소비 후 취침으로 런 시작, 행동이 체력·돈·지식을 변동, 공부가 무기 이해도(메타)를 올림.

### M6 — 루프 완성
취침→꿈→기상→정산→재진입 1회전. 탈출 vs 사망(현실 체력 −) 페널티. 침구 1단계(지속시간↑). 의존 환경 신호 1종(방 상태 변화).
**완료 기준:** GDD §9의 "코어 루프 1회전 완결" 충족. **강화 0·T1 무기로 1스테이지 클리어 가능**한지 검증.

### M7 — (스트레치) 조합 레이어
능력 1~2종(스테이지 ramp) + 패시브 1~2 + 공명 1세트 데모.
**완료 기준:** 같은 테마 패시브 N개 정렬 시 세트 보너스 발현.

---

## 4. M1 상세 스펙 (지금 작업 — Claude Code에 그대로 전달 가능)

**목표:** 조작감 좋은 2D 캐릭터 컨트롤러. 플레이스홀더 캡슐로 시작.

**구성요소**
- `Player` 프리팹: `Rigidbody2D`(Body Type = **Dynamic**, gravity), `CapsuleCollider2D`, 단색 스프라이트(32 PPU 기준).
- 입력: 새 **Input System**. `InputActions` 에셋에 `Move`(Vector2)·`Jump`(Button)·`Dash`(Button) 액션. 키보드 + 게임패드 둘 다 바인딩.
- 수치는 전부 **`MovementConfig`(ScriptableObject)** 또는 `[SerializeField]`로 노출.

**스크립트 (Mong.Player)**
- `PlayerInputReader` — Input System 콜백을 읽어 입력 상태 보관(Update).
- `PlayerMotor` — 물리 이동 처리(FixedUpdate). `Rigidbody2D.linearVelocity` 사용.
- `GroundCheck` — 발밑 OverlapCircle/Raycast로 접지 판정 + 레이어마스크.

**이동 디테일 (조작감 핵심)**
- 수평: 목표 속도까지 `accel`로 가속, 입력 없으면 `decel`로 감속(즉시 정지 X).
- 점프: **가변 높이** — 점프 버튼 떼면 상승 속도 컷. `jumpForce`로 발동.
- **Coyote time** — 발판 떠난 뒤 `coyoteTime`(예 0.1s) 동안 점프 허용.
- **Jump buffer** — 착지 직전 `jumpBufferTime`(예 0.1s) 내 입력은 착지 시 발동.
- 낙하: `maxFallSpeed`로 종단속도 클램프.
- **대시:** 바라보는 방향으로 `dashSpeed`·`dashDuration` 버스트 + `dashCooldown`. `dashInvuln`이 true면 그동안 무적 플래그(M2의 피격과 연동 예정).

**완료 기준 (Acceptance)**
1. 캡슐이 좌우로 가감속 있게 움직인다.
2. 점프가 가변 높이 + coyote + buffer로 "기분 좋게" 작동한다.
3. 대시가 쿨다운과 함께 작동한다.
4. `MovementConfig`의 모든 값이 인스펙터에서 즉시 조정된다.
5. 물리는 `FixedUpdate`에서 처리되어 프레임레이트와 무관하다.

**하지 말 것**
- `Rigidbody2D.velocity`(폐기) 사용 금지 → `linearVelocity`.
- 수치 하드코딩 금지(전부 노출).
- 적·무기·애니메이션은 M1 범위 밖(다음 마일스톤).

---

## 5. 진행 규칙
- 새 마일스톤 착수 시: 먼저 짧은 구현 계획을 제시 → 승인 후 코딩.
- 마일스톤 종료 시: 완료 기준 자가 점검 + `CLAUDE.md`의 "현재 작업 단계"를 다음 M으로 갱신 제안.
- GDD/플랜과 충돌하는 설계 판단이 필요하면 임의 진행 금지, 질문할 것.

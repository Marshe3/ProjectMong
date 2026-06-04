# CLAUDE.md — 프로젝트 「몽(夢)」 (ProjectMong)

> 이 파일은 Claude Code가 매 세션 자동으로 읽는 상시 컨텍스트다. 얇게 유지한다(200줄 미만).
> 설계의 "무엇을"은 `docs/꿈세계_GDD.md`, 구현의 "어떻게"는 `docs/IMPLEMENTATION_PLAN.md` 참조.
> **상세가 필요하면 그 두 문서를 직접 열어 읽어라.** (토큰 절약을 위해 여기에 본문을 import하지 않는다.)

## 한 줄 정의
잠들면 꿈세계(2D 플랫포머 로그라이트)를 모험하고, 현실에서 쌓은 지식이 꿈에서의 힘이 되는 게임. PC/Steam 타깃. 솔로 개발 + 학습 목적.

## 기술 스택 (고정)
- **엔진:** Unity 6.4 (6000.4.x)
- **렌더:** Universal Render Pipeline — **2D Renderer** (Universal 2D 템플릿)
- **언어:** C# / **에디터:** VS Code
- **입력:** 새 **Input System** 패키지 사용 (레거시 Input Manager 금지)
- **버전관리:** Git + Git LFS (바이너리 에셋), GitHub
- **플랫폼:** Windows 단일 빌드 (모바일/웹 빌드 타깃 추가 금지)

## 코딩 컨벤션 (반드시 준수)
- **루트 네임스페이스:** `Mong` (하위: `Mong.Player`, `Mong.Combat`, `Mong.Dream`, `Mong.Reality`, `Mong.Systems`, `Mong.Data`, `Mong.UI`)
- 클래스/메서드 `PascalCase`, 필드 `camelCase`, 직렬화 필드는 `[SerializeField] private`.
- **한 파일 = 한 클래스.** 파일명 = 클래스명.
- 코드 식별자는 영어, 주석은 한국어 OK.
- 물리 이동은 `FixedUpdate`, 입력 수집은 `Update`.
- Unity 6 API 주의: `Rigidbody2D.velocity`는 폐기됨 → **`linearVelocity` 사용**.

## 아키텍처 원칙 (반드시 준수)
- **데이터 주도 설계:** 무기·능력·패시브·적·밸런스 수치는 코드에 하드코딩하지 말고 **ScriptableObject** 또는 `[SerializeField]`로 노출한다. GDD의 모든 `[튜닝값]`은 인스펙터에서 조정 가능해야 한다.
- **메타 vs 런 상태 분리 (핵심):**
  - `MetaState` = 영구 저장(무기 이해도·숙련, 해금, 현실 업그레이드, 침구, 의존, 호감도, 돈, 지식).
  - `RunState` = 인메모리, 매 런 리셋(능력·패시브·몽편·꿈HP·지속시간·임시 발현물).
  - 둘을 절대 섞지 않는다.
- **타이머 2종 분리:** ① 무기별 *감쇠 타이머*(전투 중·전술) ② 런 전체 *지속시간 게이지*(전략). 별개 시스템.
- **씬 구성:** `Reality` 씬 + `Dream` 씬 분리. 둘 사이를 잇는 영속 `GameManager`(DontDestroyOnLoad)가 `MetaState` 보유·전환 담당.

## 설계 제약 (밸런스·구현에 직접 영향)
- **강화 비강제:** T1 무기 + 강화 0으로도 *이론상 클리어 가능*해야 한다. 적 HP·난이도를 메타 강화 필수로 잡지 마라.
- **가시성 규칙:** 현실 체력 = 보이는 게이지 / 의존 수치 = **숨김**(환경 연출로만 표현, 게이지 UI 만들지 말 것).
- **플레이스홀더 아트:** 단색 스프라이트/프리미티브로 진행, 32 PPU 그리드에 맞춰 사이즈만 정렬. 아트 때문에 막히지 말 것.
- **프로토 범위:** 절차 생성은 **아직 만들지 않는다.** 스테이지는 손배치(고정 레이아웃). 다중 스테이지·풀스토리·사운드 제외.

## 픽셀아트 렌더 설정
- 스프라이트 import 기본: Filter Mode = **Point**, Compression = **None**, **PPU = 32**.
- **Pixel Perfect Camera** 사용.

## 버전관리 주의
- `Library/` `Temp/` 등은 .gitignore로 무시됨 — 커밋 시도 금지.
- 새 바이너리(.png/.wav 등) 추가 시 LFS 추적되는지 확인(`.gitattributes`에 규칙 있음).
- 자동 생성물(`*.csproj` `*.sln` `*.slnx`)은 커밋하지 않는다.

## 현재 작업 단계
- **M0 (환경 구축): 완료.**
- **다음: M1 — 2D 캐릭터 컨트롤러(이동/점프/대시).** 상세 스펙은 `docs/IMPLEMENTATION_PLAN.md`의 M1 섹션을 읽고 진행할 것.

## 작업 방식
- 큰 기능은 먼저 계획을 제시하고 승인받은 뒤 구현한다.
- 마일스톤의 "완료 기준(Acceptance)"을 충족했는지 스스로 점검한다.
- GDD/플랜과 충돌하는 결정이 필요하면 임의로 진행하지 말고 물어본다.

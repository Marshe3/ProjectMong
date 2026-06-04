# ProjectMong Codex Skill v4 사용법

이 패키지는 ProjectMong을 Codex가 이어받을 때 쓰는 지침 묶음이다.

## 설치 위치

ZIP을 풀고 아래 항목을 Unity 프로젝트 루트에 복사한다.

```text
AGENTS.md
.agents/
prompts/
docs/
```

## v4 핵심 변경점

v4는 자동 구현보다 학습형 구현을 우선한다.

- 코드를 한 번에 많이 만들지 않는다.
- 한 기능씩 구현한다.
- 사용자가 직접 따라칠 수 있도록 코드 전체 또는 변경 구간을 보여준다.
- 코드 설명을 한국어로 제공한다.
- 구현 파트별 학습 문서를 `docs/learning/`에 나눠서 만든다.

## 권장 사용법

처음에는 Codex에 아래 파일 내용을 붙여넣는다.

```text
prompts/CODEX_M1_START_PROMPT.md
```

그 다음부터는 순서대로 한 단계씩 진행한다.

```text
prompts/CODEX_M1_STEP_01_MOVEMENT_CONFIG.md
prompts/CODEX_M1_STEP_02_PLAYER_INPUT_READER.md
prompts/CODEX_M1_STEP_03_GROUND_CHECK.md
prompts/CODEX_M1_STEP_04_HORIZONTAL_MOVEMENT.md
prompts/CODEX_M1_STEP_05_JUMP_COYOTE_BUFFER.md
prompts/CODEX_M1_STEP_06_DASH.md
prompts/CODEX_M1_STEP_07_EDITOR_SETUP_TEST.md
```

## 문서 위치

```text
docs/learning/M1_PlayerController/
```

각 문서는 하나의 구현 파트만 설명한다.

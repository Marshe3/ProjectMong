# 게임 기획서 (GDD) — 프로젝트 「몽(夢)」 *(코드네임 / 정식 제목 미정)*

**버전:** v0.9 (1스테이지 프로토타입 기준)
**v0.8 → v0.9 변경 요약:** 다이어그램 7종을 본문 관련 섹션에 인라인 SVG로 삽입(코어 루프·학습 사이클·무기 곡선·빌드 구조·엔딩 매트릭스·의존 자금 흐름·런 경로) / 코어 루프 그림의 꿈→현실 라벨을 현재 설계(실전→숙련 전이)에 맞게 정정
**엔진:** Unity 6.4 / **플랫폼:** PC (Steam 출시 가정) / **장르:** 2D 플랫포머 로그라이트 + 라이트 라이프시뮬

> ⚠ 모든 숫자는 **[튜닝값]** — 테스트하며 조정 전제의 임의 시작값.
> 🖼 본문 다이어그램은 인라인 SVG. VS Code·Obsidian·Typora 등 대부분의 마크다운 편집기에서 렌더됨.

---

## 0. 설계 철학 (Design Pillars)

1. **현실은 강요가 아니라 유혹이다.** 강화·지식 없이도 *이론상 클리어 가능*.
2. **강화 비강제 = 의존이 '유혹'으로 작동하기 위한 전제.**
3. **반복이 재미의 핵심.** 절차 생성 런 + 메타 프로그레션. 서사는 런을 거치며(하데스식).
4. **과정 = 결말.** 일상의 관리·무너짐까지 엔딩을 가른다.
5. **이해의 순환 = 게임의 심장.** 이론(공부) → 발현 → 실전(꿈) → 체화(숙련).
6. **깊이는 무기가 아니라 조합 레이어에 둔다.** 무기는 적고 영구한 기반, 능력·패시브는 많고 매번 바뀌는 변수. *(스컬식)*

---

## 1. 한 줄 피치

> 꿈도 희망도 없이 알바로 연명하던 청년이, 잠들 때마다 펼쳐지는 꿈세계를 모험한다. 꿈에서는 '상상'으로 무기와 능력을 만들어내지만 — *제대로 알지 못하면 금세 흩어진다.* 현실에서 쌓은 지식이 꿈에서의 힘이 되고, **꿈에 어떻게 닿았는지가 결말의 색을 정한다.**

---

## 2. 컨셉 & 구조

- **장르 구조:** 로그라이트. 한 번의 잠 = 한 런(절차 생성). 클리어/사망/탈출 시 기상 → 현실 허브(메타). 꿈의 매일 리셋 = 로그라이트 리셋의 명분.
- **서사 전달(하데스식):** 런은 절차적, 이야기는 authored로 런을 거치며. 두 히로인 = 다이브 사이 깊어지는 관계. 꿈 레이어 고정 순서로 판타지→악몽 심화.
- **지식 = 힘:** 상세히 이해한 상상일수록 안정·강함. 어설픈 상상은 곧 소멸.

---

## 3. 스토리 & 캐릭터

- **주인공:** 20대 중후반, 목표 없이 알바로 버티는 청년. → 가장 잘 아는 것이 일상 물건(배트·공·식칼).
- **꿈 히로인:** 꿈세계 동반자, '꿈으로의 끌림'. → 이벤트 방에서 서사 진행(7장).
- **현실 히로인:** 현실 인물, '현실로의 끌림' + 의존·붕괴 경고의 사회적 거울.
- 두 히로인 호감도 → 엔딩 가로축.

---

## 4. 코어 게임플레이 루프

**매크로(런):** 현실 허브(4턴) → 취침 → 꿈 주파(다중 스테이지) → 기상(클리어/사망/탈출) → 정산·강화 → 반복
**마이크로(꿈):** 방 진입 → 발현 → 전투 → 보상(패시브 픽업) → 다음 방 → 스테이지 클리어(시간 회복·능력 ramp) → 다음 (or 탈출)

**두 세계 연결(학습 사이클, 5.1):** 현실→꿈 지식(공부)으로 무기 해금·기초 이해도 / 꿈→현실 실전이 숙련으로 환산 → 이해도 심화.

<svg viewBox="0 0 680 260" xmlns="http://www.w3.org/2000/svg" font-family="-apple-system, BlinkMacSystemFont, 'Segoe UI', Roboto, sans-serif" font-size="13" fill="#2A2A28" role="img" aria-label="현실과 꿈을 오가는 코어 루프">
  <defs>
    <marker id="d1teal" viewBox="0 0 10 10" refX="8" refY="5" markerWidth="6" markerHeight="6" orient="auto-start-reverse"><path d="M2 1L8 5L2 9" fill="none" stroke="#1D9E75" stroke-width="1.5" stroke-linecap="round" stroke-linejoin="round"/></marker>
    <marker id="d1purple" viewBox="0 0 10 10" refX="8" refY="5" markerWidth="6" markerHeight="6" orient="auto-start-reverse"><path d="M2 1L8 5L2 9" fill="none" stroke="#7F77DD" stroke-width="1.5" stroke-linecap="round" stroke-linejoin="round"/></marker>
  </defs>
  <rect x="1" y="1" width="678" height="258" rx="12" fill="#FAF9F5" stroke="#E6E4DC" stroke-width="1"/>
  <path d="M280 115 Q340 20 400 115" fill="none" stroke="#1D9E75" stroke-width="1.5" marker-end="url(#d1teal)"/>
  <text x="340" y="30" text-anchor="middle" font-size="14" font-weight="600">잠든다 (런 시작)</text>
  <text x="340" y="48" text-anchor="middle" font-size="12" fill="#6E6E66">지식 → 무기 발현</text>
  <rect x="70" y="95" width="200" height="66" rx="8" fill="#D6EFE6" stroke="#1D9E75" stroke-width="1.5"/>
  <text x="170" y="120" text-anchor="middle" font-size="15" font-weight="600">현실 (Reality)</text>
  <text x="170" y="142" text-anchor="middle" font-size="12" fill="#6E6E66">알바·공부·이벤트</text>
  <rect x="410" y="95" width="200" height="66" rx="8" fill="#E4E1F7" stroke="#7F77DD" stroke-width="1.5"/>
  <text x="510" y="120" text-anchor="middle" font-size="15" font-weight="600">꿈 (Dream)</text>
  <text x="510" y="142" text-anchor="middle" font-size="12" fill="#6E6E66">발현·전투·플랫포밍</text>
  <path d="M400 141 Q340 236 280 141" fill="none" stroke="#7F77DD" stroke-width="1.5" marker-end="url(#d1purple)"/>
  <text x="340" y="214" text-anchor="middle" font-size="14" font-weight="600">기상 (클리어/사망)</text>
  <text x="340" y="232" text-anchor="middle" font-size="12" fill="#6E6E66">실전 → 숙련 환산</text>
</svg>

---

## 5. 핵심 시스템

### 5.1 무기 (Layer 1 — 영구 메타 기반)

- 무기마다 **이해도(Knowledge Level)** — *영구 누적.* 낮음=감쇠 타이머로 소멸 / 높음=안정·강함·고유효과.
- **이해도 두 경로:** 공부(현실 지식, 해금+T0~T2 '폭') / 실전 숙련(꿈 사용, T2~T3+고유효과 '깊이'). 둘 다 필요.

**학습 사이클 (이론 → 발현 → 실전 → 체화):**

<svg viewBox="0 0 540 480" xmlns="http://www.w3.org/2000/svg" font-family="-apple-system, BlinkMacSystemFont, 'Segoe UI', Roboto, sans-serif" font-size="13" fill="#2A2A28" role="img" aria-label="무기 이해도의 학습 사이클">
  <defs>
    <marker id="d7p" viewBox="0 0 10 10" refX="8" refY="5" markerWidth="6.5" markerHeight="6.5" orient="auto-start-reverse"><path d="M2 1L8 5L2 9" fill="none" stroke="#7F77DD" stroke-width="1.5" stroke-linecap="round" stroke-linejoin="round"/></marker>
    <marker id="d7g" viewBox="0 0 10 10" refX="8" refY="5" markerWidth="6.5" markerHeight="6.5" orient="auto-start-reverse"><path d="M2 1L8 5L2 9" fill="none" stroke="#1D9E75" stroke-width="1.5" stroke-linecap="round" stroke-linejoin="round"/></marker>
  </defs>
  <rect x="1" y="1" width="538" height="478" rx="12" fill="#FAF9F5" stroke="#E6E4DC" stroke-width="1"/>
  <text x="270" y="232" text-anchor="middle" font-size="15" font-weight="600">학습 사이클</text>
  <text x="270" y="252" text-anchor="middle" font-size="12" fill="#6E6E66">이론 → 실전 → 체화</text>
  <path d="M352 70 Q452 110 444 208" fill="none" stroke="#7F77DD" stroke-width="1.6" marker-end="url(#d7p)"/>
  <path d="M438 270 Q415 365 356 398" fill="none" stroke="#7F77DD" stroke-width="1.6" marker-end="url(#d7p)"/>
  <path d="M184 400 Q86 366 96 270" fill="none" stroke="#1D9E75" stroke-width="1.6" marker-end="url(#d7g)"/>
  <path d="M102 208 Q110 110 188 72" fill="none" stroke="#1D9E75" stroke-width="1.6" marker-end="url(#d7g)"/>
  <rect x="185" y="35" width="170" height="54" rx="8" fill="#D6EFE6" stroke="#1D9E75" stroke-width="1.5"/>
  <text x="270" y="56" text-anchor="middle" font-size="15" font-weight="600">공부 (현실)</text>
  <text x="270" y="74" text-anchor="middle" font-size="12" fill="#6E6E66">이론 · 해금 · 기초</text>
  <rect x="355" y="213" width="170" height="54" rx="8" fill="#E4E1F7" stroke="#7F77DD" stroke-width="1.5"/>
  <text x="440" y="234" text-anchor="middle" font-size="15" font-weight="600">발현 (꿈)</text>
  <text x="440" y="252" text-anchor="middle" font-size="12" fill="#6E6E66">무기 등장</text>
  <rect x="185" y="391" width="170" height="54" rx="8" fill="#E4E1F7" stroke="#7F77DD" stroke-width="1.5"/>
  <text x="270" y="412" text-anchor="middle" font-size="15" font-weight="600">실전 (꿈)</text>
  <text x="270" y="430" text-anchor="middle" font-size="12" fill="#6E6E66">싸우며 체득</text>
  <rect x="15" y="213" width="170" height="54" rx="8" fill="#D6EFE6" stroke="#1D9E75" stroke-width="1.5"/>
  <text x="100" y="234" text-anchor="middle" font-size="15" font-weight="600">숙련 (현실)</text>
  <text x="100" y="252" text-anchor="middle" font-size="12" fill="#6E6E66">이해도 ↑ · 마스터</text>
</svg>

**지식 출처 분류 — 친숙도가 시작점·천장을 정함:**

| 출처 | 친숙도 | 곡선 | 예시 |
|---|---|---|---|
| **일상 / 기억** | 높음 | 높은 시작·낮은 천장 | 야구배트, 식칼, 야구공 |
| **학습** (책·매체) | 중 | 중간 시작·중간 천장 | 마법(판타지 책), 무술(무술 책) |
| **이질 / 탐구** | 낮음 | 바닥 시작·높은 천장 | 총기, 사이버펑크 병기, 개념무기 |

<svg viewBox="0 0 680 350" xmlns="http://www.w3.org/2000/svg" font-family="-apple-system, BlinkMacSystemFont, 'Segoe UI', Roboto, sans-serif" font-size="13" fill="#2A2A28" role="img" aria-label="친숙도에 따른 무기 성장 곡선">
  <rect x="1" y="1" width="678" height="348" rx="12" fill="#FAF9F5" stroke="#E6E4DC" stroke-width="1"/>
  <text x="88" y="40" text-anchor="start" font-size="12" fill="#6E6E66">실효 전투 가치 ↑</text>
  <line x1="90" y1="55" x2="90" y2="300" stroke="#B8B8B0" stroke-width="1"/>
  <line x1="90" y1="300" x2="628" y2="300" stroke="#B8B8B0" stroke-width="1"/>
  <text x="360" y="328" text-anchor="middle" font-size="12" fill="#6E6E66">지식 투자 (이해도) →</text>
  <path d="M90 156 C 250 150, 430 134, 620 127" fill="none" stroke="#1D9E75" stroke-width="2.5"/>
  <path d="M90 288 C 300 284, 400 200, 620 66" fill="none" stroke="#D85A30" stroke-width="2.5"/>
  <text x="360" y="100" text-anchor="middle" font-size="14" font-weight="600">일상 무기 (배트·식칼)</text>
  <text x="360" y="118" text-anchor="middle" font-size="12" fill="#6E6E66">즉시 안정 · 낮은 천장</text>
  <text x="205" y="248" text-anchor="middle" font-size="14" font-weight="600">이질 무기</text>
  <text x="205" y="266" text-anchor="middle" font-size="12" fill="#6E6E66">불안정 시작 · 높은 천장</text>
</svg>

**무기 목록(현재):**

| 무기 | 출처 | 분류 | 테마 | 감각 | T3 고유효과 |
|---|---|---|---|---|---|
| **야구배트** | 일상 | 근접·타격 | 충격 | 넓은 횡스윙, 느림, 큰 넉백 | **받아치기**(투사체 반사) |
| **식칼** | 일상 | 원거리·투척 | 출혈 | 빠른 직선 투척, 정밀, 출혈 소 | **관통**(일직선 다수) |
| **야구공** | 일상 | 원거리·투척 | 충격 | 던져서 벽 **도탄**, 변칙 각 | **강속구**(차징→관통+큰 넉백, 가드 파괴) |
| **마법(파이어볼)** | 학습(책) | 원거리·마법 | 화염 | 포물선 투사+착탄 범위 | (예) **연쇄 폭발** |
| **마법(서리창)** | 학습(책) | 원거리·마법 | 냉기 | 직선 관통+둔화 | (예) **빙결** |

- **프로토 시작 로드아웃:** 야구배트 + (야구공 *or* 식칼). 마법·이질군은 해금 대상.
- **이해도 단계 [튜닝값]:** T0 미학습(5초 소멸·50%·글리치) / T1 공부10(15초·100%·기준선) / T2 공부30(런 안정·130%) / T3 T2+실전숙련(안정·160%·고유효과).

### 5.2 능력 · 패시브 (Layer 2 — 런 한정 조합) — *스컬식*

- **로드아웃 구성:** 무기 슬롯 2(스왑) + **액티브 능력 1~2** + **패시브 슬롯 N**(예: 4~6 [튜닝값]).
- **획득:** 스테이지 클리어 보상 · 보상 방(택1) · 상점(몽편). **매 런 리셋**(메타 아님).
- **액티브 능력:** 이단 점프, 대시 무적, 짧은 시간 정지, 순간이동(유틸 마법) 등 — 발동형 보조기.
- **패시브:** 스탯·전투 변형(피해↑, 흡혈, 투사체 도탄, 발현 안정화 등).
- **스테이지 ramp:** 깊이 들수록 슬롯이 차고 픽이 강해짐 = "이번 다이브에서 얼마나 깊이 갔나".

<svg viewBox="0 0 680 380" xmlns="http://www.w3.org/2000/svg" font-family="-apple-system, BlinkMacSystemFont, 'Segoe UI', Roboto, sans-serif" font-size="13" fill="#2A2A28" role="img" aria-label="빌드 구조: 무기 레이어와 능력·패시브 레이어">
  <rect x="1" y="1" width="678" height="378" rx="12" fill="#FAF9F5" stroke="#E6E4DC" stroke-width="1"/>
  <text x="40" y="34" text-anchor="start" font-size="14" font-weight="600">무기 — 영구 · 메타 · 1~2칸</text>
  <text x="40" y="52" text-anchor="start" font-size="12" fill="#6E6E66">현실 지식으로 갈고닦은 기반 · 적지만 안정적 · "어떻게 싸우나"</text>
  <rect x="40" y="64" width="180" height="50" rx="8" fill="#D6EFE6" stroke="#1D9E75" stroke-width="1.5"/>
  <text x="130" y="93" text-anchor="middle" font-size="15" font-weight="600">무기 슬롯 1</text>
  <rect x="236" y="64" width="180" height="50" rx="8" fill="#D6EFE6" stroke="#1D9E75" stroke-width="1.5"/>
  <text x="326" y="93" text-anchor="middle" font-size="15" font-weight="600">무기 슬롯 2</text>
  <line x1="40" y1="146" x2="640" y2="146" stroke="#DCDCD4" stroke-width="1"/>
  <text x="40" y="178" text-anchor="start" font-size="14" font-weight="600">능력 · 패시브 — 런 한정 · 다수칸</text>
  <text x="40" y="196" text-anchor="start" font-size="12" fill="#6E6E66">스테이지 클리어 · 보상 방 · 상점에서 획득 · 매 런 리셋 · "어떻게 강해지나"</text>
  <rect x="40" y="212" width="142" height="48" rx="8" fill="#E4E1F7" stroke="#7F77DD" stroke-width="1.5"/>
  <text x="111" y="231" text-anchor="middle" font-size="14" font-weight="600">패시브</text>
  <text x="111" y="248" text-anchor="middle" font-size="12" fill="#6E6E66">화염</text>
  <rect x="194" y="212" width="142" height="48" rx="8" fill="#E4E1F7" stroke="#7F77DD" stroke-width="1.5"/>
  <text x="265" y="231" text-anchor="middle" font-size="14" font-weight="600">패시브</text>
  <text x="265" y="248" text-anchor="middle" font-size="12" fill="#6E6E66">화염</text>
  <rect x="348" y="212" width="142" height="48" rx="8" fill="#E4E1F7" stroke="#7F77DD" stroke-width="1.5"/>
  <text x="419" y="231" text-anchor="middle" font-size="14" font-weight="600">패시브</text>
  <text x="419" y="248" text-anchor="middle" font-size="12" fill="#6E6E66">화염</text>
  <rect x="502" y="212" width="138" height="48" rx="8" fill="#E4E1F7" stroke="#7F77DD" stroke-width="1.5"/>
  <text x="571" y="231" text-anchor="middle" font-size="14" font-weight="600">능력</text>
  <text x="571" y="248" text-anchor="middle" font-size="12" fill="#6E6E66">대시 무적</text>
  <path d="M48 272 L48 284 L482 284 L482 272" fill="none" stroke="#1D9E75" stroke-width="1.5"/>
  <line x1="265" y1="284" x2="265" y2="300" stroke="#1D9E75" stroke-width="1.5"/>
  <rect x="150" y="302" width="230" height="50" rx="8" fill="#DBEFD8" stroke="#46A646" stroke-width="1.5"/>
  <text x="265" y="321" text-anchor="middle" font-size="15" font-weight="600">공명 — 화염 ×3</text>
  <text x="265" y="339" text-anchor="middle" font-size="12" fill="#6E6E66">정렬되면 세트 보너스 발현</text>
</svg>

**공명 (Resonance) — 세트효과:**
- 무기·패시브는 **테마 태그**를 가짐 (예: 화염·냉기·출혈·전격·충격 [프로토는 2~3개만]).
- 같은 테마 **N개(2/3/4)** 정렬 시 단계별 **세트 보너스** 발현 [튜닝값].
- **서사 스킨:** 같은 결의 상상이 *공명*하여 또렷해진다 → 발현 강화. (스컬 세트효과를 *발현 컨셉* 위에 얹은 고유 결.)
- 무기도 테마를 가지므로 **무기 + 패시브가 한 테마로 엮여 공명** 가능 → 두 레이어가 테마로 연결.

> **용어 구분(중요):** **이해도** = 무기별 영구 숙련(T0~T3, 5.1). **공명** = 런 한정 세트 보너스(5.2). 둘 다 "또렷해진다" 결을 공유하나 별개 메커니즘.

### 5.3 통화 체계
| 통화 | 획득 | 사용 | 성격 | 범위 |
|---|---|---|---|---|
| **지식** | 공부(대)·알바(소)·이벤트 | 무기 해금·이해도(공부 경로) | 꿈의 *힘* | 영구 |
| **돈** | 알바 | 침구·생활·술/수면제 | 그날의 *생존·선택* | 영구(현실) |
| **몽편** | 꿈 내 적·상자 | 꿈 상점·꿈속 게임플레이(회복·일시버프·리롤·패시브·이번 런 발현) | 런 *골드* | 런 한정 |

> 끊긴 꿈→현실 고리는 5.1 경험 전이가 담당. `[열린]` 몽편 이중 용도(들고 나가기)는 후순위 확장.

### 5.4 꿈 지속시간 · 침구 · 의존 · 스테이지 회복
- 꿈 지속시간 게이지 = 런 상한(기본 60초 [튜닝값]). **스테이지 클리어 시 회복**(+40초 or 풀충전) = 체크포인트형 보상.
- **타이머 2종 분리:** 감쇠 타이머(무기별·전술) vs 지속시간 게이지(런 전체·전략).
- **영구 연장(둘 다 돈) [튜닝값]:** 침구(베개200/침대500, +20~40초)·운동(턴+체력, +5초/회)=건강 / 술·수면제(15돈, 그 런 +30초, 의존+10·다음날 체력−25)=의존.

**돈 한 통화가 건강·의존 두 길을 다 산다 (의존 시스템의 엔진):**

<svg viewBox="0 0 680 362" xmlns="http://www.w3.org/2000/svg" font-family="-apple-system, BlinkMacSystemFont, 'Segoe UI', Roboto, sans-serif" font-size="13" fill="#2A2A28" role="img" aria-label="돈이 건강한 길과 의존의 길을 동시에 사는 구조">
  <defs>
    <marker id="d3a" viewBox="0 0 10 10" refX="8" refY="5" markerWidth="6" markerHeight="6" orient="auto-start-reverse"><path d="M2 1L8 5L2 9" fill="none" stroke="#9A9A92" stroke-width="1.5" stroke-linecap="round" stroke-linejoin="round"/></marker>
  </defs>
  <rect x="1" y="1" width="678" height="360" rx="12" fill="#FAF9F5" stroke="#E6E4DC" stroke-width="1"/>
  <rect x="270" y="30" width="140" height="52" rx="8" fill="#EAEAE5" stroke="#A6A69E" stroke-width="1.5"/>
  <text x="340" y="60" text-anchor="middle" font-size="15" font-weight="600">돈 (수입)</text>
  <line x1="300" y1="82" x2="178" y2="148" stroke="#9A9A92" stroke-width="1.5" marker-end="url(#d3a)"/>
  <line x1="380" y1="82" x2="502" y2="148" stroke="#9A9A92" stroke-width="1.5" marker-end="url(#d3a)"/>
  <rect x="55" y="150" width="215" height="66" rx="8" fill="#D6EFE6" stroke="#1D9E75" stroke-width="1.5"/>
  <text x="162" y="178" text-anchor="middle" font-size="15" font-weight="600">침구 구매</text>
  <text x="162" y="198" text-anchor="middle" font-size="12" fill="#6E6E66">건강한 연장 → 굿</text>
  <rect x="410" y="150" width="215" height="66" rx="8" fill="#F8DED2" stroke="#D85A30" stroke-width="1.5"/>
  <text x="517" y="178" text-anchor="middle" font-size="15" font-weight="600">술 · 수면제</text>
  <text x="517" y="198" text-anchor="middle" font-size="12" fill="#6E6E66">의존 누적 → 배드</text>
  <line x1="158" y1="216" x2="270" y2="328" stroke="#9A9A92" stroke-width="1.5" marker-end="url(#d3a)"/>
  <line x1="480" y1="216" x2="290" y2="328" stroke="#9A9A92" stroke-width="1.5" marker-end="url(#d3a)"/>
  <rect x="232" y="284" width="216" height="58" rx="8" fill="#EAEAE5" stroke="#A6A69E" stroke-width="1.5"/>
  <text x="340" y="306" text-anchor="middle" font-size="15" font-weight="600">꿈 지속시간 ↑</text>
  <text x="340" y="326" text-anchor="middle" font-size="12" fill="#6E6E66">효과 자체는 동일</text>
</svg>

- 의존 악순환·밸런싱(철학 1·2 직결): 맨몸 클리어 가능하므로 의존은 강제가 아닌 욕심.
- **가시성:** 체력=가시 게이지 / 의존=비가시(현실 방 어질러짐·현실 히로인 반응·꿈 맵 고정 '시그니처' — 테마 변화와 반드시 구분).

### 5.5 꿈 HP
- 현실 체력과 **별개 자원.** 전투 피해는 꿈 HP로. 매 런 풀. 0=사망(강제 기상). 휴식 방·몽편으로 회복.

### 5.6 현실 허브 — 행동·붕괴·약속 [튜닝값]
- 하루 4턴, 행동 1회=1턴, 현실 체력 최대 100, 일부 행동 최소 체력 요구.

| 행동 | 턴 | 체력요구 | 체력 | 돈 | 지식 | 기타 |
|---|---|---|---|---|---|---|
| 알바 | 1 | ≥20 | −20 | +30 | +3 | 이벤트 확률 |
| 공부 | 1 | ≥30 | −30 | 0 | +12 | 무기 해금·이해도 |
| 운동 | 1 | ≥10 | −10 | 0 | 0 | 최대체력+5, 꿈지속+5초 |
| 휴식 | 1 | — | +40 | 0 | 0 | 항상 가능 |
| 술·수면제 | 1 | — | (다음날 −25) | −15 | 0 | 꿈지속+30초(일시), 의존+10 |
| 취침 | — | — | — | — | — | 하루 종료 → 런 |

- **붕괴(체력 0):** 강제 하루 종료 → 취침(런 진행), 남은 턴 소멸 / 알바 펑크 −20 / 호감도 −5 / 약속일 −20.
- **약속:** 사전 통지 필수, 불이행 시 호감도 대폭 −. `[프로토]` 스크립트 1건.

### 5.7 로그라이트 진행 · 탈출 vs 사망 [튜닝값]
- 휘발: 임시 발현물·획득물·레이아웃·**능력·패시브·몽편**. / 영구: **무기 이해도·숙련**, 무기 풀, 현실 업그레이드, 침구, 의존, 호감도, 지식, 돈.
- **탈출:** 방 사이 출구. 지식 조각 100% 회수, 손실 없음.
- **사망:** 꿈 HP 0 → 강제 기상, 현실 체력 −30, 그 런 능력·패시브·몽편 소멸.
- **연쇄:** 사망 → 다음 날 체력 부족 → 붕괴 위험↑ → 알바 펑크·호감도↓ → 현실 길 후퇴.

---

## 6. 엔딩 분기 — 2축 모델

**가로축:** 막판 선택 + 히로인 호감도. **세로축:** 건강(침구·운동) vs 의존(술·수면제), 임계 초과 시 배드.

<svg viewBox="0 0 680 360" xmlns="http://www.w3.org/2000/svg" font-family="-apple-system, BlinkMacSystemFont, 'Segoe UI', Roboto, sans-serif" font-size="13" fill="#2A2A28" role="img" aria-label="4개 엔딩 2x2 매트릭스">
  <rect x="1" y="1" width="678" height="358" rx="12" fill="#FAF9F5" stroke="#E6E4DC" stroke-width="1"/>
  <text x="250" y="58" text-anchor="middle" font-size="15" font-weight="600">현실</text>
  <text x="500" y="58" text-anchor="middle" font-size="15" font-weight="600">꿈</text>
  <text x="88" y="132" text-anchor="middle" font-size="15" font-weight="600">건강</text>
  <text x="88" y="150" text-anchor="middle" font-size="12" fill="#6E6E66">운동·침대</text>
  <text x="88" y="267" text-anchor="middle" font-size="15" font-weight="600">의존</text>
  <text x="88" y="285" text-anchor="middle" font-size="12" fill="#6E6E66">술·수면제</text>
  <rect x="140" y="80" width="220" height="115" rx="8" fill="#DBEFD8" stroke="#46A646" stroke-width="1.5"/>
  <text x="250" y="127" text-anchor="middle" font-size="15" font-weight="600">현실 — 행복</text>
  <text x="250" y="149" text-anchor="middle" font-size="12" fill="#6E6E66">성실히 살아낸 현실</text>
  <rect x="390" y="80" width="220" height="115" rx="8" fill="#DBEFD8" stroke="#46A646" stroke-width="1.5"/>
  <text x="500" y="127" text-anchor="middle" font-size="15" font-weight="600">꿈 — 행복</text>
  <text x="500" y="149" text-anchor="middle" font-size="12" fill="#6E6E66">건강하게 닿은 꿈</text>
  <rect x="140" y="215" width="220" height="115" rx="8" fill="#F8DED2" stroke="#D85A30" stroke-width="1.5"/>
  <text x="250" y="262" text-anchor="middle" font-size="15" font-weight="600">현실 — 암울</text>
  <text x="250" y="284" text-anchor="middle" font-size="12" fill="#6E6E66">택했으나 무너진 현실</text>
  <rect x="390" y="215" width="220" height="115" rx="8" fill="#F8DED2" stroke="#D85A30" stroke-width="1.5"/>
  <text x="500" y="262" text-anchor="middle" font-size="15" font-weight="600">꿈 — 갇힘</text>
  <text x="500" y="284" text-anchor="middle" font-size="12" fill="#6E6E66">도피가 삼켜버린 꿈</text>
</svg>

| | **현실** | **꿈** |
|---|---|---|
| **건강(굿)** | 현실 — 행복 | 꿈 — 행복 |
| **의존(배드)** | 현실 — 암울 | 꿈 — 갇힘 |

`[프로토]` 두 축 수치 내부 계산 + 디버그 표시.

---

## 7. 꿈 스테이지 구성 — 방 종류 & 런 구조

| 방 | 역할 | 시스템 연결 |
|---|---|---|
| 시작 방 | 적 없는 진입부 | 런 도입 |
| 전투 방 | 기본 전투 | 핵심, 레이아웃 다수 |
| **보상 방** | 셋 중 택1(새 발현 / 지식 조각 / **패시브**) | 발현·조합 무대 |
| 이벤트 방 | 전투 없는 서사 | 꿈 히로인·하데스식 통로 |
| 휴식 방 | 안전·회복 | 꿈 HP 회복 |
| 상점 방 | 몽편 소비 | 런 골드 경제(패시브·소모품) |
| 보스 방 | 스테이지 종료 | 클리어 → 시간 회복·능력 ramp |
| (선택) 엘리트 방 | 고위험·고보상 | "한 방 더?" 긴장 |

<svg viewBox="0 0 560 560" xmlns="http://www.w3.org/2000/svg" font-family="-apple-system, BlinkMacSystemFont, 'Segoe UI', Roboto, sans-serif" font-size="13" fill="#2A2A28" role="img" aria-label="스테이지 1 런 경로 구조">
  <defs>
    <marker id="d6a" viewBox="0 0 10 10" refX="8" refY="5" markerWidth="6" markerHeight="6" orient="auto-start-reverse"><path d="M2 1L8 5L2 9" fill="none" stroke="#9A9A92" stroke-width="1.5" stroke-linecap="round" stroke-linejoin="round"/></marker>
  </defs>
  <rect x="1" y="1" width="558" height="558" rx="12" fill="#FAF9F5" stroke="#E6E4DC" stroke-width="1"/>
  <rect x="190" y="24" width="180" height="46" rx="8" fill="#EAEAE5" stroke="#A6A69E" stroke-width="1.5"/>
  <text x="280" y="51" text-anchor="middle" font-size="15" font-weight="600">시작 방</text>
  <line x1="280" y1="70" x2="280" y2="94" stroke="#9A9A92" stroke-width="1.5" marker-end="url(#d6a)"/>
  <rect x="190" y="96" width="180" height="46" rx="8" fill="#D6EFE6" stroke="#1D9E75" stroke-width="1.5"/>
  <text x="280" y="123" text-anchor="middle" font-size="15" font-weight="600">전투 방</text>
  <line x1="280" y1="142" x2="280" y2="166" stroke="#9A9A92" stroke-width="1.5" marker-end="url(#d6a)"/>
  <rect x="190" y="168" width="180" height="46" rx="8" fill="#D6EFE6" stroke="#1D9E75" stroke-width="1.5"/>
  <text x="280" y="195" text-anchor="middle" font-size="15" font-weight="600">전투 방</text>
  <text x="280" y="234" text-anchor="middle" font-size="12" fill="#6E6E66">문 선택 (택1)</text>
  <line x1="270" y1="214" x2="158" y2="246" stroke="#9A9A92" stroke-width="1.5" marker-end="url(#d6a)"/>
  <line x1="290" y1="214" x2="402" y2="246" stroke="#9A9A92" stroke-width="1.5" marker-end="url(#d6a)"/>
  <rect x="58" y="248" width="180" height="46" rx="8" fill="#EAEAE5" stroke="#A6A69E" stroke-width="1.5"/>
  <text x="148" y="275" text-anchor="middle" font-size="15" font-weight="600">상점</text>
  <rect x="322" y="248" width="180" height="46" rx="8" fill="#DBEFD8" stroke="#46A646" stroke-width="1.5"/>
  <text x="412" y="275" text-anchor="middle" font-size="15" font-weight="600">보상 방</text>
  <line x1="158" y1="294" x2="270" y2="326" stroke="#9A9A92" stroke-width="1.5" marker-end="url(#d6a)"/>
  <line x1="402" y1="294" x2="290" y2="326" stroke="#9A9A92" stroke-width="1.5" marker-end="url(#d6a)"/>
  <rect x="190" y="328" width="180" height="46" rx="8" fill="#D6EFE6" stroke="#1D9E75" stroke-width="1.5"/>
  <text x="280" y="355" text-anchor="middle" font-size="15" font-weight="600">전투 방</text>
  <line x1="280" y1="374" x2="280" y2="398" stroke="#9A9A92" stroke-width="1.5" marker-end="url(#d6a)"/>
  <rect x="190" y="400" width="180" height="46" rx="8" fill="#E4E1F7" stroke="#7F77DD" stroke-width="1.5"/>
  <text x="280" y="419" text-anchor="middle" font-size="15" font-weight="600">이벤트 방</text>
  <text x="280" y="437" text-anchor="middle" font-size="12" fill="#6E6E66">꿈 히로인 · 서사</text>
  <line x1="280" y1="446" x2="280" y2="470" stroke="#9A9A92" stroke-width="1.5" marker-end="url(#d6a)"/>
  <rect x="190" y="472" width="180" height="54" rx="8" fill="#F8DED2" stroke="#D85A30" stroke-width="1.5"/>
  <text x="280" y="491" text-anchor="middle" font-size="15" font-weight="600">보스 방</text>
  <text x="280" y="510" text-anchor="middle" font-size="12" fill="#6E6E66">스테이지 클리어 → 시간 회복</text>
</svg>

**런 구조(예):** 시작 → 전투 → 전투 → [상점/보상] 택1 → 전투 → 이벤트 → 보스. 방 사이마다 탈출 가능. **다양성은 방 개수가 아니라 배치 경우의 수에서.**
**프로토 규모:** 손 배치 ≈10~12개 목표, **최초 플레이 빌드는 전투3+보스1+상점1=5개**로 충분.

---

## 8. 컨트롤 (PC / 키보드+패드)
이동 / 점프 / 대시 / **무기1·무기2 스왑** / 근접·원거리 공격 / **액티브 능력** / 상호작용 / 기상(탈출)

---

## 9. 프로토타입 스코프 — 1스테이지 수직 슬라이스

> **빌드 전략:** 스테이지 1은 **손 배치(고정)** 먼저. 전투 + 현실↔꿈 1사이클 검증이 절차 생성보다 선결.

**포함(Must):** 현실 허브 4턴(행동 6종, 체력·돈·지식) / 붕괴+약속 1건 / 꿈 1스테이지(판타지, 손 배치) 방 5개~ + 클리어 시간 회복 / **무기 2칸(배트+야구공/식칼) + 이해도(공부·실전)·감쇠** / **액티브 1 + 패시브 1~2 + 공명 1세트** 데모 / 꿈 HP / 몽편 런 경제 + 상점 / 통화 3종 정산 / 침구 1단계 + 의존 환경 신호 1종 / 탈출 + 사망 페널티 / 보스 1 / **코어 루프 1회전 완결** / **철학 검증: 강화 0·T1로 클리어 가능?**

**제외(후순위):** 풀 스토리·컷씬·엔딩 연출 / 다수 스테이지 / 절차 생성 / 미니게임 / 사운드 / 본 픽셀 아트 / 이질 무기군 / 마법 외 학습 무기 / 다수 패시브 풀·다중 세트 / 몽편 이중 용도 / 풀 약속·달력

**학습 포인트(Unity 6.4):** 2D 컨트롤러, 충돌·물리, 적 AI(기초), 손 배치 레벨·방 전환, UI(이중 타이머·게이지·슬롯·통화·꿈HP·패시브 목록), 저장(메타 vs 런 분리), 씬 전환(현실↔꿈), 상태 기반 환경 연출, 근접 히트박스 + 투척체(직선/도탄) 물리, 무기 숙련 누적, 테마 태그·공명 판정

---

## 10. 난이도 설계 기준
- **기준선:** T1 무기 + 침구 0 + 강화 0 = 평균 플레이어 빡빡하지만 클리어 가능.
- **여유분:** 지식·실전 숙련·능력·패시브·공명·침구·몽편 = 빡빡함을 푸는 선택지.
- **세 결의 플레이:** ① 맨몸 ② 적당히 강화 ③ 의존으로 더 깊이(배드 리스크).

---

## 11. 아트 & 에셋 (플레이스홀더)
- 픽셀아트 지향, 규격 플레이스홀더 후 교체. 일상 무기(배트·공·식칼)는 플레이스홀더 수월.
- 선결: 타일 크기(16×16 or 32×32), 캐릭터 픽셀 높이, PPU 통일.
- 후반 톤·의존 시그니처·방 데코는 팔레트/오버레이/데코 스왑 가능하게 폴더·네이밍 분리.
- **테마 태그**는 색/이펙트로 읽히게 — 공명 시 시각 피드백(같은 색 오라 등).

---

## 12. 남은 결정 사항 (Open Questions)
1. **정식 제목** (코드네임 「몽」)
2. **테마 목록 확정** — 프로토 2~3개(예: 충격·화염·출혈), 각 공명 보너스
3. **패시브 풀 1차** — 프로토 3~5종 + 세트 1개
4. **능력 목록** — 액티브 프로토 1~2종
5. **이질 무기군** — 목록·해금 조건(공부 기반)
6. **유틸 마법의 슬롯** — 능력으로 확정했으나 어떤 주문을 넣을지
7. **수치 곡선** — 전 영역(지속시간 회복·꿈HP·몽편 단가·공명 보너스)

---

*컨셉·시스템 뼈대 + 다이어그램까지 채워져 v0.9는 "Unity 열기 직전 스냅샷"으로 충분. 다음 후보 — ① 테마 2~3개 + 패시브 풀·세트 1차 ② 꿈 스테이지 1 방 5개 설계도(제작 착수) ③ 적·미니보스 디자인.*

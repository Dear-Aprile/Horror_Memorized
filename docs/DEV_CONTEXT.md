# DEV_CONTEXT — Horror-Memorized

> AI 협업 및 장기 개발 맥락 유지용 마스터 문서 (스포일러 포함)  
> 마지막 업데이트: 2026-12-23 | 현재 단계: Milestone 0 (프로젝트 세팅)

---

## 1. 프로젝트 핵심 요약
- **제목:** Horror-Memorized
- **형태/엔진:** 1인 개발 / Unity 6 (URP 3D) / 무료 에셋 활용
- **장르/목표 볼륨:** 1인칭 3D 심리 추리 호러 / 20~30분 (4막 + 멀티 엔딩)
- **개발 목적:** ① 실전 게임 아키텍처 역량 강화 ② 포트폴리오 완성
- **협업 원칙:**
  - AI는 단순 코더가 아닌 **기획·연출·아키텍처 전문가 파트너**로 적극 제안한다.
  - 코드를 통째로 복사하기보다 **설계 의도(Why) → 구조 합의 → 구현 → 리뷰** 순서로 역량을 쌓는다.

---

## 2. 세계관 & 전체 스토리 (스포일러 포함)
- **무대:** 재개발 철거 하루 전의 「서광 사진관」 (1층 촬영실·카운터 / 2층 주거공간 / 1층 밀폐 암실)
- **시간축:** 사건일 `2023.10.14 밤` ↔ 현재 `2026.10.14 밤`
- **인물:**
  - **강민혁 (주인공):** 전직 형사, 현 사설 탐정. 과거 승진·성과 집착으로 오판을 내리고 증거를 은폐한 뒤, 죄책감 때문에 그 기억을 스스로 봉인함.
  - **한태수 (사진관 주인):** 무고하게 용의자로 몰려 구속 후 지병으로 사망. 실제로는 피해자를 숨겨주려 했던 조력자.
  - **윤서연 (피해자):** 스토커에게 쫓겨 사진관으로 피신했다가 혼란 속 뒷문으로 탈출 후 실종.

### 4막 & 3대 기억 모순 + 플레이어블 회상 흐름
1. **오프닝 컷씬 (Timeline):** 비 오는 밤, 폴리스 라인을 넘어 서광 사진관 진입.
2. **Act 1 — 시간의 모순 (1층):**
   - *거짓 기억:* 밤 11시경 주인이 피해자를 감금하고 다툼.
   - *진실:* 9시 40분 멈춘 시계 + 22:05 약국 영수증으로 모순 돌파 → **짧은 2023년 회상 플레이(수사 착수 시점)** → 정전 및 2층 개방.
3. **Act 2 — 동기의 모순 (2층):**
   - *거짓 기억:* 주인이 집착해 2층에 감금, 피해자가 문고리 파손.
   - *진실:* 안쪽에서 잠갔다가 밖에서 뜯긴 걸쇠(플래시 확인) + 일기장 + 사진 뒷면 감사 메모 → **2023년 회상(체포 당시 환청 및 현장 조사)** → 1층 암실 개방.
4. **Act 3 — 진범의 모순 (1층 암실):**
   - *거짓 기억:* 무고함을 입증할 물증은 현장에 없었다.
   - *진실:* 경찰 봉인 흔적이 남은 미현상 필름 + 침입자 촬영 사진 + 본인 필체 은폐 메모 발견 → **강제 플레이어블 회상: 3년 전의 '나'가 되어 직접 필름을 암실 바닥 아래 숨김**.
5. **Act 4 — 대면 & 멀티 엔딩 (뒤틀린 1층):**
   - **진엔딩 [Unblurred]:** 필름을 택하고 진실 수용 → 새벽빛과 함께 자수하러 나섬.
   - **배드엔딩 [Memorized]:** 진실 부정 → 강렬한 플래시 후 Act 1 현관 앞 루프 회귀.

---

## 3. 핵심 시스템 & 적용 아키텍처
| 시스템 | 기술 / 패턴 | 상태 |
|---|---|---|
| 이동 · 시점 · 손전등 | New Input System, `CharacterController` | 미구현 |
| 오브젝트 상호작용 | `IInteractable` 인터페이스 + Raycast | 미구현 |
| 상태 관리 | FSM (`Explore` / `Inspect` / `Deduce` / `Cutscene`) | 미구현 |
| 3D 확대 관찰 | 카메라 앞 피벗 회전·줌 Inspect 시스템 | 미구현 |
| 단서 & 기억 대조 | `ScriptableObject` (`ClueData`, `MemoryData`) | 미구현 |
| 기억의 플래시 | Spot/Point Light + 과거 잔상 레이어/오브젝트 페이드 | 미구현 |
| 컷씬 & 회상 전환 | Unity `Timeline` + `Cinemachine` + URP Volume 스왑 | 미구현 |
| 호러 이벤트 연출 | `C# event/Action` 옵저버 패턴 + 3D 공간 음향 | 미구현 |

---

## 4. 구현된 스크립트 목록
- `Assets/_Project/Input/PlayerControls.inputactions` (C# 자동 생성 포함: Move, Look, Flashlight, Interact)
- `Assets/_Project/Scripts/Player/PlayerInputHandler.cs`: New Input System 입력 래퍼 및 이벤트 발행, 입력 잠금 메서드 제공
- `Assets/_Project/Scripts/Player/FirstPersonController.cs`: CharacterController 이동, 상하/좌우 분리 시점, 손전등 토글
- `Assets/_Project/Scripts/Interaction/IInteractable.cs`: 상호작용 공통 인터페이스
- `Assets/_Project/Scripts/Interaction/Door.cs`: 경첩 기준 Slerp 여닫이 문 및 잠금/해제(`Unlock`) 지원
- `Assets/_Project/Scripts/Interaction/PlayerInteractor.cs`: 카메라 중앙 Raycast 감지 및 `OnPromptChanged` 이벤트 발행
- `Assets/_Project/Scripts/UI/InteractionUI.cs`: 크로스헤어 반응 및 상호작용 안내 문구 HUD (1920×1080 기준)

---

## 5. Git 커밋 규칙 (Conventional Commits)
- `feat:` 새로운 게임 기능 구현 (예: `feat: 1인칭 이동 및 마우스 시점 회전 구현`)
- `fix:` 버그 및 물리/UI 오류 수정
- `refactor:` 동작 변경 없는 코드 구조 개선
- `scene:` 씬 배치, 라이팅, 컷씬(Timeline) 작업
- `asset:` 무료 에셋 추가, 머티리얼·사운드 정리
- `docs:` README, DEV_CONTEXT, 기획 문서 수정

---

## 6. 현재 작업 & 다음 목표
- **완료:** Milestone 0(세팅), Milestone 1(그레이박스 방, 1인칭 이동·시점·손전등, `IInteractable` 문 상호작용, HUD)
- **진행 예정 (Milestone 2):**
  1. `[M2-1]` 플레이어 상태 머신(FSM: `Explore` / `Inspect` / `Deduce`) + 3D 단서 확대 관찰(Inspect) 시스템
  2. `[M2-2]` `ScriptableObject` 기반 단서(`ClueData`)·기억(`MemoryData`) 데이터 구조
  3. `[M2-3]` 기억 대조 수첩 UI (모순 연결 → 거짓 기억 덮어쓰기 → 문 잠금 해제 연동)

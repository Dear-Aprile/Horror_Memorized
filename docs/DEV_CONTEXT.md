# Horror-Memorized 개발 컨텍스트 (DEV_CONTEXT)

## 1. 프로젝트 개요
- **제목:** Horror-Memorized
- **장르:** 1인칭 3D 심리 추리 호러 (Unity 6, URP, 1인 개발 포트폴리오)
- **배경:** 철거 하루 전의 「서광 사진관」 (1층 촬영실·카운터, 2층 주거공간, 1층 밀폐 암실)
- **주인공 & 반전:** 전직 형사 출신 사설 탐정(강민혁). 3년 전 오판과 증거 은폐(미현상 필름 숨김)로 무고한 사진관 주인(한태수)을 몰락시킨 죄책감에 기억을 왜곡(조사관으로 착각)해 왔으며, 현장을 탐색하며 거짓 기억의 모순을 스스로 깨뜨리는 구조.
- **협업 스타일:** 1) 아키텍처 합의 → 2) Unity 클릭·수치 중심의 세세한 단계별 가이드 → 3) 모듈 완료 후 Notion 복습 자료 작성 및 Git 커밋.

## 2. 환경 및 디자인 규칙
- **엔진/패키지:** Unity 6 (URP), New Input System(`Both`), ProBuilder, Cinemachine, Timeline
- **해상도 & 폰트:** UI 기준 `1920×1080` (`Scale With Screen Size`, Match `0.5`), 한글 폰트 `Pretendard-Regular SDF` (Dynamic, Multi Atlas Textures, TMP Default 등록 완료)
- **스케일 원칙:** 바닥 윗면 `Y = 0`, 천장 높이 `2.8m`, 눈높이 `1.65m`, 기본 테스트 씬 `Assets/Scenes/Greybox_Test.unity`

## 3. 구현 완료 시스템 (Milestone 0 ~ 2 완료)
- **Input (`Assets/_Project/Input/PlayerControls.inputactions`, C# 자동 생성):**
  - `Player` 맵: `Move(WASD)`, `Look(Mouse Delta)`, `Flashlight(F)`, `Interact(E)`, `Notebook(Tab)`
  - `Inspect` 맵: `Rotate(Mouse Delta)`, `Exit(Mouse Right)`
  - `Deduce` 맵: `Close(Tab)`
- **Player (`Assets/_Project/Scripts/Player/`):**
  - `PlayerState.cs`: `enum PlayerState { Explore, Inspect, Deduce, Cutscene }`
  - `PlayerStateManager.cs`: 상태 전환 총괄, `OnStateChanged` 이벤트, 커서 잠금/표시 전담(`Deduce`에서만 표시)
  - `PlayerInputHandler.cs`: 상태 변경 시 Action Map 자동 스위칭 및 버튼 이벤트 발행
  - `FirstPersonController.cs`: `CharacterController` 이동, 상하/좌우 분리 시점, 손전등 토글, `Inspect` 진입 시 자동 감광(`1.5`) 및 복원
- **Interaction (`Assets/_Project/Scripts/Interaction/`):**
  - `IInteractable.cs`: 공통 상호작용 인터페이스 (`InteractionPrompt`, `Interact()`)
  - `PlayerInteractor.cs`: 카메라 중앙 Raycast 감지 (`Explore` 상태 전용), `OnPromptChanged` 발행
  - `Door.cs`: `DoorPivot` 경첩 기준 `Slerp` 여닫이 문, 잠금(`_isLocked`) 및 `Unlock()` 지원
  - `InspectableItem.cs`: `IInteractable` 구현, `ClueData` 연결, `static event OnInspectRequested` 발행
  - `ObjectInspector.cs`: 카메라 앞 `InspectPoint(0, 0, 0.65)`로 이동 후 카메라 축 기준 360도 회전 및 원상 복구
  - `MemoryDoorUnlocker.cs`: `DeductionManager.OnMemorySolved` 구독 → 지정 `MemoryData` 해결 시 `Door.Unlock()` 호출
- **Deduction (`Assets/_Project/Scripts/Deduction/` & `ScriptableObjects/`):**
  - `ClueData.cs`, `MemoryData.cs`: `ScriptableObject` 데이터 에셋 (`Clue_BrokenClock`, `Clue_OldPhoto`, `Memory_Act1_Time` 테스트 완료)
  - `DeductionManager.cs`: 단서 자동 수집(중복 방지), `TrySolveMemory()` 참조 비교 판정, `OnClueCollected` / `OnMemorySolved` 이벤트 발행
- **UI (`Assets/_Project/Scripts/UI/`):**
  - `InteractionUI.cs`: 크로스헤어 반응 및 `[E]` 안내 문구 HUD (가독성 Outline/Underlay 적용)
  - `DeductionUI.cs`: `Tab` 수첩 토글, 동적 버튼 생성(`NotebookSlotButton` 프리팹), 모순 제기 판정, 취소선(`<s>`) 진짜 기억 덮어쓰기 연출

## 4. 진행 예정 (Milestone 3)
- `[M3-1]` 주인공 독백 자막 UI (`MonologueUI`) + 기억 해금 시 공포/플래시 연출 & 효과음(SFX) 기반 구축
- `[M3-2]` 「서광 사진관」 실제 2층 구조 그레이박스 맵 제작 + Act 1~3 전체 단서·기억·잠긴 문 배치 (대사/말투 다듬기 포함)
- `[M3-3]` 최종 진실 해금 & 멀티 엔딩 분기 시스템 + 타이틀/일시정지 메뉴

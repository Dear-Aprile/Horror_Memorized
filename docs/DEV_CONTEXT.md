# Horror-Memorized 개발 컨텍스트 (DEV_CONTEXT)

## 1. 프로젝트 개요
- **제목:** Horror-Memorized (1인 개발 학습 & 포트폴리오용 프로토타입 완주)
- **장르:** 1인칭 3D 심리 추리 호러 (Unity 6, URP)
- **무대:** 철거 하루 전의 「서광 사진관」 (1층 촬영실·카운터 / 2층 거실 / 2층 안쪽 서재 / 지하 필름 창고 / 1층 밀폐 암실)
- **스토리:** 3년 전 증거 은폐로 무고한 사진관 주인(한태수)을 몰락시킨 전직 형사(강민혁)가 스스로 써둔 익명의 의뢰서에 이끌려 돌아와, 왜곡된 기억 6단계의 모순을 깨뜨리며 진실을 마주하는 구조. (멀티엔딩은 스코프 정리로 제외하고 단일 엔딩으로 마감)

## 2. 개발 환경 및 규칙
- **엔진/패키지:** Unity 6 (URP), New Input System(`Both`), ProBuilder, Cinemachine, Timeline
- **해상도 & 폰트:** UI `1920×1080` (`Scale With Screen Size`, Match `0.5`), `Pretendard-Regular SDF`
- **Build Profiles Scene List:** `0: Assets/Scenes/Title.unity`, `1: Assets/Scenes/Seogwang_Studio.unity` (테스트용 `Greybox_Test.unity` 보존)

## 3. 구현 완료 시스템 (Milestone 0 ~ 4 완주)
- **Input (`Assets/_Project/Input/PlayerControls.inputactions`):**
  - `Player`: `Move(WASD)`, `Look(Mouse)`, `Flashlight(F)`, `Interact(E)`, `Notebook(Tab)`, `Pause(ESC/P)`
  - `Inspect`: `Rotate(Mouse)`, `Confirm(Left Click)`, `Exit(Right Click)`
  - `Deduce`: `Close(Tab)`
  - `Paused`: `Resume(ESC/P)`
- **Player (`Assets/_Project/Scripts/Player/`):**
  - `PlayerState.cs`: `Explore`, `Inspect`, `Deduce`, `Keypad`, `Paused`, `Cutscene`
  - `PlayerStateManager.cs`: 상태 전환 이벤트 및 커서 잠금/표시 전담
  - `PlayerInputHandler.cs`: 상태 전환 시 Action Map 자동 스위칭
  - `FirstPersonController.cs`: 이동·시점·손전등 토글·감광, `Explore` 외 업데이트 잠금, `GameSettings.MouseSensitivity` 연동
- **Interaction (`Assets/_Project/Scripts/Interaction/`):**
  - `IInteractable.cs`, `PlayerInteractor.cs`, `Door.cs`, `MemoryDoorUnlocker.cs`
  - `InspectableItem.cs`, `InspectHotspot.cs`, `ObjectInspector.cs` (`Vector3.Dot` 뒷면 투시 차단 핫스팟)
  - `LockedDrawer.cs` (`Drawer_2F_Root`: `0940`, `Drawer_Base_Root`: `1014`)
- **Deduction (`Assets/_Project/Scripts/Deduction/` & `_ScriptableObjects/`):**
  - `ClueData.cs`, `MemoryData.cs` (`_nextMemory` 순차 해금 체인), `DeductionManager.cs`
  - 단서 13개 · 기억 6단계 체인 (`Memory_Act1_Time` → `Act2_Alibi` → `Act3_Threat` → `Act4_Coverup` → `Act5_Client` → `Act3_Truth`)
  - 잠긴 문 4개 (`Door_Stairs`, `Door_2F_Study`, `Door_Basement`, `Door_Darkroom`)
- **Horror (`Assets/_Project/Scripts/Horror/`):**
  - `MemoryFlashEffect.cs` (카메라 플래시 + 위치 흔들림 + SFX 슬롯)
  - `OffScreenAnomaly.cs` (`WorldToViewportPoint` + `Linecast` 시야 밖 변화: `Prop_1F_TripodCamera`, `Prop_Base_Easel`)
  - `FlashlightFlicker.cs` (손전등 치직거림)
  - `HorrorTriggerZone.cs` (`UnityEvent` 기반 트리거 존)
  - `HorrorPostProcess.cs` (URP `Global Volume` 동적 색수차·왜곡·비네팅 펄스 및 밝기 제어)
- **Managers (`Assets/_Project/Scripts/Managers/`):**
  - `GameSettings.cs` (`PlayerPrefs` 감도·볼륨·밝기 영구 저장)
  - `SceneFader.cs` (`DontDestroyOnLoad` 싱글톤 + `unscaledDeltaTime` 비동기 페이드 전환)
  - `CutsceneManager.cs` (`Timeline` `TL_Opening`/`TL_Ending` + `CinemachineBrain` 제어 + 레터박스/엔딩 화면)
- **UI (`Assets/_Project/Scripts/UI/`):**
  - `InteractionUI.cs`, `DeductionUI.cs` (`Scroll View` 기반), `MonologueUI.cs`, `KeypadUI.cs` (`Grid Layout Group`)
  - `SettingsUI.cs` (`SettingsBox` 공용 프리팹), `PauseMenuUI.cs`, `TitleMenuUI.cs`

## 4. 추후 재개 시 잔여 점검 메모 (직전 씬 검사에서 검출된 항목)
- `Seogwang_Studio`: `Cam_Opening`/`Cam_Ending`/`CinemachineBrain` 에디터 비활성화 및 `Main Camera` Local Transform `(0, 1.65, 0)`·`(0, 0, 0)` 원복
- `Seogwang_Studio`: `Cutscene_Ending` Transform 리셋 `(0, 0, 0)` 후 `Cam_Ending` 선택 상태로 0초/5초 키프레임 재녹화
- `Seogwang_Studio`: `PauseTitle`/`PauseButtons`를 `PauseMainBox` 자식으로 이동 및 버튼 너비(`280×54`) 조정, `EndingSubtext`의 `\n` 문자열을 실제 줄바꿈으로 교체
- `Title`: `Btn_Settings` 텍스트 오타(`횐경 설정` → `환경 설정`) 및 `Btn_Start`/`Btn_Quit` 끝 빈 줄바꿈 제거
- `Seogwang_Studio`: 지하 진입 트리거(`Trigger_Basement_Descent`) 배치 여부 최종 확인 및 추후 무료 에셋·사운드(SFX/빗소리)·기획 다듬기 진행 가능

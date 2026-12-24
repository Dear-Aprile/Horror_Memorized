public enum PlayerState
{
    Explore,    // 자유롭게 걸어 다니며 탐색하는 상태
    Inspect,    // 3D 단서를 눈앞으로 가져와 돌려보는 상태
    Deduce,     // 기억 대조 수첩 UI를 열어둔 상태 (커서 표시)
    Keypad,     // [추가] 비밀번호 자물쇠 입력 UI 상태 (커서 표시)
    Cutscene    // 오프닝·회상 컷씬 재생 상태 (조작 잠금)
}
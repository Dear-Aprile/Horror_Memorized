using System;
using UnityEngine;

public class PlayerStateManager : MonoBehaviour
{
    public PlayerState CurrentState { get; private set; } = PlayerState.Explore;

    // 상태가 바뀔 때 PlayerInputHandler, PlayerInteractor 등이 구독할 이벤트
    public event Action<PlayerState> OnStateChanged;

    private void Start()
    {
        ApplyCursorState(CurrentState);
    }

    public void SetState(PlayerState newState)
    {
        if (CurrentState == newState) return;

        CurrentState = newState;
        ApplyCursorState(newState);
        OnStateChanged?.Invoke(newState);
    }

    private void ApplyCursorState(PlayerState state)
    {
        bool showCursor = (state == PlayerState.Deduce
                           || state == PlayerState.Keypad
                           || state == PlayerState.Paused);
        Cursor.lockState = showCursor ? CursorLockMode.None : CursorLockMode.Locked;
        Cursor.visible = showCursor;
    }
}
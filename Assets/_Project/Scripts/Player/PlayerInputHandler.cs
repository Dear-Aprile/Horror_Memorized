using System;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(PlayerStateManager))]
public class PlayerInputHandler : MonoBehaviour
{
    private PlayerControls _controls;
    private PlayerStateManager _stateManager;

    // Explore 상태용 입력
    public Vector2 MoveInput => _controls.Player.Move.ReadValue<Vector2>();
    public Vector2 LookInput => _controls.Player.Look.ReadValue<Vector2>();

    // [추가] Inspect 상태용 입력
    public Vector2 InspectRotateInput => _controls.Inspect.Rotate.ReadValue<Vector2>();

    public event Action OnFlashlightPressed;
    public event Action OnInteractPressed;
    public event Action OnInspectExitPressed; // [추가] 우클릭 내려놓기 이벤트

    private void Awake()
    {
        _controls = new PlayerControls();
        _stateManager = GetComponent<PlayerStateManager>();
    }

    private void OnEnable()
    {
        _stateManager.OnStateChanged += HandleStateChanged;

        _controls.Player.Flashlight.performed += HandleFlashlightPerformed;
        _controls.Player.Interact.performed += HandleInteractPerformed;
        _controls.Inspect.Exit.performed += HandleInspectExitPerformed;

        // 시작 상태(Explore)에 맞는 Action Map 켜기
        HandleStateChanged(_stateManager.CurrentState);
    }

    private void OnDisable()
    {
        _stateManager.OnStateChanged -= HandleStateChanged;

        _controls.Player.Flashlight.performed -= HandleFlashlightPerformed;
        _controls.Player.Interact.performed -= HandleInteractPerformed;
        _controls.Inspect.Exit.performed -= HandleInspectExitPerformed;

        _controls.Player.Disable();
        _controls.Inspect.Disable();
    }

    private void OnDestroy()
    {
        _controls?.Dispose();
    }

    private void HandleStateChanged(PlayerState state)
    {
        // 먼저 모든 맵을 끄고, 현재 상태에 필요한 맵만 켭니다.
        _controls.Player.Disable();
        _controls.Inspect.Disable();

        switch (state)
        {
            case PlayerState.Explore:
                _controls.Player.Enable();
                break;
            case PlayerState.Inspect:
                _controls.Inspect.Enable();
                break;
        }
    }

    private void HandleFlashlightPerformed(InputAction.CallbackContext context)
    {
        OnFlashlightPressed?.Invoke();
    }

    private void HandleInteractPerformed(InputAction.CallbackContext context)
    {
        OnInteractPressed?.Invoke();
    }

    private void HandleInspectExitPerformed(InputAction.CallbackContext context)
    {
        OnInspectExitPressed?.Invoke();
    }
}
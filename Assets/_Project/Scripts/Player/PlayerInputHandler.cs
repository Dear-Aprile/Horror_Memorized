using System;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(PlayerStateManager))]
public class PlayerInputHandler : MonoBehaviour
{
    private PlayerControls _controls;
    private PlayerStateManager _stateManager;

    public Vector2 MoveInput => _controls.Player.Move.ReadValue<Vector2>();
    public Vector2 LookInput => _controls.Player.Look.ReadValue<Vector2>();
    public Vector2 InspectRotateInput => _controls.Inspect.Rotate.ReadValue<Vector2>();

    public event Action OnFlashlightPressed;
    public event Action OnInteractPressed;
    public event Action OnInspectExitPressed;
    public event Action OnNotebookTogglePressed; // [추가] Tab 수첩 열기/닫기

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
        _controls.Player.Notebook.performed += HandleNotebookTogglePerformed; // [추가]
        _controls.Inspect.Exit.performed += HandleInspectExitPerformed;
        _controls.Deduce.Close.performed += HandleNotebookTogglePerformed;    // [추가]

        HandleStateChanged(_stateManager.CurrentState);
    }

    private void OnDisable()
    {
        _stateManager.OnStateChanged -= HandleStateChanged;

        _controls.Player.Flashlight.performed -= HandleFlashlightPerformed;
        _controls.Player.Interact.performed -= HandleInteractPerformed;
        _controls.Player.Notebook.performed -= HandleNotebookTogglePerformed; // [추가]
        _controls.Inspect.Exit.performed -= HandleInspectExitPerformed;
        _controls.Deduce.Close.performed -= HandleNotebookTogglePerformed;    // [추가]

        _controls.Player.Disable();
        _controls.Inspect.Disable();
        _controls.Deduce.Disable(); // [추가]
    }

    private void OnDestroy()
    {
        _controls?.Dispose();
    }

    private void HandleStateChanged(PlayerState state)
    {
        _controls.Player.Disable();
        _controls.Inspect.Disable();
        _controls.Deduce.Disable(); // [추가]

        switch (state)
        {
            case PlayerState.Explore:
                _controls.Player.Enable();
                break;
            case PlayerState.Inspect:
                _controls.Inspect.Enable();
                break;
            case PlayerState.Deduce: // [추가] 수첩 열림 상태에서는 닫기(Tab)만 활성
                _controls.Deduce.Enable();
                break;
        }
    }

    private void HandleFlashlightPerformed(InputAction.CallbackContext context) => OnFlashlightPressed?.Invoke();
    private void HandleInteractPerformed(InputAction.CallbackContext context) => OnInteractPressed?.Invoke();
    private void HandleInspectExitPerformed(InputAction.CallbackContext context) => OnInspectExitPressed?.Invoke();
    private void HandleNotebookTogglePerformed(InputAction.CallbackContext context) => OnNotebookTogglePressed?.Invoke();
}
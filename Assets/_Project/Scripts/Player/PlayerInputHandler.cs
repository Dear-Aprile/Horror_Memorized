using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInputHandler : MonoBehaviour
{
    private PlayerControls _controls;

    public Vector2 MoveInput => _controls.Player.Move.ReadValue<Vector2>();
    public Vector2 LookInput => _controls.Player.Look.ReadValue<Vector2>();

    public event Action OnFlashlightPressed;
    public event Action OnInteractPressed; // [추가] E키 눌림 이벤트

    private void Awake()
    {
        _controls = new PlayerControls();
    }

    private void OnEnable()
    {
        _controls.Player.Enable();
        _controls.Player.Flashlight.performed += HandleFlashlightPerformed;
        _controls.Player.Interact.performed += HandleInteractPerformed; // [추가]
    }

    private void OnDisable()
    {
        _controls.Player.Flashlight.performed -= HandleFlashlightPerformed;
        _controls.Player.Interact.performed -= HandleInteractPerformed; // [추가]
        _controls.Player.Disable();
    }

    private void OnDestroy()
    {
        _controls?.Dispose();
    }

    private void HandleFlashlightPerformed(InputAction.CallbackContext context)
    {
        OnFlashlightPressed?.Invoke();
    }

    // [추가] E키 눌림 처리 함수
    private void HandleInteractPerformed(InputAction.CallbackContext context)
    {
        OnInteractPressed?.Invoke();
    }

    public void SetPlayerInputActive(bool isActive)
    {
        if (isActive) _controls.Player.Enable();
        else _controls.Player.Disable();
    }
}
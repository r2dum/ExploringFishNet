using System;
using UnityEngine;
using UnityEngine.InputSystem;
using VContainer.Unity;

namespace CodeBase.Runtime.Infrastructure.Input
{
  public class InputListener : IInputListener, IInitializable, IDisposable
  {
    private const string PlayerActionMap = "Player";
    private const string MoveAction = "Move";
    private const string JumpAction = "Jump";
    private const string InteractAction = "Interact";

    private readonly InputActionAsset _inputActionAsset;

    private InputActionMap _playerInputActionMap;
    private InputAction _moveAction;
    private InputAction _jumpAction;
    private InputAction _interactAction;

    public InputListener(InputActionAsset inputActionAsset) =>
      _inputActionAsset = inputActionAsset;

    public void Initialize()
    {
      _inputActionAsset.Enable();
      _playerInputActionMap = _inputActionAsset.FindActionMap(PlayerActionMap);

      _moveAction = _playerInputActionMap.FindAction(MoveAction);
      _jumpAction = _playerInputActionMap.FindAction(JumpAction);
      _interactAction = _playerInputActionMap.FindAction(InteractAction);
    }

    public void Dispose() =>
      _inputActionAsset.Disable();

    public Vector2 GetMovementInput() =>
      _moveAction?.ReadValue<Vector2>() ?? Vector2.zero;

    public bool IsJumpPressed() =>
      _jumpAction?.WasPressedThisFrame() ?? false;

    public bool IsInteractPressed() =>
      _interactAction?.WasPressedThisFrame() ?? false;

    public void EnablePlayerActionMap() =>
      _playerInputActionMap.Enable();

    public void DisablePlayerActionMap() =>
      _playerInputActionMap.Disable();
  }
}
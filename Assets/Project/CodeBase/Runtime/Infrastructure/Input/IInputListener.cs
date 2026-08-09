using UnityEngine;

namespace CodeBase.Runtime.Infrastructure.Input
{
  public interface IInputListener
  {
    Vector2 GetMovementInput();
    bool IsJumpPressed();
    bool IsInteractPressed();
    void EnablePlayerActionMap();
    void DisablePlayerActionMap();
  }
}
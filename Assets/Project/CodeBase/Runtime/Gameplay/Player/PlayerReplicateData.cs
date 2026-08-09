using FishNet.Object.Prediction;
using UnityEngine;

namespace CodeBase.Runtime.Gameplay.Player
{
  public struct PlayerReplicateData : IReplicateData
  {
    public Vector2 MovementInput;
    public bool Jump;

    public PlayerReplicateData(Vector2 movementInput, bool jump) : this()
    {
      MovementInput = movementInput;
      Jump = jump;
    }

    private uint _tick;
    public void Dispose() {}
    public uint GetTick() => _tick;
    public void SetTick(uint value) => _tick = value;
  }

}
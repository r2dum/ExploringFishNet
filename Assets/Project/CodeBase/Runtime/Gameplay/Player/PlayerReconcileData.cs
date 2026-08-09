using FishNet.Object.Prediction;

namespace CodeBase.Runtime.Gameplay.Player
{
  public struct PlayerReconcileData : IReconcileData
  {
    public PredictionRigidbody PredictionRigidbody;

    public PlayerReconcileData(PredictionRigidbody predictionRigidbody) : this() =>
      PredictionRigidbody = predictionRigidbody;

    private uint _tick;
    public void Dispose() {}
    public uint GetTick() => _tick;
    public void SetTick(uint value) => _tick = value;
  }
}
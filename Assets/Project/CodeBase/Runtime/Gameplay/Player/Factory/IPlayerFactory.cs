using FishNet.Connection;

namespace CodeBase.Runtime.Gameplay.Player.Factory
{
  public interface IPlayerFactory
  {
    void Create(NetworkConnection owner);
  }
}
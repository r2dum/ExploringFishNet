using FishNet;
using FishNet.Connection;
using FishNet.Object;
using UnityEngine;

namespace CodeBase.Runtime.Gameplay.Player.Factory
{
  public class PlayerFactory : IPlayerFactory
  {
    private readonly PlayerBehaviour _playerBehaviourPrefab;

    public PlayerFactory(PlayerBehaviour playerBehaviourPrefab) =>
      _playerBehaviourPrefab = playerBehaviourPrefab;

    public void Create(NetworkConnection owner)
    {
      NetworkObject networkObject =
        InstanceFinder.NetworkManager.GetPooledInstantiated(_playerBehaviourPrefab, Vector3.one, Quaternion.identity, true);
      InstanceFinder.ServerManager.Spawn(networkObject, owner);
      InstanceFinder.SceneManager.AddOwnerToDefaultScene(networkObject);
    }
  }
}
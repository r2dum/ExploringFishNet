using System;
using CodeBase.Runtime.Gameplay.Player.Factory;
using CodeBase.Runtime.Network;
using FishNet.Connection;
using VContainer.Unity;

namespace CodeBase.Runtime.Gameplay.Player
{
  public class NetworkPlayerSpawner : IInitializable, IDisposable
  {
    private readonly INetworkConnectionService _networkConnectionService;
    private readonly IPlayerFactory _playerFactory;

    public NetworkPlayerSpawner(INetworkConnectionService networkConnectionService, IPlayerFactory playerFactory)
    {
      _networkConnectionService = networkConnectionService;
      _playerFactory = playerFactory;
    }

    public void Initialize() =>
      _networkConnectionService.OnClientStartScenesLoaded += OnClientLoadedStartScenes;

    public void Dispose() =>
      _networkConnectionService.OnClientStartScenesLoaded -= OnClientLoadedStartScenes;

    private void OnClientLoadedStartScenes(NetworkConnection networkConnection, bool asServer)
    {
      if (asServer == false)
        return;

      _playerFactory.Create(networkConnection);
    }
  }
}
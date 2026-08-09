using System;
using FishNet;
using FishNet.Connection;
using FishNet.Transporting;
using VContainer.Unity;

namespace CodeBase.Runtime.Network
{
  public class NetworkConnectionService : INetworkConnectionService, IInitializable, IDisposable
  {
    public event Action<LocalConnectionState> OnServerStateChanged;
    public event Action<LocalConnectionState> OnClientStateChanged;
    public event Action<NetworkConnection, bool> OnClientStartScenesLoaded;

    public void Initialize()
    {
      InstanceFinder.ServerManager.OnServerConnectionState += OnServerConnectionState;
      InstanceFinder.ClientManager.OnClientConnectionState += OnClientConnectionState;
      InstanceFinder.SceneManager.OnClientLoadedStartScenes += OnClientLoadedStartScenes;
    }

    public void Dispose()
    {
      if (InstanceFinder.ServerManager != null)
        InstanceFinder.ServerManager.OnServerConnectionState -= OnServerConnectionState;
      if (InstanceFinder.ClientManager != null)
        InstanceFinder.ClientManager.OnClientConnectionState -= OnClientConnectionState;
      if (InstanceFinder.SceneManager != null)
        InstanceFinder.SceneManager.OnClientLoadedStartScenes -= OnClientLoadedStartScenes;
    }

    public void StartHost()
    {
      StartServer();
      StartClient();
    }

    public void StartServer() =>
      InstanceFinder.ServerManager.StartConnection();

    public void StopServer() =>
      InstanceFinder.ServerManager.StopConnection(true);

    public void StartClient() =>
      InstanceFinder.ClientManager.StartConnection();

    public void StopClient() =>
      InstanceFinder.ClientManager.StopConnection();

    public bool IsServer() =>
      InstanceFinder.ServerManager.Started;

    public bool IsClient() =>
      InstanceFinder.ClientManager.Started;

    public NetworkConnection ClientConnection() =>
      InstanceFinder.ClientManager.Connection;

    public void SetClientAddress(string address) =>
      InstanceFinder.TransportManager.Transport.SetClientAddress(address);

    private void OnServerConnectionState(ServerConnectionStateArgs args) =>
      OnServerStateChanged?.Invoke(args.ConnectionState);

    private void OnClientConnectionState(ClientConnectionStateArgs args) =>
      OnClientStateChanged?.Invoke(args.ConnectionState);

    private void OnClientLoadedStartScenes(NetworkConnection networkConnection, bool asServer) =>
      OnClientStartScenesLoaded?.Invoke(networkConnection, asServer);
  }
}
using System;
using FishNet.Connection;
using FishNet.Transporting;

namespace CodeBase.Runtime.Network
{
  public interface INetworkConnectionService
  {
    event Action<LocalConnectionState> OnServerStateChanged;
    event Action<LocalConnectionState> OnClientStateChanged;
    event Action<NetworkConnection, bool> OnClientStartScenesLoaded;

    void StartHost();
    void StartServer();
    void StopServer();
    void StartClient();
    void StopClient();
    bool IsServer();
    bool IsClient();
    NetworkConnection ClientConnection();
    void SetClientAddress(string address);
  }
}
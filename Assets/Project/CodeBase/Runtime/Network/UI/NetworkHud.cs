using FishNet.Transporting;
using UnityEngine;
using UnityEngine.UI;
using VContainer;

namespace CodeBase.Runtime.Network.UI
{
  public class NetworkHud : MonoBehaviour
  {
    [SerializeField] private Image _serverImage;
    [SerializeField] private Image _clientImage;

    [SerializeField] private Color _startedColor;
    [SerializeField] private Color _stoppedColor;
    [SerializeField] private Color _changingColor;

    private INetworkConnectionService _networkConnectionService;

    [Inject]
    private void Construct(INetworkConnectionService networkConnectionService) =>
      _networkConnectionService = networkConnectionService;

    private void Start()
    {
      UpdateServerStatus(_networkConnectionService.IsServer()
        ? LocalConnectionState.Started
        : LocalConnectionState.Stopped);

      UpdateClientStatus(_networkConnectionService.IsClient()
        ? LocalConnectionState.Started
        : LocalConnectionState.Stopped);
    }

    private void OnEnable()
    {
      _networkConnectionService.OnServerStateChanged += UpdateServerStatus;
      _networkConnectionService.OnClientStateChanged += UpdateClientStatus;
    }

    private void OnDisable()
    {
      _networkConnectionService.OnServerStateChanged -= UpdateServerStatus;
      _networkConnectionService.OnClientStateChanged -= UpdateClientStatus;
    }

    private void UpdateServerStatus(LocalConnectionState connectionState) =>
      _serverImage.color = GetColorForConnectionState(connectionState);

    private void UpdateClientStatus(LocalConnectionState connectionState) =>
      _clientImage.color = GetColorForConnectionState(connectionState);

    private Color GetColorForConnectionState(LocalConnectionState connectionState) =>
      connectionState switch
      {
        LocalConnectionState.Started => _startedColor,
        LocalConnectionState.Stopped => _stoppedColor,
        _ => _changingColor
      };
  }
}
using CodeBase.Runtime.Infrastructure.GameFlowStateMachine;
using CodeBase.Runtime.Infrastructure.GameFlowStateMachine.GameStates;
using CodeBase.Runtime.Network;
using CodeBase.Runtime.Network.UI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using VContainer;

namespace CodeBase.Runtime.Lobby.UI
{
  public class LobbyHud : MonoBehaviour
  {
    [SerializeField] private NetworkHud _networkHud;

    [SerializeField] private Button _startHostButton;
    [SerializeField] private Button _startClientButton;
    [SerializeField] private TMP_InputField _inputAddress;

    private INetworkConnectionService _networkConnectionService;
    private GameStateMachine _gameStateMachine;

    [Inject]
    private void Construct(INetworkConnectionService networkConnectionService, GameStateMachine gameStateMachine)
    {
      _networkConnectionService = networkConnectionService;
      _gameStateMachine = gameStateMachine;
    }

    private void OnEnable()
    {
      _startHostButton.onClick.AddListener(StartHost);
      _startClientButton.onClick.AddListener(StartClient);
      _inputAddress.onValueChanged.AddListener(SetAddress);
    }

    private void OnDisable()
    {
      _startHostButton.onClick.RemoveListener(StartHost);
      _startClientButton.onClick.RemoveListener(StartClient);
      _inputAddress.onValueChanged.RemoveListener(SetAddress);
    }

    private void StartHost()
    {
      _gameStateMachine.Enter<StartHostState>();
      OpenNetworkHud();
    }

    private void StartClient()
    {
      _gameStateMachine.Enter<StartClientState>();
      OpenNetworkHud();
    }

    private void OpenNetworkHud()
    {
      _networkHud.gameObject.SetActive(true);
      gameObject.SetActive(false);
    }

    private void SetAddress(string address) =>
      _networkConnectionService.SetClientAddress(address);
  }
}
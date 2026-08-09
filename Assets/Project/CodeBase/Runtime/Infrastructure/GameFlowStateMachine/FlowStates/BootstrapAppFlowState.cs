using CodeBase.Runtime.Infrastructure.AssetManagement;
using CodeBase.Runtime.Infrastructure.Debugs.Log;
using CodeBase.Runtime.Infrastructure.StateMachine;
using UnityEngine;
using UnityEngine.InputSystem;

namespace CodeBase.Runtime.Infrastructure.GameFlowStateMachine.FlowStates
{
  public class BootstrapAppFlowState : IState
  {
    private readonly GameStateMachine _gameStateMachine;
    private readonly IAssetProvider _assetProvider;
    private readonly ILogService _logService;

    public BootstrapAppFlowState(GameStateMachine gameStateMachine, IAssetProvider assetProvider,
      ILogService logService)
    {
      _gameStateMachine = gameStateMachine;
      _assetProvider = assetProvider;
      _logService = logService;
    }

    public async void Enter()
    {
      _logService.Write("Enter " + nameof(BootstrapAppFlowState));
      if (Application.isMobilePlatform)
        Application.targetFrameRate = 120;
      if (Mouse.current.enabled == false)
        InputSystem.EnableDevice(Mouse.current);
      await _assetProvider.InitializeAsync();
      _gameStateMachine.Enter<GameFlowState>();
    }

    public void Exit() =>
      _logService.Write("Exit " + nameof(BootstrapAppFlowState));
  }
}
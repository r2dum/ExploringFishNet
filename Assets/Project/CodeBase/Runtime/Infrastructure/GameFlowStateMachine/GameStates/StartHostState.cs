using CodeBase.Runtime.Infrastructure.Debugs.Log;
using CodeBase.Runtime.Infrastructure.StateMachine;
using CodeBase.Runtime.Network;

namespace CodeBase.Runtime.Infrastructure.GameFlowStateMachine.GameStates
{
  public class StartHostState : IState
  {
    private readonly GameStateMachine _gameStateMachine;
    private readonly INetworkConnectionService _networkConnectionService;
    private readonly ILogService _logService;

    public StartHostState(GameStateMachine gameStateMachine, INetworkConnectionService networkConnectionService, ILogService logService)
    {
      _gameStateMachine = gameStateMachine;
      _networkConnectionService = networkConnectionService;
      _logService = logService;
    }

    public void Enter()
    {
      _logService.Write("Enter " + nameof(StartHostState));
      _networkConnectionService.StartHost();
      _gameStateMachine.Enter<GameLoopState>();
    }

    public void Exit() =>
      _logService.Write("Exit " + nameof(StartHostState));
  }
}
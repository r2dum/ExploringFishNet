using CodeBase.Runtime.Infrastructure.Debugs.Log;
using CodeBase.Runtime.Infrastructure.StateMachine;
using CodeBase.Runtime.Network;

namespace CodeBase.Runtime.Infrastructure.GameFlowStateMachine.GameStates
{
  public class StartClientState : IState
  {
    private readonly GameStateMachine _gameStateMachine;
    private readonly INetworkConnectionService _networkConnectionService;
    private readonly ILogService _logService;

    public StartClientState(GameStateMachine gameStateMachine, INetworkConnectionService networkConnectionService,
      ILogService logService)
    {
      _gameStateMachine = gameStateMachine;
      _networkConnectionService = networkConnectionService;
      _logService = logService;
    }

    public void Enter()
    {
      _logService.Write("Enter " + nameof(StartClientState));
      _networkConnectionService.StartClient();
      _gameStateMachine.Enter<GameLoopState>();
    }

    public void Exit() =>
      _logService.Write("Exit " + nameof(StartClientState));
  }
}
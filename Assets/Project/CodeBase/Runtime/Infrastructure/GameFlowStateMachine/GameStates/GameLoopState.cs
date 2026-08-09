using CodeBase.Runtime.Infrastructure.Debugs.Log;
using CodeBase.Runtime.Infrastructure.StateMachine;

namespace CodeBase.Runtime.Infrastructure.GameFlowStateMachine.GameStates
{
  public class GameLoopState : IState
  {
    private readonly ILogService _logService;

    public GameLoopState(ILogService logService) =>
      _logService = logService;

    public void Enter() =>
      _logService.Write("Enter " + nameof(GameLoopState));

    public void Exit() =>
      _logService.Write("Exit " + nameof(GameLoopState));
  }
}
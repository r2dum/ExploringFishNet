using CodeBase.Runtime.Infrastructure.Debugs.Log;
using CodeBase.Runtime.Infrastructure.StateMachine;

namespace CodeBase.Runtime.Infrastructure.GameFlowStateMachine.GameStates
{
  public class LobbyState : IState
  {
    private readonly ILogService _logService;

    public LobbyState(ILogService logService) =>
      _logService = logService;

    public void Enter() =>
      _logService.Write("Enter " + nameof(LobbyState));

    public void Exit() =>
      _logService.Write("Exit " + nameof(LobbyState));
  }
}
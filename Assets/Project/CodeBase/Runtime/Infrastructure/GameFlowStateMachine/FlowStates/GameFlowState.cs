using CodeBase.Runtime.Infrastructure.Debugs.Log;
using CodeBase.Runtime.Infrastructure.SceneLoading;
using CodeBase.Runtime.Infrastructure.StateMachine;
using CodeBase.Shared;

namespace CodeBase.Runtime.Infrastructure.GameFlowStateMachine.FlowStates
{
  public class GameFlowState : IState
  {
    private readonly ISceneLoader _sceneLoader;
    private readonly ILogService _logService;

    public GameFlowState(ISceneLoader sceneLoader, ILogService logService)
    {
      _sceneLoader = sceneLoader;
      _logService = logService;
    }

    public async void Enter()
    {
      _logService.Write("Enter " + nameof(GameFlowState));
      await _sceneLoader.LoadAsync(Constants.Scene.Game);
    }

    public void Exit() =>
      _logService.Write("Exit " + nameof(GameFlowState));
  }
}
using CodeBase.Runtime.Infrastructure.StateMachine;
using CodeBase.Runtime.Infrastructure.StateMachine.Registrar;

namespace CodeBase.Runtime.Infrastructure.GameFlowStateMachine.GameStates.Registrar
{
  public class GameStatesRegistrar : StatesRegistrarBase
  {
    public GameStatesRegistrar(GameStateMachine stateMachine, IStatesFactory statesFactory) : base(stateMachine, statesFactory) {}

    public override void RegisterStates()
    {
      Register<LobbyState>();
      Register<StartHostState>();
      Register<StartClientState>();
      Register<GameLoopState>();
    }
  }
}
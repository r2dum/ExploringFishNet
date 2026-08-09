using CodeBase.Runtime.Infrastructure.StateMachine;
using CodeBase.Runtime.Infrastructure.StateMachine.Registrar;

namespace CodeBase.Runtime.Infrastructure.GameFlowStateMachine.FlowStates.Registrar
{
  public class FlowStatesRegistrar : StatesRegistrarBase
  {
    public FlowStatesRegistrar(GameStateMachine stateMachine, IStatesFactory statesFactory) : base(stateMachine, statesFactory) {}

    public override void RegisterStates()
    {
      Register<BootstrapAppFlowState>();
      Register<GameFlowState>();
    }
  }
}
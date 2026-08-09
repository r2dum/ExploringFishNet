namespace CodeBase.Runtime.Infrastructure.StateMachine
{
  public interface IStatesFactory
  {
    TState Create<TState>() where TState : IExitState;
  }
}
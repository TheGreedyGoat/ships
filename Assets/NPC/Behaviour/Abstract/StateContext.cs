namespace StatePattern
{
    public abstract class StateContext<TState> : IStateContext
        where TState : IState
    {
        private TState activeState;

        public virtual TState ActiveState
        {
            get => activeState;
            set
            {
                activeState?.ExitState();
                activeState = value;
                activeState.EnterState(this);
            }
        }
        public abstract void InitializeStates();
    }
}

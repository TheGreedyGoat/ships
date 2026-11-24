namespace StatePattern
{
    /// <summary>
    /// The states for the state machines
    /// </summary>
    public interface IState
    {
        /// <summary>
        /// Called whenever the State Machine switches TO this state
        /// </summary>
        /// <param name="context"></param>
        public void EnterState(IStateContext context);

        /// <summary>
        /// Called whenever the State Machine switches FROM this state
        /// </summary>
        public void ExitState();

        /// <summary>
        /// Called Every frame while this state is active
        /// </summary>
        public void UpdateState();
    }
}

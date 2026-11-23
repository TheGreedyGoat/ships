namespace StatePattern
{
    /// <summary>
    /// Interface for the state pattern's Contexts, wich act as controllers for the states
    /// </summary>
    public interface IStateContext
    {
        /// <summary>
        /// Initilaize States is callede in Start.
        /// Use to setup all state instances
        /// </summary>
        public void InitializeStates();
    }
}

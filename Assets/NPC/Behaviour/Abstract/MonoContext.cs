using System;
using UnityEngine;

namespace StatePattern
{
    /// <summary>
    /// A State machine context wich also inherits from Monovbehaviour
    /// </summary>
    /// <typeparam name="T">
    /// The Type of States the context should use
    /// </typeparam>
    public abstract class MonoContext<T> : MonoBehaviour, IStateContext
        where T : IState
    {
        private T activeState;

        /// <summary>
        /// Initilaize States is callede in Start.
        /// Use to setup all state instances
        /// </summary>
        public abstract void InitializeStates();

        /// <summary>
        /// The concrete state the State Machine is currently in.
        /// </summary>
        public T ActiveState
        {
            get => activeState;
            set
            {
                activeState?.ExitState();
                activeState = value;
                activeState.EnterState(this);
            }
        }

        private void Start()
        {
            InitializeStates();
        }

        /// <summary>
        /// Unity Update
        /// </summary>
        public virtual void Update()
        {
            activeState.UpdateState();
        }
    }
}

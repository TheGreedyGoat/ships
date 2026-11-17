using System;
using UnityEngine;

namespace StatePattern
{
    public abstract class MonoContext<T> : MonoBehaviour, IStateContext
        where T : IState
    {
        private T currentState;
        public abstract void InitializeStates();

        public T CurrentState
        {
            get => currentState;
            set
            {
                currentState?.ExitState();
                currentState = value;
                currentState.Enterstate(this);
            }
        }

        private void Start()
        {
            InitializeStates();
        }

        public virtual void Update()
        {
            currentState.UpdateState();
        }
    }

    // just some testing bs
    public class TestImpl : MonoContext<TestState>
    {
        [HideInInspector]
        public TestState state1;

        public override void InitializeStates()
        {
            state1 = new();
            CurrentState = state1;
        }
    }

    [Serializable]
    public class TestState : IState
    {
        public void Enterstate(IStateContext context) { }

        public void ExitState() { }

        public void UpdateState() { }
    }
}

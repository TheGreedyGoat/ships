namespace StatePattern
{
    public interface IState
    {
        public void Enterstate(IStateContext context);
        public void ExitState();
        public void UpdateState();
    }
}

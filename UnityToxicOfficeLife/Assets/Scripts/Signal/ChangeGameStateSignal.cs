namespace TheOneStudio.HyperCasual.Signal
{
    using System;

    public class ChangeGameStateSignal
    {
        public Type NextState;

        public ChangeGameStateSignal(Type nextState) { this.NextState = nextState; }
    }
}
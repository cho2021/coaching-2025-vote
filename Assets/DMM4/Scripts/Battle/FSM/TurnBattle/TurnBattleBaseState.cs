public abstract class TurnBattleBaseState
{
    
    public BattleInfo.StateType stateType;
    protected BattleManager CurrentContext{get; private set;}
    protected TurnBattleStateFactory CurrentFactory{get; private set;}
    public TurnBattleBaseState(BattleManager currentContext, TurnBattleStateFactory chatacterStateFactory){
        this.CurrentContext = currentContext;
        CurrentFactory = chatacterStateFactory;
    }
    public abstract void EnterState();
    public abstract void UpdateState();
    public abstract void ExitState();
    public abstract void CheckSwitchState();

    //public void UpdateStates(){
    //    UpdateState();
    //}
    //public void ExitStates(){
    //    ExitState();
    //}
    
    public void SwitchState(TurnBattleBaseState newState){
        ExitState();
        CurrentContext.CurrentState = newState;
        newState.EnterState();
    }
}

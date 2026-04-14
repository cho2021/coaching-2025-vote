public abstract class CharacterBaseState 
{
    protected CharacterManager currentContext;
    protected ChatacterStateFactory currentFactory;
    public CharacterBaseState(CharacterManager currentContext, ChatacterStateFactory chatacterStateFactory){
        this.currentContext = currentContext;
        currentFactory = chatacterStateFactory;
    }
    public abstract void EnterState();
    public abstract void UpdateState();
    public abstract void ExitState();
    public abstract void CheckSwitchState();
    public void SwitchState(CharacterBaseState newState){
        ExitState();
        currentContext.CurrentState = newState;
        newState.EnterState();
    }
}

public class TurnBattleStateFactory 
{
    BattleManager _context;
    public TurnBattleStateFactory(BattleManager currentContext){
        _context = currentContext;
    }

    public TurnBattleBaseState Init(){
        return new TurnBattleInitState(_context,this);
    }

    public TurnBattleBaseState Start(){
        return new TurnBattleStartState(_context,this);
    }

    public TurnBattleBaseState Wait(){
        return new TurnBattleWaitState(_context,this);
    }

    public TurnBattleBaseState Action(){
        return new TurnBattleActionState(_context,this);
    }

    public TurnBattleBaseState Perform(SkillSetSO _skillSet){
        return new TurnBattlePerformState(_context,this,_skillSet);
    }

    public TurnBattleBaseState End(bool isWin)
    {
        return new TurnBattleEndState(_context,this,isWin);
    }

    public TurnBattleBaseState Check(){
        return new TurnBattleCheckState(_context,this);
    }
}

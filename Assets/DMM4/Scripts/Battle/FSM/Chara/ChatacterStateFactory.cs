using UnityEngine;
using System;

public class ChatacterStateFactory 
{
    CharacterManager _context;
    public ChatacterStateFactory(CharacterManager currentContext){
        _context = currentContext;
    }

    public CharacterBaseState Idle(){
        return new CharacterIdleState(_context,this);
    }

    public CharacterBaseState Attack(BaseSkillSO ability){
        return new CharacterAttackState(_context,this,ability);
    }

    public CharacterBaseState Dead(){
        return new CharacterDeadState(_context,this);
    }

    public CharacterBaseState Skill(){
        return new CharacterSkillState(_context,this);
    }

    public CharacterBaseState Walk(Vector3 targetPos){
        return new CharacterWalkState(_context,this,targetPos);
    }
}

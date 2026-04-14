using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UIBattleManager : MonoBehaviour
{
    public static UIBattleManager Instance { get; private set; }
     void Awake(){
        //init self
        if (Instance != null && Instance != this)
            Destroy(this);
        else 
            Instance = this;
    }

    public UIEnemyState enemyState;
    public UIBattleCount battleCount;
    public UICharaQueue charaQueue;
    public UICharaTeam charaTeam;
    public UICharaAction charaAction;
    public UICharaSelector charaSelector;

}

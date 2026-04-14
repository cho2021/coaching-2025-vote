using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SkillManager : MonoBehaviour
{
    CharacterManager _chara;
    List<SkillSetSO> activeSkillSets;
    List<SkillSetSO> passiveSkillSets;
    //List<SkillSetSO> talentSkillSets;
    //List<SkillSetSO> upgradeSkillSets;
    
    void Awake()
    {
        _chara = GetComponent<CharacterManager>();
    }

    public void Init()
    {
        activeSkillSets = _chara.BaseProp.activeSkillSets;
        foreach (var skillSet in activeSkillSets)
        {
            skillSet.Init(_chara);
        }
        
        passiveSkillSets = _chara.BaseProp.passiveSkillSets;
        foreach (var skillSet in passiveSkillSets)
        {
            skillSet.Init(_chara);
        }
    }
}

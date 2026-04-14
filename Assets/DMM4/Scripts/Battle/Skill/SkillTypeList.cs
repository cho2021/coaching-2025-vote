using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "SkillTypeList", menuName = "DMM4/Skill/SkillTypeList")]
public class SkillTypeList : ScriptableObject
{
    public List<BaseSkillSO> skillList;
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "AddBuffSkill", menuName = "DMM4/Skill/AddBuffSkill")]
public class ManageBuffSkill : BaseSkillSO
{
    public List<BaseBuffSO> buffs;
    public override IEnumerator ExecuteSkill(List<CharacterManager> _targetList)
    {
        if (targetType != 0) TargetList = BattleManager.Instance.GetTargetList(this);
        Start();
        //Doing();
        End();
        yield return null;
    }

    protected override void Start()
    {
        base.Start();
        foreach (var target in TargetList)
        {
            foreach (var buff in buffs)
            {
                target.GetComponent<BuffManager>().InitBuff(buff);
            }
        }
    }
}

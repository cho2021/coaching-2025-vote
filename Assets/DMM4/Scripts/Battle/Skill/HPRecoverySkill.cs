using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "HPRecoverySkill", menuName = "DMM4/Skill/HPRecoverySkill")]
public class HPRecoverySkill : BaseSkillSO
{
    public override IEnumerator ExecuteSkill(List<CharacterManager> _targetList)
    {
        if (targetType != 0) TargetList = BattleManager.Instance.GetTargetList(this);
        Start();
        Doing();
        End();
        yield return null;
    }

    protected override void Doing()
    {

        foreach (var target in TargetList)
        {
            target.Status.HealHP((int)CommonTool.GetReferValueSum(Excutor, skillReferType1, skillReferValue1, skillReferType2, skillReferValue2, skillReferType3, skillReferValue3));
        }
    }
}

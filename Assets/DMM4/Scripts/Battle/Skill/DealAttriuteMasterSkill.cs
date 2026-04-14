using CodeStage.AntiCheat.ObscuredTypes;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "DealAttriuteMasterSkill", menuName = "DMM4/Skill/DealAttriuteMasterSkill")]
public class DealAttriuteMasterSkill : BaseSkillSO
{
    private List<(CharacterManager, ObscuredInt)> _targetList;
    public override IEnumerator ExecuteSkill(List<CharacterManager> targetList)
    {
        if (targetType != 0) TargetList = BattleManager.Instance.GetTargetList(this);
        Start();
        Doing();
        End();
        yield return null;
    }

    protected override void Start()
    {
        base.Start();
        _targetList = new List<(CharacterManager, ObscuredInt)>();
        TriggerCalculator.TriggerRegister(this);
    }

    protected override void Doing()
    {
        foreach (var target in TargetList)
        {
            var amount = (int)CommonTool.GetReferValueSum(Excutor, skillReferType1, skillReferValue1, skillReferType2, skillReferValue2, skillReferType3, skillReferValue3);
            target.Status.DealAttributeMaster(amount);
            target.Status.OnAttributeChanged += OnTriggerAct;
            _targetList.Add((target, amount));
        }
    }

    protected override void UnExecute()
    {
        foreach (var target in _targetList)
        {
            target.Item1.Status.DealAttributeMaster(-target.Item2);
        }
    }

    protected override void OnTriggerAct(ObscuredFloat amount)
    {
        
    }
}

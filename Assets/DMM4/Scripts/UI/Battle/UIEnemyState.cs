using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class UIEnemyState : UIBase
{
    [SerializeField] TMP_Text enemyName;
    [SerializeField] Image enemyHPPercentage;
    [SerializeField] TMP_Text enemyHP;
    
    // Start is called before the first frame update
    void Start()
    {
        BattleManager.Instance.OnSelectEnemy += FreshEnemyStateUI;
        UICharaSelector.OnUserCommandEnd += (SkillSetSO selectedAbility) =>{SetVisible(false);};
        SetVisible(false);
    }

    public void FreshEnemyStateUI(int enemyId){
        var enemyStateTmp = BattleManager.Instance.AliveEnemyList.Find(x=> x.BaseProp.charaId==enemyId);
        if(enemyStateTmp!=null){
            //ƒƒ‚@‘ºã@Rate‚ªint‚Å‹A‚Á‚Ä‚¢‚é‚Ì‚Å0‚©1‚É‚È‚Á‚Ä‚¢‚é‚Ì‚ğC³
            enemyName.text = enemyStateTmp.BaseProp.charaName;
            enemyHPPercentage.fillAmount = enemyStateTmp.Status.GetHPRate();
            enemyHP.text = ((int)(enemyStateTmp.Status.GetHPRate()*100)).ToString() +"%";
            SetVisible(true);
        }
    }
}

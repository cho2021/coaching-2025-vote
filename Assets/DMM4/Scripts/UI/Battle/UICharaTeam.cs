using UnityEngine;
using UnityEngine.UI;

public class UICharaTeam : UIBase
{
    [SerializeField] GameObject charaStateIcon;

    void Start(){
        for(int i=0; i<BattleManager.Instance.AliveHeroList.Count;i++){
            GameObject icon = Instantiate(charaStateIcon);
            icon.transform.SetParent(this.transform);
            icon.name = BattleManager.Instance.AliveHeroList[i].BaseProp.charaId.ToString();
            var uiCharaIcon = icon.GetComponent<UICharaIcon>();
            uiCharaIcon.charaIcon.sprite = BattleManager.Instance.AliveHeroList[i].BaseProp.icon;
            uiCharaIcon.hpRate.fillAmount = BattleManager.Instance.AliveHeroList[i].Status.GetHPRate();
            uiCharaIcon.energyRate.fillAmount = BattleManager.Instance.AliveHeroList[i].Status.GetEnergyRate();
            BattleManager.Instance.AliveHeroList[i].Status.OnHPChanged += (hpPercentage)=>{
                uiCharaIcon.hpRate.fillAmount = hpPercentage;
            };
            BattleManager.Instance.AliveHeroList[i].Status.OnEnergyChanged += (energyPercentage)=>{
                uiCharaIcon.energyRate.fillAmount = energyPercentage;
            };
        }
    }
}

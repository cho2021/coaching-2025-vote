using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UIAutoMode : UIBase
{
    public Toggle autoRandom;
    public Toggle autoMaxDamage;
    public Toggle autoTopScore;

    void Start()
    {
        autoRandom.onValueChanged.AddListener(delegate {OnAutoRandomToggle();});
        autoTopScore.onValueChanged.AddListener(delegate {OnAutoTopScoreToggle();});
        autoMaxDamage.onValueChanged.AddListener(delegate {OnAutoMaxDamageToggle();});
    }

    void OnAutoRandomToggle()
    {
        if(autoRandom.isOn){
            BattleManager.Instance.HeroAutoBattleMode = AIEntity.AutoBattleType.AUTO_NORMAL;
        }
        else{
            BattleManager.Instance.HeroAutoBattleMode = AIEntity.AutoBattleType.NONE;
        }
    }

    void OnAutoMaxDamageToggle()
    {
        if(autoMaxDamage.isOn){
            BattleManager.Instance.HeroAutoBattleMode = AIEntity.AutoBattleType.AUTO_WITH_MAX_DAMAGE;
        }
        else{
            BattleManager.Instance.HeroAutoBattleMode = AIEntity.AutoBattleType.NONE;
        }
    }

    void OnAutoTopScoreToggle()
    {
        if (autoTopScore.isOn)
        {
            BattleManager.Instance.HeroAutoBattleMode = AIEntity.AutoBattleType.AUTO_WITH_TOP_SCORE;
        }
        else
        {
            BattleManager.Instance.HeroAutoBattleMode = AIEntity.AutoBattleType.NONE;
        }
    }
}

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GachaRateTableScrollNode : TableScrollNodeBase
{

    //見た目に必要なものを用意
    [SerializeField]
    Text CharaName = null;

    [SerializeField]
    Text RateNum = null;

    [SerializeField]
    Text Rank = null;

    /// <summary>
    /// 映る際に見た目反映
    /// </summary>
    public override void onShow(int itemIndex)
    {
        GachaRateCharacterModel gachaRateCharacterModel = table[itemIndex] as GachaRateCharacterModel;
        CharaName.text = gachaRateCharacterModel.name;
        RateNum.text = gachaRateCharacterModel.par;
        
        switch (gachaRateCharacterModel.rank) {
            case 1:     Rank.text = "R";    break;
            case 2:     Rank.text = "SR";   break;
            case 3:     Rank.text = "SSR";  break;
            default:    Rank.text = "？";    break;
        }

    }

}

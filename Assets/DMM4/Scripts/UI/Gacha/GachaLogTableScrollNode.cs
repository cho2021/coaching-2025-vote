using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GachaLogTableScrollNode : TableScrollNodeBase
{

    //見た目に必要なものを用意
    [SerializeField]
    Text CharaName = null;

    [SerializeField]
    Text ResultText = null;

    [SerializeField]
    Text Rank = null;

    [SerializeField]
    Text DateText = null;

    /// <summary>
    /// 映る際に見た目反映
    /// </summary>
    public override void onShow(int itemIndex)
    {
        GachaLogModel gachaLogCharacterModel = table[itemIndex] as GachaLogModel;
        CharaName.text = gachaLogCharacterModel.name;
        ResultText.text = gachaLogCharacterModel.result;
        DateText.text = gachaLogCharacterModel.date;

        switch (gachaLogCharacterModel.rank) {
            case 1:     Rank.text = "R";    break;
            case 2:     Rank.text = "SR";   break;
            case 3:     Rank.text = "SSR";  break;
            default:    Rank.text = "？";    break;
        }

    }

}

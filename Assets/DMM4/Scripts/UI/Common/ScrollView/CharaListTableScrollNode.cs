using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CharaListTableScrollNode : TableScrollNodeBase
{

    //CharaListの見た目に必要なものを用意
    [SerializeField]
    Text Label = null;

    [SerializeField]
    GameObject CharacterIcon;

    /// <summary>
    /// 映る際に見た目反映
    /// </summary>
    public override void onShow(int itemIndex)
    {
        CharaListNode charaListNode = (CharaListNode)table[itemIndex];
        Label.text = charaListNode.id+"\n"+charaListNode.name + "\nLv:" + charaListNode.lv;

        //キャラアイコンロード
        TextureAssetsManager.Instance.LoadTexture(CharacterIcon, charaListNode.iconUrl);
    }

}

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TableScrollNodeBase : TableNodeElement
{

    [SerializeField]
    GameObject Focus = null;

    [SerializeField]
    Button btn = null;

    public bool FocusOnly = false;

    /// <summary>
    /// フォーカス ON/OFF の表示をここに記述する
    /// </summary>
    public override void onEffectFocus(bool focus, bool isAnimation)
    {
        if(Focus != null) Focus.SetActive(focus);
    }

    /// <summary>
    /// 行の表示更新通知があった場合、ここで表示を更新する
    /// </summary>
    public override void onEffectChange(int itemIndex)
    {
        onShow(itemIndex);
        if(btn != null)
        {
            btn.onClick.RemoveAllListeners();
            btn.onClick.AddListener(()=> {
                if(!FocusOnly) OnPointerClick(itemIndex);
            });
        }
    }

    /// <summary>
    /// 見た目の調整だけ書く
    /// </summary>
    public virtual void onShow(int itemIndex)
    {
    }
}

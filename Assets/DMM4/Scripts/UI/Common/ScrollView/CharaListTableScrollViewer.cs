using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// キャラクター一覧用 NodeのClass
/// </summary>
public class CharaListNode
{
    public int id = 0;
    public string name = "";
    public int lv = 0;
    public string iconUrl = "";
}

/// <summary>
/// キャラクター一覧用 TableScrollViewer
/// </summary>
public class CharaListTableScrollViewer : TableScrollViewerBase
{

    
    public void CreateTableScroll(List<object> data = null, Action<object> OnClick = null)
    {
        //データ整形
        viewerList = new List<object>();
        for(int i = 0; i<data.Count; i++)
        {
            CharaListNode param = new CharaListNode();
            param.id = i;
            param.name = "リスト" + i + "番目くん";
            param.lv = i + 10;
            param.iconUrl = "https://dja6bo108gfe4.cloudfront.net/img/dummy/dummy" +((i % 20) +1).ToString("00") + ".png";
            viewerList.Add(param);
        }

        //データ渡してTableScroll作成
        init(viewerList, OnClick);

    }

}

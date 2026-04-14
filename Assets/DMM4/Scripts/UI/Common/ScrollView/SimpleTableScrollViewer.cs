using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// NodeのClass
/// </summary>
public class SimpleTableNode
{
    public int id = 0;
    public string name = "";
    public string description = "";
    public int num = 0;
    public string img_url = "";
}

/// <summary>
/// 一覧用 TableScrollViewer
/// </summary>
public class SimpleTableScrollViewer : TableScrollViewerBase
{
    //データ整形など 必要であればoverrideで書く
    //public override void CreateTableScroll<T>(List<T> data = null, Action<object> OnClick = null)
    //{
    //    viewerList = DataTable(data);

    //    //データ渡してTableScroll作成
    //    init(viewerList, OnClick);
    //}

    ////データ整形など 必要であればoverrideで書く
    //public override void Refresh<T>(List<T> data = null)
    //{
    //    viewerList = DataTable(data);
    //    RefreshNodeData(viewerList, true);//フォーカスリセットもする

    //    //データ渡してTableScrollリロード
    //    Refresh();
    //}


    ////データ整える
    //private List<object> DataTable<T>(List<T> data = null)
    //{
    //    viewerList = new List<object>();
    //    for (int i = 0; i < data.Count; i++)
    //    {
    //        viewerList.Add(data[i]);
    //    }
    //    return viewerList;
    //}
}

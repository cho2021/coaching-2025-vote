using System;
using System.Collections;
using System.Collections.Generic;
using System.Web;
using UnityEngine;


/// <summary>
/// TableScrollViewerを整理して使いやすくしたやつ
/// </summary>
public class TableScrollViewerBase : TableScrollViewer
{
    public List<object> viewerList = null;

    TableScrollViewer viewer = null;

    Action<object> OnClickAction;

    public void Awake()
    {
        viewer = this;
        viewer.Initialize();
        viewer.ResetTable();

        viewer.OnSelect.RemoveAllListeners();
        viewer.OnSelect.AddListener(OnSelectProc);
    }

    public void OnSelectProc(List<object> table, int itemIndex, int subIndex, bool isCancel)
    {
        //int row = (int)table[itemIndex];
        //Debug.Log($"selected vertical: {row}");

        //Debug.Log($"selected vertical: {itemIndex}");
        OnClickAction?.Invoke(table[itemIndex]);
    }

    public void reset()
    {
        viewer.ResetTable();
    }

    public void init(List<object> viewerList = null, Action<object> OnClick = null)
    {
        viewer?.Initialize();

        if (viewerList == null)
        {
            viewer.ResetTable();
        }
        else
        {
            viewer?.SetTable(viewerList);
            OnClickAction = OnClick;
        }
    }
    public void SetSelectIndex(int i = 0)
    {
        viewer?.SetSelectedIndex(i);
    }
    public void AddIndex(int i = 0)
    {
        viewer?.AddSelectedIndex(i, TableScrollViewer.ePositionMoveMode.ScrollMove);
    }

    public virtual void CreateTableScroll<T>(List<T> data = null, Action<object> OnClick = null)
    {
        viewerList = DataTable(data);

        //データ渡してTableScroll作成
        init(viewerList, OnClick);
    }
    public virtual void Refresh<T>(List<T> data = null)
    {
        viewerList = DataTable(data);
        RefreshNodeData(viewerList, true);//フォーカスリセットもする

        //データ渡してTableScrollリロード
        Refresh();
    }

    //データ整える
    public virtual List<object> DataTable<T>(List<T> data = null)
    {
        viewerList = new List<object>();
        for (int i = 0; i < data.Count; i++)
        {
            viewerList.Add(data[i]);
        }
        return viewerList;
    }
}

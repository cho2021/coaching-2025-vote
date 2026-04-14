using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;


public class PartyCanvasManager : CanvasManagerBase
{
    [SerializeField]
    private CharaListTableScrollViewer CharaListTableScrollViewer;

    [SerializeField]
    private Text debugText;

    public override IEnumerator OnEnableCoroutine(Action onComplete = null)
    {
        yield return new WaitForSeconds(1f);

        onComplete?.Invoke();
        yield break;
    }
    public override void Init()
    {
    }
    public override void Free()
    {
        CharaListTableScrollViewer.reset();
        debugText.text = "";
    }



    public void testScroll1()
    {
        SetTableScroll(0);
    }

    public void testScroll2()
    {
        SetTableScroll(1);
    }
    public void testScroll7()
    {
        SetTableScroll(2);
    }

    public void testScroll3()
    {
        SetTableScroll(18);
    }
    public void testScroll4()
    {
        SetTableScroll(10000);
    }
    private void SetTableScroll(int max)
    {
        CharaListTableScrollViewer.reset();
        debugText.text = "";


        //DBから受け取ったList<obj>があるとする。一旦仮で枠だけ再現
        List<object> viewerList = new List<object>();
        for (int i = 0; i < max; i++)
        {
            viewerList.Add(i);
        }

        //TableScrollView作成
        CharaListTableScrollViewer.CreateTableScroll(
            viewerList,
            (obj) => {
                //Nodeをクリックした際の処理
                CharaListNode param = (CharaListNode)obj;
                debugText.text = $"選択したキャラ「{param.name}」レベルは{param.lv}";
            });

    }
    public void testScrollSelected()
    {
        CharaListTableScrollViewer.SetSelectIndex(11);
    }
    public void testScrollAddSelectedIndexPlus()
    {
        CharaListTableScrollViewer.AddIndex(1);
    }
    public void testScrollAddSelectedIndexMinus()
    {
        CharaListTableScrollViewer.AddIndex(-1);
    }
}

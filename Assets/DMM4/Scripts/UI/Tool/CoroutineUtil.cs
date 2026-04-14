using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CoroutineUtil : MonoBehaviour
{
    public static CoroutineUtil Instance { get; private set; }
    private void Awake()
    {
        // If there is an instance, and it's not me, delete myself.
        if (Instance != null && Instance != this)
            Destroy(this);
        else
            Instance = this;

    }

    /// <summary>
    /// 同じソース内でならいける処理…
    /// </summary>
    /// <param name="OnComplete"></param>
    /// <param name="IEnumeratorList"></param>
    //public void aaa()
    //{
    //    CoroutineUtil.Instance.WhenAllCoroutine(
    //        () =>
    //        {
    //            DebugLogger.Log("========END========");
    //        },
    //        new Func<IEnumerator>(colA).Method.Name,
    //        new Func<IEnumerator>(colB).Method.Name,
    //        new Func<IEnumerator>(colC).Method.Name
    //        );
    //}
    public void WhenAllCoroutine(Action OnComplete, params string[] IEnumeratorList)
    {
        List<Coroutine> col = new List<Coroutine>();
        foreach (string methodName in IEnumeratorList)
        {
            col.Add(StartCoroutine(methodName));
        }
        StartCoroutine(CoroutineCheckCol(col, OnComplete));
    }
    private IEnumerator CoroutineCheckCol(List<Coroutine> col, Action OnComplete)
    {
        foreach (Coroutine _col in col)
        {
            yield return _col;
        }
        OnComplete();
    }




    public void WhenAllCoroutine(Action OnComplete, params Coroutine[] col)
    {
        StartCoroutine(CoroutineCheckCol(col, OnComplete));
    }
    private IEnumerator CoroutineCheckCol(Coroutine[] col, Action OnComplete)
    {
        foreach (Coroutine _col in col)
        {
            yield return _col;
        }
        OnComplete();
    }
}

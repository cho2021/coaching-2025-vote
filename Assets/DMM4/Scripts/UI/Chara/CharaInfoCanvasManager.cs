using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharaInfoCanvasManager : CanvasManagerBase
{

    public override IEnumerator OnEnableCoroutine(Action onComplete = null)
    {
        yield return new WaitForSeconds(1f);

        onComplete?.Invoke();
        yield break;
    }
    public override void Free()
    {
    }





}

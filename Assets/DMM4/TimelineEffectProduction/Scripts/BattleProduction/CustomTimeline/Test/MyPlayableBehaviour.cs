using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;

/// <summary> ƒNƒŠƒbƒv‚ÌU‚é•‘‚¢ </summary>
[Serializable]
public class MyPlayableBehaviour : PlayableBehaviour
{
    [Header("Ä¶ID")]
    public int PlayId;

    public override void OnGraphStart(Playable playable)
    {
        Debug.Log("PlayID" + PlayId);
    }
}
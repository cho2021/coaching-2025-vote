using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

public class UiControlClip : BaseClip
{
    public UiControlPlayableBehaviour template = new UiControlPlayableBehaviour(); // ƒpƒ‰ƒ[ƒ^

    public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
    {
        return ScriptPlayable<UiControlPlayableBehaviour>.Create(graph, template);
    }

  
}

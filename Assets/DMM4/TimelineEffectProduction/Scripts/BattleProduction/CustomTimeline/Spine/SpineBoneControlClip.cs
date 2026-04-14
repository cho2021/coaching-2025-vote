using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

public class SpineBoneControlClip : BaseClip
{
    public SpineBoneControlPlayableBehaviour template = new SpineBoneControlPlayableBehaviour(); // ƒpƒ‰ƒ[ƒ^


    //public ClipCaps clipCaps => ClipCaps.None;

    public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
    {
        return ScriptPlayable<SpineBoneControlPlayableBehaviour>.Create(graph, template);
    }
}

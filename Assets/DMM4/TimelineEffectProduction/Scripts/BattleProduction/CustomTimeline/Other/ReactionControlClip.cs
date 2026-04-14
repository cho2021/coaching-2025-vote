using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

public class ReactionControlClip : BaseClip
{
    public ReactionControlPlayableBehaviour template = new ReactionControlPlayableBehaviour(); // ƒpƒ‰ƒ[ƒ^
    //public ClipCaps clipCaps => ClipCaps.None;

    public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
    {
        return ScriptPlayable<ReactionControlPlayableBehaviour>.Create(graph, template);
    }


}

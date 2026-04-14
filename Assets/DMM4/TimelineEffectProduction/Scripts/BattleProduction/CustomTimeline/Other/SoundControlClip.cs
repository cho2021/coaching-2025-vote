using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

public class SoundControlClip : BaseClip
{
    public SoundControlPlayableBehaviour template = new SoundControlPlayableBehaviour(); // ƒpƒ‰ƒ[ƒ^
    //public ClipCaps clipCaps => ClipCaps.None;

    public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
    {
        return ScriptPlayable<SoundControlPlayableBehaviour>.Create(graph, template);
    }


}

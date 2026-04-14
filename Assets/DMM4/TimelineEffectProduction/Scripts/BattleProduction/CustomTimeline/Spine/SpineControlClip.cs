using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

public class SpineControlClip : BaseClip
{
    public SpineControlPlayableBehaviour template = new SpineControlPlayableBehaviour(); // ƒpƒ‰ƒ[ƒ^


    //public ClipCaps clipCaps => ClipCaps.None;

    public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
    {
        return ScriptPlayable<SpineControlPlayableBehaviour>.Create(graph, template);
    }


    //Ä¶ŒãŒ³‚É–ß‚·‚â‚Â‚ğŒã‚Å’Ç‰Á‚·‚é



}

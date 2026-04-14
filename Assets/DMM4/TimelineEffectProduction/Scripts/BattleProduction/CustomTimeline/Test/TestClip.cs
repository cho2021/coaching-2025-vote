using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

#if UNITY_EDITOR
using UnityEditor;
using UnityEditorInternal;
#endif

public class TestClip : BaseClip
{
    public TestPlayableBehaviour template = new TestPlayableBehaviour(); // ƒpƒ‰ƒ[ƒ^


    //public ClipCaps clipCaps => ClipCaps.None;

    public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
    {
        return ScriptPlayable<TestPlayableBehaviour>.Create(graph, template);
    }
}

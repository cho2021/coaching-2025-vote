using System;
using UnityEngine.Playables;

internal class TestInstanceObject
{
    public PlayableDirector Director { get; internal set; }

    internal void OnEvent(int playId)
    {
        throw new NotImplementedException();
    }
}
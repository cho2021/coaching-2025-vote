using System;
using UnityEngine;
using UnityEngine.Playables;

[CreateAssetMenu(fileName = "Data", menuName = "ScriptableObjects/ObjectControlInstanceObject")]
public class BaseInstanceObject : ScriptableObject
{
    public PlayableDirector Director { get; internal set; }

    internal void OnEvent(int playId)
    {
        throw new NotImplementedException();
    }
}
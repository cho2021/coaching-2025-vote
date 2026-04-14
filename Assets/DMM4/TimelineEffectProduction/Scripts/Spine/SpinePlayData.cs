using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[CreateAssetMenu(fileName = "SpinePlayData", menuName = "ScriptableObjects/CreateSpinePlayData")]
public class SpinePlayData : ScriptableObject
{
    public List<Data> Datas = new List<Data>();

    [Serializable]
    public class Data
    {
        public float StartTime = 0f;
        public bool Loop = false;
        public string TargetAnimationName = "";
        public string NextAnimationName = "";
    }
}

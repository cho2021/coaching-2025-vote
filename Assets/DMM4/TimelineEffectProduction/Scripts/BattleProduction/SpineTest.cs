using Spine.Unity;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpineTest : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        var a = this.gameObject.AddComponent<SkeletonUtility>();
        a.SpawnHierarchy(SkeletonUtilityBone.Mode.Override, false, false, false);
        var b = a.GetBoneRoot();
        var c =    b.Find("root/bone7");
        c.GetComponent<SkeletonUtilityBone>().position = true;
        c.transform.localPosition += new Vector3(-3f, 0f, 0f);

    }

    // Update is called once per frame
    void Update()
    {
        
    }
}

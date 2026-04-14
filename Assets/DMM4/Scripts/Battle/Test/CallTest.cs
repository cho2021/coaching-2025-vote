using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;

public class CallTest : MonoBehaviour
{
    //load group scriptobjects from addressables
    public void LoadGroup()
    {

        ScriptableObjectManager.Instance.GetGroupScriptableObject("Chara", (so) =>
        {
            foreach (var item in so)
            {
                Debug.Log(item.name);
            }
        });
    }

    public void LoadSO()
    {
        ScriptableObjectManager.Instance.GetScriptableObject("BaseHero", (so) =>
        {
            Debug.Log(so.name);
        });
    }
}

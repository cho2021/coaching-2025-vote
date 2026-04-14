using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public class CameraComponentSyncSepia : MonoBehaviour
{
    private void Awake()
    {
        OnDisable();
    }
    void OnEnable()
    {
        PostEffectsSwitch.Instance.Sepia(true);
    }
    void OnDisable()
    {
        PostEffectsSwitch.Instance.Sepia(false);
    }
}

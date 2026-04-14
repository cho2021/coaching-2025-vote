using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public class PostEffectsSwitch : MonoBehaviour
{
    [SerializeField] Volume volume_sepia;
    public static PostEffectsSwitch Instance { get; private set; }

    void Awake()
    {
        if (Instance != null && Instance != this)
            Destroy(this);
        else
            Instance = this;


        ResetAll();
    }

    private void ResetAll()
    {
        volume_sepia.enabled = false;
    }

    public void Sepia(bool b = true)
    {
        volume_sepia.enabled = b;
    }
}

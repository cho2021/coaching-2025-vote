using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AutoCanvasCamera : MonoBehaviour
{
    [SerializeField]
    private string LayerName = "Default";

    void OnEnable()
    {
        StartCoroutine(AwakeCoroutine());
    }
    IEnumerator AwakeCoroutine()
    {
        Canvas c = gameObject.GetComponent<Canvas>();

        while (Camera.main == null)
        {
            yield return null;
        }

        c.worldCamera = Camera.main;
        c.sortingLayerName = LayerName;

        yield break;
    }
}

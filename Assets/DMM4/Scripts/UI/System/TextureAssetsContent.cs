using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Web;
using UnityEngine;
using UnityEngine.UI;

public class TextureAssetsContent : MonoBehaviour
{
    //一旦作ってみた。
    //ImagePathに書いたものをロードして貼り付け

    [SerializeField]
    private string ImagePath;

    private bool isFinish = false;

    private void Awake()
    {
        StartCoroutine(col());
    }

    IEnumerator col()
    {
        while (TextureAssetsManager.Instance == null)
        {
            yield return null;
        }

        TextureAssetsManager.Instance.LoadTexture(gameObject, ImagePath, () => {
            isFinish = true;
            DebugLogger.Log("TextureAssetsContent finish " + gameObject.name);
        });

        yield break;
    }

}

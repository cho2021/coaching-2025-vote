using System;
using System.Collections;
using System.Collections.Generic;
using System.Web;
using UnityEngine;
using UnityEngine.UI;

public class BgCanvasManager : MonoBehaviour
{

    public static BgCanvasManager Instance { get; private set; }

    [SerializeField]
    private GameObject BgCanvasImage;

    [SerializeField]
    private GameObject BgCanvasBefore;

    private Animation _animation;

    private void Awake()
    {
        // If there is an instance, and it's not me, delete myself.
        if (Instance != null && Instance != this)
            Destroy(this);
        else
            Instance = this;

        _animation = gameObject.GetComponent<Animation>();
        _animation.playAutomatically = false;

        //DontDestroyOnLoad(this.gameObject);

    }

    public void BgChange(Texture after, Action onComplete = null)
    {
        BgCanvasBefore.GetComponent<RawImage>().texture = BgCanvasImage.GetComponent<RawImage>().texture;
        BgCanvasImage.GetComponent<RawImage>().texture = after;

        StartCoroutine(BgChangeCoroutine(onComplete));
    }

    IEnumerator BgChangeCoroutine(Action onComplete = null)
    {
        _animation.Play();

        //再生後は1フレーム待つ
        yield return null;

        while (_animation.isPlaying)
        {
            yield return null;
        }

        onComplete?.Invoke();

        yield break;
    }

}

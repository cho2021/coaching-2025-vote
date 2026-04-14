using Newtonsoft.Json;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UiHiddenController : MonoBehaviour
{

    [SerializeField] List<CanvasGroup> targetCanvasGroups;
    [SerializeField] float fadeTime = 0.2f;
    [SerializeField] GameObject ShowButton;

    private void Awake()
    {
        if (ShowButton != null) ShowButton.SetActive(false);
    }

    public void Hide()
    {
        StartCoroutine(ChangeAlpha(false, 1f, 0f));
        if(ShowButton != null) ShowButton.SetActive(true);
    }
    public void Show()
    {
        StartCoroutine(ChangeAlpha(true, 0f, 1f));
        if (ShowButton != null) ShowButton.SetActive(false);
    }

    private List<CanvasGroup> GetTargetList()
    {
        List<CanvasGroup> _list = new List<CanvasGroup>();

        foreach (CanvasGroup c in targetCanvasGroups)
        {
            _list.Add(c);
        }

        GameObject GlobalCanvas = GameObject.Find("GlobalCanvas");
        if (GlobalCanvas != null)
        {
            CanvasGroup c = GlobalCanvas.GetComponent<CanvasGroup>();
            if(c != null)
            {
                _list.Add(c);
            }
        }

        return _list;
    }

    IEnumerator ChangeAlpha(bool _show, float _startA, float _endA)
    {
        List<CanvasGroup> _taregtList = GetTargetList();

        foreach (CanvasGroup c in _taregtList)
        {
            c.alpha = _startA;
            c.blocksRaycasts = _show;
        }

        NowLoadingManager.showBlockRaycast();

        float time = 0;
        float FadeTime = 0.5f;

        time = 0;
        while (time <= FadeTime)
        {
            time += Time.deltaTime;
            foreach (CanvasGroup c in _taregtList)
            {
                c.alpha = _startA + ((_endA - _startA) * (time / fadeTime));
            }
            yield return null;
        }
        foreach (CanvasGroup c in _taregtList)
        {
            c.alpha = _endA;
        }

        NowLoadingManager.hide();

        yield break;
    }
}

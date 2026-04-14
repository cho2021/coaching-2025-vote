using Newtonsoft.Json;
using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class HomeWordController : MonoBehaviour
{

    [SerializeField]
    Text character_name;

    [SerializeField]
    Text character_text;

    [SerializeField]
    TypefaceAnimator typefaceAnimator;

    public void Show()
    {
        gameObject.SetActive(true);
    }

    public void Hide()
    {
        gameObject.SetActive(false);
    }

    public void init(string _name, string _text)
    {
        character_name.text = _name;
        character_text.text = _text;

        typefaceAnimator.progress = 0f;
        typefaceAnimator.Play();
    }

    public void Replay()
    {
        typefaceAnimator.progress = 0f;
        typefaceAnimator.Play();
    }
}

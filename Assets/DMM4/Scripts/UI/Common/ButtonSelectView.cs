using System;
using System.Collections;
using System.Collections.Generic;
using System.Web;
using UnityEngine;
using UnityEngine.UI;

public class ButtonSelectView : MonoBehaviour
{

    [SerializeField]
    private GameObject NormalView;

    [SerializeField]
    private GameObject SelectedView;

    private CanvasGroup NormalViewCG;
    private CanvasGroup SelectedViewCG;

    private void Awake()
    {
        NormalView.SetActive(true);
        SelectedView.SetActive(true);
        NormalViewCG = NormalView.GetComponent<CanvasGroup>();
        SelectedViewCG = SelectedView.GetComponent<CanvasGroup>();

        ViewNormal();
    }

    
    // alphaでやる
    public void ViewNormal()
    {
        NormalViewCG.alpha = 1f;
        SelectedViewCG.alpha = 0f;
    }
    public void ViewSelected()
    {
        NormalViewCG.alpha = 0f;
        SelectedViewCG.alpha = 1f;
    }

}

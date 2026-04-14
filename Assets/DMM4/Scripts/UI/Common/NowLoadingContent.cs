using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class NowLoadingContent : UIBase
{
    [SerializeField]
    private GameObject black;

    [SerializeField]
    private GameObject white;

    [SerializeField]
    private GameObject text;

    const float black_alpha = 0.59f;

    public void ShowNormal()
    {
        black.GetComponent<CanvasGroup>().alpha = black_alpha;
        white.GetComponent<CanvasGroup>().alpha = 0;
        text.GetComponent<CanvasGroup>().alpha = 1;
    }
    public void ShowTextOnly()
    {
        black.GetComponent<CanvasGroup>().alpha = 0;
        white.GetComponent<CanvasGroup>().alpha = 0;
        text.GetComponent<CanvasGroup>().alpha = 1;
    }
    public void ShowBlockRaycast()
    {
        black.GetComponent<CanvasGroup>().alpha = 0;
        white.GetComponent<CanvasGroup>().alpha = 0;
        text.GetComponent<CanvasGroup>().alpha = 0;
    }
    public void ShowFullBlock()
    {
        black.GetComponent<CanvasGroup>().alpha = 1;
        white.GetComponent<CanvasGroup>().alpha = 0;
        text.GetComponent<CanvasGroup>().alpha = 1;
    }
    public void ShowFullWhite()
    {
        black.GetComponent<CanvasGroup>().alpha = 0;
        white.GetComponent<CanvasGroup>().alpha = 1;
        text.GetComponent<CanvasGroup>().alpha = 1;
    }

    public void ShowFadeBlackStart()
    {
        black.GetComponent<CanvasGroup>().alpha = 0;
        white.GetComponent<CanvasGroup>().alpha = 0;
        text.GetComponent<CanvasGroup>().alpha = 1;
    }
    public void ShowFadeBlackEnd()
    {
        black.GetComponent<CanvasGroup>().alpha = 1;
        white.GetComponent<CanvasGroup>().alpha = 0;
        text.GetComponent<CanvasGroup>().alpha = 1;
    }
    public void ShowBlockRaycastFadeBlackEnd()
    {
        black.GetComponent<CanvasGroup>().alpha = 1;
        white.GetComponent<CanvasGroup>().alpha = 0;
        text.GetComponent<CanvasGroup>().alpha = 0;
    }
    public CanvasGroup ShowFadeBlackTargetCanvasGroup()
    {
        return black.GetComponent<CanvasGroup>();
    }
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NowLoadingManager : CanvasManagerBase
{
    private const string object_name = "NowLoadingCanvas";
    private static GameObject _now_loading_obj = null;

    public static GameObject Instant()
    {
        DebugLogger.Log("NowLoading On");


        //重複でshowが呼ばれても1つしか存在させない
        if (_now_loading_obj == null)
        {
            _now_loading_obj = UIObjPool.Instance.SpawnFromPool(object_name, null, true);
        }
        _now_loading_obj.SetActive(true);


        return _now_loading_obj;
    }
    public static void show()
    {
        Instant().GetComponent<NowLoadingContent>().ShowNormal();
    }
    public static void showTextOnly()
    {
        Instant().GetComponent<NowLoadingContent>().ShowTextOnly();
    }
    public static void showBlockRaycast()
    {
        Instant().GetComponent<NowLoadingContent>().ShowBlockRaycast();
    }
    public static void showFull()
    {
        Instant().GetComponent<NowLoadingContent>().ShowFullBlock();
    }
    public static void showFullWhite()
    {
        Instant().GetComponent<NowLoadingContent>().ShowFullWhite();
    }



    public static void hide()
    {
        DebugLogger.Log("NowLoading Off");
        UIObjPool.Instance.RecycleToPool(_now_loading_obj);
    }














    public static void showFadeBlack(MonoBehaviour _behaviour)
    {
        Instant().GetComponent<NowLoadingContent>().ShowFadeBlackStart();
        _behaviour.StartCoroutine(FadeShowCoroutine(Instant().GetComponent<NowLoadingContent>().ShowFadeBlackTargetCanvasGroup()));
    }
    public static void hideFadeBlack(MonoBehaviour _behaviour)
    {
        Instant().GetComponent<NowLoadingContent>().ShowFadeBlackEnd();
        _behaviour.StartCoroutine(FadeHideCoroutine(Instant().GetComponent<NowLoadingContent>().ShowFadeBlackTargetCanvasGroup()));
    }
    public static void hideBlockRaycastFadeBlack(MonoBehaviour _behaviour)
    {
        Instant().GetComponent<NowLoadingContent>().ShowBlockRaycastFadeBlackEnd();
        _behaviour.StartCoroutine(FadeHideCoroutine(Instant().GetComponent<NowLoadingContent>().ShowFadeBlackTargetCanvasGroup()));
    }
    public static float FadeTime = 0.75f;
    private static IEnumerator FadeShowCoroutine(CanvasGroup _TargetCanvasGroup)
    {
        //表示
        float time = 0f;
        while (time <= FadeTime)
        {
            time += Time.deltaTime;
            _TargetCanvasGroup.alpha = (time / FadeTime);
            yield return null;
        }
        _TargetCanvasGroup.alpha = 1f;

        yield break;
    }
    private static IEnumerator FadeHideCoroutine(CanvasGroup _TargetCanvasGroup)
    {
        //表示
        float time = 0f;
        while (time <= FadeTime)
        {
            time += Time.deltaTime;
            _TargetCanvasGroup.alpha = 1f - (time / FadeTime);
            yield return null;
        }
        _TargetCanvasGroup.alpha = 0f;

        hide();

        yield break;
    }







}

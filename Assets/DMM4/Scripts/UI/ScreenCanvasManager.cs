using System;
using System.Collections;
using System.Collections.Generic;
using System.Web;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ScreenCanvasManager : MonoBehaviour
{

    public static ScreenCanvasManager Instance { get; private set; }

    private static List<GameObject> ShowCanvasList;

    public static string SCENE_NAME_MAIN = "Main";
    public static string SCENE_NAME_ADV = "Adv";
    public static string SCENE_NAME_BATTLE = "Battle";
    public static string[] scene_list = new string[] { SCENE_NAME_MAIN, SCENE_NAME_ADV, SCENE_NAME_BATTLE };

    public static string CANVAS_NAME_TITLE = "TitleCanvas";
    public static string CANVAS_NAME_HOME = "HomeCanvas";
    public static string CANVAS_NAME_CHARA = "CharaCanvas";
    public static string CANVAS_NAME_CHARA_INFO = "CharaInfoCanvas";
    public static string CANVAS_NAME_PARTY = "PartyCanvas";
    public static string CANVAS_NAME_STORY = "StoryCanvas";
    public static string CANVAS_NAME_QUEST = "QuestCanvas";
    public static string CANVAS_NAME_BASE = "BaseCanvas";
    public static string CANVAS_NAME_GACHA = "GachaCanvas";
    public static string CANVAS_NAME_SHOP = "ShopCanvas";

    const string DefaultCanvasName = "BootCanvas";
    const string CONST_UI_OBJ_POOL = "UIObjPool";
    const string CONST_MAIN_CANVAS_ROOT = "MainCanvasRoot";
    const string CONST_GLOBAL_CANVAS_ROOT = "GlobalCanvasRoot";
    const string CONST_FRONT_CANVAS_ROOT = "FrontCanvasRoot";
    const string CONST_GLOBAL_CANVAS = "GlobalCanvas";
    

    /// <summary>
    /// グローバルメニューが非表示になるもの
    /// </summary>
    private static List<string> GlobalCanvasHidden = new List<string>{ "BootCanvas", "TitleCanvas" };

    /// <summary>
    /// そこにいく際に画面転換演出がいるもの 予定
    /// </summary>
    private static List<string> InTransitionRuleCanvas = new List<string> {  };

    /// <summary>
    /// そこから抜ける際に画面転換演出がいるもの
    /// </summary>
    private static List<string> OutTransitionRuleCanvas = new List<string> { "TitleCanvas" };

    private static Dictionary<string, GameObject> _targetPool = new Dictionary<string, GameObject>();

    private GameObject LastOpenMainCanvas = null;



    //Scene関係
    private string OpenSceneName = "";
    private List<string> LoadedScene = new List<string>();




    public static GameObject TargetObj(string name)
    {
        GameObject tmp = null;
        if (!_targetPool.ContainsKey(name))
        {
            tmp = GameObject.Find(name);
            if (tmp != null) _targetPool.Add(name, tmp);
        }

        if (_targetPool.ContainsKey(name)) tmp = _targetPool[name];

        return tmp;
    }
    public static GameObject GetMainCanvas()
    {
        return TargetObj(CONST_MAIN_CANVAS_ROOT);
    }
    public static GameObject GetGlobalCanvas()
    {
        return TargetObj(CONST_GLOBAL_CANVAS_ROOT);
    }
    public static GameObject GetFrontCanvas()
    {
        return TargetObj(CONST_FRONT_CANVAS_ROOT);
    }
    


    private void Awake()
    {
        // If there is an instance, and it's not me, delete myself.
        if (Instance != null && Instance != this)
            Destroy(this);
        else
            Instance = this;

        Application.targetFrameRate = 60;

        //DontDestroyOnLoad(this.gameObject);

        ////frontは各シーンでもいる気がする説
        //DontDestroyOnLoad(TargetObj(CONST_FRONT_CANVAS_ROOT));

        //今開いているシーン
        SetOpenSceneName();

        StartCoroutine(AwakeCoroutine());
    }
    IEnumerator AwakeCoroutine()
    {
        // poolの生成を待つ
        if (TargetObj(CONST_UI_OBJ_POOL).transform.childCount == 0)
        {
            yield return null;
        }

        //初期化開始
        InitMainCanvasRoot();

        yield break;
    }


    //初期化
    private void InitMainCanvasRoot()
    {
        if (OpenSceneName == SCENE_NAME_MAIN)
        {
            ChangeCanvas(DefaultCanvasName);
        }
    }


    /// <summary>
    /// MainCanvasの切り替え
    /// </summary>
    public void ChangeCanvas(string target)
    {
        DebugLogger.Log("ChangeCanvas " + target + "");

        Action act = () => {
            resetMainCanvas();
            onCanvasObjectPool(target);
        };

        if (LastOpenMainCanvas != null)
        {
            //前いたCanvasの終了演出

            StartCoroutine(onCanvasAnimationCoroutine(
                false,
                LastOpenMainCanvas,
                () => {
                    act();
                }));
        }
        else
        {
            act();
        }


    }

    /// <summary>
    /// MainCanvasに重ねて表示
    /// </summary>
    public void AddCanvas(string target)
    {
        onCanvasObjectPool(target);
    }



    /// <summary>
    /// MainCanvasをまっさらにする
    /// </summary>
    private void resetMainCanvas()
    {
        //poolに戻す
        GameObject MainCanvasRoot = GetMainCanvas();
        while (MainCanvasRoot != null && MainCanvasRoot.transform.childCount > 0)
        {
            //foreach内で移動させると配列がリアルタイムで変わるため最後まで回らない。のでwhileで繰り返す

            foreach (Transform child in MainCanvasRoot.transform)
            {
                if (UIObjPool.Instance.TryRecycleToPool(child.gameObject))
                {
                    UIObjPool.Instance.RecycleToPool(child.gameObject);
                }
                else
                {
                    //移動できなかったもの
                    child.parent = null;
                    Destroy(child.gameObject);
                }
            }
        }

        GameObject GlobalCanvasRoot = GetGlobalCanvas();
        while (GlobalCanvasRoot != null && GlobalCanvasRoot.transform.childCount > 0)
        {
            //foreach内で移動させると配列がリアルタイムで変わるため最後まで回らない。のでwhileで繰り返す

            foreach (Transform child in GlobalCanvasRoot.transform)
            {
                if (UIObjPool.Instance.TryRecycleToPool(child.gameObject))
                {
                    UIObjPool.Instance.RecycleToPool(child.gameObject);
                }
                else
                {
                    //移動できなかったもの
                    child.parent = null;
                    Destroy(child.gameObject);
                }
            }
        }

        GameObject FrontCanvasRoot = GetFrontCanvas();
        while (FrontCanvasRoot != null && FrontCanvasRoot.transform.childCount > 0)
        {
            //foreach内で移動させると配列がリアルタイムで変わるため最後まで回らない。のでwhileで繰り返す

            foreach (Transform child in FrontCanvasRoot.transform)
            {
                if (UIObjPool.Instance.TryRecycleToPool(child.gameObject))
                {
                    UIObjPool.Instance.RecycleToPool(child.gameObject);
                }
                else
                {
                    //移動できなかったもの
                    child.parent = null;
                    Destroy(child.gameObject);
                }
            }
        }
    }



    /// <summary>
    /// MainCanvasを開く処理 最終的にはここに集う
    /// </summary>
    private void onCanvasObjectPool(string target)
    {
        //タイトル画面で問答無用リセット
        if (target == CANVAS_NAME_TITLE)
        {
            resetMainCanvas();
        }


        //poolから呼び出す
        GameObject MainCanvasRoot = GetMainCanvas();
        GameObject targetObj = UIObjPool.Instance.SpawnFromPool(target, MainCanvasRoot.transform);

        if (targetObj == null)
        {
            DebugLogger.LogError("ChangeCanvas " + target + " is NULL");
        }

        //開いたCanvasの保存
        LastOpenMainCanvas = targetObj;

        //グローバルメニュー連動
        CanvasGroup cg = TargetObj(CONST_GLOBAL_CANVAS).GetComponent<CanvasGroup>();
        cg.alpha = (GlobalCanvasHidden.Contains(target) ? 0 : 1);
        cg.blocksRaycasts = (GlobalCanvasHidden.Contains(target) ? false : true);
        GlobalMenuManager.Instance.GlobalMenuView(target);

        //開く演出
        StartCoroutine(onCanvasAnimationCoroutine(
            true,
            targetObj, 
            ()=> {
            }));
    }

    /// <summary>
    /// 演出用コルーチン
    /// </summary>
    /// <param name="isIn">trueが開始、falseが終了</param>
    IEnumerator onCanvasAnimationCoroutine(bool isIn = true, GameObject targetObj=null, Action PlayAnimAction=null)
    {
        bool wait = true;

        CanvasStateController targetState = targetObj.GetComponent<CanvasStateController>();

        if (targetState != null)
        {
            NowLoadingManager.showTextOnly();

            if (isIn)
            {
                //開く先のCanvasのInitが終わるまで待つ
                targetState.OnEnableAction?.Invoke();
                while (!targetState.IsInit)
                {
                    yield return null;
                }


                //背景切り替え
                BgCanvasManager.Instance.BgChange(targetState.BgTexture);


                //Transition切り替えがあるならoffへ
                wait = true;
                TransitionRuleController.Instance.CheckOff(() => {
                    wait = false;
                });
                while (wait)
                {
                    yield return null;
                }

                //演出前にやりたいこと
                targetState.OnAnimInAction?.Invoke();
            }
            else if (!isIn)
            {
                //演出前にやりたいこと
                targetState.OnAnimOutAction?.Invoke();
            }

            //アニメーションあれば再生
            if (isIn && targetState.AnimationIn != null)
            {
                NowLoadingManager.hide();
                NowLoadingManager.showBlockRaycast();
                wait = true;
                targetState.PlayAnimationIn(
                    () => {
                    },
                    () => {
                        wait = false;
                    });
            }
            else if (!isIn && targetState.AnimationOut != null)
            {
                NowLoadingManager.hide();
                NowLoadingManager.showBlockRaycast();
                wait = true;
                targetState.PlayAnimationOut(
                    () => {
                    },
                    () => {
                        wait = false;
                    });
            }
            else
            {
                DebugLogger.Log("Init anim miss");
                wait = false;
            }

        }
        else
        {
            DebugLogger.Log("csc nothing " + targetObj.name);
            wait = false;
        }

        while (wait)
        {
            yield return null;
        }


        //Transition切り替え
        if (!isIn && OutTransitionRuleCanvas.Contains(targetObj.name))
        {
            wait = true;
            TransitionRuleController.Instance.On(() => {
                wait = false;
            });
            while (wait)
            {
                yield return null;
            }
        }


        //解放処理
        if (!isIn) targetState.OnDisableAction?.Invoke();

        NowLoadingManager.hide();
        PlayAnimAction();

        yield break;
    }



    /// <summary>
    /// Canvas強制切り替え 元々開いていたCanvasの終了演出はしないで画面転換演出で移動
    /// </summary>
    public void ForcedChangeCanvas(string target)
    {
        StartCoroutine(ForcedChangeCanvasCol(target, ()=> { }));
    }
    IEnumerator ForcedChangeCanvasCol(string target = "", Action OnComplete = null)
    {
        bool wait = true;
        TransitionRuleController.Instance.On(() => {
            wait = false;
        });
        while (wait)
        {
            yield return null;
        }

        resetMainCanvas();

        onCanvasObjectPool(target);

        OnComplete?.Invoke();

        yield break;
    }


    //private void ResetCanvasTransform(GameObject targetObj)
    //{
    //    Transform trans = targetObj.transform;
    //    RectTransform rect = (RectTransform)targetObj.transform;

    //    trans.parent = GetMainCanvas().transform;
    //    trans.localPosition = Vector3.zero;
    //    trans.localScale = Vector3.one;

    //    rect.anchorMin = new Vector2(0, 0);
    //    rect.anchorMax = new Vector2(1, 1);
    //    rect.offsetMin = new Vector2(0, 0);
    //    rect.offsetMax = new Vector2(0, 0);

    //    targetObj.SetActive(true);
    //}










    /// <summary>
    /// 今開いてるScene
    /// </summary>
    private void SetOpenSceneName()
    {
        if (OpenSceneName == "")
        {
            int cnt = 0;
            foreach (string name in scene_list)
            {
                Scene scene = SceneManager.GetSceneByName(name);
                if (scene.IsValid())
                {
                    OpenSceneName = name;
                    if (!LoadedScene.Contains(name)) LoadedScene.Add(name);
                    cnt++;
                }
            }
            //対象Sceneを1つも開いてない場合はMainを開く
            if (cnt == 0)
            {
                OpenSceneName = SCENE_NAME_MAIN;
                SceneManager.LoadScene(OpenSceneName, LoadSceneMode.Additive);
                LoadedScene.Add(OpenSceneName);
            }
        }
    }
    /// <summary>
    /// Scene切り替え処理
    /// </summary>
    public void ChangeScene(string SceneName = "", Action OnComplete = null)
    {
        StartCoroutine(ChangeSceneCol(SceneName, ()=> { }));
    }
    IEnumerator ChangeSceneCol(string SceneName = "", Action OnComplete = null)
    {
        bool wait = true;

        DebugLogger.Log("SceneName " + SceneName);

        //Transition切り替え
        wait = true;
        TransitionRuleController.Instance.On(() => {
            wait = false;
        });
        while (wait)
        {
            yield return null;
        }





        //Main以外は破棄
        foreach (string name in ScreenCanvasManager.scene_list)
        {
            if (name == SCENE_NAME_MAIN) continue;

            Scene unload_scene = SceneManager.GetSceneByName(name);
            if (unload_scene.IsValid())
            {
                yield return SceneManager.UnloadSceneAsync(name);
                LoadedScene.Remove(name);
            }
        }

        //開く
        bool _FirstMainOpen = false;
        OpenSceneName = SceneName;
        if (!LoadedScene.Contains(OpenSceneName))
        {
            yield return SceneManager.LoadSceneAsync(OpenSceneName, LoadSceneMode.Additive);
            LoadedScene.Add(OpenSceneName);

#if UNITY_EDITOR
            //Advとかから開いたとき用 初めてMainを開くときもInit実行
            if (OpenSceneName == SCENE_NAME_MAIN)
            {
                _FirstMainOpen = true;
                InitMainCanvasRoot();
            }
#endif
        }
        Scene scene = SceneManager.GetSceneByName(OpenSceneName); //一応チェック
        while (!scene.IsValid() && !scene.isLoaded)
        {
            yield return null;
        }

        //Mainは残り続けるので内容をActiveで切り替える…
        Scene main_scene = SceneManager.GetSceneByName(SCENE_NAME_MAIN);
        if (main_scene.IsValid())
        {
            foreach (var rootGameObject in main_scene.GetRootGameObjects())
            {
                rootGameObject.SetActive((OpenSceneName == SCENE_NAME_MAIN));
            }
        }




        //Mainの時はonCanvasAnimationCoroutineでOffされるのでいらない
        if (!_FirstMainOpen)
        {
            //Transition切り替え
            wait = true;
            TransitionRuleController.Instance.Off(() => {
                wait = false;
            });
            while (wait)
            {
                yield return null;
            }
        }


        OnComplete?.Invoke();

        yield break;
    }




    public void MemoryFree()
    {
        //AssetusManagerの分 TextureAssetsManager経由で…。
        TextureAssetsManager.Instance.MemoryFree();

        System.GC.Collect();
        Resources.UnloadUnusedAssets();
    }





}

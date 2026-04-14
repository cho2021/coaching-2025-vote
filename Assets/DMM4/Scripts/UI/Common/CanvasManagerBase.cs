using System;
using System.Collections;
using System.Collections.Generic;
using System.Web;
using UnityEngine;

[RequireComponent(typeof(CanvasGroup))]
[RequireComponent(typeof(CanvasStateController))]

public class CanvasManagerBase : MonoBehaviour
{
    private CanvasStateController _canvasState;
    public CanvasStateController canvasState
    {
        get
        {
            if (_canvasState == null) _canvasState = GetComponent<CanvasStateController>();
            return _canvasState;
        }
    }
        
    private static GameObject _networkManagerObj;
    public static GameObject networkManagerObj
    {
        get
        {
            if (_networkManagerObj == null) _networkManagerObj = GameObject.Find("NetworkManager");
            return _networkManagerObj;
        }
    }

    private static DmmApiManager _dmmApiManager;
    public static DmmApiManager dmmApiManager
    {
        get
        {
            if (_dmmApiManager == null) _dmmApiManager = networkManagerObj.GetComponent<DmmApiManager>();
            return _dmmApiManager;
        }
    }

    private static NetworkManager _networkManager;
    public static NetworkManager networkManager
    {
        get
        {
            if (_networkManager == null) _networkManager = networkManagerObj.GetComponent<NetworkManager>();
            return _networkManager;
        }
    }

    public static GameObject Instatnt(string object_name)
    {
        return UIObjPool.Instance.SpawnFromPool(object_name, ScreenCanvasManager.GetMainCanvas().transform);
    }
    public static GameObject InstatntFront(string object_name)
    {
        return UIObjPool.Instance.SpawnFromPool(object_name, ScreenCanvasManager.GetFrontCanvas().transform);
    }

    private CanvasGroup _canvasGroup;
    public CanvasGroup canvasGroup
    {
        get
        {
            if (_canvasGroup == null) _canvasGroup = GetComponent<CanvasGroup>();
            return _canvasGroup;
        }
    }





    void OnEnable()
    {
        canvasState.IsInit = false;
    }
    public void Awake()
    {
        canvasState.OnEnableAction.AddListener(() => {
            //Canvas表示時点

            //Enable時にはalpha0
            canvasGroup.alpha = 0f;

            //初期化前割込み処理あれば
            OnEnableProc();

            //初期化処理
            Init();
            Free();

            //初期化類予定
            StartCoroutine(OnEnableCoroutine(() => {

                //初期化終わり
                canvasState.IsInit = true;
                StartProc();

            }));
        });

        canvasState.OnAnimInAction.AddListener(() => {
            //表示演出タイミングで表示
            canvasGroup.alpha = 1f;
        });

        canvasState.OnDisableAction.AddListener(() => {
            //Canvas非表示時点
            Free();
        });
    }

    /// <summary>
    /// 初期化前割込み処理あれば
    /// </summary>
    public virtual void OnEnableProc() { }

    /// <summary>
    /// 画面ごと初期化処理 Canvas表示時にだけする処理
    /// </summary>
    public virtual void Init() { }

    /// <summary>
    /// 画面ごと解放処理 Canvas表示時と非表示時にする処理
    /// </summary>
    public virtual void Free() { }

    /// <summary>
    /// 画面ごと初期化終了後処理
    /// </summary>
    public virtual void StartProc() { }

    /// <summary>
    /// 通信や非同期が発生する初期化処理はoverrideでここに書く
    /// </summary>
    public virtual IEnumerator OnEnableCoroutine(Action onComplete = null)
    {
        onComplete?.Invoke();
        yield break;
    }
}

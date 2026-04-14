using System;
using System.Collections;
using System.Collections.Generic;
using System.Web;
using UnityEngine;

public class PlayerDataManager : MonoBehaviour
{

    public static PlayerDataManager Instance { get; private set; }


    private DmmApiManager _dmmApiManager;
    public DmmApiManager dmmApiManager
    {
        get
        {
            if (_dmmApiManager == null) _dmmApiManager = gameObject.GetComponent<DmmApiManager>();
            return _dmmApiManager;
        }
    }

    private NetworkManager _networkManager;
    public NetworkManager networkManager
    {
        get
        {
            if (_networkManager == null) _networkManager = gameObject.GetComponent<NetworkManager>();
            return _networkManager;
        }
    }


    private void Awake()
    {
        // If there is an instance, and it's not me, delete myself.
        if (Instance != null && Instance != this)
            Destroy(this);
        else
            Instance = this;

    }


    /// <summary>
    /// user_dataの再取得 ヘッダー更新用
    /// </summary>
    public void ReloadPlayerData(Action OnComplete=null)
    {

        NowLoadingManager.show();

        //ヘッダーの更新
        networkManager.GetResponsesFromServer(
        DefineServerInfo.USERDATA,
        (responses) =>
        {
            var tmp = responses;
            DebugLogger.Log(responses);

            if (tmp.user_data != null)
            {
                //UserDataLocalDB user = new UserDataLocalDB();
                //user.AddOrUpdateUserData(responses.user_data);

                //ヘッダー更新
                GlobalMenuManager.Instance.SetHeaderParams_UserData(responses.user_data);
            }

            NowLoadingManager.hide();

            OnComplete?.Invoke();
        });
    }
    /// <summary>
    /// NowLoading無しでuser_dataの再取得 ヘッダー更新用
    /// </summary>
    public void ReloadPlayerDataSilent(Action OnComplete = null)
    {
        //ヘッダーの更新
        networkManager.GetResponsesFromServer(
        DefineServerInfo.USERDATA,
        (responses) =>
        {
            var tmp = responses;
            DebugLogger.Log(responses);

            if (tmp.user_data != null)
            {
                //UserDataLocalDB user = new UserDataLocalDB();
                //user.AddOrUpdateUserData(responses.user_data);

                //ヘッダー更新
                GlobalMenuManager.Instance.SetHeaderParams_UserData(responses.user_data);
            }

            OnComplete?.Invoke();
        });
    }


}

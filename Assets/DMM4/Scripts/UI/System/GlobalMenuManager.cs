using System;
using System.Collections;
using System.Collections.Generic;
using System.Web;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class GlobalMenuManager : MonoBehaviour
{

    public static GlobalMenuManager Instance { get; private set; }

    public enum GLOBAL_MENU_SCENE {
        //HomeCanvas = 0,
        StoryCanvas = 0,
        CharaCanvas,
        QuestCanvas,
        BaseCanvas,
        GachaCanvas,
        ShopCanvas
    }

    /// <summary>
    /// グローバルメニューを押したことにするために連動するもの紐づけ
    /// </summary>
    public Dictionary<string, GLOBAL_MENU_SCENE> GlobalMenuConnect = new Dictionary<string, GlobalMenuManager.GLOBAL_MENU_SCENE>() {
        //{ScreenCanvasManager.CANVAS_NAME_HOME,          GLOBAL_MENU_SCENE.HomeCanvas    },
        {ScreenCanvasManager.CANVAS_NAME_CHARA,         GLOBAL_MENU_SCENE.CharaCanvas   },
        {ScreenCanvasManager.CANVAS_NAME_CHARA_INFO,    GLOBAL_MENU_SCENE.CharaCanvas   },
        {ScreenCanvasManager.CANVAS_NAME_PARTY,         GLOBAL_MENU_SCENE.CharaCanvas   },
        {ScreenCanvasManager.CANVAS_NAME_STORY,         GLOBAL_MENU_SCENE.StoryCanvas   },
        {ScreenCanvasManager.CANVAS_NAME_QUEST,         GLOBAL_MENU_SCENE.QuestCanvas   },
        {ScreenCanvasManager.CANVAS_NAME_BASE,          GLOBAL_MENU_SCENE.BaseCanvas    },
        {ScreenCanvasManager.CANVAS_NAME_GACHA,         GLOBAL_MENU_SCENE.GachaCanvas   },
        {ScreenCanvasManager.CANVAS_NAME_SHOP,          GLOBAL_MENU_SCENE.ShopCanvas    },
    };

    [SerializeField]
    private GameObject[] GlobalMenuButton;

    [SerializeField]
    private Text NameText;

    [SerializeField]
    private Text PLvText;

    [SerializeField]
    private Text StoneText;

    public UserDataModel global_user_data;

    private void Awake()
    {
        // If there is an instance, and it's not me, delete myself.
        if (Instance != null && Instance != this)
            Destroy(this);
        else
            Instance = this;

        //とりあえず起動時は消しておく
        gameObject.GetComponent<CanvasGroup>().alpha = 0f;
    }

    /// <summary>
    /// グローバルメニューの切り替え
    /// </summary>
    public void ChangeHome()
    {
        ChangeGlobalScene(ScreenCanvasManager.CANVAS_NAME_HOME);
    }
    public void ChangeChara()
    {
        ChangeGlobalScene(ScreenCanvasManager.CANVAS_NAME_CHARA);
    }
    public void ChangeParty()
    {
        ChangeGlobalScene(ScreenCanvasManager.CANVAS_NAME_PARTY);
    }
    public void ChangeStory()
    {
        ChangeGlobalScene(ScreenCanvasManager.CANVAS_NAME_STORY);
    }
    public void ChangeQuest()
    {
        ChangeGlobalScene(ScreenCanvasManager.CANVAS_NAME_QUEST);
    }
    public void ChangeBase()
    {
        ChangeGlobalScene(ScreenCanvasManager.CANVAS_NAME_BASE);
    }
    public void ChangeGacha()
    {
        ChangeGlobalScene(ScreenCanvasManager.CANVAS_NAME_GACHA);
    }
    public void ChangeShop()
    {
        ChangeGlobalScene(ScreenCanvasManager.CANVAS_NAME_SHOP);
    }


    /// <summary>
    /// グローバルメニューの切り替え処理元
    /// </summary>
    private void ChangeGlobalScene(string scene_name)
    {
        ScreenCanvasManager.Instance.ChangeCanvas(scene_name);

        GlobalMenuView(scene_name);
    }

    /// <summary>
    /// グローバルメニューの見た目
    /// </summary>
    public void GlobalMenuView(string scene_name)
    {
        if (GlobalMenuConnect.ContainsKey(scene_name))
        {
            int scene_id = (int)GlobalMenuConnect[scene_name];

            for (int i = 0; i < GlobalMenuButton.Length; i++)
            {
                if (i == scene_id)
                {
                    GlobalMenuButton[i].GetComponent<ButtonSelectView>().ViewSelected();
                }
                else
                {
                    GlobalMenuButton[i].GetComponent<ButtonSelectView>().ViewNormal();
                }
            }
            EventSystem.current.SetSelectedGameObject(null);
        }
        else
        {
            for (int i = 0; i < GlobalMenuButton.Length; i++)
            {
                GlobalMenuButton[i].GetComponent<ButtonSelectView>().ViewNormal();
            }
            EventSystem.current.SetSelectedGameObject(null);
        }

    }

    /// <summary>
    /// グローバルメニュー ヘッダーの更新 user_data
    /// </summary>
    public void SetHeaderParams_UserData(UserDataModel user_data)
    {
        global_user_data = user_data;

        //プレイヤー名
        NameText.text = user_data.name;

        //プレイヤーレベル
        PLvText.text = user_data.level.ToString();

        //所持石
        StoneText.text = (user_data.starstone + user_data.starstone_free).ToString();
    }



    /// <summary>
    /// ヘッダーメニューボタン
    /// </summary>
    public void ButtonMenu()
    {
        MenuWindowManager.show();
    }
}

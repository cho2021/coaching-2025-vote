using Newtonsoft.Json;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class HomeCanvasManager : CanvasManagerBase
{

    [SerializeField]
    GameObject testImage;

    [SerializeField]
    GameObject favo_chara;

    [SerializeField]
    GameObject MovieObj;

    [SerializeField] GameObject HomeWordObj;

    public override IEnumerator OnEnableCoroutine(Action onComplete = null)
    {
        CoroutineUtil.Instance.WhenAllCoroutine(
            () =>
            {
                //↓全部終わったら終わり
                onComplete?.Invoke();
            },

            //home_index
            StartCoroutine(home_index_coroutine(() => {
                DebugLogger.Log("サーバーから取得OK");
            }))

            //他あれば追加
            , StartCoroutine(sample_coroutine())

            );

        yield break;
    }


    /// <summary>
    /// home_indexのリクエスト
    /// </summary>
    /// <param name="OnComplete"></param>
    /// <returns></returns>
    public IEnumerator home_index_coroutine(Action OnComplete)
    {
        DebugLogger.Log("home_index_coroutine start");
        int wait = 0;

        wait++;
        networkManager.GetResponsesFromServer(
        DefineServerInfo.HOME_INDEX,
        (responses) =>
        {
            wait--;
            var tmp = responses;
            DebugLogger.Log(responses);


            if (tmp.user_data != null)
            {
                //UserDataLocalDB user = new UserDataLocalDB();
                //user.AddOrUpdateUserData(responses.user_data);

                //ヘッダー更新
                GlobalMenuManager.Instance.SetHeaderParams_UserData(responses.user_data);
            }

            if (tmp.home_canvas != null)
            {
                DebugLogger.Log("bg " + tmp.home_canvas.bg);

                //背景画像取得
                if (tmp.home_canvas.bg != "")
                {
                    wait++;
                    TextureAssetsManager.Instance.GetTexture(tmp.home_canvas.bg, (tex) => {
                        canvasState.BgTexture = tex;
                        wait--;
                    });
                }

                //お気に入りキャラ
                //if (tmp.home_canvas.favo_chara != "")
                //{
                //    wait++;
                //    TextureAssetsManager.Instance.LoadTexture(favo_chara, tmp.home_canvas.favo_chara, () =>
                //    {
                //        wait--;
                //    });
                //}
                if (tmp.home_canvas.home_chara.Count > 0)
                {
                    favo_chara.SetActive(true);
                    HomeWordObj.SetActive(true);

                    //吹き出し
                    HomeWordObj.GetComponent<HomeWordController>().init(tmp.home_canvas.home_chara[0].name, tmp.home_canvas.home_chara[0].text);

                    //キャラ画像
                    wait++;
                    TextureAssetsManager.Instance.LoadTexture(favo_chara, tmp.home_canvas.home_chara[0].url, () =>
                    {
                        wait--;
                    });
                }
                else
                {
                    favo_chara.SetActive(false);
                    HomeWordObj.SetActive(false);
                }

            }
        });

        yield return new WaitUntil(() => (wait == 0)); //trueになるまでここで止まる

        OnComplete.Invoke();

        yield break;
    }

    public IEnumerator sample_coroutine()
    {
        yield return new WaitForSeconds(1f);
    }

    public override void Init()
    {
    }



















    public void ButtonChangeCanvasTitle()
    {
        ScreenCanvasManager.Instance.ChangeCanvas(ScreenCanvasManager.CANVAS_NAME_TITLE);
    }

    public void ButtonChangeCanvasShop()
    {
        ScreenCanvasManager.Instance.ChangeCanvas(ScreenCanvasManager.CANVAS_NAME_SHOP);
    }

    public void ButtonChangeCanvasBoot()
    {
        ScreenCanvasManager.Instance.ChangeCanvas("BootCanvas");
    }







    public void testLoginButton()
    {
        //dmmApiManager.testDebugText("[NetworkManager][testLoginButton]", true);

        //dmmApiManager.ReLogin((string device_id, string session_id) =>
        //{

        //    dmmApiManager.testDebugText("[NetworkManager][testLoginButton][device_id]" + device_id);
        //    dmmApiManager.testDebugText("[NetworkManager][testLoginButton][session_id]" + session_id);

        //});

        //test
        ScreenCanvasManager.Instance.ChangeScene(ScreenCanvasManager.SCENE_NAME_ADV);

    }
    public void testUserData()
    {
        networkManager.GetResponsesFromServer(
            DefineServerInfo.USERDATA_CONTROLLER,
            (responses) =>
            {
                var tmp = responses;
                if (tmp.user_data != null && !string.IsNullOrEmpty(tmp.user_data.user_id.ToString()))
                {
                    UserDataLocalDB user = new UserDataLocalDB();
                    user.AddOrUpdateUserData(responses.user_data);
                }
            });


    }
    public void testWebView()
    {
        WebViewManager.Instance.Open("gadget_gamenews");
        //WebViewManager.Instance.Open("gacha_info?id=11");
    }

    public void testAsset01()
    {
        TextureAssetsManager.Instance.LoadTexture(
            testImage,
            "https://dja6bo108gfe4.cloudfront.net/img/test01.jpg");
    }
    public void testAsset02()
    {
        TextureAssetsManager.Instance.LoadTexture(
            testImage,
            "Assets/Addressables/Image/test03.jpg");
    }
    public void testAsset03()
    {
        TextureAssetsManager.Instance.LoadTexture(
            testImage,
            "Dummy/test");
    }
    public void testAudioRes()
    {
        SoundAssetsManager.Instance.PlayLoadSe("Audio/testse");
    }
    public void testAudioServer()
    {
        SoundAssetsManager.Instance.PlayLoadSe("Assets/Addressables/Audio/SE_005.mp3");
    }
    public void testPrefabsServer()
    {
        //NowLoadingManager.showTextOnly();

        AddressablesManager.Instance.LoadPrefabs(
            "Assets/Addressables/Prefabs/testprefabs4.prefab",
            (result) => {
                result.transform.parent = ScreenCanvasManager.GetFrontCanvas().transform;
                result.transform.localPosition = new Vector3(UnityEngine.Random.RandomRange(-200f, 200f), UnityEngine.Random.RandomRange(-200f, 200f), 0f);

                //NowLoadingManager.hide();
            }
            );
    }
    public void testUpdateCatalog()
    {
        AddressablesManager.Instance.UpdateCatalog();
    }

    /// <summary>
    /// デバッグ用テキスト処理
    /// </summary>
    public void testPurchaseRequest()
    {
        dmmApiManager.testDebugText("[testPurchaseRequest]", true);

        //実際はサーバーから取得してくる
        MasterStoneModel stone_data = new MasterStoneModel();
        stone_data.id = 99;
        stone_data.price = 100;
        stone_data.title = "テスト課金アイテム";
        stone_data.type = 1;
        stone_data.description = "テスト課金アイテムです";
        dmmApiManager.purchaseRequest(stone_data,
            (result, order_id) => {
                //success

                //ヘッダーの更新
                PlayerDataManager.Instance.ReloadPlayerData(() => {
                    //購入完了しました
                    PopupWindowManager.Popup(result);
                });

            },
            (result) => {
                //error
                PopupWindowManager.Popup(result);
            });

        //PopupWindowManager.Popup("わーい");
    }

    public void testPopup()
    {
        PopupWindowManager.PopupMiddleCenter("テストポップアップ", "", "ですよ");
    }
    public void testPopupTitle()
    {
        PopupWindowManager.PopupTitle("テストポップアップ タイトルへ", "確認");
    }

    public void testInput()
    {
        dmmApiManager.testDebugText("[testInput]", true);

        InputWindowManager.show(InputWindowManager.SetTextType.NAME,
            (inputText) => {
                //OKボタン(通信)後に何かあれば
                //dmmApiManager.testDebugText("送ったよ");
                //dmmApiManager.testDebugText("[testInput]ok " + inputText);


                //ヘッダーの更新
                PlayerDataManager.Instance.ReloadPlayerData(() => {
                    //InputWindow閉じる
                    InputWindowManager.hide();
                });


            },
            (inputText) => {
                //閉じるボタン後に何かあれば
                //PopupWindowManager.Popup("閉じたよ");
            });
    }
    public void testInputComment()
    {
        dmmApiManager.testDebugText("[testInputComment]", true);

        InputWindowManager.show(InputWindowManager.SetTextType.COMMENT,
            (inputText) => {
                //OKボタン(通信)後に何かあれば
                //dmmApiManager.testDebugText("送ったよ");
                dmmApiManager.testDebugText("[testInputComment]ok " + inputText);
            },
            (inputText) => {
                //閉じるボタン後に何かあれば
                //PopupWindowManager.Popup("閉じたよ");
            });
    }

    public void testWhenAllCoroutine()
    {
        DebugLogger.Log("========Start========");

        CoroutineUtil.Instance.WhenAllCoroutine(
            () =>
            {
                DebugLogger.Log("========END========");
            },
            StartCoroutine(home_index_coroutine(() => {
                DebugLogger.Log("サーバーから取得OK");
            }))
            );
    }



    public void testAdv()
    {
        AdvUtil.Instance.StartADVAsync("Test3");
    }
    public void testAdvTalk()
    {
        AdvUtil.Instance.StartADVAsync("Test3", AdvUtil.AdvMode.TALK);
    }
    public void testAdvTalk3()
    {
        AdvUtil.Instance.StartADVAsync("Chara_00000_test", AdvUtil.AdvMode.ADV);
        //AdvUtil.Instance.StartADVAsync("Test2", AdvUtil.AdvMode.ADV);
    }
    public void testAdvTalkJump1()
    {
        AdvUtil.Instance.StartADVAsync("Test3", AdvUtil.AdvMode.TALK, "Test3_0001");
    }
    public void testAdvTalkJump2()
    {
        AdvUtil.Instance.StartADVAsync("Test3", AdvUtil.AdvMode.TALK, "Test3_0002");
    }
    public void testAdvSample1()
    {
        AdvUtil.Instance.StartADVAsync("Main_00001", AdvUtil.AdvMode.ADV);
    }
    public void testAdvSample2()
    {
        AdvUtil.Instance.StartADVAsync("Chara_00000_test", AdvUtil.AdvMode.ADV);
    }
    public void testAdvTestName(string name)
    {
        AdvUtil.Instance.StartADVAsync(name, AdvUtil.AdvMode.ADV);
    }




    public void testMovie01()
    {
        //MovieAssetsManager.Instance.PlayLoadMovie(videoPlayer, "https://dja6bo108gfe4.cloudfront.net/movie/event_210803.mp4");

        MoviePlayer moviePlayer = new MoviePlayer(MovieObj, "https://dja6bo108gfe4.cloudfront.net/movie/event_210803.mp4");
        moviePlayer.OnPlayStart = () => {
            DebugLogger.Log($"[MoviePlayer]testMovie01 OnPlayStart {moviePlayer.url}");
        };
        moviePlayer.OnLoaded = () => {
            DebugLogger.Log($"[MoviePlayer]testMovie01 OnLoaded {moviePlayer.url}");
        };
        moviePlayer.OnPlayFinish = () => {
            DebugLogger.Log($"[MoviePlayer]testMovie01 OnPlayFinish {moviePlayer.url}");
        };
        moviePlayer.Play();
    }
    public void testMovie02()
    {
        //MovieAssetsManager.Instance.PlayLoadMovie(videoPlayer, "https://dja6bo108gfe4.cloudfront.net/movie/event_210803.mp4");

        MoviePlayer moviePlayer = new MoviePlayer(MovieObj, "https://dja6bo108gfe4.cloudfront.net/movie/event_210803.mp4", true);
        moviePlayer.OnPlayStart = () => {
            DebugLogger.Log($"[MoviePlayer]testMovie02 OnPlayStart {moviePlayer.url}");
        };
        moviePlayer.OnLoaded = () => {
            DebugLogger.Log($"[MoviePlayer]testMovie02 OnLoaded {moviePlayer.url}");
        };
        moviePlayer.OnPlayFinish = () => {
            DebugLogger.Log($"[MoviePlayer]testMovie02 OnPlayFinish {moviePlayer.url}");
        };
        moviePlayer.Play();
    }
    public void testMovie03()
    {
        //MovieAssetsManager.Instance.PlayLoadMovie(videoPlayer, "https://dja6bo108gfe4.cloudfront.net/movie/event_210803.mp4");

        MoviePlayer moviePlayer = new MoviePlayer(MovieObj, "https://dja6bo108gfe4.cloudfront.net/movie/event_210803.mp4", true, MoviePlayer.VideoPlayerType.Once);
        moviePlayer.OnPlayStart = () => {
            DebugLogger.Log($"[MoviePlayer]testMovie03 OnPlayStart {moviePlayer.url}");
        };
        moviePlayer.OnLoaded = () => {
            DebugLogger.Log($"[MoviePlayer]testMovie03 OnLoaded {moviePlayer.url}");
        };
        moviePlayer.OnPlayFinish = () => {
            DebugLogger.Log($"[MoviePlayer]testMovie03 OnPlayFinish {moviePlayer.url}");
        };
        moviePlayer.Load();
    }


    public void testFadeLoading()
    {
        StartCoroutine(testFadeLoadingCoroutine());
    }
    IEnumerator testFadeLoadingCoroutine()
    {
        NowLoadingManager.showFadeBlack(this);

        yield return new WaitForSeconds(2f);

        NowLoadingManager.hideFadeBlack(this);
    }


    public void testTutorialMaskPreset(int index = 0)
    {
        TutorialMask.TutorialMask.Instance.Show(index);
    }
    public void testTutorialMaskTest()
    {
        TutorialMask.TutorialMask.Instance.Show(TutorialMask.AnchorPresets.TopLeft, 400f, -250f, 300f, 90f);
    }
    public void testTutorialMaskHide()
    {
        TutorialMask.TutorialMask.Instance.Hide();
    }

    public void testNaninovelSetting()
    {
        NaninovelManager.Instance.ShowSettingUI();
    }
}

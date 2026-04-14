using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using DMM.Unity;
using UniRx;
using UniRx.Diagnostics;
using UnityEngine;
using UnityEngine.UI;

namespace DMM.Unity.Sample
{
/// <summary>
/// サンプルシーン用のUI処理クラス.
/// </summary>
public class TestUIController : MonoBehaviour
{
    public Text userIdText;
    public Text nicknameText;
    public Button clearAllLogsButton;
    public ScrollRect logViewScrollRect;
    public GameObject logViewItemPrefab;

    public CanvasGroup loadingView;

    public Button testAllAPIsButton;
    public Button testObsoleteAPIsButton;

    public Button batchGetProfileButton;
    public Button batchPostMessageButton;
    public Button batchGetPaymentButton;
    public Button batchGetInspectionButton;
    public Button batchGetIgnorelistButton;
    public Button batchExistsInIgnorelistButton;
    public Button batchGetThumbnailButton;
    public Button batchPostMakeRequestButton;

    public Button requestGetMyProfileButton;
    public Button requestPostActivityButton;
    public Button requestPostMessageButton;
    public Button requestPostPaymentButton;
    public Button requestGetInspectionButton;
    public Button requestPutInspectionButton;
    public Button requestPostInspectionButton;
    public Button requestDeleteInspectionButton;
    public Button requestGetMyIgnorelistButton;
    public Button requestExistsInMyIgnorelistButton;
    public Button requestGetThumbnailButton;

    public Button openPaymentViewButton;

    const string LoggerName = "DMM SDK TEST";
    UniRx.Diagnostics.Logger _logger = new UniRx.Diagnostics.Logger(LoggerName);
    Stack<Text> _textObjectCache = new Stack<Text>();

    void Awake()
    {
        SdkPlugin.Initialize();

        var logStream = ObservableLogger.Listener.Where(x => x.LoggerName == LoggerName);

        // ログをコンソールに出力
        logStream.Select(x =>
            {
                var entry = new LogEntry(x.LoggerName,
                                x.LogType, x.Timestamp,
                                "[" + LoggerName + "]: " + x.Message,
                                x.Context, x.Exception,
                                x.StackTrace, x.State);
                return entry;
            })
        .ObserveOnMainThread()
        .LogToUnityDebug()
        .AddTo(this);

        // ログを左ペインに出力
        logStream.ObserveOnMainThread().Subscribe(x =>
            {
                Text text;
                if (_textObjectCache.Count > 0)
                {
                    text = _textObjectCache.Pop();
                    text.rectTransform.SetSiblingIndex(text.rectTransform.parent.childCount - 1);
                    text.gameObject.SetActive(true);
                }
                else
                {
                    text = (Instantiate(logViewItemPrefab) as GameObject).GetComponent<Text>();
                }
                text.text = x.Message;

                switch (x.LogType)
                {
                case LogType.Exception:
                    text.color = Color.magenta;
                    break;

                case LogType.Warning:
                    text.color = Color.yellow;
                    break;

                case LogType.Error:
                    text.color = Color.red;
                    break;

                case LogType.Assert:
                    text.color = Color.red;
                    break;

                default:
                    text.color = Color.white;
                    break;
                }

                text.rectTransform.SetParent(logViewScrollRect.content, false);
                logViewScrollRect.normalizedPosition = new Vector2(0f, 0f);
            }).AddTo(this);

        var testAll = TestBatchGetProfile()
            .Concat(TestBatchPostMessage())
            .Concat(TestBatchGetIgnorelist())
            .Concat(TestBatchExistsInIgnorelist())
            .Concat(TestBatchGetThumbnail())
            .Concat(TestBatchPostMakeRequest())
            .Concat(TestRequestGetProfile())
            .Concat(TestRequestGetMyProfile())
            .Concat(TestRequestPostActivity())
            .Concat(TestRequestPostMessage())
            .Concat(TestRequestPostPayment())
            .Concat(TestBatchGetPayment())
            .Concat(TestRequestPostInspection())
            .Concat(TestRequestPutInspection())
            .Concat(TestBatchGetInspection())
            .Concat(TestRequestGetInspection())
            .Concat(TestRequestDeleteInspection())
            .Concat(TestRequestGetIgnorelist())
            .Concat(TestRequestExistsInIgnorelist())
            .Concat(TestRequestGetMyIgnorelist())
            .Concat(TestRequestExistsInMyIgnorelist())
            .Concat(TestRequestGetThumbnail())
            .SubscribeOn(Scheduler.ThreadPool);

        clearAllLogsButton.OnClickAsObservable()
            .Subscribe(_ =>
            {
                foreach (RectTransform child in logViewScrollRect.content)
                {
                    child.gameObject.SetActive(false);
                    _textObjectCache.Push(child.gameObject.GetComponent<Text>());
                }
            });

        _myProfile.Where(x => x != null)
            .ObserveOnMainThread()
            .Subscribe(x =>
            {
                userIdText.text = x.id;
                nicknameText.text = x.nickname;
            });

        _payment.Select(x => x != null)
            .ObserveOnMainThread()
            .Subscribe(x =>
            {
                batchGetPaymentButton.interactable = x;
                openPaymentViewButton.interactable = x;
            });

        _userTexts.ObserveCountChanged()
            .StartWith(0)
            .Select(x => x > 0)
            .ObserveOnMainThread()
            .Subscribe(x =>
            {
                batchGetInspectionButton.interactable = x;
                requestGetInspectionButton.interactable = x;
                requestPutInspectionButton.interactable = x;
                requestDeleteInspectionButton.interactable = x;
            });

        _ignoreTargetIds.ObserveCountChanged()
            .StartWith(0)
            .Select(x => x > 0)
            .ObserveOnMainThread()
            .Subscribe(x =>
            {
                batchExistsInIgnorelistButton.interactable = x;
                requestExistsInMyIgnorelistButton.interactable = x;
            });

        testAllAPIsButton.OnClickAsObservable().SelectMany(ShowLoading(testAll)).Subscribe();
        testObsoleteAPIsButton.OnClickAsObservable().Subscribe(_ => TestObsoleteAPIs.Test(_logger));

        batchGetProfileButton.OnClickAsObservable().SelectMany(ShowLoading(TestBatchGetProfile())).Subscribe();
        batchPostMessageButton.OnClickAsObservable().SelectMany(ShowLoading(TestBatchPostMessage())).Subscribe();
        batchGetPaymentButton.OnClickAsObservable().SelectMany(ShowLoading(TestBatchGetPayment())).Subscribe();
        batchGetInspectionButton.OnClickAsObservable().SelectMany(ShowLoading(TestBatchGetInspection())).Subscribe();
        batchGetIgnorelistButton.OnClickAsObservable().SelectMany(ShowLoading(TestBatchGetIgnorelist())).Subscribe();
        batchExistsInIgnorelistButton.OnClickAsObservable().SelectMany(ShowLoading(TestBatchExistsInIgnorelist())).Subscribe();
        batchGetThumbnailButton.OnClickAsObservable().SelectMany(ShowLoading(TestBatchGetThumbnail())).Subscribe();
        batchPostMakeRequestButton.OnClickAsObservable().SelectMany(ShowLoading(TestBatchPostMakeRequest())).Subscribe();

        requestGetMyProfileButton.OnClickAsObservable().SelectMany(ShowLoading(TestRequestGetMyProfile())).Subscribe();
        requestPostActivityButton.OnClickAsObservable().SelectMany(ShowLoading(TestRequestPostActivity())).Subscribe();
        requestPostMessageButton.OnClickAsObservable().SelectMany(ShowLoading(TestRequestPostMessage())).Subscribe();
        requestPostPaymentButton.OnClickAsObservable().SelectMany(ShowLoading(TestRequestPostPayment())).Subscribe();
        requestGetInspectionButton.OnClickAsObservable().SelectMany(ShowLoading(TestRequestGetInspection())).Subscribe();
        requestPutInspectionButton.OnClickAsObservable().SelectMany(ShowLoading(TestRequestPutInspection())).Subscribe();
        requestPostInspectionButton.OnClickAsObservable().SelectMany(ShowLoading(TestRequestPostInspection())).Subscribe();
        requestDeleteInspectionButton.OnClickAsObservable().SelectMany(ShowLoading(TestRequestDeleteInspection())).Subscribe();
        requestGetMyIgnorelistButton.OnClickAsObservable().SelectMany(ShowLoading(TestRequestGetMyIgnorelist())).Subscribe();
        requestExistsInMyIgnorelistButton.OnClickAsObservable().SelectMany(ShowLoading(TestRequestExistsInMyIgnorelist())).Subscribe();
        requestGetThumbnailButton.OnClickAsObservable().SelectMany(ShowLoading(TestRequestGetThumbnail())).Subscribe();

        openPaymentViewButton.OnClickAsObservable().SelectMany(TestOpenPaymentView()).Subscribe();
    }

    UniRx.IObservable<Unit> TestBatchGetProfile()
    {
        return Observable.Defer(() =>
            {
                _logger.Log("");
                _logger.Log("BatchGetProfile 開始");

                var userId = SdkPlugin.loginInfo.userId;
                _logger.LogFormat("ユーザー(ID:{0})のプロフィールを取得", userId);

                var queryParams = new PeopleQueryParameterBuilder();
                queryParams.fields.Add(Person.Fields.Id);
                queryParams.fields.Add(Person.Fields.Nickname);
                queryParams.fields.Add(Person.Fields.AboutMe);
                queryParams.fields.Add(Person.Fields.Addresses);
                queryParams.fields.Add(Person.Fields.Birthday);

                return RestApiHelper.Batch.GetProfile(userId, queryParams);
            })
        .Do(result =>
            {
                _logger.Log("BatchGetProfile 成功");
                _logger.Log("Http Status Code: " + result.statusCode);
                _logger.Log("Total Results: " + result.totalResults);
                _logger.Log("Items Per Page: " + result.itemsPerPage);
                _logger.Log("Start Index: " + result.startIndex);

                var profile = result.GetFirstEntry();
                _logger.Log("ユーザーID: " + profile.id);
                _logger.Log("ニックネーム: " + profile.nickname);
                _logger.Log("自己紹介: " + profile.aboutMe);
                _logger.Log("都道府県コード: " + profile.addresses.formatted);
                _logger.Log("誕生日: " + profile.birthday);
                _myProfile.Value = profile;
            }, error =>
            {
                _logger.Error("BatchGetProfile 失敗");
                DumpError(error);
            })
        .CatchIgnore()
        .Select(_ => Unit.Default);
    }

    UniRx.IObservable<Unit> TestBatchPostMessage()
    {
        return Observable.Defer(() =>
            {
                _logger.Log("");
                _logger.Log("BatchPostMessage 開始");

                var message = new Message();
                message.title = "メッセージのタイトル";
                message.body = "メッセージの本文";
                message.recipients.Add(SdkPlugin.loginInfo.userId);
                message.urls.Add(new Url() { type = Url.Type.Canvas, value = "?appParams=" + Uri.EscapeDataString("http://example.com") });
                message.urls.Add(new Url() { type = Url.Type.Touch, value = "http://sp.example.com" });
                message.urls.Add(new Url() { type = Url.Type.Mobile, value = "http://p.example.com" });

                return RestApiHelper.Batch.PostMessage(message);
            })
        .Do(result =>
            {
                _logger.Log("BatchPostMessage 成功");
                _logger.Log("Http Status Code: " + result.statusCode);
                _logger.Log("Total Results: " + result.totalResults);
                _logger.Log("Items Per Page: " + result.itemsPerPage);
                _logger.Log("Start Index: " + result.startIndex);
            }, error =>
            {
                _logger.Error("BatchPostMessage 失敗");
                DumpError(error);
            })
        .CatchIgnore()
        .Select(_ => Unit.Default);
    }

	UniRx.IObservable<Unit> TestBatchGetPayment()
    {
        return Observable.Defer(() =>
            {
                _logger.Log("");
                _logger.Log("BatchGetPayment 開始");

                return RestApiHelper.Batch.GetPayment(SdkPlugin.loginInfo.userId, CheckAndGetPayment().paymentId);
            })
        .Do(result =>
            {
                _logger.Log("BatchGetPayment 成功");
                _logger.Log("Http Status Code: " + result.statusCode);
                _logger.Log("Total Results: " + result.totalResults);
                _logger.Log("Items Per Page: " + result.itemsPerPage);
                _logger.Log("Start Index: " + result.startIndex);

                var payment = result.GetFirstEntry();
                //通常、アプリID, 決済日時はnullとなる
                //_logger.Log("アプリID: " + payment.appId);
                _logger.Log("ペイメントID: " + payment.paymentId);
                _logger.Log("ステータス: " + payment.status);
                _logger.Log("メッセージ: " + payment.message);
                _logger.Log("注文日時: " + payment.orderedTime);
                //_logger.Log("決済日時: " + payment.executedTime);
                foreach (var item in payment.paymentItems)
                {
                    _logger.Log("\t単価: " + item.unitPrice);
                    _logger.Log("\t個数: " + item.quantity);
                    _logger.Log("\t説明: " + item.description);
                }
            }, error =>
            {
                _logger.Error("BatchGetPayment 失敗");
                DumpError(error);
            })
        .CatchIgnore()
        .Select(_ => Unit.Default);
    }

	UniRx.IObservable<Unit> TestBatchGetInspection()
    {
        return Observable.Defer(() =>
            {
                _logger.Log("");
                _logger.Log("BatchGetInspection 開始");

                return RestApiHelper.Batch.GetInspection(CheckAndGetUserTexts().Select(x => x.textId));
            })
        .Do(result =>
            {
                _logger.Log("BatchGetInspection 成功");
                _logger.Log("Http Status Code: " + result.statusCode);
                _logger.Log("Total Results: " + result.totalResults);
                _logger.Log("Items Per Page: " + result.itemsPerPage);
                _logger.Log("Start Index: " + result.startIndex);

                foreach (var userText in result.GetEntry())
                {
                    _logger.Log("ユーザー入力文ID: " + userText.textId);
                    _logger.Log("ゲームID: " + userText.appId);
                    _logger.Log("入力したユーザーのID: " + userText.authorId);
                    _logger.Log("実行中ゲームの所有者ID: " + userText.ownerId);
                    _logger.Log("テキスト内容: " + userText.data);
                    _logger.Log("状態: " + userText.status);
                }
            }, error =>
            {
                _logger.Error("BatchGetInspection 失敗");
                DumpError(error);
            })
        .CatchIgnore()
        .Select(_ => Unit.Default);
    }

	UniRx.IObservable<Unit> TestBatchGetIgnorelist()
    {
        return Observable.Defer(() =>
            {
                _logger.Log("");
                _logger.Log("BatchGetIgnorelist 開始");
                var userId = SdkPlugin.loginInfo.userId;
                return RestApiHelper.Batch.GetIgnorelist(userId);
            })
        .Do(result =>
            {
                _logger.Log("BatchGetIgnorelist 成功");
                _logger.Log("Http Status Code: " + result.statusCode);
                _logger.Log("totalResults: " + result.totalResults);
                _logger.Log("itemsPerPage: " + result.itemsPerPage);
                _logger.Log("Start Index: " + result.startIndex);

                foreach (var ignorelist in result.GetEntry())
                {
                    _logger.Log("禁止リスト所持者ユーザーのID: " + ignorelist.id);
                    _logger.Log("禁止リスト対象者ユーザーのID: " + ignorelist.ignorelistId);

                    _ignoreTargetIds.Add(ignorelist.ignorelistId);
                }
            }, error =>
            {
                _logger.Error("BatchGetIgnorelist 失敗");
                DumpError(error);
            })
        .CatchIgnore()
        .Select(_ => Unit.Default);
    }

	UniRx.IObservable<Unit> TestBatchExistsInIgnorelist()
    {
        return Observable.Defer(() =>
            {
                _logger.Log("");
                _logger.Log("BatchExistsInIgnorelist 開始");
                var userId = SdkPlugin.loginInfo.userId;
                var targetId = CheckAndGetSomeIgnoreTargetId();
                _logger.LogFormat("ユーザー(ID:{0})の禁止リストにユーザー(ID:{1})が含まれているか", userId, targetId);
                return RestApiHelper.Batch.ExistsInIgnorelist(userId, targetId);
            })
        .Do(result =>
            {
                _logger.Log("BatchExistsInIgnorelist 成功");
                _logger.Log("Http Status Code: " + result.statusCode);
                _logger.Log("totalResults: " + result.totalResults);
                _logger.Log("itemsPerPage: " + result.itemsPerPage);
                _logger.Log("Start Index: " + result.startIndex);

                _logger.LogFormat("結果: 含まれて" + (result.GetFirstEntry() ? "いる" : "いない"));
            }, error =>
            {
                _logger.Error("BatchExistsInIgnorelist 失敗");
                DumpError(error);
            })
        .CatchIgnore()
        .Select(_ => Unit.Default);
    }

	UniRx.IObservable<Unit> TestBatchGetThumbnail()
    {
        return Observable.Defer(() =>
            {
                _logger.Log("");
                _logger.Log("BatchGetThumbnail 開始");

                var queryParams = new ThumbnailQueryParameterBuilder();
                queryParams.size = Thumbnail.Size.Huge;

                return RestApiHelper.Batch.GetThumbnail(SdkPlugin.loginInfo.userId);
            })
        .Do(result =>
            {
                _logger.Log("BatchGetThumbnail 成功");
                _logger.Log("Http Status Code: " + result.statusCode);
                _logger.Log("Http Status Code: " + result.statusCode);
                _logger.Log("totalResults: " + result.totalResults);
                _logger.Log("itemsPerPage: " + result.itemsPerPage);
                _logger.Log("Start Index: " + result.startIndex);

                foreach (var thumbnail in result.GetEntry())
                {
                    _logger.Log("ユーザーのID: " + thumbnail.id);
                    _logger.Log("ユーザーのプロフィール画像URL: " + thumbnail.url);
                }
            }, error =>
            {
                _logger.Error("BatchGetThumbnail 失敗");
                DumpError(error);
            })
        .CatchIgnore()
        .Select(_ => Unit.Default);
    }

	UniRx.IObservable<Unit> TestBatchPostMakeRequest()
    {
        const string TestName = "BatchPostMakeRequest";
        return Observable.Defer(() =>
            {
                _logger.Log("");
                _logger.LogFormat("{0} 開始", TestName);

                var callbackUrl = "https://dmmgames.co.jp/";
                var postData = new Dictionary<string, string>();
                postData.Add("key1", "value1");
                postData.Add("key2", "バリュー2");

                _logger.Log("Callback URL: " + callbackUrl);

                return RestApiHelper.Batch.PostMakeRequest(
                    callbackUrl,
                    postData);
            }).Do(result =>
            {
                _logger.LogFormat("{0} 成功", TestName);
                _logger.Log("Http Status Code: " + result.statusCode);
                _logger.Log("rc: " + result.rc);
                _logger.Log("body: \n" + result.body);
                _logger.Log("headers:");
                foreach (var header in result.headers)
                {
                    _logger.LogFormat("\t{0}: {1}", header.Key, header.Value);
                }

            }, error =>
            {
                _logger.ErrorFormat("{0} 失敗", TestName);
                DumpError(error);
            })
        .CatchIgnore()
        .Select(_ => Unit.Default);
    }

	UniRx.IObservable<Unit> TestRequestGetProfile()
    {
        return Observable.Defer(() =>
            {
                _logger.Log("");
                _logger.Log("RequestGetProfile 開始");

                var userId = SdkPlugin.loginInfo.userId;
                _logger.LogFormat("ユーザー(ID:{0})のプロフィールを取得", userId);

                var queryParams = new PeopleQueryParameterBuilder();
                queryParams.fields.Add(Person.Fields.Id);
                queryParams.fields.Add(Person.Fields.Nickname);
                queryParams.fields.Add(Person.Fields.AboutMe);

                return RestApiHelper.Request.GetProfile(userId, queryParams);
            })
        .Do(result =>
            {
                _logger.Log("RequestGetProfile 成功");
                _logger.Log("Http Status Code: " + result.statusCode);
                _logger.Log("Total Results: " + result.totalResults);
                _logger.Log("Items Per Page: " + result.itemsPerPage);
                _logger.Log("Start Index: " + result.startIndex);

                var profile = result.GetFirstEntry();
                _logger.Log("ユーザーID: " + profile.id);
                _logger.Log("ニックネーム: " + profile.nickname);
                _logger.Log("自己紹介: " + profile.aboutMe);

                _myProfile.Value = profile;
            }, error =>
            {
                _logger.Error("RequestGetProfile 失敗");
                DumpError(error);
            })
        .CatchIgnore()
        .Select(_ => Unit.Default);
    }

    UniRx.IObservable<Unit> TestRequestGetMyProfile()
    {
        return Observable.Defer(() =>
            {
                _logger.Log("");
                _logger.Log("RequestGetProfile 開始");
                _logger.LogFormat("自分(ID:{0})のプロフィールを取得", SdkPlugin.loginInfo.userId);

                var queryParams = new PeopleQueryParameterBuilder();
                queryParams.fields.Add(Person.Fields.Id);
                queryParams.fields.Add(Person.Fields.Nickname);
                queryParams.fields.Add(Person.Fields.Age);
                queryParams.fields.Add(Person.Fields.Birthday);
                queryParams.fields.Add(Person.Fields.AboutMe);

                return RestApiHelper.Request.GetMyProfile(queryParams);
            })
        .Do(result =>
            {
                _logger.Log("RequestGetProfile 成功");
                _logger.Log("Http Status Code: " + result.statusCode);
                _logger.Log("Total Results: " + result.totalResults);
                _logger.Log("Items Per Page: " + result.itemsPerPage);
                _logger.Log("Start Index: " + result.startIndex);

                var profile = result.GetFirstEntry();
                _logger.Log("ユーザーID: " + profile.id);
                _logger.Log("ニックネーム: " + profile.nickname);
                if (profile.age == string.Empty)
                {
                    _logger.Log("年齢: 非公開");
                }
                else
                {
                    _logger.Log("年齢: " + profile.age);
                }
                if (profile.birthday == new DateTime())
                {
                    _logger.Log("誕生日: 非公開");
                }
                else
                {
                    _logger.Log("誕生日: " + profile.birthday);
                }
                _logger.Log("自己紹介: " + profile.aboutMe);

                _myProfile.Value = profile;
            }, error =>
            {
                _logger.Error("RequestGetProfile 失敗");
                DumpError(error);
            })
        .CatchIgnore()
        .Select(_ => Unit.Default);
    }

    UniRx.IObservable<Unit> TestRequestPostActivity()
    {
        return Observable.Defer(() =>
            {
                _logger.Log("");
                _logger.Log("RequestPostActivity 開始");

                var activity = new Activity();
                activity.title = "○○さんと協力して○○を倒した";

                return RestApiHelper.Request.PostActivity(activity);
            })
        .Do(result =>
            {
                _logger.Log("RequestPostActivity 成功");
                _logger.Log("Http Status Code: " + result.statusCode);
                _logger.Log("Total Results: " + result.totalResults);
                _logger.Log("Items Per Page: " + result.itemsPerPage);
                _logger.Log("Start Index: " + result.startIndex);
            }, error =>
            {
                _logger.Error("RequestPostActivity 失敗");
                DumpError(error);
            })
        .CatchIgnore()
        .Select(_ => Unit.Default);
    }

	UniRx.IObservable<Unit> TestRequestPostMessage()
    {
        return Observable.Defer(() =>
            {
                _logger.Log("");
                _logger.Log("RequestPostMessage 開始");

                var message = new Message();
                message.title = "メッセージのタイトル";
                message.body = "メッセージの本文";
                message.recipients.Add(SdkPlugin.loginInfo.userId);
                message.urls.Add(new Url() { type = Url.Type.Canvas, value = "?appParams=" + Uri.EscapeDataString("http://example.com") });
                message.urls.Add(new Url() { type = Url.Type.Touch, value = "http://sp.example.com" });
                message.urls.Add(new Url() { type = Url.Type.Mobile, value = "http://p.example.com" });

                return RestApiHelper.Request.PostMessage(message);
            })
        .Do(result =>
            {
                _logger.Log("RequestPostMessage 成功");
                _logger.Log("Http Status Code: " + result.statusCode);
                _logger.Log("Total Results: " + result.totalResults);
                _logger.Log("Items Per Page: " + result.itemsPerPage);
                _logger.Log("Start Index: " + result.startIndex);
            }, error =>
            {
                _logger.Error("RequestPostMessage 失敗");
                DumpError(error);
            })
        .CatchIgnore()
        .Select(_ => Unit.Default);
    }

	UniRx.IObservable<Unit> TestRequestPostPayment()
    {
        return Observable.Defer(() =>
            {
                _logger.Log("");
                _logger.Log("RequestPostPayment 開始");

                Payment payment = new Payment();
                payment.callbackUrl = "http://mtn2.demogame-dmm.com/payment/handler/";
                payment.finishPageUrl = "http://mtn2.demogame-dmm.com/sp/payment/complete/";
                payment.message = "セットアイテム。肉、薬草の組み合わせ。";

                PaymentItem item1 = new PaymentItem();
                item1.itemId = "ex101";
                item1.itemName = "肉";
                item1.unitPrice = 10;
                item1.quantity = 1;
                item1.imageUrl = "http://example.com/ex101.jpg";
                item1.description = "肉の説明";
                payment.paymentItems.Add(item1);

                PaymentItem item2 = new PaymentItem();
                item2.itemId = "ex201";
                item2.itemName = "薬草";
                item2.unitPrice = 10;
                item2.quantity = 2;
                item2.imageUrl = "http://example.com/ex201.jpg";
                item2.description = "薬草の説明";
                payment.paymentItems.Add(item2);

                return RestApiHelper.Request.PostPayment(payment);
            })
        .Do(result =>
            {
                _logger.Log("RequestPostPayment 成功");
                _logger.Log("Http Status Code: " + result.statusCode);
                _logger.Log("Total Results: " + result.totalResults);
                _logger.Log("Items Per Page: " + result.itemsPerPage);
                _logger.Log("Start Index: " + result.startIndex);

                var payment = result.GetFirstEntry();
                //通常、アプリID, メッセージ, 決済日時はnullとなる
                //_logger.Log("アプリID: " + payment.appId);
                _logger.Log("ペイメントID: " + payment.paymentId);
                _logger.Log("ステータス: " + payment.status);
                //_logger.Log("メッセージ: " + payment.message);
                _logger.Log("注文日時: " + payment.orderedTime);
                //_logger.Log("決済日時: " + payment.executedTime);

                _payment.Value = payment;
            }, error =>
            {
                _logger.Error("RequestPostPayment 失敗");
                DumpError(error);
            })
        .CatchIgnore()
        .Select(_ => Unit.Default);
    }

	UniRx.IObservable<Unit> TestRequestGetInspection()
    {
        return Observable.Defer(() =>
            {
                _logger.Log("");
                _logger.Log("RequestGetInspection 開始");

                return RestApiHelper.Request.GetInspection(CheckAndGetUserTexts().Select(x => x.textId));
            })
        .Do(result =>
            {
                _logger.Log("RequestGetInspection 成功");
                _logger.Log("Http Status Code: " + result.statusCode);
                _logger.Log("Total Results: " + result.totalResults);
                _logger.Log("Items Per Page: " + result.itemsPerPage);
                _logger.Log("Start Index: " + result.startIndex);

                foreach (var userText in result.GetEntry())
                {
                    _logger.Log("ユーザー入力文ID: " + userText.textId);
                    _logger.Log("ゲームID: " + userText.appId);
                    _logger.Log("入力したユーザーのID: " + userText.authorId);
                    _logger.Log("実行中ゲームの所有者ID: " + userText.ownerId);
                    _logger.Log("テキスト内容: " + userText.data);
                    _logger.Log("状態: " + userText.status);
                }
            }, error =>
            {
                _logger.Error("RequestGetInspection 失敗");
                DumpError(error);
            })
        .CatchIgnore()
        .Select(_ => Unit.Default);

    }

	UniRx.IObservable<Unit> TestRequestPutInspection()
    {
        return Observable.Defer(() =>
            {
                _logger.Log("");
                _logger.Log("RequestPutInspection 開始");

                return RestApiHelper.Request.PutInspection(CheckAndGetSomeUserText().textId, "変更されたユーザーテキスト" + Guid.NewGuid());
            })
        .Do(result =>
            {
                _logger.Log("RequestPutInspection 成功");
                _logger.Log("Http Status Code: " + result.statusCode);
                _logger.Log("Total Results: " + result.totalResults);
                _logger.Log("Items Per Page: " + result.itemsPerPage);
                _logger.Log("Start Index: " + result.startIndex);
            }, error =>
            {
                _logger.Error("RequestPutInspection 失敗");
                DumpError(error);
            })
        .CatchIgnore()
        .Select(_ => Unit.Default);
    }

	UniRx.IObservable<Unit> TestRequestPostInspection()
    {
        return Observable.Defer(() =>
            {
                _logger.Log("");
                _logger.Log("RequestPostInspection 開始");

                return RestApiHelper.Request.PostInspection("ユーザーテキストのテスト " + Guid.NewGuid());
            })
        .Do(result =>
            {
                _logger.Log("RequestPostInspection 成功");
                _logger.Log("Http Status Code: " + result.statusCode);
                _logger.Log("Total Results: " + result.totalResults);
                _logger.Log("Items Per Page: " + result.itemsPerPage);
                _logger.Log("Start Index: " + result.startIndex);

                var userText = result.GetFirstEntry();
                _logger.Log("ユーザー入力文ID: " + userText.textId);
                _logger.Log("ゲームID: " + userText.appId);
                _logger.Log("入力したユーザーのID: " + userText.authorId);
                _logger.Log("実行中ゲームの所有者ID: " + userText.ownerId);
                _logger.Log("テキスト内容: " + userText.data);
                _logger.Log("状態: " + userText.status);

                _userTexts[userText.textId] = userText;
            }, error =>
            {
                _logger.Error("RequestPostInspection 失敗");
                DumpError(error);
            })
        .CatchIgnore()
        .Select(_ => Unit.Default);
    }

	UniRx.IObservable<Unit> TestRequestDeleteInspection()
    {
        return Observable.Defer(() =>
            {
                _logger.Log("");
                _logger.Log("RequestDeleteInspection 開始");

                var userTexts = CheckAndGetUserTexts();
                var textIdsToDelete = userTexts.Take(Math.Min(3, userTexts.Count)).Select(x => x.textId);
                textIdsToDelete.ToList().ForEach(x => _userTexts.Remove(x));
                return RestApiHelper.Request.DeleteInspection(userTexts.Take(Math.Min(3, userTexts.Count)).Select(x => x.textId));
            })
        .Do(result =>
            {
                _logger.Log("RequestDeleteInspection 成功");
                _logger.Log("Http Status Code: " + result.statusCode);
                _logger.Log("Total Results: " + result.totalResults);
                _logger.Log("Items Per Page: " + result.itemsPerPage);
                _logger.Log("Start Index: " + result.startIndex);
            }, error =>
            {
                _logger.Error("RequestDeleteInspection 失敗");
                DumpError(error);
            })
        .CatchIgnore()
        .Select(_ => Unit.Default);
    }

	UniRx.IObservable<Unit> TestRequestGetIgnorelist()
    {
        return Observable.Defer(() =>
            {
                _logger.Log("");
                _logger.Log("RequestGetIgnorelist 開始");
                var userId = SdkPlugin.loginInfo.userId;
                return RestApiHelper.Request.GetIgnorelist(userId);
            })
        .Do(result =>
            {
                _logger.Log("RequestGetIgnorelist 成功");
                _logger.Log("Http Status Code: " + result.statusCode);
                _logger.Log("totalResults: " + result.totalResults);
                _logger.Log("itemsPerPage: " + result.itemsPerPage);
                _logger.Log("Start Index: " + result.startIndex);

                foreach (var ignorelist in result.GetEntry())
                {
                    _logger.Log("禁止リスト所持者ユーザーのID: " + ignorelist.id);
                    _logger.Log("禁止リスト対象者ユーザーのID: " + ignorelist.ignorelistId);

                    _ignoreTargetIds.Add(ignorelist.ignorelistId);
                }
            }, error =>
            {
                _logger.Error("RequestGetIgnorelist 失敗");
                DumpError(error);
            })
        .CatchIgnore()
        .Select(_ => Unit.Default);
    }

	UniRx.IObservable<Unit> TestRequestExistsInIgnorelist()
    {
        return Observable.Defer(() =>
            {
                _logger.Log("");
                _logger.Log("RequestExistsInIgnorelist 開始");
                var userId = SdkPlugin.loginInfo.userId;
                var targetId = CheckAndGetSomeIgnoreTargetId();
                _logger.LogFormat("ユーザー(ID:{0})の禁止リストにユーザー(ID:{1})が含まれているか", userId, targetId);
                return RestApiHelper.Request.ExistsInIgnorelist(userId, targetId);
            })
        .Do(result =>
            {
                _logger.Log("RequestExistsInIgnorelist 成功");
                _logger.Log("Http Status Code: " + result.statusCode);
                _logger.Log("totalResults: " + result.totalResults);
                _logger.Log("itemsPerPage: " + result.itemsPerPage);
                _logger.Log("Start Index: " + result.startIndex);

                _logger.LogFormat("結果: 含まれて" + (result.GetFirstEntry() ? "いる" : "いない"));
            }, error =>
            {
                _logger.Error("RequestExistsInIgnorelist 失敗");
                DumpError(error);
            })
        .CatchIgnore()
        .Select(_ => Unit.Default);
    }

	UniRx.IObservable<Unit> TestRequestGetMyIgnorelist()
    {
        return Observable.Defer(() =>
            {
                _logger.Log("");
                _logger.Log("RequestGetMyIgnorelist 開始");

                return RestApiHelper.Request.GetMyIgnorelist();
            })
        .Do(result =>
            {
                _logger.Log("RequestGetMyIgnorelist 成功");
                _logger.Log("Http Status Code: " + result.statusCode);
                _logger.Log("totalResults: " + result.totalResults);
                _logger.Log("itemsPerPage: " + result.itemsPerPage);
                _logger.Log("Start Index: " + result.startIndex);

                foreach (var ignorelist in result.GetEntry())
                {
                    _logger.Log("禁止リスト所持者ユーザーのID: " + ignorelist.id);
                    _logger.Log("禁止リスト対象者ユーザーのID: " + ignorelist.ignorelistId);

                    _ignoreTargetIds.Add(ignorelist.ignorelistId);
                }
            }, error =>
            {
                _logger.Error("RequestGetMyIgnorelist 失敗");
                DumpError(error);
            })
        .CatchIgnore()
        .Select(_ => Unit.Default);
    }

	UniRx.IObservable<Unit> TestRequestExistsInMyIgnorelist()
    {
        return Observable.Defer(() =>
            {
                _logger.Log("");
                _logger.Log("RequestExistsInMyIgnorelist 開始");
                var targetId = CheckAndGetSomeIgnoreTargetId();
                _logger.LogFormat("自分(ID:{0})の禁止リストにユーザー(ID:{1})が含まれているか", SdkPlugin.loginInfo.userId, targetId);
                return RestApiHelper.Request.ExistsInMyIgnorelist(targetId);
            })
        .Do(result =>
            {
                _logger.Log("RequestExistsInMyIgnorelist 成功");
                _logger.Log("Http Status Code: " + result.statusCode);
                _logger.Log("totalResults: " + result.totalResults);
                _logger.Log("itemsPerPage: " + result.itemsPerPage);
                _logger.Log("Start Index: " + result.startIndex);

                _logger.LogFormat("結果: 含まれて" + (result.GetFirstEntry() ? "いる" : "いない"));
            }, error =>
            {
                _logger.Error("RequestExistsInMyIgnorelist 失敗");
                DumpError(error);
            })
        .CatchIgnore()
        .Select(_ => Unit.Default);
    }

	UniRx.IObservable<Unit> TestRequestGetThumbnail()
    {
        return Observable.Defer(() =>
            {
                _logger.Log("");
                _logger.Log("RequestGetThumbnail 開始");

                var queryParams = new ThumbnailQueryParameterBuilder();
                queryParams.size = Thumbnail.Size.Huge;

                return RestApiHelper.Request.GetThumbnail(SdkPlugin.loginInfo.userId);
            })
        .Do(result =>
            {
                _logger.Log("RequestGetThumbnail 成功");
                _logger.Log("Http Status Code: " + result.statusCode);
                _logger.Log("Http Status Code: " + result.statusCode);
                _logger.Log("totalResults: " + result.totalResults);
                _logger.Log("itemsPerPage: " + result.itemsPerPage);

                foreach (var thumbnail in result.GetEntry())
                {
                    _logger.Log("ユーザーのID: " + thumbnail.id);
                    _logger.Log("ユーザーのプロフィール画像URL: " + thumbnail.url);
                }
            }, error =>
            {
                _logger.Error("RequestGetThumbnail 失敗");
                DumpError(error);
            })
        .CatchIgnore()
        .Select(_ => Unit.Default);
    }
    
	UniRx.IObservable<Unit> TestOpenPaymentView()
    {
        const string TestName = "OpenPaymentView";
        return Observable.Defer(() =>
            {
                _logger.Log("");
                _logger.LogFormat("{0} 開始", TestName);

                return SdkPlugin.OpenPaymentViewAsObservable(CheckAndGetPayment());
            }).Do(result =>
            {
                _logger.LogFormat("{0} 成功", TestName);
                _logger.Log("Event: " + result.kind);
                _logger.Log("Result: " + result.value);
                _logger.Log("Message: " + result.message);
            }, error =>
            {
                _logger.ErrorFormat("{0} 失敗", TestName);
                DumpError(error);
            })
        .CatchIgnore()
        .Select(_ => Unit.Default);
    }

    void DumpError(Exception error)
    {
        var webEx = error as HttpException;
        if (webEx != null)
        {
            if (!webEx.IsNetworkError)
            {
                _logger.Error("Http Status Code: " + webEx.StatusCode);
            }
        }
        _logger.Exception(error);
    }

    ReactiveProperty<Person> _myProfile = new ReactiveProperty<Person>();
    ReactiveProperty<Payment> _payment = new ReactiveProperty<Payment>();
    ReactiveDictionary<string, UserText> _userTexts = new ReactiveDictionary<string, UserText>();
    ReactiveCollection<string> _ignoreTargetIds = new ReactiveCollection<string>();

    class TestException : Exception
    {
        public TestException(string message)
            : base(message)
        {
        }

        public TestException(string message, Exception innerException)
            : base(message, innerException)
        {
        }
    }

    Payment CheckAndGetPayment()
    {
        if (_payment.Value == null)
        {
            throw new TestException("Paymentが未登録です");
        }

        return _payment.Value;
    }

    List<UserText> CheckAndGetUserTexts()
    {
        if (_userTexts.Count == 0)
        {
            throw new TestException("UserTextが未登録です");
        }

        return _userTexts.Select(x => x.Value).ToList();
    }

    UserText CheckAndGetSomeUserText()
    {
        var userTexts = CheckAndGetUserTexts();
        return userTexts[userTexts.Count - 1];
    }

    string CheckAndGetSomeIgnoreTargetId()
    {
        if (_ignoreTargetIds.Count == 0)
        {
            throw new TestException("禁止リストの候補となるユーザーIDが未取得です");
        }

        return _ignoreTargetIds[_ignoreTargetIds.Count - 1];
    }

    void BeginLoading()
    {
        loadingView.gameObject.SetActive(true);
    }

    void EndLoading()
    {
        loadingView.gameObject.SetActive(false);
    }

		UniRx.IObservable<Unit> ShowLoading(UniRx.IObservable<Unit> task)
    {
        return Observable.Defer(() =>
            {
                BeginLoading();
                return task;
            })
        .ObserveOnMainThread()
        .Finally(() => EndLoading());
    }
}
}

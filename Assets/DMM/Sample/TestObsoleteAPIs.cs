using System;
using System.Collections.Generic;
using DMM.Unity;
using DMM.Unity.Api;
using UniRx;

#pragma warning disable 0612, 0618
/// <summary>
/// 旧APIのテストコード.
/// </summary>
public static class TestObsoleteAPIs
{
    static UniRx.Diagnostics.Logger _logger;

    static void Log(string message)
    {
        _logger.Log(message);
    }

    static void LogError(string message)
    {
        _logger.Error(message);
    }

    static IEnumerable<DmmPerson> _friends;
    static DmmUserText _userText;
    static DmmPayment _payment;

    public static void Test(UniRx.Diagnostics.Logger logger)
    {
        _logger = logger;

        Observable.Start(() =>
            {
                ExecIgnoreException(TestBatchApiCheckIgnoredUser);
                ExecIgnoreException(TestRequestApiCheckIgnoredUser);
                ExecIgnoreException(TestBatchApiRequestFriends);
                ExecIgnoreException(TestBatchApiRequestIgnorelist);
                ExecIgnoreException(TestRequestApiRequestIgnorelist);
                ExecIgnoreException(TestBatchApiRequestPerson);
                ExecIgnoreException(TestRequestApiRequestProfile);
                ExecIgnoreException(TestBatchApiRequestThumbnail);
                ExecIgnoreException(TestRequestApiRequestThumbnail);
                ExecIgnoreException(TestRequestApiPostActivity);
                ExecIgnoreException(TestRequestApiPostMakeRequest);
                ExecIgnoreException(TestBatchApiPostMessage);
                ExecIgnoreException(TestRequestApiPostMessage);
                ExecIgnoreException(TestRequestApiPostPayment);
                ExecIgnoreException(TestBatchApiRequestPayment);
                ExecIgnoreException(TestRequestApiPostUserText);
                ExecIgnoreException(TestRequestApiUpdateUserText);
                ExecIgnoreException(TestBatchApiRequestUserText);
                ExecIgnoreException(TestRequestApiRequestUserText);
                ExecIgnoreException(TestRequestApiDeleteUserText);

            }, Scheduler.ThreadPool)
        .Subscribe(_ =>
            {
                logger.Log("========================================");
                logger.Log("終了");
            }, ex =>
            {
                logger.Exception(ex);
            });


    }

    static void ExecIgnoreException(Action action)
    {
        try
        {
            action();
        }
        catch (Exception ex)
        {
            _logger.Exception(ex);
        }
    }

    static void TestBatchApiCheckIgnoredUser()
    {
        Log("========================================");
        Log("禁止リストチェック");
        DmmIgnorelistRequest req = Dmm.BatchApi.CheckIgnoredUserBy(Dmm.Settings.UserId, "10000022");
        DmmIgnorelistResponse res = req.Execute();
        Log("レスポンスコード: " + res.ResponseCode);
        if (res.IsSuccess)
        {
            if (res.Ignorelist.Count > 0)
            {
                Log("禁止リストに入っている");
            }
            else
            {
                Log("禁止リストに入ってない");
            }
        }
        else
        {
            throw new Exception(res.ErrorMessage);
        }
    }

    static void TestRequestApiCheckIgnoredUser()
    {
        Log("========================================");
        Log("禁止リストチェック");
        DmmIgnorelistRequest req = Dmm.RequestApi.CheckIgnoredUser("10000022");
        DmmIgnorelistResponse res = req.Execute();
        Log("レスポンスコード: " + res.ResponseCode);
        if (res.IsSuccess)
        {
            if (res.Ignorelist.Count > 0)
            {
                Log("禁止リストに入っている");
            }
            else
            {
                Log("禁止リストに入ってない");
            }
        }
        else
        {
            throw new Exception(res.ErrorMessage);
        }
    }

    static void TestRequestApiDeleteUserText()
    {
        Log("========================================");
        Log("ユーザーテキスト削除");
        DmmInspectionRequest req = Dmm.RequestApi.DeleteUserText(_userText.TextId);
        DmmInspectionResponse res = req.Execute();
        Log("レスポンスコード: " + res.ResponseCode);
        if (res.IsSuccess)
        {
            foreach (DmmUserText text in res.UserTexts)
            {
                Log("-------------");
                Log("テキストID: " + text.TextId);
                Log("アプリID: " + text.AppId);
                Log("Author ID: " + text.AuthorId);
                Log("Owner ID: " + text.OwnerId);
                Log("データ: " + text.Data);
                Log("ステータス: " + text.Status);
                Log("作成日時: " + text.CreatedTime);
                Log("更新日時: " + text.ModifiedTime);
            }
        }
        else
        {
            throw new Exception(res.ErrorMessage);
        }
    }

    static void TestBatchApiRequestFriends()
    {
        Log("========================================");
        Log("フレンド取得");
        DmmPeopleRequest req = Dmm.BatchApi.RequestFriends(SdkPlugin.loginInfo.userId);
        DmmPeopleResponse res = req.Execute();
        Log("レスポンスコード: " + res.ResponseCode);
        if (res.IsSuccess)
        {
            Log("フレンド数: " + res.TotalResults);
            Log("ItemsPerPage: " + res.ItemsPerPage);
            foreach (DmmPerson profile in res.Persons)
            {
                Log("------------");
                Log("ユーザーId: " + profile.Id);
                Log("表示名: " + profile.DisplayName);
                Log("ニックネーム: " + profile.Nickname);
            }
            _friends = res.Persons;
        }
        else
        {
            throw new Exception(res.ErrorMessage);
        }
    }

    static void TestRequestApiRequestFriends()
    {
        Log("========================================");
        Log("フレンド取得");
        DmmPeopleRequest req = Dmm.RequestApi.RequestFriends();
        DmmPeopleResponse res = req.Execute();
        Log("レスポンスコード: " + res.ResponseCode);
        if (res.IsSuccess)
        {
            Log("フレンド数: " + res.TotalResults);
            Log("ItemsPerPage: " + res.ItemsPerPage);
            foreach (DmmPerson profile in res.Persons)
            {
                Log("------------");
                Log("ユーザーId: " + profile.Id);
                Log("表示名: " + profile.DisplayName);
                Log("ニックネーム: " + profile.Nickname);
            }
            _friends = res.Persons;
        }
        else
        {
            throw new Exception(res.ErrorMessage);
        }
    }

    static void TestBatchApiRequestIgnorelist()
    {
        Log("========================================");
        Log("禁止リスト取得");
        DmmIgnorelistRequest req = Dmm.BatchApi.RequestIgnorelist(SdkPlugin.loginInfo.userId, 0, 20);
        DmmIgnorelistResponse res = req.Execute();
        Log("レスポンスコード: " + res.ResponseCode);
        Log("アイテム数: " + res.TotalResults);
        Log("ItemsPerPage: " + res.ItemsPerPage);
        if (res.IsSuccess)
        {
            foreach (DmmIgnorelistItem item in res.Ignorelist)
            {
                Log("------------");
                Log("所有者Id: " + item.OwnerId);
                Log("対象Id: " + item.TargetId);
            }
        }
        else
        {
            throw new Exception(res.ErrorMessage);
        }
    }

    static void TestRequestApiRequestIgnorelist()
    {
        Log("========================================");
        Log("禁止リスト取得");
        DmmIgnorelistRequest req = Dmm.RequestApi.RequestIgnorelist(0, 20);
        DmmIgnorelistResponse res = req.Execute();
        Log("レスポンスコード: " + res.ResponseCode);
        Log("アイテム数: " + res.TotalResults);
        Log("ItemsPerPage: " + res.ItemsPerPage);
        if (res.IsSuccess)
        {
            foreach (DmmIgnorelistItem item in res.Ignorelist)
            {
                Log("------------");
                Log("所有者Id: " + item.OwnerId);
                Log("対象Id: " + item.TargetId);
            }
        }
        else
        {
            throw new Exception(res.ErrorMessage);
        }
    }

    static void TestBatchApiRequestPayment()
    {
        Log("========================================");
        Log("ペイメント取得");
        DmmPaymentRequest req = Dmm.BatchApi.RequestPayment(SdkPlugin.loginInfo.userId, _payment.PaymentId);
        DmmPaymentResponse res = req.Execute();
        Log("レスポンスコード: " + res.ResponseCode);
        if (res.IsSuccess)
        {
            foreach (DmmPayment payment in res.Payments)
            {
                Log("------------");
                Log("アプリID: " + payment.AppId);
                Log("ペイメントID: " + payment.PaymentId);
                Log("ステータス: " + payment.Status);
                Log("メッセージ: " + payment.Message);
                Log("注文日時: " + payment.OrderedTime);
                Log("決済日時: " + payment.ExecutedTime);
                foreach (DmmPaymentItem item in payment.PaymentItems)
                {
                    Log("\t-------------");
                    Log("\tアイテム名: " + item.ItemName);
                    Log("\t単価: " + item.UnitPrice);
                    Log("\t個数: " + item.Quantity);
                    Log("\t説明: " + item.Description);
                }
            }
        }
        else
        {
            throw new Exception(res.ErrorMessage);
        }
    }

    static void TestBatchApiRequestPerson()
    {
        Log("========================================");
        Log("プロフィール取得");
        DmmPeopleRequest req = Dmm.BatchApi.RequestPerson(SdkPlugin.loginInfo.userId);
        DmmPeopleResponse res = req.Execute();
        Log("レスポンスコード: " + res.ResponseCode);
        if (res.IsSuccess)
        {
            DmmPerson profile = res.Persons[0];
            Log("ユーザーId: " + profile.Id);
            Log("表示名: " + profile.DisplayName);
            Log("ニックネーム: " + profile.Nickname);
            Log("自己紹介: " + profile.AboutMe);
        }
        else
        {
            throw new Exception(res.ErrorMessage);
        }
    }

    static void TestRequestApiRequestProfile()
    {
        Log("========================================");
        Log("プロフィール取得");
        DmmPeopleRequest req = Dmm.RequestApi.RequestProfile();
        DmmPeopleResponse res = req.Execute();
        Log("レスポンスコード: " + res.ResponseCode);
        if (res.IsSuccess)
        {
            DmmPerson profile = res.Persons[0];
            Log("ユーザーId: " + profile.Id);
            Log("表示名: " + profile.DisplayName);
            Log("ニックネーム: " + profile.Nickname);
            Log("自己紹介: " + profile.AboutMe);
        }
        else
        {
            throw new Exception(res.ErrorMessage);
        }
    }

    static void TestBatchApiRequestThumbnail()
    {
        Log("========================================");
        Log("サムネイル取得");
        DmmThumbnailRequest req = Dmm.BatchApi.RequestThumbnail(SdkPlugin.loginInfo.userId, ThumbnailSize.Normal, false);
        DmmThumbnailResponse res = req.Execute();
        Log("レスポンスコード: " + res.ResponseCode);
        if (res.IsSuccess)
        {
            foreach (DmmThumbnail thumb in res.Thumbnails)
            {
                Log("-----------------------------");
                Log("サムネイルID: " + thumb.Id);
                Log("サムネイルURL: " + thumb.Url);
            }
        }
        else
        {
            throw new Exception(res.ErrorMessage);
        }
    }

    static void TestRequestApiRequestThumbnail()
    {
        Log("========================================");
        Log("サムネイル取得");
        DmmThumbnailRequest req = Dmm.RequestApi.RequestThumbnail(SdkPlugin.loginInfo.userId, ThumbnailSize.Normal, false);
        DmmThumbnailResponse res = req.Execute();
        Log("レスポンスコード: " + res.ResponseCode);
        if (res.IsSuccess)
        {
            foreach (DmmThumbnail thumb in res.Thumbnails)
            {
                Log("-----------------------------");
                Log("サムネイルID: " + thumb.Id);
                Log("サムネイルURL: " + thumb.Url);
            }
        }
        else
        {
            throw new Exception(res.ErrorMessage);
        }
    }

    static void TestBatchApiRequestUserText()
    {
        Log("========================================");
        Log("ユーザーテキスト取得");
        DmmInspectionRequest req = Dmm.BatchApi.RequestUserText(_userText.TextId);
        DmmInspectionResponse res = req.Execute();
        Log("レスポンスコード: " + res.ResponseCode);
        if (res.IsSuccess)
        {
            foreach (DmmUserText text in res.UserTexts)
            {
                Log("-------------");
                Log("テキストID: " + text.TextId);
                Log("アプリID: " + text.AppId);
                Log("Author ID: " + text.AuthorId);
                Log("Owner ID: " + text.OwnerId);
                Log("データ: " + text.Data);
                Log("ステータス: " + text.Status);
                Log("作成日時: " + text.CreatedTime);
                Log("更新日時: " + text.ModifiedTime);
            }
        }
        else
        {
            throw new Exception(res.ErrorMessage);
        }
    }

    static void TestRequestApiRequestUserText()
    {
        Log("========================================");
        Log("ユーザーテキスト取得");
        DmmInspectionRequest req = Dmm.RequestApi.RequestUserText(_userText.TextId);
        DmmInspectionResponse res = req.Execute();
        Log("レスポンスコード: " + res.ResponseCode);
        if (res.IsSuccess)
        {
            foreach (DmmUserText text in res.UserTexts)
            {
                Log("-------------");
                Log("テキストID: " + text.TextId);
                Log("アプリID: " + text.AppId);
                Log("Author ID: " + text.AuthorId);
                Log("Owner ID: " + text.OwnerId);
                Log("データ: " + text.Data);
                Log("ステータス: " + text.Status);
                Log("作成日時: " + text.CreatedTime);
                Log("更新日時: " + text.ModifiedTime);
            }
        }
        else
        {
            throw new Exception(res.ErrorMessage);
        }
    }

    static void TestRequestApiPostActivity()
    {
        Log("========================================");
        Log("アクティビティ送信");
        DmmActivityRequest req = Dmm.RequestApi.PostActivity("タイトル", null, null,
                                     null);
        DmmActivityResponse res = req.Execute();
        Log("レスポンスコード: " + res.ResponseCode);
        if (!res.IsSuccess)
        {
            LogError(res.ErrorMessage);
        }
    }

    static void TestRequestApiPostMakeRequest()
    {
        Log("========================================");
        Log("makeRequest送信");
        String callBackUrl = "https://dmmgames.co.jp/";
        Dictionary<string, string> dic = new Dictionary<string, string>();
        dic.Add("key1", "value1");
        dic.Add("key2", "バリュー２");
        DmmMakeRequest req = Dmm.RequestApi.PostMakeRequest(callBackUrl, dic);
        DmmMakeResponse res = req.Execute();
        Log("レスポンスコード : " + res.ResponseCode);
        if (res.IsSuccess)
        {
            Log("CallBackURL : " + callBackUrl);
            Log("OSAPIサーバー レスポンスコード : " + res.Code);
            Log("postData : " + res.Data);
        }
        else
        {
            throw new Exception(res.ErrorMessage);
        }
    }

    static void TestBatchApiPostMessage()
    {
        Log("========================================");
        Log("メッセージ送信");
        List<string> recipients = new List<string>();
        recipients.Add(SdkPlugin.loginInfo.userId);
        if (_friends != null)
        {
            foreach (DmmPerson person in _friends)
            {
                recipients.Add(person.Id);
            }
        }
        List<DmmUrl> urls = new List<DmmUrl>();
        urls.Add(new DmmUrl(UrlType.Canvas, "?appParams=" + NetUtility.EscapeUriString("http://example.com")));
        urls.Add(new DmmUrl(UrlType.Touch, "http://sp.example.com"));
        urls.Add(new DmmUrl(UrlType.Mobile, "http://p.example.com"));
        DmmMessageRequest req = Dmm.BatchApi.PostMessage("テストタイトル", "本文", recipients
            , urls);
        DmmMessageResponse res = req.Execute();
        Log("レスポンスコード: " + res.ResponseCode);
        if (!res.IsSuccess)
        {
            LogError(res.ErrorMessage);
        }
    }

    static void TestRequestApiPostMessage()
    {
        Log("========================================");
        Log("メッセージ送信");
        List<string> recipients = new List<string>();
        recipients.Add(SdkPlugin.loginInfo.userId);
        List<DmmUrl> urls = new List<DmmUrl>();
        urls.Add(new DmmUrl(UrlType.Canvas, "?appParams=" + NetUtility.EscapeUriString("http://example.com")));
        urls.Add(new DmmUrl(UrlType.Touch, "http://sp.example.com"));
        urls.Add(new DmmUrl(UrlType.Mobile, "http://p.example.com"));
        DmmMessageRequest req = Dmm.RequestApi.PostMessage("テストタイトル", "本文", recipients
            , urls);
        DmmMessageResponse res = req.Execute();
        Log("レスポンスコード: " + res.ResponseCode);
        if (!res.IsSuccess)
        {
            throw new Exception(res.ErrorMessage);
        }
    }

    static void TestRequestApiPostPayment()
    {
        Log("========================================");
        Log("ペイメント送信");
        DmmPayment payment = new DmmPayment();
        payment.CallbackUrl = "http://example.com/callback";
        payment.FinishPageUrl = "http://example.com/finish";
        payment.Message = "テストペイメント";

        DmmPaymentItem item1 = new DmmPaymentItem();
        item1.ItemId = "ex101";
        item1.ItemName = "アイテム1";
        item1.UnitPrice = 10;
        item1.Quantity = 1;
        item1.ImageUrl = "http://example.com/ex101.jpg";
        item1.Description = "アイテム1説明";
        payment.PaymentItems.Add(item1);

        DmmPaymentItem item2 = new DmmPaymentItem();
        item2.ItemId = "ex202";
        item2.ItemName = "アイテム2";
        item2.UnitPrice = 10;
        item2.Quantity = 2;
        item2.ImageUrl = "http://example.com/ex202.jpg";
        item2.Description = "アイテム2説明";
        payment.PaymentItems.Add(item2);

        DmmPaymentRequest req = Dmm.RequestApi.PostPayment(payment);
        DmmPaymentResponse res = req.Execute();
        Log("レスポンスコード: " + res.ResponseCode);
        if (res.IsSuccess)
        {
            foreach (DmmPayment payment2 in res.Payments)
            {
                _payment = payment2;
                Log("------------");
                Log("アプリID: " + payment2.AppId);
                Log("ペイメントID: " + payment2.PaymentId);
                Log("ステータス: " + payment2.Status);
                Log("メッセージ: " + payment2.Message);
                Log("注文日時: " + payment2.OrderedTime);
                Log("決済日時: " + payment2.ExecutedTime);
                foreach (DmmPaymentItem item in payment2.PaymentItems)
                {
                    Log("\t-------------");
                    Log("\tアイテム名: " + item.ItemName);
                    Log("\t単価: " + item.UnitPrice);
                    Log("\t個数: " + item.Quantity);
                    Log("\t説明: " + item.Description);
                }
            }
        }
        else
        {
            throw new Exception(res.ErrorMessage);
        }
    }

    static void TestRequestApiPostUserText()
    {
        Log("========================================");
        Log("ユーザーテキスト送信");
        DmmInspectionRequest req = Dmm.RequestApi.PostUserText("テキスト");
        DmmInspectionResponse res = req.Execute();
        Log("レスポンスコード: " + res.ResponseCode);
        if (res.IsSuccess)
        {
            foreach (DmmUserText text in res.UserTexts)
            {
                _userText = text;
                Log("-------------");
                Log("テキストID: " + text.TextId);
                Log("アプリID: " + text.AppId);
                Log("Author ID: " + text.AuthorId);
                Log("Owner ID: " + text.OwnerId);
                Log("データ: " + text.Data);
                Log("ステータス: " + text.Status);
                Log("作成日時: " + text.CreatedTime);
                Log("更新日時: " + text.ModifiedTime);
            }
        }
        else
        {
            throw new Exception(res.ErrorMessage);
        }
    }

    static void TestRequestApiUpdateUserText()
    {
        Log("========================================");
        Log("ユーザーテキスト更新");
        DmmInspectionRequest req = Dmm.RequestApi.UpdateUserText(_userText.TextId, "本文 " + new DateTime());
        DmmInspectionResponse res = req.Execute();
        Log("レスポンスコード: " + res.ResponseCode);
        if (res.IsSuccess)
        {
            foreach (DmmUserText text in res.UserTexts)
            {
                _userText = text;
                Log("-------------");
                Log("テキストID: " + text.TextId);
                Log("アプリID: " + text.AppId);
                Log("Author ID: " + text.AuthorId);
                Log("Owner ID: " + text.OwnerId);
                Log("データ: " + text.Data);
                Log("ステータス: " + text.Status);
                Log("作成日時: " + text.CreatedTime);
                Log("更新日時: " + text.ModifiedTime);
            }
        }
        else
        {
            throw new Exception(res.ErrorMessage);
        }
    }
}
#pragma warning restore 0612, 0618

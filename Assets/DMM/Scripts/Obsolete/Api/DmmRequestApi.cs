using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace DMM.Unity.Api
{
    /// <summary>
    /// リクエストAPIの発行を行うクラス
    /// </summary>
    [Obsolete("use DMM.Unity.RestApiHelper instead.")]
    public class DmmRequestApi : DmmApi
    {
        internal DmmRequestApi()
        {
            this.AdditionalParameters["xoauth_requestor_id"] = Dmm.Settings.UserId;
        }

        /// <summary>
        /// pidに指定したIDのユーザー情報のリクエストを取得する。
        /// 対象ユーザーはフレンドである必要がある
        ///
        /// <param name="pid">ユーザーID</param>
        /// <returns>{@link DmmPeopleRequest}オブジェクト</returns>
        ///
        public DmmPeopleRequest RequestPerson(String pid)
        {
            DmmPeopleRequest req = new DmmPeopleRequest(this);
            req.Guid = "@me";
            req.Selector = "@friends";
            req.Pid = pid;

            return req;
        }

        /// <summary>
        /// ユーザーのプロフィールのリクエストを取得する。
        /// <returns>DmmPeopleRequest</returns>
        ///
        public DmmPeopleRequest RequestProfile()
        {
            DmmPeopleRequest req = new DmmPeopleRequest(this);
            req.Guid = "@me";
            req.Selector = "@self";

            return req;
        }

        /// <summary>
        /// ユーザーのフレンドのリストのリクエストを取得する。
        /// </summary>
        /// <returns>DmmPeopleRequest</returns>
        ///
        public DmmPeopleRequest RequestFriends()
        {
            DmmPeopleRequest req = new DmmPeopleRequest(this);
            req.Guid = "@me";
            req.Selector = "@friends";

            return req;
        }

        /// <summary>
        /// アクティビティを追加するリクエストを取得する。
        /// </summary>
        /// <param name="title">タイトル</param>
        /// <param name="url">URL</param>
        /// <param name="mobileUrl">携帯URL</param>
        /// <param name="touchUrl">スマートフォンURL</param>
        /// <returns>DmmActivityRequest</returns>
        ///
        public DmmActivityRequest PostActivity(String title, String url,
                String mobileUrl, String touchUrl)
        {
            DmmActivity activity = new DmmActivity();
            activity.Title = title;
            activity.Url = url;
            activity.MobileUrl = mobileUrl;
            activity.TouchUrl = touchUrl;
            return this.PostActivity(activity);
        }

        /// <summary>
        /// アクティビティを送信する
        /// </summary>
        /// <param name="activity"アクティビティm>
        /// <returns>DmmActivityRequest</returns>
        public DmmActivityRequest PostActivity(DmmActivity activity)
        {
            DmmActivityRequest req = new DmmActivityRequest(this);
            req.Method = "POST";
            req.Activity = activity;
            req.AppId = Dmm.Settings.AppId;
            return req;
        }


        /// <summary>
        /// メッセージを投稿するリクエストを取得する。
        /// </summary>
        /// <param name="title">タイトル</param>
        /// <param name="body"></param>本文</param>
        /// <param name="recipients">メッセージ受信者のユーザーIDのリスト</param>
        /// <param name="urls">メッセージのリンク先URLのリスト</param>
        /// <returns>DmmMessageRequest</returns>
        ///
        public DmmMessageRequest PostMessage(String title, String body,
                List<String> recipients, List<DmmUrl> urls)
        {
            DmmMessageRequest req = new DmmMessageRequest(this);
            req.Method = "POST";
            DmmMessage message = new DmmMessage();
            message.Body = body;
            message.Title = title;
            message.Recipients = recipients;
            message.Urls = urls;
            req.Message = message;
            return req;
        }

        /// <summary>
        /// ペイメントを追加するリクエストを取得する。
        /// </summary>
        /// <param name="payment">ペイメント情報</param>
        /// <returns>DmmPaymentRequest
        ///
        public DmmPaymentRequest PostPayment(DmmPayment payment)
        {
            DmmPaymentRequest req = new DmmPaymentRequest(this);
            req.Method = "POST";
            req.Guid = "@me";
            req.Selector = "@self";
            req.AppId = "@app";
            req.Payment = payment;
            return req;
        }

        /// <summary>
        /// ユーザーの禁止リストのリクエストを取得する。
        ///
        /// <param name="startIndex">禁止リスト開始値</param>
        /// <param name="count">禁止リストのアイテム数</param>
        /// <returns>DmmIgnorelistRequest</returns>
        ///
        public DmmIgnorelistRequest RequestIgnorelist(int startIndex, int count)
        {
            DmmIgnorelistRequest req = new DmmIgnorelistRequest(this);
            req.Guid = "@me";
            req.Selector = "@all";
            req.StartIndex = startIndex;
            req.Count = count;
            req.Method = "GET";
            return req;
        }

        /// <summary>
        /// targetで指定したユーザーが禁止リストに含まれているかのリクエストを取得する。
        /// </summary>
        /// <param name="target">ユーザーID</param>
        /// <returns>DmmIgnorelistRequest</returns>
        ///
        public DmmIgnorelistRequest CheckIgnoredUser(String target)
        {
            DmmIgnorelistRequest req = new DmmIgnorelistRequest(this);
            req.Guid = "@me";
            req.Selector = "@all";
            req.Pid = target;
            req.Method = "GET";
            return req;
        }

        /// <summary>
        /// userTextIdで指定したユーザーテキストを取得するリクエストを取得する。
        /// </summary>
        /// <param name="userTextId">ユーザーテキストID</param>
        /// <returns>DmmInspectionRequest</returns>
        ///
        public DmmInspectionRequest RequestUserText(String userTextId)
        {
            DmmInspectionRequest req = new DmmInspectionRequest(this);
            req.Method = "GET";
            req.TextId = userTextId;
            req.AppId = "@app";
            return req;
        }

        /// <summary>
        /// userTextIdで指定したユーザーテキストを更新するリクエストを取得する。
        /// </summary>
        /// <param name="userTextId">ユーザーテキストID</param>
        /// <param name="data">テキスト</param>
        /// <returns>DmmInspectionRequest</returns>
        ///
        public DmmInspectionRequest UpdateUserText(String userTextId, String data)
        {
            DmmInspectionRequest req = new DmmInspectionRequest(this);
            req.Method = "PUT";
            req.AppId = "@app";
            req.Text = data;
            req.TextId = userTextId;
            return req;
        }

        /// <summary>
        /// ユーザーテキストを投稿するリクエストを取得する。
        /// </summary>
        /// <param name="data">テキスト</param>
        /// <returns>DmmInspectionRequest
        ///
        public DmmInspectionRequest PostUserText(String data)
        {
            DmmInspectionRequest req = new DmmInspectionRequest(this);
            req.Method = "POST";
            req.AppId = "@app";
            req.Text = data;
            return req;
        }

        /// <summary>
        /// ユーザーテキストを削除するリクエストを取得する。
        /// <param name="userTextId">ユーザーテキストID</param>
        /// <returns>DmmInspectionRequest</returns>
        ///
        public DmmInspectionRequest DeleteUserText(String userTextId)
        {
            DmmInspectionRequest req = new DmmInspectionRequest(this);
            req.Method = "DELETE";
            req.TextId = userTextId;
            req.AppId = "@app";
            return req;
        }

        /// <summary>
        /// pidで指定したユーザーのサムネイルのリクエストを取得する
        /// </summary>
        /// <param name="pid">ユーザーID</param>
        /// <param name="size">サイズ</param>
        /// <param name="isAdjustVga">サムネイルサイズを二倍の解像度にするかどうか</param>
        /// <returns>{@link DmmThumbnailRequest}オブジェクト</returns>
        ///
        public DmmThumbnailRequest RequestThumbnail(String pid, ThumbnailSize size,
                bool isAdjustVga)
        {
            DmmThumbnailRequest req = new DmmThumbnailRequest(this);
            req.AppId = "@app";
            req.Pid.Add(pid);
            req.Size = size;
            req.IsAdjustVga = isAdjustVga;
            return req;
        }

        /// <summary>
        /// 指定したユーザーの禁止リスト情報のリクエストを取得する。
        /// </summary>
        /// <param name="pid">ユーザーId</param>
        /// <param name="startIndex">取得するリストの開始値</param>
        /// <param name="count">取得するリストのアイテム数</param>
        /// <returns>{@link DmmIgnorelistRequest}オブジェクト</returns>
        ///
        public DmmIgnorelistRequest RequestIgnorelist(String pid, int startIndex, int count)
        {
            DmmIgnorelistRequest req = new DmmIgnorelistRequest(this);
            req.Method = "GET";
            req.Guid = pid;
            req.Selector = "@all";
            req.StartIndex = startIndex;
            req.Count = count;
            return req;
        }

        /// <summary>
        /// makeRequestApiを利用して指定データを送信する。
        /// </summary>
        /// <param name="callBackUrl">リクエストするコールバックURL</param>
        /// <param name="postData">ゲームサーバーへ渡すデータ</param>
        ///
        public DmmMakeRequest PostMakeRequest(String callBackUrl, Dictionary<string, string> postData)
        {
            DmmMakeRequest req = new DmmMakeRequest(this);
            req.Method = "POST";
            req.CallbackUrl = callBackUrl;
            req.PostData = postData;
            // TODO MakeRequest内部でSTを更新するようになるので、必要なくなるかもしれない
            return req;
        }
    }
}

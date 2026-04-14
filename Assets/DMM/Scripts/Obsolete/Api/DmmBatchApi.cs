using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace DMM.Unity.Api
{
    /// <summary>
    /// バッチAPIを発行するクラス
    /// </summary>
    [Obsolete("use DMM.Unity.RestApiHelper instead.")]
    public class DmmBatchApi : DmmApi
    {
        internal DmmBatchApi() { }

        /// <summary>
        /// pidに指定したIDのユーザー情報のリクエストを取得する。
        /// </summary>
        /// <param name="pid">ユーザーID</param>
        /// <returns>DmmPeopleRequestオブジェクト</returns>
        public DmmPeopleRequest RequestPerson(String pid)
        {
            DmmPeopleRequest req = new DmmPeopleRequest(this);
            req.Guid = pid;
            req.Selector = "@self";

            return req;
        }

        /// <summary>
        /// pidに指定したIDのフレンドのリクエストを取得する。
        /// </summary>
        /// <param name="pid">ユーザーID</param>
        /// <returns>DmmPeopleRequestオブジェクト</returns>
        public DmmPeopleRequest RequestFriends(String pid)
        {
            DmmPeopleRequest req = new DmmPeopleRequest(this);
            req.Guid = pid;
            req.Selector = "@friends";

            return req;
        }

        /// <summary>
        /// ペイメント情報のリクエストを取得する。
        /// </summary>
        /// <param name="pid">ユーザーID</param>
        /// <param name="paymentId">ペイメントID</param>
        /// <returns>DmmPaymentRequestオブジェクト</returns>
        public DmmPaymentRequest RequestPayment(String pid, String paymentId)
        {
            DmmPaymentRequest req = new DmmPaymentRequest(this);
            req.Method = "GET";
            req.Guid = pid;
            req.Selector = "@self";
            req.AppId = "@app";
            req.PaymentId = paymentId;
            return req;
        }

        /// <summary>
        /// userTextIdで指定したIDのユーザーテキストのリクエストを取得する。
        /// </summary>
        /// <param name="userTextId">ユーザーテキストID</param>
        /// <returns>DmmInspectionRequestオブジェクト</returns>
        public DmmInspectionRequest RequestUserText(String userTextId)
        {
            DmmInspectionRequest req = new DmmInspectionRequest(this);
            req.Method = "GET";
            req.TextId = userTextId;
            req.AppId = "@app";
            return req;
        }

        /// <summary>
        /// 指定したユーザーの禁止リスト情報のリクエストを取得する。
        /// </summary>
        /// <param name="pid">ユーザーId</param>
        /// <param name="startIndex">取得するリストの開始値</param>
        /// <param name="count">取得するリストのアイテム数</param>
        /// <returns>DmmIgnorelistRequestオブジェクト</returns>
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
        /// targetに指定したのIDのユーザーが、pidで指定したユーザーの禁止リストに含まれているかをチェックするリクエストを取得する。
        /// </summary>
        /// <param name="pid">禁止リストを取得するユーザーのID</param>
        /// <param name="target">禁止リストに含まれているかチェックするユーザーのID</param>
        /// <returns>DmmIgnorelistRequestオブジェクト</returns>
        public DmmIgnorelistRequest CheckIgnoredUserBy(String pid, String target)
        {
            DmmIgnorelistRequest req = new DmmIgnorelistRequest(this);
            req.Method = "GET";
            req.Guid = pid;
            req.Selector = "@all";
            req.Pid = target;
            return req;
        }

        /// <summary>
        /// pidで指定したユーザーのサムネイルのリクエストを取得する
        /// </summary>
        /// <param name="pid">ユーザーID</param>
        /// <param name="size">サイズ</param>
        /// <param name="isAdjustVga">サムネイルサイズを二倍の解像度にするかどうか</param>
        /// <returns>DmmThumbnailRequestオブジェクト</returns>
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
        /// メッセージを投稿するリクエストを取得する。
        /// </summary>
        /// <param name="title">タイトル</param>
        /// <param name="body">本文</param>
        /// <param name="recipients">メッセージ受信者のユーザーIDのリスト</param>
        /// <param name="urls">メッセージのリンク先URLのリスト</param>
        /// <returns>DmmMessageRequest</returns>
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

        public override int AuthLegged
        {
            get
            {
                return 2;
            }
        }
    }
}

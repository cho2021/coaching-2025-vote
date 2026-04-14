using System;
using System.Collections.Generic;
using System.Linq;
using UniRx;
using UnityEngine;
using System.Net;

namespace DMM.Unity
{
    /// <summary>
    /// DMM Game Platform REST API を実行するUnityインターフェイス.
    /// </summary>
    public static class RestApiHelper
    {
        /// <summary>
        /// エラー時にリトライする回数. デフォルト値: 3
        /// </summary>
        public static int retryCount { get; set; }

        /// <summary>
        /// タイムアウト時間(秒). デフォルト値: 15s
        /// </summary>
        public static double timeoutSeconds { get; set; }

        /// <summary>
        /// バッチAPI
        /// </summary>
        public static class Batch
        {
            /// <summary>
            /// 指定したユーザーのプロフィールを取得する.
            /// </summary>
            /// <param name="userId">取得するユーザーのID</param>
            /// <param name="queryParams"></param>
            /// <code>
            /// // ユーザーID "123456" のプロフィールを取得する
            /// RestApiHelper.Batch.GetProfile("123456")
            ///     .Subscribe(result =>
            ///     {
            ///         // 正常終了時の処理
            ///         var profile = result.GetFirstEntry();
            ///         Debug.Log("ユーザーID: " + profile.id);
            ///         Debug.Log("ニックネーム: " + profile.nickname);
            ///         Debug.Log("自己紹介: " + profile.aboutMe);
            ///     }, error =>
            ///     {
            ///         // エラー時の処理
            ///         Debug.LogException(error);
            ///     });
            /// </code>
            public static UniRx.IObservable<RestApiResult<Person>> GetProfile(
                string userId,
                PeopleQueryParameterBuilder queryParams = null)
            {
                return RestApiHelper.GetProfile(userId, queryParams, OAuthKind);
            }

            /// <summary>
            /// 指定したユーザーの友達を取得する.
            /// </summary>
            public static UniRx.IObservable<RestApiResult<Person>> GetFriends(
                string userId,
                PeopleQueryParameterBuilder queryParams = null)
            {
                return RestApiHelper.GetFriends(userId, queryParams, OAuthKind);
            }

            /// <summary>
            /// メッセージを送信する.
            /// </summary>
            /// <param name="message">送信するMessageオブジェクト</param>
            public static UniRx.IObservable<RestApiResult<Unit>> PostMessage(Message message)
            {
                return RestApiHelper.PostMessage(message, OAuthKind);
            }

            public static UniRx.IObservable<RestApiResult<Payment>> GetPayment(
                string userId,
                string paymentId,
                PaymentQueryParameterBuilder queryParams = null)
            {
                return RestApiHelper.GetPayment(userId, paymentId, queryParams, OAuthKind);
            }

            public static UniRx.IObservable<RestApiResult<UserText>> GetInspection(
                IEnumerable<string> textIds,
                InspectionQueryParameterBuilder queryParams = null)
            {
                return RestApiHelper.GetInspection(textIds, queryParams, OAuthKind);
            }

            public static UniRx.IObservable<RestApiResult<UserText>> GetInspection(params string[] textIds)
            {
                return RestApiHelper.GetInspection(textIds, null as InspectionQueryParameterBuilder, OAuthKind);
            }

            public static UniRx.IObservable<RestApiResult<Ignorelist>> GetIgnorelist(
                string userId,
                IgnorelistQueryParameterBuilder queryParams = null)
            {
                return RestApiHelper.GetIgnorelist(userId, queryParams, OAuthKind);
            }

            public static UniRx.IObservable<RestApiResult<bool>> ExistsInIgnorelist(
                string userId,
                string targetUserId)
            {
                return RestApiHelper.ExistsInIgnorelist(userId, targetUserId, OAuthKind);
            }

            public static UniRx.IObservable<RestApiResult<Thumbnail>> GetThumbnail(
                IEnumerable<string> userIds,
                ThumbnailQueryParameterBuilder queryParams = null)
            {
                return RestApiHelper.GetThumbnail(userIds, queryParams, OAuthKind);
            }

            public static UniRx.IObservable<RestApiResult<Thumbnail>> GetThumbnail(params string[] userIds)
            {
                return RestApiHelper.GetThumbnail(userIds, null as ThumbnailQueryParameterBuilder, OAuthKind);
            }

            public static UniRx.IObservable<MakeRequestResult> PostMakeRequest(
                string callbackUrl,
                IEnumerable<KeyValuePair<string, string>> postData)
            {
                return RestApiHelper.PostMakeRequest(callbackUrl, postData, OAuthKind);
            }

            public static UniRx.IObservable<MakeRequestResult> PostMakeRequest(
                string name,
                string callbackUrl,
                IEnumerable<KeyValuePair<string, string>> postData)
            {
                return RestApiHelper.PostMakeRequest(name, callbackUrl, postData, OAuthKind);
            }

            static readonly OAuthKind OAuthKind = OAuthKind.TwoLegged;
        }

        public static class Request
        {
            /// <summary>
            /// 指定したユーザーのプロフィールを取得する.
            /// </summary>
            /// <param name="userId">取得するユーザーのID</param>
            public static UniRx.IObservable<RestApiResult<Person>> GetProfile(
                string userId,
                PeopleQueryParameterBuilder queryParams = null)
            {
                return RestApiHelper.GetProfile(userId, queryParams, OAuthKind);
            }

            /// <summary>
            /// 指定したユーザーの友達を取得する.
            /// </summary>
            public static UniRx.IObservable<RestApiResult<Person>> GetFriends(
                string userId,
                PeopleQueryParameterBuilder queryParams = null)
            {
                return RestApiHelper.GetFriends(userId, queryParams, OAuthKind);
            }

            /// <summary>
            /// 自分のプロフィールを取得する.
            /// </summary>
            public static UniRx.IObservable<RestApiResult<Person>> GetMyProfile(
                PeopleQueryParameterBuilder queryParams = null)
            {
                return RestApiHelper.GetMyProfile(queryParams, OAuthKind);
            }

            /// <summary>
            /// 自分の友達を取得する.
            /// </summary>
            public static UniRx.IObservable<RestApiResult<Person>> GetMyFriends(
                PeopleQueryParameterBuilder queryParams = null)
            {
                return RestApiHelper.GetMyFriends(queryParams, OAuthKind);
            }

            /// <summary>
            /// アクティビティを記録する.
            /// </summary>
            /// <param name="activity">記録するActivityオブジェクト</param>
            public static UniRx.IObservable<RestApiResult<Unit>> PostActivity(Activity activity)
            {
                return RestApiHelper.PostActivity(activity, OAuthKind);
            }

            /// <summary>
            /// メッセージを記録する.
            /// </summary>
            /// <param name="message">送信するMessageオブジェクト</param>
            public static UniRx.IObservable<RestApiResult<Unit>> PostMessage(Message message)
            {
                return RestApiHelper.PostMessage(message, OAuthKind);
            }

            public static UniRx.IObservable<RestApiResult<Payment>> PostPayment(
                Payment payment,
                PaymentQueryParameterBuilder queryParams = null)
            {
                return RestApiHelper.PostPayment(payment, queryParams, OAuthKind);
            }

            public static UniRx.IObservable<RestApiResult<UserText>> GetInspection(
                IEnumerable<string> textIds,
                InspectionQueryParameterBuilder queryParams = null)
            {
                return RestApiHelper.GetInspection(textIds, queryParams, OAuthKind);
            }

            public static UniRx.IObservable<RestApiResult<UserText>> GetInspection(params string[] textIds)
            {
                return RestApiHelper.GetInspection(textIds, null as InspectionQueryParameterBuilder, OAuthKind);
            }

            public static UniRx.IObservable<RestApiResult<Unit>> PutInspection(string textId, string text)
            {
                return RestApiHelper.PutInspection(textId, text, OAuthKind);
            }

            public static UniRx.IObservable<RestApiResult<UserText>> PostInspection(
                string text,
                InspectionQueryParameterBuilder queryParams = null)
            {
                return RestApiHelper.PostInspection(text, queryParams, OAuthKind);
            }

            public static UniRx.IObservable<RestApiResult<Unit>> DeleteInspection(IEnumerable<string> textIds)
            {
                return RestApiHelper.DeleteInspection(textIds, OAuthKind);
            }

            public static UniRx.IObservable<RestApiResult<Unit>> DeleteInspection(params string[] textIds)
            {
                return RestApiHelper.DeleteInspection(textIds, OAuthKind);
            }

            public static UniRx.IObservable<RestApiResult<Ignorelist>> GetIgnorelist(
                string userId,
                IgnorelistQueryParameterBuilder queryParams = null)
            {
                return RestApiHelper.GetIgnorelist(userId, queryParams, OAuthKind);
            }

            public static UniRx.IObservable<RestApiResult<bool>> ExistsInIgnorelist(
                string userId,
                string targetUserId)
            {
                return RestApiHelper.ExistsInIgnorelist(userId, targetUserId, OAuthKind);
            }

            public static UniRx.IObservable<RestApiResult<Ignorelist>> GetMyIgnorelist(IgnorelistQueryParameterBuilder queryParams = null)
            {
                return RestApiHelper.GetMyIgnorelist(queryParams, OAuthKind);
            }

            public static UniRx.IObservable<RestApiResult<bool>> ExistsInMyIgnorelist(string targetUserId)
            {
                return RestApiHelper.ExistsInMyIgnorelist(targetUserId, OAuthKind);
            }

            public static UniRx.IObservable<RestApiResult<Thumbnail>> GetThumbnail(
                IEnumerable<string> userIds,
                ThumbnailQueryParameterBuilder queryParams = null)
            {
                return RestApiHelper.GetThumbnail(userIds, queryParams, OAuthKind);
            }

            public static UniRx.IObservable<RestApiResult<Thumbnail>> GetThumbnail(params string[] userIds)
            {
                return RestApiHelper.GetThumbnail(userIds, null as ThumbnailQueryParameterBuilder, OAuthKind);
            }

            static readonly OAuthKind OAuthKind = OAuthKind.ThreeLegged;
        }

        /// <summary>
        /// 指定したユーザーのプロフィールを取得する.
        /// </summary>
        static UniRx.IObservable<RestApiResult<Person>> GetProfile(
            string userId,
            PeopleQueryParameterBuilder queryParams,
            OAuthKind oauthKind)
        {
            return RestApi.GetPeopleAsObservable(
                userId,
                RestApi.Selector.Self,
                null,
                queryParams != null ? queryParams.Build() : null,
                oauthKind)
                .AppendHelperSettings();
        }

        /// <summary>
        /// 指定したユーザーの友達を取得する.
        /// </summary>
        static UniRx.IObservable<RestApiResult<Person>> GetFriends(
            string userId,
            PeopleQueryParameterBuilder queryParams,
            OAuthKind oauthKind)
        {
            return RestApi.GetPeopleAsObservable(
                userId,
                RestApi.Selector.Friends,
                null,
                queryParams != null ? queryParams.Build() : null,
                oauthKind)
                .AppendHelperSettings();
        }

        /// <summary>
        /// 指定したユーザーの友達を取得する.
        /// </summary>
        static UniRx.IObservable<RestApiResult<Person>> GetFriend(
            string userId,
            string friendUserId,
            PeopleQueryParameterBuilder queryParams,
            OAuthKind oauthKind)
        {
            return RestApi.GetPeopleAsObservable(
                userId,
                RestApi.Selector.Friends,
                friendUserId,
                queryParams != null ? queryParams.Build() : null,
                oauthKind)
                .AppendHelperSettings();
        }

        /// <summary>
        /// 自分のプロフィールを取得する.
        /// </summary>
        static UniRx.IObservable<RestApiResult<Person>> GetMyProfile(
            PeopleQueryParameterBuilder queryParams,
            OAuthKind oauthKind)
        {
            return GetProfile(RestApi.Guid.Me, queryParams, oauthKind);
        }


        /// <summary>
        /// 自分の友達を取得する.
        /// </summary>
        static UniRx.IObservable<RestApiResult<Person>> GetMyFriends(
            PeopleQueryParameterBuilder queryParams,
            OAuthKind oauthKind)
        {
            return GetFriends(RestApi.Guid.Me, queryParams, oauthKind);
        }

        /// <summary>
        /// アクティビティを記録する.
        /// </summary>
        /// <param name="activity">記録するActivityオブジェクト</param>
        static UniRx.IObservable<RestApiResult<Unit>> PostActivity(
            Activity activity,
            OAuthKind oauthKind)
        {
            return RestApi.PostActivityAsObservable(
                RestApi.Guid.Me,
                RestApi.Selector.Self,
                RestApi.AppId.App,
                null,
                activity,
                oauthKind)
                .AppendHelperSettings();
        }

        /// <summary>
        /// メッセージを送信する.
        /// </summary>
        /// <param name="message">送信するMessageオブジェクト</param>
        static UniRx.IObservable<RestApiResult<Unit>> PostMessage(
            Message message,
            OAuthKind oauthKind)
        {
            return RestApi.PostMessageAsObservable(
                RestApi.Guid.Me,
                RestApi.MsgCollId.Outbox,
                null,
                message,
                oauthKind)
                .AppendHelperSettings();
        }

        static UniRx.IObservable<RestApiResult<Payment>> GetPayment(
            string userId,
            string paymentId,
            PaymentQueryParameterBuilder queryParams,
            OAuthKind oauthKind)
        {
            return RestApi.GetPaymentAsObservable(
                userId,
                RestApi.Selector.Self,
                RestApi.AppId.App,
                paymentId,
                queryParams != null ? queryParams.Build() : null,
                oauthKind)
                .AppendHelperSettings();
        }

        static UniRx.IObservable<RestApiResult<Payment>> PostPayment(
            Payment payment,
            PaymentQueryParameterBuilder queryParams,
            OAuthKind oauthKind)
        {
            return RestApi.PostPaymentAsObservable(
                RestApi.Guid.Me,
                RestApi.Selector.Self,
                RestApi.AppId.App,
                null,
                queryParams != null ? queryParams.Build() : null,
                payment,
                oauthKind)
                .AppendHelperSettings();
        }

        static UniRx.IObservable<RestApiResult<UserText>> GetInspection(
            IEnumerable<string> textIds,
            InspectionQueryParameterBuilder queryParams,
            OAuthKind oauthKind)
        {
            if (textIds == null)
            {
                throw new ArgumentNullException("textIds");
            }
            if (textIds.Count() == 0)
            {
                throw new ArgumentException("textIds.Count must be > 0");
            }

            return RestApi.GetInspectionAsObservable(
                RestApi.AppId.App,
                string.Join(",", textIds.ToArray()),
                queryParams != null ? queryParams.Build() : null,
                oauthKind)
                .AppendHelperSettings();
        }

        static UniRx.IObservable<RestApiResult<Unit>> PutInspection(
            string textId,
            string text,
            OAuthKind oauthKind)
        {
            if (string.IsNullOrEmpty(text))
            {
                throw new ArgumentException("text must not be Null or Empty");
            }

            return RestApi.PutInspectionAsObservable(
                RestApi.AppId.App,
                textId,
                null,
                new { data = text },
                oauthKind)
                .AppendHelperSettings();
        }

        static UniRx.IObservable<RestApiResult<UserText>> PostInspection(
            string text,
            InspectionQueryParameterBuilder queryParams,
            OAuthKind oauthKind)
        {
            if (string.IsNullOrEmpty(text))
            {
                throw new ArgumentException("text must not be Null or Empty");
            }

            return RestApi.PostInspectionAsObservable(
                RestApi.AppId.App,
                null,
                queryParams != null ? queryParams.Build() : null,
                new { data = text },
                oauthKind)
                .AppendHelperSettings();
        }

        static UniRx.IObservable<RestApiResult<Unit>> DeleteInspection(
            string textId,
            OAuthKind oauthKind)
        {
            return RestApi.DeleteInspectionAsObservable(
                RestApi.AppId.App,
                textId,
                null,
                oauthKind)
                .AppendHelperSettings();
        }

        static UniRx.IObservable<RestApiResult<Unit>> DeleteInspection(
            IEnumerable<string> textIds,
            OAuthKind oauthKind)
        {
            if (textIds == null)
            {
                throw new ArgumentNullException("textIds");
            }
            if (textIds.Count() == 0)
            {
                throw new ArgumentException("textIds.Count must be > 0");
            }

            return RestApi.DeleteInspectionAsObservable(
                RestApi.AppId.App,
                string.Join(",", textIds.ToArray()),
                null,
                oauthKind)
                .AppendHelperSettings();
        }

        static UniRx.IObservable<RestApiResult<Ignorelist>> GetIgnorelist(
            string userId,
            IgnorelistQueryParameterBuilder queryParams,
            OAuthKind oauthKind)
        {
            return RestApi.GetIgnorelistAsObservable(
                userId,
                RestApi.Selector.All,
                null,
                queryParams != null ? queryParams.Build() : null,
                oauthKind)
                .AppendHelperSettings();
        }

        static UniRx.IObservable<RestApiResult<bool>> ExistsInIgnorelist(
            string userId,
            string targetUserId,
            OAuthKind oauthKind)
        {
            return RestApi.GetIgnorelistAsObservable(
                userId,
                RestApi.Selector.All,
                targetUserId,
                null,
                oauthKind)
                .Select(x =>
                {
                    var entry = x.GetFirstEntry();
                    var boolean = x.Convert<bool>(_ => entry != null && entry.ignorelistId == targetUserId);
                    return boolean;
                })
                .AppendHelperSettings();
        }

        static UniRx.IObservable<RestApiResult<Ignorelist>> GetMyIgnorelist(
            IgnorelistQueryParameterBuilder queryParams,
            OAuthKind oauthKind)
        {
            return GetIgnorelist(RestApi.Guid.Me, queryParams, oauthKind);
        }

        static UniRx.IObservable<RestApiResult<bool>> ExistsInMyIgnorelist(
            string targetUserId,
            OAuthKind oauthKind)
        {
            return ExistsInIgnorelist(RestApi.Guid.Me, targetUserId, oauthKind);
        }

        static UniRx.IObservable<RestApiResult<Thumbnail>> GetThumbnail(
            IEnumerable<string> userIds,
            ThumbnailQueryParameterBuilder queryParams,
            OAuthKind oauthKind)
        {
            var userId = userIds != null && userIds.Count() > 0 ? string.Join(",", userIds.ToArray()) : null;

            return RestApi.GetThumbnailAsObservable(
                RestApi.AppId.App,
                userId,
                queryParams != null ? queryParams.Build() : null,
                oauthKind)
                .AppendHelperSettings();
        }

        static UniRx.IObservable<MakeRequestResult> PostMakeRequest(
            string callbackUrl,
            IEnumerable<KeyValuePair<string, string>> postData,
            OAuthKind oauthKind)
        {
            return PostMakeRequest("", callbackUrl, postData, oauthKind);
        }

        static UniRx.IObservable<MakeRequestResult> PostMakeRequest(
            string name,
            string callbackUrl,
            IEnumerable<KeyValuePair<string, string>> postData,
            OAuthKind oauthKind)
        {
            return RestApi.PostMakeRequestAsObservable(
                name,
                callbackUrl,
                postData,
                null,
                oauthKind)
                .AppendHelperSettings();
        }

        static UniRx.IObservable<T> AppendHelperSettings<T>(this UniRx.IObservable<T> observer)
        {
            return observer.Timeout(TimeSpan.FromSeconds(timeoutSeconds))
                .OnErrorRetry((HttpException ex) =>
                {
                }, retryCount)
                .OnErrorRetry((TimeoutException ex) =>
                {
                }, retryCount);
        }

        static RestApiHelper()
        {
            retryCount = 3;
            timeoutSeconds = 15.0;
        }
    }
}

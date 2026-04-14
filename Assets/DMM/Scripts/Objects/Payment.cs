using System;
using System.Collections.Generic;

namespace DMM.Unity
{
    /// <summary>
    /// Payment APIで使用する.
    /// </summary>
    public class Payment
    {
        /// <summary>
        /// PaymentオブジェクトのID
        /// </summary>
        public string paymentId;

        /// <summary>
        /// ゲームID
        /// </summary>
        public string appId;

        /// <summary>
        /// ユーザーID
        /// </summary>
        public string userId;

        /// <summary>
        /// 決済完了ステータス値
        /// 1: 決済ID発行, 2: 決済完了, 3: キャンセル, 4: 期限切れ
        /// </summary>
        public int? status;

        /// <summary>
        /// パートナー様への決済確定通知用URL
        /// </summary>
        public string callbackUrl;

        /// <summary>
        /// パートナー様の決済終了画面表示用URL
        /// </summary>
        public string finishPageUrl;

        /// <summary>
        /// 決済のトランザクションを実行するDMMのURL
        /// </summary>
        public string transactionUrl;

        /// <summary>
        /// 決済画面のパネルに表示するメッセージ
        /// </summary>
        public string message;

        /// <summary>
        /// PaymentItemオブジェクトのコレクション
        /// </summary>
        public List<PaymentItem> paymentItems = new List<PaymentItem>();

        /// <summary>
        /// 注文日時
        /// </summary>
        public DateTime? orderedTime;

        /// <summary>
        /// 決済の処理日時
        /// </summary>
        public DateTime? executedTime;
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ComponentModel;

namespace DMM.Unity.Api
{
    /// <summary>
    /// 支払情報を表すクラス
    /// </summary>
    [Serializable]
    [Obsolete("use DMM.Unity.RestApiHelper instead.")]
    public class DmmPayment
    {
        public DmmPayment()
        {
            this.PaymentItems = new List<DmmPaymentItem>();
        }

        /// <summary>
        /// ペイメントID
        /// </summary>

        public String PaymentId { get; set; }
        /// <summary>
        /// アプリID
        /// </summary>

        public String AppId { get; set; }
        /// <summary>
        /// ユーザーID
        /// </summary>

        public String UserId { get; set; }
        /// <summary>
        /// 支払いステータス
        /// </summary>

        public PaymentStatus Status { get; set; }
        /// <summary>
        /// コールバックURL
        /// </summary>

        public String CallbackUrl { get; set; }
        /// <summary>
        /// 完了URL
        /// </summary>

        public String FinishPageUrl { get; set; }
        /// <summary>
        /// 決済URL
        /// </summary>

        public String TransactionUrl { get; set; }
        /// <summary>
        /// メッセージ
        /// </summary>

        public String Message { get; set; }
        /// <summary>
        /// 購入アイテムのリスト
        /// </summary>

        public IList<DmmPaymentItem> PaymentItems { get; set; }
        /// <summary>
        /// 注文日時
        /// </summary>

        [TypeConverter(typeof(DmmDateTimeConverter))]
        public DateTime? OrderedTime { get; set; }
        /// <summary>
        /// 支払い日時
        /// </summary>

        [TypeConverter(typeof(DmmDateTimeConverter))]
        public DateTime? ExecutedTime { get; set; }

        /// <summary>
        /// 支払画面を開く。
        /// </summary>
        public void OpenTransactionDialog()
        {
            if (String.IsNullOrEmpty(this.TransactionUrl))
            {
                throw new InvalidOperationException("TransactionUrl property must be specified.");
            }

            Dmm.OpenWebView(WebViewPage.Payment, this.TransactionUrl);
        }

        public static implicit operator DmmPayment(Payment other)
        {
            return new DmmPayment()
            {
                PaymentId = other.paymentId,
                AppId = other.appId,
                UserId = other.userId,
                Status = (PaymentStatus)other.status,
                CallbackUrl = other.callbackUrl,
                FinishPageUrl = other.finishPageUrl,
                TransactionUrl = other.transactionUrl,
                Message = other.message,
                PaymentItems = other.paymentItems.Select(x => (DmmPaymentItem)x).ToList(),
                OrderedTime = other.orderedTime,
                ExecutedTime = other.executedTime,
            };
        }

        public Payment Compat()
        {
            return new Payment()
            {
                paymentId = PaymentId,
                appId = AppId,
                userId = UserId,
                status = (int)Status,
                callbackUrl = CallbackUrl,
                finishPageUrl = FinishPageUrl,
                transactionUrl = TransactionUrl,
                message = Message,
                paymentItems = PaymentItems.Select(x => x.Compat()).ToList(),
                orderedTime = OrderedTime,
                executedTime = ExecutedTime,
            };
        }
    }

    /// <summary>
    /// 支払い状態
    /// </summary>
    public enum PaymentStatus
    {
        /// <summary>
        /// 発行済み
        /// </summary>
        Published = 1,
        /// <summary>
        /// 完了済み
        /// </summary>
        Completed = 2,
        /// <summary>
        /// キャンセル済み
        /// </summary>
        Canceled = 3,
        /// <summary>
        /// 期限切れ
        /// </summary>
        Expired = 4,
    }
}

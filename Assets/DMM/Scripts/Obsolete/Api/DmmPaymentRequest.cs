using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Net;

namespace DMM.Unity.Api
{
    /// <summary>
    /// Payment APIを発行するクラス
    /// </summary>
    [Obsolete("use DMM.Unity.RestApiHelper instead.")]
    public class DmmPaymentRequest : DmmRequest<DmmPaymentResponse>
    {
        public String Guid { get; set; }
        public String Selector { get; set; }
        public String AppId { get; set; }
        /// <summary>
        /// 取得するペイメントID
        /// </summary>
        public String PaymentId { get; set; }
        /// <summary>
        /// 送信するペイメントオブジェクト
        /// </summary>
        public DmmPayment Payment { get; set; }

        public DmmPaymentRequest(DmmApi api) : base(api)
        {
            this.Selector = "@self";
            this.AppId = "@app";
        }

        protected override void BuildEndpoint(UriBuilder uri)
        {
            uri.AppendEncodedPath("payment");
            uri.AppendEncodedPath(this.Guid);
            uri.AppendEncodedPath(this.Selector);
            uri.AppendEncodedPath(this.AppId);
            if (this.PaymentId != null)
            {
                uri.AppendEncodedPath(this.PaymentId);
            }
        }

        protected override string GetJson()
        {
            if (this.Payment != null)
            {
                return DMM.Unity.Json.JsonMapper.ToJson(this.Payment.Compat());
            }
            else
            {
                return base.GetJson();
            }
        }

        protected override DmmPaymentResponse GetDmmResponse(RawResult response)
        {
            return new DmmPaymentResponse(this, response);
        }

        internal String getFormat()
        {
            return (string)this.Parameters["format"];
        }

        internal void setFormat(String format)
        {
            this.Parameters["format"] = format;
        }
    }
}

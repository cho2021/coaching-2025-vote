using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Net;
using DMM.Unity.Json;

namespace DMM.Unity.Api
{
    /// <summary>
    /// Payment APIのレスポンスを表すクラス
    /// </summary>
    [Obsolete("use DMM.Unity.RestApiHelper instead.")]
    public class DmmPaymentResponse : DmmResponse
    {
        /// <summary>
        /// ペイメントオブジェクトのリスト
        /// </summary>
        public ReadOnlyCollection<DmmPayment> Payments { get; private set; }

        public DmmPaymentResponse(DmmPaymentRequest request, RawResult response) : base(request, response)
        {
        }

        protected override void LoadJson(RawResult response)
        {
            if (this.IsSuccess)
            {
                var result = LoadEntry<Payment>(response);
                if (result.GetEntry() != null)
                {
                    this.Payments = new ReadOnlyCollection<DmmPayment>(result.GetEntry().Select(x => (DmmPayment)x).ToList());
                }
                else
                {
                    this.Payments = new ReadOnlyCollection<DmmPayment>(new DmmPayment[0]);
                }
            }
            else
            {
                this.Payments = new ReadOnlyCollection<DmmPayment>(new DmmPayment[0]);
            }
        }
    }
}

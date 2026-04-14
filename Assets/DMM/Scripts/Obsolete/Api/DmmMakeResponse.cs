using System;
using System.Collections.Generic;
using System.Net;
using DMM.Unity.Json;

namespace DMM.Unity.Api
{
    /// <summary>
    /// makeRequestAPIのレスポンスを表すクラス
    /// </summary>
    [Obsolete("use DMM.Unity.RestApiHelper instead.")]
    public class DmmMakeResponse : DmmResponse
    {

        public int Code { get; set; }
        public String Data { get; private set; }

        public DmmMakeResponse(DmmMakeRequest request, MakeRequestResult result, RawResult response) : base(request, response)
        {
            if (IsSuccess)
            {
                Code = result.rc;
                Data = result.body;
            }
            else
            {
                if (ErrorMessage.IndexOf("INVALID_GADGET_TOKEN") > 0)
                {
                    this.Data = "INVALID_GADGET_TOKEN セキュリティトークンが不正です";
                }
                else
                {
                    this.Data = ErrorMessage;
                }
            }
        }

        protected override void LoadJson(RawResult response)
        {
        }

    }
}

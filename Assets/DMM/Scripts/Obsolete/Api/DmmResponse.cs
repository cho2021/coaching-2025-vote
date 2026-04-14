using System;
using System.Net;
using System.Text;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using DMM.Unity.Json;

namespace DMM.Unity.Api
{
    /// <summary>
    /// DMM APIのレスポンスを表す基本クラス
    /// </summary>
    [Obsolete("use DMM.Unity.RestApiHelper instead.")]
    public abstract class DmmResponse
    {
        public DmmApi Api { get; set; }

        /// <summary>
        /// レスポンスの元となったリクエスト
        /// </summary>
        public IDmmRequest SourceRequest { get; private set; }
        /// <summary>
        /// HTTPレスポンスコード
        /// </summary>
        public HttpStatusCode ResponseCode { get; private set; }
        /// <summary>
        /// エラーメッセージ
        /// </summary>
        public string ErrorMessage { get; private set; }

        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="sourceRequest">レスポンスの元となったリクエスト</param>
        /// <param name="response">WebResponse</param>
        public DmmResponse(IDmmRequest sourceRequest, RawResult response)
        {
            this.Api = sourceRequest.Api;
            this.SourceRequest = sourceRequest;
            this.ResponseCode = (HttpStatusCode)response.statusCode;
            if (!this.IsSuccess)
            {
                this.ErrorMessage = Encoding.UTF8.GetString(response.body);
            }
            this.LoadJson(response);
        }

        protected abstract void LoadJson(RawResult response);

        protected static RestApiResult<T> LoadEntry<T>(RawResult response)
        {
            var json = Encoding.UTF8.GetString(response.body);
            var root = DMM.Unity.Json.JsonMapper.ToObject(json);
            RestApiResult<T> result;
            if (root.Keys.Contains("entry"))
            {
                var entry = root["entry"];
                if (entry.IsArray)
                {
                    result = DMM.Unity.Json.JsonMapper.ToObject<RestApiResult<T>>(json);
                }
                else if (entry.IsObject)
                {
                    result = DMM.Unity.Json.JsonMapper.ToObject<RestApiSimplexResult<T>>(json);
                }
                else
                {
                    result = new RestApiResult<T>();
                }
            }
            else
            {
                result = new RestApiResult<T>();
            }

            result.statusCode = response.statusCode;
            return result;
        }

        /// <summary>
        /// リクエストが成功したかどうか
        /// </summary>
        public bool IsSuccess
        {
            get
            {
                var code = this.ResponseCode;
                return code == HttpStatusCode.OK
                    || code == HttpStatusCode.Accepted
                    || code == HttpStatusCode.Created
                    || code == HttpStatusCode.NoContent
                    || code == HttpStatusCode.NonAuthoritativeInformation;
            }
        }
    }
}
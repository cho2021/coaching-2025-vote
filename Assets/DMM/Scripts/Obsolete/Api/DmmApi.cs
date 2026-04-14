using System;
using System.Collections.Generic;
using System.Net;

namespace DMM.Unity.Api
{
    /// <summary>
    /// DMM APIの基本クラス
    /// </summary>
    [Obsolete("use DMM.Unity.RestApiHelper instead.")]
    public abstract class DmmApi
    {
        /// <summary>
        /// デフォルトのタイムアウト値を取得・設定します。
        /// </summary>
        public static int DefaultTimeout { get; set; }

        static DmmApi()
        {
            DMM.Unity.Json.JsonMapper.RegisterImporter<string, int>(x => int.Parse(x));
            DMM.Unity.Json.JsonMapper.RegisterImporter<int, string>(x => x.ToString());

            if (SdkPlugin.settings.IsSandbox())
            {
                ServicePointManager.ServerCertificateValidationCallback = (sender, certificate, chain, sslPolicyErrors) =>
                {
                    return true;
                };
            }
            DefaultTimeout = 30000;
        }

        internal IDictionary<string, string> AdditionalParameters { get; set; }

        protected DmmApi()
        {
            this.AdditionalParameters = new Dictionary<string, string>();
        }

        public virtual int AuthLegged
        {
            get
            {
                return 3;
            }
        }
    }
}


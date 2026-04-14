namespace DMM.Unity
{
    /// <summary>
    /// 'Config.Get'の結果を格納する構造体.
    /// </summary>
    public struct ConfigGetResult
    {
        public string code;
        public Result result;

        public struct Result
        {
            public string site;
            public Title title;
            public WebView webview;
            public SocialApi social_api;
            public PortalApp portalapp;
            public Mente mente;

            public struct Title
            {
                public string profile;
                public string setting;
                public string invite;
                public string inquiry;
                public string support;
                public string point;
                public string rule;
            }

            public struct WebView
            {
                public string profile;
                public string setting;
                public string invite;
                public string inquiry;
                public string support;
                public string point;
            }

            public struct SocialApi
            {
                public string scheme;
                public string host;
                public string endpoint;
            }

            public struct PortalApp
            {
                public string rule;
            }

            public struct Mente
            {
                public int flag;
                public string message;
            }
        }
    }
}

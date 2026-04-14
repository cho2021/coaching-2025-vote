namespace DMM.Unity
{
    /// <summary>
    /// 'Auth.LoginSmartPhone'の結果を格納する構造体.
    /// </summary>
    public struct AuthLoginSmartPhoneResult
    {
        public int error;
        public Data data;

        public struct Data
        {
            public string memberId;
            public string uniqueId;
            public string secureId;
            public string autoLoginToken;
            public string sendMailFlg;
            public string loginDevice;
            public string appToken;
            public string url;
            public string grade;
        }
    }
}

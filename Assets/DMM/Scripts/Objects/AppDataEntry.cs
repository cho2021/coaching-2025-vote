namespace DMM.Unity
{
    /// <summary>
    /// AppData APIで使用する.
    /// </summary>
    public class AppDataEntry
    {
        /// <summary>
        /// 永続化データのキー
        /// </summary>
        public string key;

        /// <summary>
        /// 永続化データの値
        /// </summary>
        public string value;

        public static class Fields
        {
            public static readonly string Key = "key";

            public static readonly string Value = "value";
        }
    }
}

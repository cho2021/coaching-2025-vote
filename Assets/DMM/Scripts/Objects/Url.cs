namespace DMM.Unity
{
    /// <summary>
    /// Message APIで使用する.
    /// </summary>
    public class Url
    {
        /// <summary>
        /// URL
        /// </summary>
        public string value;

        /// <summary>
        /// URLの種類.
        /// "mobile"(ケータイ用), "touch"(スマートフォン用), "canvas"(PC用)
        /// </summary>
        public string type;

        /// <summary>
        /// URLの種類.
        /// </summary>
        public static class Type
        {
            /// <summary>
            /// ケータイ用
            /// </summary>
            public static readonly string Mobile = "mobile";

            /// <summary>
            /// スマートフォン用
            /// </summary>
            public static readonly string Touch = "touch";

            /// <summary>
            /// PC用
            /// </summary>
            public static readonly string Canvas = "canvas";
        }
    }
}

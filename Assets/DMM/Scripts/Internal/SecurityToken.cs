using System;

namespace DMM.Unity
{
    /// <summary>
    /// セキュリティートークンを表す構造体
    /// </summary>
    public struct SecurityToken
    {
        /// <summary>
        /// セキュリティートークンの有効期間(分)
        /// </summary>
        public static readonly double ValidDurationMinutes = 30.0;

        /// <summary>
        /// トークン文字列
        /// </summary>
        public string token;

        /// <summary>
        /// 取得日時
        /// </summary>
        public DateTime dateTime;

        public SecurityToken(string token, DateTime dateTime)
        {
            this.token = token;
            this.dateTime = dateTime;
        }
    }
}

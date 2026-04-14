using System;

namespace DMM.Unity
{
    /// <summary>
    /// Inspection APIで使用する.
    /// </summary>
    public class UserText
    {
        /// <summary>
        /// ユーザー入力文ID
        /// </summary>
        public string textId;

        /// <summary>
        /// ゲームID
        /// </summary>
        public string appId;

        /// <summary>
        /// 入力したユーザーのID
        /// </summary>
        public string authorId;

        /// <summary>
        /// 実行中ゲームの所有者ID
        /// </summary>
        public string ownerId;

        /// <summary>
        /// テキスト内容
        /// </summary>
        public string data;

        /// <summary>
        /// 状態
        /// </summary>
        public int? status;

        /// <summary>
        /// 生成日時
        /// </summary>
        public DateTime? ctime;

        /// <summary>
        /// 更新日時
        /// </summary>
        public DateTime? mtime;
    }
}

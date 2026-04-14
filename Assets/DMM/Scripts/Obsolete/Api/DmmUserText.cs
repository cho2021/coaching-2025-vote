using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ComponentModel;

namespace DMM.Unity.Api
{
    /// <summary>
    /// ユーザーテキスト
    /// </summary>
    [Serializable]
    [Obsolete("use DMM.Unity.RestApiHelper instead.")]
    public class DmmUserText
    {
        /// <summary>
        /// テキストID
        /// </summary>

        public String TextId { get; set; }
        /// <summary>
        /// アプリID
        /// </summary>

        public String AppId { get; set; }
        /// <summary>
        /// 編集者のID
        /// </summary>

        public String AuthorId { get; set; }

        /// <summary>
        /// 所有者のID
        /// </summary>

        public String OwnerId { get; set; }

        /// <summary>
        /// 本文
        /// </summary>

        public String Data { get; set; }

        /// <summary>
        /// ユーザーテキストのステータス
        /// </summary>

        public UserTextStatus Status { get; set; }

        /// <summary>
        /// 作成日時
        /// </summary>

        [TypeConverter(typeof(CustomDateTimeConverter))]
        public DateTime? CreatedTime { get; set; }

        /// <summary>
        /// 更新日時
        /// </summary>

        [TypeConverter(typeof(CustomDateTimeConverter))]
        public DateTime? ModifiedTime { get; set; }

        private class CustomDateTimeConverter : DmmDateTimeConverter
        {
            public override string FormatString
            {
                get
                {
                    return @"yyyy-MM-dd\THH:mm:ss";
                }
                set
                {
                    base.FormatString = value;
                }
            }
        }

        public static implicit operator DmmUserText(UserText other)
        {
            return new DmmUserText()
            {
                TextId = other.textId,
                AppId = other.appId,
                AuthorId = other.authorId,
                OwnerId = other.ownerId,
                Data = other.data,
                Status = (UserTextStatus)other.status,
                CreatedTime = other.ctime,
                ModifiedTime = other.mtime,
            };
        }
    }

    /// <summary>
    /// ユーザーテキストの状態
    /// </summary>
    public enum UserTextStatus
    {
        /// <summary>
        /// 保留中
        /// </summary>
        Pending = 0,
        /// <summary>
        /// 完了
        /// </summary>
        Completed = 1,
        /// <summary>
        /// 削除済み
        /// </summary>
        Deleted = 2,
        /// <summary>
        /// 却下済み
        /// </summary>
        Denied = 3,
    }
}

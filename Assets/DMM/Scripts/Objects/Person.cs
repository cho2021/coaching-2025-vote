using System;
using System.Collections.Generic;
using UniRx;
using System.Linq;

namespace DMM.Unity
{
    /// <summary>
    /// People APIで使用する.
    /// </summary>
    public class Person
    {
        /// <summary>
        /// ユーザーID(基本情報)
        /// </summary>
        public string id;

        /// <summary>
        /// ニックネーム(基本情報)
        /// </summary>
        public string nickname;

        /// <summary>
        /// ニックネームと同義(基本情報)
        /// </summary>
        public string displayName;

        /// <summary>
        /// 自己紹介(基本情報)
        /// </summary>
        public string aboutMe;

        /// <summary>
        /// 誕生日(プロフィール情報)
        /// </summary>
        public DateTime? birthday;

        /// <summary>
        /// 住所(プロフィール情報)
        /// </summary>
        public Address addresses;

        /// <summary>
        /// プロフィールURL(基本情報)
        /// </summary>
        public string profileUrl;

        /// <summary>
        /// 標準サイズサムネイル画像URL(基本情報)
        /// </summary>
        public string thumbnailUrl;

        /// <summary>
        /// 小サイズサムネイル画像URL(基本情報)
        /// </summary>
        public string thumbnailUrlSmall;

        /// <summary>
        /// 大サイズサムネイル画像URL(基本情報)
        /// </summary>
        public string thumbnailUrlLarge;

        /// <summary>
        /// 特大サイズサムネイル画像URL(基本情報)
        /// </summary>
        public string thumbnailUrlHuge;

        /// <summary>
        /// 性別(プロフィール情報)
        /// </summary>
        public string gender;

        /// <summary>
        /// 年齢(プロフィール情報)
        /// </summary>
        public string age;

        /// <summary>
        /// 血液型(プロフィール情報)
        /// </summary>
        public string bloodType;

        /// <summary>
        /// ゲームを利用済みかどうか(基本情報)
        /// </summary>
        public bool? hasApp;

        /// <summary>
        /// ユーザータイプ(基本情報)
        /// </summary>
        public string userType;

        /// <summary>
        /// ユーザーグレード
        /// 1: ゲスト, 2: 会員登録済み
        /// </summary>
        public string grade;

        public static class Fields
        {
            public static readonly string Id = "id";

            public static readonly string Nickname = "nickname";

            public static readonly string DisplayName = "displayName";

            public static readonly string AboutMe = "aboutMe";

            public static readonly string Birthday = "birthday";

            public static readonly string Addresses = "addresses";

            public static readonly string ProfileUrl = "profileUrl";

            public static readonly string ThumbnailUrl = "thumbnailUrl";

            public static readonly string ThumbnailUrlSmall = "thumbnailUrlSmall";

            public static readonly string ThumbnailUrlLarge = "thumbnailUrlLarge";

            public static readonly string ThumbnailUrlHuge = "thumbnailUrlHuge";

            public static readonly string Gender = "gender";

            public static readonly string Age = "age";

            public static readonly string BloodType = "bloodType";

            public static readonly string HasApp = "hasApp";

            public static readonly string UserType = "userType";

            public static readonly string Grade = "grade";
        }
    }
}

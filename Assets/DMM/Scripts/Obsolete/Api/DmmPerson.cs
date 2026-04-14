using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace DMM.Unity.Api
{
    /// <summary>
    /// プレイヤー情報を表すクラス
    /// </summary>
    [Obsolete("use DMM.Unity.RestApiHelper instead.")]
    public class DmmPerson
    {
        /// <summary>
        /// プレイヤーID
        /// </summary>

        public String Id { get; set; }
        /// <summary>
        /// ニックネーム
        /// </summary>

        public String Nickname { get; set; }
        /// <summary>
        /// 表示名
        /// </summary>

        public String DisplayName { get; set; }
        /// <summary>
        /// 自己紹介
        /// </summary>

        public String AboutMe { get; set; }
        /// <summary>
        /// 誕生日
        /// </summary>

        public string Birthday { get; set; }
        /// <summary>
        /// 住所
        /// </summary>

        public IList<DmmAddress> Addresses { get; set; }
        /// <summary>
        /// プロフィールURL
        /// </summary>

        public String ProfileUrl { get; set; }
        /// <summary>
        /// サムネイルURL
        /// </summary>

        public String ThumbnailUrl { get; set; }
        /// <summary>
        /// 小サムネイルURL
        /// </summary>

        public String ThumbnailUrlSmall { get; set; }
        /// <summary>
        /// 大サムネイルURL
        /// </summary>

        public String ThumbnailUrlLarge { get; set; }
        /// <summary>
        /// 特大サムネイルURL
        /// </summary>

        public String ThumbnailUrlHuge { get; set; }
        /// <summary>
        /// 性別
        /// </summary>

        public String Gender { get; set; }
        /// <summary>
        /// 年齢
        /// </summary>

        public String Age { get; set; }
        /// <summary>
        /// 血液型
        /// </summary>

        public String BloodType { get; set; }
        /// <summary>
        /// このゲームを持っているかどうか
        /// </summary>

        public Boolean HasApp { get; set; }
        /// <summary>
        /// ユーザータイプ
        /// </summary>

        public String UserType { get; set; }

        public static implicit operator DmmPerson(Person other)
        {
            return new DmmPerson()
            {
                Id = other.id,
                Nickname = other.nickname,
                DisplayName = other.displayName,
                AboutMe = other.aboutMe,
                Birthday = other.birthday.HasValue ? other.birthday.Value.ToString() : null,
                Addresses = new List<DmmAddress>() { other.addresses },
                ProfileUrl = other.profileUrl,
                ThumbnailUrl = other.thumbnailUrl,
                ThumbnailUrlSmall = other.thumbnailUrlSmall,
                ThumbnailUrlLarge = other.thumbnailUrlLarge,
                ThumbnailUrlHuge = other.thumbnailUrlHuge,
                Gender = other.gender,
                Age = other.age,
                BloodType = other.bloodType,
                HasApp = other.hasApp ?? false,
                UserType = other.userType,
            };
        }

        public Person Compat()
        {
            return new Person()
            {
                id = Id,
                nickname = Nickname,
                displayName = DisplayName,
                aboutMe = AboutMe,
                birthday = DateTime.Parse(Birthday),
                addresses = Addresses.Select(x => x.Compat()).ToList().FirstOrDefault(),
                profileUrl = ProfileUrl,
                thumbnailUrl = ThumbnailUrl,
                thumbnailUrlSmall = ThumbnailUrlSmall,
                thumbnailUrlLarge = ThumbnailUrlLarge,
                thumbnailUrlHuge = ThumbnailUrlHuge,
                gender = Gender,
                age = Age,
                bloodType = BloodType,
                hasApp = HasApp,
                userType = UserType,
            };
        }
    }
}

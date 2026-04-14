using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace DMM.Unity.Api
{
    /// <summary>
    /// 拒否リストのアイテム
    /// </summary>
    [Serializable]
    [Obsolete("use DMM.Unity.RestApiHelper instead.")]
    public class DmmIgnorelistItem
    {
        /// <summary>
        /// 所有者のプレイヤーID
        /// </summary>

        public String OwnerId { get; set; }
        /// <summary>
        /// 拒否対象のプレイヤーID
        /// </summary>

        public String TargetId { get; set; }

        public DmmIgnorelistItem() { }

        public DmmIgnorelistItem(String ownerId, String targetId)
        {
            this.OwnerId = ownerId;
            this.TargetId = targetId;
        }

        public static implicit operator DmmIgnorelistItem(Ignorelist other)
        {
            return new DmmIgnorelistItem(other.id, other.ignorelistId);
        }

        public Ignorelist Compat()
        {
            return new Ignorelist()
            {
                id = OwnerId,
                ignorelistId = TargetId,
            };
        }
    }
}

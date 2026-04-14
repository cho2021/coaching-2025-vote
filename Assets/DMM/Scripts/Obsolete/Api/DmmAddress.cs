using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace DMM.Unity.Api
{
    /// <summary>
    /// 住所を表すクラス
    /// </summary>
    [Serializable]
    [Obsolete("use DMM.Unity.RestApiHelper instead.")]
    public class DmmAddress
    {
        /// <summary>
        /// 都道府県コードを取得・設定します。
        /// </summary>
        /// <param name="formatted"></param>

        public string Formatted { get; set; }

        public DmmAddress()
        {

        }
        public DmmAddress(string formatted)
        {
            this.Formatted = formatted;
        }

        public static implicit operator DmmAddress(Address other)
        {
            var result = new DmmAddress();
            result.Formatted = other.formatted;
            return result;
        }

        public Address Compat()
        {
            return new Address()
            {
                formatted = Formatted
            };
        }
    }
}

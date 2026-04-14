using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace DMM.Unity.Api
{
    /// <summary>
    /// 支払いアイテム
    /// </summary>
    [Serializable]
    [Obsolete("use DMM.Unity.RestApiHelper instead.")]
    public class DmmPaymentItem
    {
        /// <summary>
        /// アイテムID
        /// </summary>

        public String ItemId { get; set; }
        /// <summary>
        /// アイテム名
        /// </summary>

        public String ItemName { get; set; }
        /// <summary>
        /// 単価
        /// </summary>

        public int UnitPrice { get; set; }
        /// <summary>
        /// 数量
        /// </summary>

        public int Quantity { get; set; }
        /// <summary>
        /// 画像URL
        /// </summary>

        public String ImageUrl { get; set; }
        /// <summary>
        /// 説明
        /// </summary>

        public String Description { get; set; }

        public DmmPaymentItem()
        {

        }

        public DmmPaymentItem(string name, int unitPrice, int quantity, string imageUrl, string description)
        {
            this.ItemName = name;
            this.UnitPrice = unitPrice;
            this.Quantity = quantity;
            this.ImageUrl = imageUrl;
            this.Description = description;
        }

        public static implicit operator DmmPaymentItem(PaymentItem other)
        {
            return new DmmPaymentItem()
            {
                ItemId = other.itemId,
                ItemName = other.itemName,
                UnitPrice = other.unitPrice ?? 0,
                Quantity = other.quantity ?? 0,
                ImageUrl = other.imageUrl,
                Description = other.description,
            };
        }

        public PaymentItem Compat()
        {
            return new PaymentItem()
            {
                itemId = ItemId,
                itemName = ItemName,
                unitPrice = UnitPrice,
                quantity = Quantity,
                imageUrl = ImageUrl,
                description = Description,
            };
        }
    }
}

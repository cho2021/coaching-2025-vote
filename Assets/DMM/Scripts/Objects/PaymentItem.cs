namespace DMM.Unity
{
    /// <summary>
    /// Payment APIで使用する.
    /// </summary>
    public class PaymentItem
    {
        /// <summary>
        /// アイテムID
        /// </summary>
        public string itemId;

        /// <summary>
        /// アイテムの名称
        /// </summary>
        public string itemName;

        /// <summary>
        /// アイテムの単価
        /// </summary>
        public int? unitPrice;

        /// <summary>
        /// アイテムの購入個数
        /// </summary>
        public int? quantity;

        /// <summary>
        /// アイテム画像のURL
        /// </summary>
        public string imageUrl;

        /// <summary>
        /// アイテムの説明文
        /// </summary>
        public string description;
    }
}

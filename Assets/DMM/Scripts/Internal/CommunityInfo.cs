namespace DMM.Unity
{
    public struct CommunityInfo
    {
        /// <summary>
        /// コミュニティが利用可能であればtrue/それ以外はfalse
        /// </summary>
        public bool available;

        /// <summary>
        /// コミュニティボタン表示タイトル
        /// </summary>
        public string title;

        public CommunityInfo(bool available, string title)
        {
            this.available = available;
            this.title = title;
        }
    }
}


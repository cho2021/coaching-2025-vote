namespace DMM.Unity
{
    /// <summary>
    /// AndroidネイティブSDK側で取得した
    /// おすすめゲーム情報のJSONをマッピングする構造体
    /// </summary>
    public struct RecommendedGame
    {
        public string appId;
        public string title;
        public string imageUrl;
        public bool isNew;
        public bool isAndroidApp;
        public bool isBrowserGame;
    }
}

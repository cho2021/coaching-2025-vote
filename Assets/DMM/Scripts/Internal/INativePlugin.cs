using System.Collections.Generic;
using UniRx;

namespace DMM.Unity
{
    /// <summary>
    /// Androidなどのネイティブプラットフォームのインターフェイス
    /// </summary>
    interface INativePlugin
    {
        /// <summary>
        /// ログイン情報を取得する.
        /// </summary>
        LoginInfo loginInfo { get; }

        /// <summary>
        /// SDK設定を取得する.
        /// </summary>
        SdkSettings settings { get; }

        /// <summary>
        /// ソーシャルAPIのエンドポイント情報を取得する.
        /// </summary>
        SocialApiInfo socialApiInfo { get; }

        /// <summary>
        /// コミュニティ情報
        /// </summary>
        /// <value>The community info.</value>
        CommunityInfo communityInfo { get; }

        /// <summary>
        /// ネイティブプラットフォームのWebViewを開く.
        /// メインスレッドから実行する必要がある.
        /// </summary>
        IObservable<WebViewEvent> OpenWebViewAsObservable(WebViewPageKind kind, string url);

        /// <summary>
        /// DMMゲームストアアプリのホームを開く.
        /// DMMゲームストアアプリがインストールされていない場合はブラウザでダウンロードページを開く.
        /// </summary>
        void OpenGameStore();

        /// <summary>
        /// DMMゲームストアアプリの該当ページを開く.
        /// DMMゲームストアアプリがインストールされていない場合はブラウザでダウンロードページを開く.
        /// </summary>
        void OpenMyGames();

        /// <summary>
        /// DMMゲームストアアプリの該当ページを開く.
        /// DMMゲームストアアプリがインストールされていない場合はブラウザでダウンロードページを開く.
        /// </summary>
        void OpenInformation();

        /// <summary>
        /// 利用規約ページを開く.
        /// </summary>
        void OpenTermsOfServiceView();

        /// <summary>
        /// 公式コミュニティをブラウザで開く
        /// </summary>
        void OpenCommunity();

        /// <summary>
        /// おすすめゲームのリストを取得する.
        /// </summary>
        IObservable<List<RecommendedGame>> GetRecommendedGamesAsObservable();

        /// <summary>
        /// DMMゲームストアアプリのおすすめゲームのページを開く.
        /// DMMゲームストアアプリがインストールされていない場合はブラウザでダウンロードページを開く.
        /// </summary>
        /// <param name="appId">おすすめゲームのアプリID</param>
        void OpenRecommendedGame(string appId);

        /// <summary>
        /// ゲストユーザーが会員専用APIをコールした場合の昇格ダイアログ(会員登録)を表示する.
        /// </summary>
        void OpenUpgradeDialogForGuest();

        /// <summary>
        /// トーストを表示する.
        /// ストリームには特に何も流さない.
        /// トースト表示終了後にコンプリートする.
        /// </summary>
        /// <param name="message">表示するメッセージ</param>
        IObservable<Unit> ShowToastAsObservable(string message);
    }
}

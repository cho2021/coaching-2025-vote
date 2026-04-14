using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using DMM.Unity.Utils;
using UniRx;
using UniRx.Triggers;
using UnityEngine;
using UnityEngine.UI;

namespace DMM.Unity
{
    /// <summary>
    /// ナビゲーションドロワー制御クラス
    /// </summary>
    public class NavigationDrawer : MonoBehaviour
    {
        public enum AnimationType
        {
            SlideInLeft,
            SlideInRight,
        }

        public enum LaunchType
        {
            Swipe,
            MenuButton,
        }

        public AnimationType animationType = AnimationType.SlideInLeft;
        public LaunchType launchType = LaunchType.Swipe;

        public RectTransform menuList;
        public Button menuButton;
        public RectTransform draggableRect;
        public CanvasGroup glassPane;
        public Image swipeNavigationLeft;
        public Image swipeNavigationRight;

        public Button gameStoreButton;
        public Button chargePointsButton;
        public Button myGamesButton;
        public Button communityButton;
        public Button settingsButton;
        public Button tosButton;
        public Button inquiryButton;
        public Button informationButton;
        public GameObject recommendedGamesSectionHeader;
        public List<Button> recommendedGameButtons;

        const string PrefKeyHasSwipeNavigationBeenShown = "DMM.Unity.NavigationDrawer.HasSwipeNavigationBeenShown";
        static NavigationDrawer _instance;
        const float AnimationDuration = .3f;
        const float SlideAnimationPositionThreshold = 3.6f;
        IDisposable _slideAnimation = Disposable.Empty;
        bool _isSlideAnimating = false;
        Subject<Unit> _stopDraggingSubject = new Subject<Unit>();

        /// <summary>
        /// ゲストプレイ中の場合はtrue, そうでない場合はfalse, 状態未取得の場合はnullとする.
        /// </summary>
        bool? _isGuest;

        public static void ShowSwipeNavigation()
        {
            if (instance.launchType != LaunchType.Swipe)
            {
                return;
            }

            PlayerPrefs.SetInt(PrefKeyHasSwipeNavigationBeenShown, 1);

            var image = instance.IsSlideInLeftAnimation() ? instance.swipeNavigationLeft : instance.swipeNavigationRight;

            image.gameObject.SetActive(true);

            var fadeIn = image.gameObject.UpdateAsObservable()
                .QuadEaseOut(0f, 1f, .3f)
                .Do(x =>
                {
                    var color = image.color;
                    color.a = x;
                    image.color = color;
                }, () =>
                {
                    var color = image.color;
                    color.a = 1f;
                    image.color = color;
                });

            var stay = Observable.Defer(() =>
                {
                    return Observable.Timer(TimeSpan.FromSeconds(3.6), Scheduler.DefaultSchedulers.TimeBasedOperations).Select(_ => 0f);
                });

            var fadeOut = image.gameObject.UpdateAsObservable()
                .QuadEaseIn(1f, -1f, .3f)
                .Do(x =>
                {
                    var color = image.color;
                    color.a = x;
                    image.color = color;
                }, () =>
                {
                    var color = image.color;
                    color.a = 0f;
                    image.color = color;
                    image.gameObject.SetActive(false);
                });

            fadeIn.Concat(stay).Concat(fadeOut).Finally(() => image.gameObject.SetActive(false)).Subscribe();
        }

        static NavigationDrawer instance
        {
            get
            {
                if (_instance == null || _instance.gameObject == null)
                {
                    _instance = GameObject.FindObjectOfType<NavigationDrawer>();
                }

                if (_instance == null)
                {
                    throw new InvalidOperationException("'Navigation Drawer' not found in the scene");
                }

                return _instance;
            }
        }

        void Awake()
        {
            menuButton.gameObject.SetActive(launchType == LaunchType.MenuButton);
            menuButton.OnClickAsObservable().Subscribe(_ => SlideIn());
            glassPane.GetComponent<Button>().OnClickAsObservable().Subscribe(_ => SlideOut());

            // フリック&ドラッグ
            var draggable = draggableRect.GetComponent<Selectable>();
            draggable.OnDragAsObservable()
                .Where(_ => !_isSlideAnimating)
                .TakeUntil(draggable.OnEndDragAsObservable())
                .TakeUntil(_stopDraggingSubject)
                .Do(pointer =>
                {
                    // ドラッグ処理
                    if (launchType != LaunchType.Swipe)
                    {
                        return;
                    }
                            
                    glassPane.blocksRaycasts = true;

                    var pos = menuList.position;
                    pos.x += pointer.delta.x;
                    menuList.position = pos;
                    var anchoredPosition = menuList.anchoredPosition;
                    if (IsSlideInLeftAnimation())
                    {
                        if (anchoredPosition.x > 0f)
                        {
                            anchoredPosition.x = 0f;
                        }
                        else if (anchoredPosition.x < -menuList.sizeDelta.x)
                        {
                            anchoredPosition.x = -menuList.sizeDelta.x;
                        }
                    }
                    else
                    {
                        if (anchoredPosition.x < 0f)
                        {
                            anchoredPosition.x = 0f;
                        }
                        else if (anchoredPosition.x > menuList.sizeDelta.x)
                        {
                            anchoredPosition.x = menuList.sizeDelta.x;
                        }
                    }
                    menuList.anchoredPosition = anchoredPosition;
                })
                .Select(pointer => pointer.delta.x / Time.deltaTime)
                .Buffer(5, 1)
                .LastOrDefault()
                .Do(buff =>
                {
                    // フリック処理
                    if (launchType != LaunchType.Swipe)
                    {
                        return;
                    }

                    // フリック判定のしきい値
                    const float FlickVelocityThreshold = 480f;

                    // Left: -1, Right: 1
                    var direction = 0;

                    if (buff != null)
                    {
                        var ave = buff.FloatAverage();
                        if (ave < -FlickVelocityThreshold)
                        {
                            direction = -1;
                        }

                        if (ave > FlickVelocityThreshold)
                        {
                            direction = 1;
                        }
                    }

                    if (direction == 0)
                    {
                        if (IsSlideInLeftAnimation())
                        {
                            direction = (menuList.anchoredPosition.x < -menuList.sizeDelta.x / 2f) ? -1 : 1;
                        }
                        else
                        {
                            direction = (menuList.anchoredPosition.x > menuList.sizeDelta.x / 2f) ? 1 : -1;
                        }
                    }

                    if (direction < 0)
                    {
                        if (IsSlideInLeftAnimation())
                        {
                            SlideOut();
                        }
                        else
                        {
                            SlideIn();
                        }
                    }
                    else if (direction > 0)
                    {
                        if (IsSlideInLeftAnimation())
                        {
                            SlideIn();
                        }
                        else
                        {
                            SlideOut();
                        }
                    }
                })
                .RepeatUntilDestroy(draggableRect.gameObject)
                .Subscribe();

            gameStoreButton.OnClickAsObservable()
                .ThrottleFirst(TimeSpan.FromSeconds(1.0))
                .Subscribe(_ =>
                {
                    _stopDraggingSubject.OnNext(Unit.Default);
                    SdkPlugin.OpenGameStore();
                });
            chargePointsButton.OnClickAsObservable()
                .First()
                .SelectMany(GetGuestPlayStateAsObservable())
                .CatchIgnore()
                .RepeatUntilDestroy(this)
                .Subscribe(x =>
                {
                    _stopDraggingSubject.OnNext(Unit.Default);
                    if (x)
                    {
                        SdkPlugin.OpenUpgradeDialogForGuest();
                    }
                    else
                    {
                        SdkPlugin.OpenChargePointViewAsObservable().Subscribe();
                    }
                });
            myGamesButton.OnClickAsObservable()
                .First()
                .SelectMany(GetGuestPlayStateAsObservable())
                .CatchIgnore()
                .RepeatUntilDestroy(this)
                .Subscribe(x =>
                {
                    _stopDraggingSubject.OnNext(Unit.Default);
                    if (x)
                    {
                        SdkPlugin.OpenUpgradeDialogForGuest();
                    }
                    else
                    {
                        SdkPlugin.OpenMyGames();
                    }
                });
            communityButton.OnClickAsObservable()
                .ThrottleFirst(TimeSpan.FromSeconds(1.0))
                .Subscribe(_ =>
                {
                    _stopDraggingSubject.OnNext(Unit.Default);
                    SdkPlugin.OpenCommunity();
                });
            settingsButton.OnClickAsObservable()
                .First()
                .SelectMany(GetGuestPlayStateAsObservable())
                .CatchIgnore()
                .RepeatUntilDestroy(this)
                .Subscribe(x =>
                {
                    _stopDraggingSubject.OnNext(Unit.Default);
                    if (x)
                    {
                        SdkPlugin.OpenUpgradeDialogForGuest();
                    }
                    else
                    {
                        SdkPlugin.OpenSettingsViewAsObservable().Subscribe();
                    }
                });
            tosButton.OnClickAsObservable()
                .ThrottleFirst(TimeSpan.FromSeconds(1.0))
                .Subscribe(_ =>
                {
                    _stopDraggingSubject.OnNext(Unit.Default);
                    SdkPlugin.OpenTermsOfServiceView();
                });
            inquiryButton.OnClickAsObservable()
                .First()
                .SelectMany(GetGuestPlayStateAsObservable())
                .CatchIgnore()
                .RepeatUntilDestroy(this)
                .Subscribe(x =>
                {
                    _stopDraggingSubject.OnNext(Unit.Default);
                    if (x)
                    {
                        SdkPlugin.OpenUpgradeDialogForGuest();
                    }
                    else
                    {
                        SdkPlugin.OpenInquiryViewAsObservable().Subscribe();
                    }
                });
            informationButton.OnClickAsObservable()
                .ThrottleFirst(TimeSpan.FromSeconds(1.0))
                .Subscribe(_ =>
                {
                    _stopDraggingSubject.OnNext(Unit.Default);
                    SdkPlugin.OpenInfomation();
                });

            // コミュニティの設定
            CommunityInfo info = SdkPlugin.communityInfo;
            communityButton.interactable = info.available;
            if (info.available)
            {
                updateCommunityButtonLabel(info.title);
            }
        }

        /// <summary>
        /// コミュニティボタンのラベルを更新する
        /// </summary>
        /// <param name="label">表示する文字列</param>
        private void updateCommunityButtonLabel(String label) {
            if (communityButton != null) {
                Transform child = communityButton.transform.Find ("Text");
                if (child != null) {
                    Text text = child.GetComponent<Text> ();
                    text.text = label;
                }
            }
        }

        IEnumerator Start()
        {
            if (!HasSwipeNavigationBeenShown())
            {
                NavigationDrawer.ShowSwipeNavigation();
            }

            while (menuList.sizeDelta.x <= float.Epsilon || draggableRect.sizeDelta.x <= float.Epsilon)
            {
                yield return null;
            }

            InitLayout();

            // おすすめゲームの取得
            SdkPlugin.nativeBridge.GetRecommendedGamesAsObservable()
                .Retry(3)
                .CatchIgnore()
                .Subscribe(x =>
                {
                    recommendedGamesSectionHeader.SetActive(x.Count > 0);

                    for (int i = 0, n = Math.Min(x.Count, recommendedGameButtons.Count); i < n; ++i)
                    {
                        var game = x[i];
                        var button = recommendedGameButtons[i];
                        button.gameObject.SetActive(true);
                        button.GetComponentInChildren<Text>().text = game.title;
                        button.OnClickAsObservable().Subscribe(_ => SdkPlugin.nativeBridge.OpenRecommendedGame(game.appId));
                    }

                    for (int i = x.Count; i < recommendedGameButtons.Count; ++i)
                    {
                        var button = recommendedGameButtons[i];
                        button.gameObject.SetActive(false);
                    }
                });    
        }

        void OnDestroy()
        {
            PlayerPrefs.Save();
        }

        void InitLayout()
        {
            const float ProtrusiveWidth = 3.6f;

            if (gameObject.activeSelf) {
                menuList.gameObject.SetActive(true);
            }

            if (IsSlideInLeftAnimation())
            {
                menuList.anchorMin = new Vector2(0f, menuList.anchorMin.y);
                menuList.anchorMax = new Vector2(0f, menuList.anchorMax.y);
                menuList.pivot = new Vector2(0f, menuList.pivot.y);
                menuList.anchoredPosition = new Vector2(-menuList.sizeDelta.x, menuList.anchoredPosition.y);

                draggableRect.anchorMin = new Vector2(1f, menuList.anchorMin.y);
                draggableRect.anchorMax = new Vector2(1f, menuList.anchorMax.y);
                draggableRect.pivot = new Vector2(1f, menuList.pivot.y);
                draggableRect.anchoredPosition = new Vector2(ProtrusiveWidth, menuList.anchoredPosition.y);
            }
            else
            {
                menuList.anchorMin = new Vector2(1f, menuList.anchorMin.y);
                menuList.anchorMax = new Vector2(1f, menuList.anchorMax.y);
                menuList.pivot = new Vector2(1f, menuList.pivot.y);
                menuList.anchoredPosition = new Vector2(menuList.sizeDelta.x, menuList.anchoredPosition.y);

                draggableRect.anchorMin = new Vector2(0f, menuList.anchorMin.y);
                draggableRect.anchorMax = new Vector2(0f, menuList.anchorMax.y);
                draggableRect.pivot = new Vector2(0f, menuList.pivot.y);
                draggableRect.anchoredPosition = new Vector2(-ProtrusiveWidth, menuList.anchoredPosition.y);
            }

            glassPane.blocksRaycasts = false;
        }
            
        void SlideIn()
        {
            _slideAnimation.Dispose();
            _isSlideAnimating = false;

            menuList.gameObject.SetActive(true);
            glassPane.blocksRaycasts = true;

            float delta;
            if (IsSlideInLeftAnimation())
            {
                if (menuList.anchoredPosition.x > -SlideAnimationPositionThreshold)
                {
                    menuList.anchoredPosition = new Vector2(0f, menuList.anchoredPosition.y);
                    return;
                }
                delta = -menuList.anchoredPosition.x;
            }
            else
            {
                if (menuList.anchoredPosition.x < SlideAnimationPositionThreshold)
                {
                    menuList.anchoredPosition = new Vector2(0f, menuList.anchoredPosition.y);
                    return;
                }
                delta = -menuList.anchoredPosition.x;
            }
            var duration = AnimationDuration * Mathf.Abs(delta / menuList.sizeDelta.x);

            _isSlideAnimating = true;
            _slideAnimation = menuList.gameObject.UpdateAsObservable()
                .QuadEaseOut(menuList.anchoredPosition, new Vector2(delta, 0f), duration)
                .Subscribe(
                x => menuList.anchoredPosition = x,
                () =>
                {
                    menuList.anchoredPosition = new Vector2(0f, menuList.anchoredPosition.y);
                    _isSlideAnimating = false;
                });
        }

        void SlideOut()
        {
            _slideAnimation.Dispose();
            _isSlideAnimating = false;

            float delta;
            if (IsSlideInLeftAnimation())
            {
                if (menuList.anchoredPosition.x < -menuList.sizeDelta.x + SlideAnimationPositionThreshold)
                {
                    InitLayout();
                    return;
                }
                delta = -menuList.sizeDelta.x - menuList.anchoredPosition.x;
            }
            else
            {
                if (menuList.anchoredPosition.x > menuList.sizeDelta.x - SlideAnimationPositionThreshold)
                {
                    InitLayout();
                    return;
                }
                delta = menuList.sizeDelta.x - menuList.anchoredPosition.x;
            }
            var duration = AnimationDuration * Mathf.Abs(delta / menuList.sizeDelta.x);

            _isSlideAnimating = true;
            _slideAnimation = menuList.gameObject.UpdateAsObservable()
                .QuadEaseIn(menuList.anchoredPosition, new Vector2(delta, 0f), duration)
                .Subscribe
                (x => menuList.anchoredPosition = x,
                () =>
                {
                    InitLayout();
                    _isSlideAnimating = false;
                });
        }

        /// <summary>
        /// Returns true if animationType is SlideInLeft, and false otherwise.
        /// </summary>
        bool IsSlideInLeftAnimation()
        {
            switch (animationType)
            {
            case AnimationType.SlideInLeft:
                return true;

            case AnimationType.SlideInRight:
                return false;

            default:
                throw new InvalidOperationException("invalid AnimationType");
            }
        }

        /// <summary>
        /// スワイプナビゲーションを一度でも表示したことがある場合はtrueを返す.
        /// </summary>
        bool HasSwipeNavigationBeenShown()
        {
            return PlayerPrefs.GetInt(PrefKeyHasSwipeNavigationBeenShown, 0) != 0;
        }

        /// <summary>
        /// ゲストプレイ状態を非同期に取得する.
        /// ゲストプレイ中の場合はtrue, そうでない場合はfalseをストリームに流す.
        /// </summary>
		UniRx.IObservable<bool> GetGuestPlayStateAsObservable()
        {
            return Observable.Defer(() =>
                {
                    if (!_isGuest.HasValue || _isGuest.Value)
                    {
                        return RestApiHelper.Request.GetMyProfile()
                            .Select(x => x.GetFirstEntry().grade == "1")
                            .ObserveOnMainThread()
                            .Do(x => _isGuest = x);
                    }
                    else
                    {
                        return Observable.Return(false);
                    }
                });
        }
    }
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

using Spine;
using Spine.Unity;
using UnityEngine.Timeline;

/// <summary>
/// スケルトンアニメーションを操作する汎用的なクラス　（になる予定）
/// </summary>
public class SpineController : MonoBehaviour
{


	//デモ対応　一旦タイムライン持ってもらう　アクセス位置強制変更
	public List<TimelineAsset> timelines;
	public int accessTimelineIndex = 0;

	///// <summary> 最初に再生するアニメーション名 </summary>
	//[SerializeField]
	//private string testAnimationNameBefore = "";

	///// <summary> 次に再生するアニメーション名 </summary>
	//[SerializeField]
	//private string testAnimationNameAfter = "";

	///// <summary> 重ねる目ぱちアニメーション名 </summary>
	//[SerializeField]
	//private string testAnimationNameSubTrack = "";

	///// <summary> 切り替えテスト用スキン名 </summary>
	//[SerializeField]
	//private string testSkinName = "";

	/// <summary>  </summary>
	[SerializeField]
	private AnimationReferenceAsset testAnimationNameAfter2;

	/// <summary> ゲームオブジェクトに設定されているSkeletonAnimation </summary>
	private SkeletonAnimation skeletonAnimation = default;

	/// <summary> Spineアニメーションを適用するために必要なAnimationState </summary>
	private Spine.AnimationState spineAnimationState = default;

	/// <summary> メインのTrackIndex、全身のアニメーションの再生に使用 </summary>
	public static readonly int mainTrackIndex = 100;

	/// <summary> サブのTrackIndex、一部分のアニメーションの再生に使用 </summary>
	public static readonly int subTrackIndex = 10;


	[Header("アセット化して生成時再生する時使用")]
	public bool PlayOnAwake = false;
	//public string AwakeAnimationName = "";
	/// <summary>
	/// 全アニメーションを保持させておく
	/// </summary>

	public Dictionary<string, AnimationReferenceAsset> spineAnimationDic = new Dictionary<string, AnimationReferenceAsset>();



	//Spineのデータと一緒にアニメーションの設定Aが終わったらBに自動的に　みたいなのを作るとか


	private SpinePlayData playerData = null;
	
	public bool FlipX { get { return flipX; } set
		{
			if (value != flipX)
			{
				flipX = value;
				if (skeletonAnimation != null)
				{
					skeletonAnimation.skeleton.ScaleX = flipX ? -1 : 1;
				}
			}
		}
	}
	public bool flipX ;
	public bool FlipY
	{
		get { return flipY; }
		set
		{
			if (value != flipY)
			{
				flipY = value;
				if (skeletonAnimation != null)
				{
					skeletonAnimation.skeleton.ScaleY = flipY ? -1 : 1;
				}
			}
		}
	}

    public SpinePlayData PlayerData { get => playerData; set => playerData = value; }
    public Spine.AnimationState SpineAnimationState { get
		{
			if(spineAnimationState == null)
            {
				// ゲームオブジェクトのSkeletonAnimationを取得
				skeletonAnimation = GetComponent<SkeletonAnimation>();

				// SkeletonAnimationからAnimationStateを取得
				spineAnimationState = skeletonAnimation.AnimationState;
			}
			return spineAnimationState;
		} set => spineAnimationState = value; }

    public bool flipY;

    private void Awake()
    {
		//// ゲームオブジェクトのSkeletonAnimationを取得
		//skeletonAnimation = GetComponent<SkeletonAnimation>();

		//// SkeletonAnimationからAnimationStateを取得
		//spineAnimationState = skeletonAnimation.AnimationState;

		//skeletonAnimation.skeleton.ScaleX = flipX ? -1 : 1;
		//skeletonAnimation.skeleton.ScaleY = flipY ? -1 : 1;


		//if(PlayOnAwake)
  //      {
		//	TrackEntry trackEntry = spineAnimationState.SetAnimation(mainTrackIndex, AwakeAnimationName, skeletonAnimation.loop);
		//	trackEntry.Complete += (_) => { Destroy(this.gameObject); };
		//}
	}
    private void Start()
	{
        // ゲームオブジェクトのSkeletonAnimationを取得
        skeletonAnimation = GetComponent<SkeletonAnimation>();

        // SkeletonAnimationからAnimationStateを取得
        spineAnimationState = skeletonAnimation.AnimationState;

        skeletonAnimation.skeleton.ScaleX = flipX ? -1 : 1;
        skeletonAnimation.skeleton.ScaleY = flipY ? -1 : 1;

		//いったんくりあ　
		skeletonAnimation.ClearState();
		if (PlayOnAwake)
		{
			//一旦直書きIDLE
			TrackEntry trackEntry = SpineAnimationState.SetAnimation(mainTrackIndex, "IDLE", skeletonAnimation.loop);
			trackEntry.Complete += (_) => { /*Destroy(this.gameObject);*/ };
		}
	}

	private void Update()
	{
		//// Aキーの入力でアニメーションを切り替えるテスト
		//if (Input.GetKeyDown(KeyCode.A))
		//{
		//	PlayAnimation(mainTrackIndex, testAnimationNameBefore, true);
		//}

		//// Bキーの入力でアニメーションを重ねるテスト
		//if (Input.GetKeyDown(KeyCode.B))
		//{
		//	PlayAnimation(subTrackIndex, testAnimationNameSubTrack, false);
		//}

		//// Cキーの入力でアニメーションを重ねるテスト
		//if (Input.GetKeyDown(KeyCode.C))
		//{
		//	SetSkin(testSkinName);
		//}
		//// dキーの入力でアニメーションを重ねるテスト
		//if (Input.GetKeyDown(KeyCode.D))
		//{
		//	PlayAnimation(mainTrackIndex, testAnimationNameAfter2, false);
		//}
	}



	/// <summary>
	/// Spineアニメーションが完了した時の処理
	/// </summary>
	/// <param name="trackEntry"></param>
	public void OnSpineComplete(TrackEntry trackEntry)
	{
		// メイントラック以外は処理を中断
		if (trackEntry.TrackIndex != mainTrackIndex) return;

		if (trackEntry.Loop == false)
		{
			//IDLEに移行
			TrackEntry toEntry = SpineAnimationState.SetAnimation(mainTrackIndex, "IDLE", skeletonAnimation.loop);

		}//if(testAnimationNameAfter != "")
		//      {
		//	spineAnimationState.SetAnimation(mainTrackIndex, testAnimationNameAfter, true);
		//}
	}

	/// <summary>
	/// スキンを変更する
	/// </summary>
	/// <param name="skinName">スキン名</param>
	public void SetSkin(string skinName)
	{
		skeletonAnimation.skeleton.SetSkin(skinName);
		skeletonAnimation.skeleton.SetSlotsToSetupPose();

	}
	/// <summary>
	/// Spineアニメーションを再生
	/// testAnimationNameに再生したいアニメーション名を記載してください。
	/// </summary>
	/// <param name="trackIndex">再生するTrackIndex</param>
	/// <param name="animName">再生するアニメーション名</param>
	/// <param name="isLoop">ループさせるかどうか</param>
	public void PlayAnimation(int trackIndex, string animName, bool isLoop)
	{
		// アニメーション「testAnimationName」を再生
		TrackEntry trackEntry = SpineAnimationState.SetAnimation(trackIndex, animName, isLoop);
		//skeletonAnimation.AnimationName = animName;
		//skeletonAnimation.loop = isLoop;
		var a = trackEntry.TrackTime;
		// 完了通知を取得準備
		trackEntry.Complete += OnSpineComplete;
		// イベントを取得準備
		trackEntry.Event += OnTestEvent;
	}

	public void PlayAnimation(int trackIndex, AnimationReferenceAsset animAsset, bool isLoop)
	{
		// アニメーション「testAnimationName」を再生
		TrackEntry trackEntry = SpineAnimationState.SetAnimation(trackIndex, animAsset.Animation, isLoop);

        {
			var duration = animAsset.Animation.Duration;

		}
		var a =	animAsset.SkeletonDataAsset;

	

		// 完了通知を取得準備
		trackEntry.Complete += OnSpineComplete;
		// イベントを取得準備
		trackEntry.Event += OnTestEvent;
	}

	//外部設定でアニメーションを動かす
	public void PlayAnimationUseData(int trackIndex, string animName, bool isLoop)
    {
		if(PlayerData != null && playerData.Datas.Exists(_=>_.TargetAnimationName == animName))
        {
			var data = playerData.Datas.Find(_ => _.TargetAnimationName == animName);
			
			TrackEntry trackEntry = SpineAnimationState.SetAnimation(trackIndex, animName, data.Loop);
			// 完了通知を取得準備
			if(data.NextAnimationName =="")
            {
				trackEntry.Complete += OnSpineComplete;
			}
			else
            {

				trackEntry.Complete += (_) => {
						PlayAnimationUseData(trackIndex, data.NextAnimationName, isLoop);
					};
			}
		}
        else
        {
			PlayAnimation(trackIndex, animName, isLoop);
		}
    
	}

	/// <summary>
	/// Spineのキーに登録されたてテストイベントを実行
	/// </summary>
	/// <param name="trackEntry"></param>
	/// <param name="e"></param>
	private void OnTestEvent(TrackEntry trackEntry, Spine.Event e)
	{
		if (e.Data.Name != "OnTestEvent") return;

		Debug.Log(e.String);
	}

	void OnValidate()
    {

		var sa = GetComponent<SkeletonAnimation>();
		if(sa != null && sa.skeleton != null)
        {
			sa.skeleton.ScaleX = flipX ? -1 : 1;
			sa.skeleton.ScaleY = flipY ? -1 : 1;
		}
	}
}


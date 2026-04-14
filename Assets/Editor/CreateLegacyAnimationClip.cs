using UnityEngine;
using UnityEditor;

/// <summary>
/// Legacy AnimationClipの生成コマンドを
/// Animation 生成コマンドの直下に追加するエディタ拡張
/// </summary>
public class CreateLegacyAnimationClip
{

    /// <summary>
    /// Legacy AnimationClip の生成
    /// priority は Assets/Create/Animation の真下に来るように適当に調整しました
    /// </summary>
    [MenuItem("Assets/Create/Animation (Legacy)", false, 402)]
    static public void Create()
    {
        AnimationClip clip = new AnimationClip();
        // AnimationClip の Legacy 化をする
        // （デバッグモードの Inspector で AnimationType を 1 にするのと同じ）
        AnimationUtility.SetAnimationType(
            clip, ModelImporterAnimationType.Legacy);

        clip.legacy = true;
        clip.wrapMode = WrapMode.Once;

        // 現在の Project Window が指しているフォルダに
        // 新規の .anim ファイルを作成
        UnityEditor.ProjectWindowUtil.CreateAsset(
            clip, "New Animation.anim");
    }

}
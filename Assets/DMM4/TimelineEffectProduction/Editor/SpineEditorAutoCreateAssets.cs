//using System.Reflection;

//using UnityEngine;
//using UnityEditor;
//using UnityEditor.Animations;

//using Spine.Unity;
//using Spine.Unity.Editor;


///// <summary>
///// Spineをimportするときに追加でアセットを作る.
///// Editorでしか動作しないので、Editorという名のディレクトリに入れること.
///// </summary>
//public class SpineEditorAutoCreateAssets
//{

//    /// <summary>
//    /// Spineのランタイムの方の処理で<see cref="SpineEditorUtilities.OnPostprocessAllAssets"/>というメソッドがSkeletonDataを作っている.
//    /// SkeletonDataを作り終わった以降に呼び出すこと.
//    /// </summary>
//    /// <param name="skeletonDataAsset"></param>
//    public static void OnSkeletonDataAssetImported(SkeletonDataAsset skeletonDataAsset)
//    {
//        //自動でAnimatorControllerを作成する。
//        CreateAnimatorController(skeletonDataAsset);
//        //自動でReferenceAssetsを作成する。
//        CreateAnimationReferenceAssets(skeletonDataAsset);

//        AssetDatabase.SaveAssets();
//    }


//    /// <summary>
//    /// SkeletonDataのインスペクタで「Create Animation Reference Assets」を押したときと同じ挙動をさせる。
//    /// 元のソースは<see cref="SkeletonDataAssetInspector.CreateAnimationReferenceAssets"/>というメソッドを流用した。
//    /// </summary>
//    /// <param name="skeletonDataAsset">対象のskeletonData</param>
//    private static void CreateAnimationReferenceAssets(SkeletonDataAsset skeletonDataAsset)
//    {
//        const string AssetFolderName = "ReferenceAssets";
//        string parentFolder = System.IO.Path.GetDirectoryName(AssetDatabase.GetAssetPath(skeletonDataAsset));
//        string dataPath = parentFolder + "/" + AssetFolderName;
//        if (!AssetDatabase.IsValidFolder(dataPath))
//        {
//            AssetDatabase.CreateFolder(parentFolder, AssetFolderName);
//        }

//        FieldInfo nameField = typeof(AnimationReferenceAsset).GetField("animationName", BindingFlags.NonPublic | BindingFlags.Instance);
//        FieldInfo skeletonDataAssetField = typeof(AnimationReferenceAsset).GetField("skeletonDataAsset", BindingFlags.NonPublic | BindingFlags.Instance);
//        foreach (var animation in skeletonDataAsset.GetSkeletonData(false)?.Animations)
//        {
//            string assetPath = string.Format("{0}/{1}.asset", dataPath, SpineEditorUtilities.GetPathSafeName(animation.Name));
//            AnimationReferenceAsset existingAsset = AssetDatabase.LoadAssetAtPath<AnimationReferenceAsset>(assetPath);
//            if (existingAsset == null)
//            {
//                AnimationReferenceAsset newAsset = ScriptableObject.CreateInstance<AnimationReferenceAsset>();
//                skeletonDataAssetField.SetValue(newAsset, skeletonDataAsset);
//                nameField.SetValue(newAsset, animation.Name);
//                AssetDatabase.CreateAsset(newAsset, assetPath);
//            }
//        }
//    }


//    /// <summary>
//    /// AnimatorControllerを作り、AnimationClipを突っ込む。
//    /// インスペクタで作るときは<see cref="SkeletonBaker.GenerateMecanimAnimationClips(SkeletonDataAsset)"/>を呼び出している。
//    /// assetの作成はSkeletonBakerに任せて、AnimationClipの調整だけ行っている。
//    /// </summary>
//    /// <param name="skeletonDataAsset"></param>
//    private static void CreateAnimatorController(SkeletonDataAsset skeletonDataAsset)
//    {
//        var controllerPath = GetAnimatorControllerPath(skeletonDataAsset);
//        var controller = AssetDatabase.LoadAssetAtPath(controllerPath, typeof(RuntimeAnimatorController)) as AnimatorController;
//        if (controller == null)
//        {
//            Debug.LogError("Animator Controllerの取得に失敗しました");
//            return;
//        }

//        foreach (var asset in AssetDatabase.LoadAllAssetsAtPath(controllerPath))
//        {
//            if (asset is AnimationClip)
//            {
//                controller.AddMotion(asset as AnimationClip);
//            }
//        }
//        SetClipPosition(controller.layers[0].stateMachine);

//    }


//    private static string GetAnimatorControllerPath(SkeletonDataAsset skeletonDataAsset)
//    {
//        SkeletonBaker.GenerateMecanimAnimationClips(skeletonDataAsset);
//        string dataPath = AssetDatabase.GetAssetPath(skeletonDataAsset);
//        string controllerPath = dataPath.Replace(SpineEditorUtilities.SkeletonDataSuffix, "_Controller").Replace(".asset", ".controller");

//        return controllerPath;
//    }


//    private static void SetClipPosition(AnimatorStateMachine stateMachine)
//    {
//        ChildAnimatorState[] childStates = stateMachine.states;

//        Vector3 pos = Vector2.zero;
//        int row = 1;
//        int h = 0;

//        for (int j = 0; j < childStates.Length; j++)
//        {
//            h = (j + 1) % 10;
//            pos.x = 210f * row + 50f;
//            pos.y = 80f * h + 10f;
//            childStates[j].position = pos;

//            if ((j + 1) % 10 == 0)
//            {
//                row++;
//            }
//        }

//        stateMachine.states = childStates;
//    }


//    /// <summary>
//    /// AnimatorControllerを作り、AnimationClipを突っ込む。
//    /// インスペクタで作るときは<see cref="SkeletonBaker.GenerateMecanimAnimationClips(SkeletonDataAsset)"/>を呼び出している。
//    /// assetの作成はSkeletonBakerに任せて、AnimationClipの調整だけ行っている。
//    /// </summary>
//    /// <param name="skeletonDataAsset"></param>
//    private static void CreateAsset(SkeletonDataAsset skeletonDataAsset)
//    {
//        var controllerPath = GetAnimatorControllerPath(skeletonDataAsset);
//        var controller = AssetDatabase.LoadAssetAtPath(controllerPath, typeof(RuntimeAnimatorController)) as AnimatorController;
//        if (controller == null)
//        {
//            Debug.LogError("Animator Controllerの取得に失敗しました");
//            return;
//        }

//        foreach (var asset in AssetDatabase.LoadAllAssetsAtPath(controllerPath))
//        {
//            if (asset is AnimationClip)
//            {
//                controller.AddMotion(asset as AnimationClip);
//            }
//        }
//        SetClipPosition(controller.layers[0].stateMachine);

//    }
//}
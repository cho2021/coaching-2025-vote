//  ResourcesAutoEvacuator.cs
//  http://kan-kikuchi.hatenablog.com/entry/ResourcesAutoEvacuator
//
//  Created by kan.kikuchi on 2017.04.20.

// ↓コメントアウトで利用
#define USE_PreprocessBuild

using System.IO;
using UnityEngine;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Callbacks;
using UnityEditor.Build.Reporting;
using System.Collections.Generic;

/// <summary>
/// ビルド時にResourcesにある特定のフォルダを自動で退けるクラス
/// </summary>
public class ResourcesAutoEvacuator
//#if USE_PreprocessBuild
//    : IPreprocessBuildWithReport, IPostprocessBuildWithReport
//#endif
{

//    //移動するディレクトリのパスと、移動先のディレクトリのパス
//    public const string TARGET_DIRECTORY_PATH = "Assets/Utage/Game/Resources/Game";
//    public const string DESTINATION_DIRECTORY_PATH = "Assets/Editor/Game";
//    //private const string DESTINATION_DIRECTORY_PATH = "Assets/Utage/Game/NotResources";

//    //Android版用 xmlを切り替える
//    //private const string TARGET_XML_PATH = "Assets/Plugins/Android/res";
//    public static Dictionary<string, string> REPLACE_LIST = new Dictionary<string, string>()
//    {
//        { "Assets/Plugins/Android/res/values-ja/string.xml",            "res/values-ja/string.xml"},
//        { "Assets/Plugins/Android/res/xml/dmm_asdk_configuration.xml",  "res/xml/dmm_asdk_configuration.xml"},
//        //{ "Assets/Plugins/Android/res/xml/network_security_config.xml", "res/xml/network_security_config.xml"},
//    };
//    public const string RELEASE_XML_PATH = "Assets/Editor/xmlspace/release/";
//    public const string SANDBOX_XML_PATH = "Assets/Editor/xmlspace/sandbox/";
//    public const string RELEASE_XML_PATH_R18 = "Assets/Editor/xmlspace/release_r18/";
//    public const string SANDBOX_XML_PATH_R18 = "Assets/Editor/xmlspace/sandbox_r18/";

//    // [SAI]ビルドツールに移行した
//#if USE_PreprocessBuild
//    /// <summary>
//    /// ビルドする前に実行される
//    /// </summary>
//    public void OnPreprocessBuild(BuildReport _report)
//    {
//        Debug.Log("ビルド前処理");

//#if UNITY_ANDROID
////        foreach (KeyValuePair<string, string> pair in REPLACE_LIST)
////        {
////            //plugins内のxmlを削除
////            string remove_path = pair.Key;
////            Debug.Log("[OnPreprocessBuild][DeleteAsset]" + remove_path);
////            AssetDatabase.DeleteAsset(remove_path);

////            //コピーしてくる
////#if SB
////            string copy_path = SANDBOX_XML_PATH + pair.Value;
////#else
////            string copy_path = RELEASE_XML_PATH + pair.Value;
////#endif
////            Debug.Log("[OnPreprocessBuild][CopyAsset]" + copy_path + " -- copy ->" + remove_path);
////            AssetDatabase.CopyAsset(copy_path, remove_path);
////        }

//      ////plugins内のxmlを削除
//      //Debug.Log("[OnPreprocessBuild][DeleteAsset]" + TARGET_XML_PATH);
//      //AssetDatabase.DeleteAsset(TARGET_XML_PATH);

//      ////コピーしてくる
//      //if (DEFINE_DATA.TrialVersion)
//      //{
//      //    Debug.Log("[OnPreprocessBuild][CopyAsset]" + SANDBOX_XML_PATH + " -- copy ->" + TARGET_XML_PATH);
//      //    AssetDatabase.CopyAsset(SANDBOX_XML_PATH, TARGET_XML_PATH);
//      //}
//      //else
//      //{
//      //    Debug.Log("[OnPreprocessBuild][CopyAsset]" + RELEASE_XML_PATH + " -- copy ->" + TARGET_XML_PATH);
//      //    AssetDatabase.CopyAsset(RELEASE_XML_PATH, TARGET_XML_PATH);
//      //}
//#endif
//        //りりあん 必要なときに解禁
//        //ディレクトリを移動
//        //AssetDatabase.MoveAsset(TARGET_DIRECTORY_PATH, DESTINATION_DIRECTORY_PATH);
//        //Debug.Log("[OnPreprocessBuild][MoveAsset]" + TARGET_DIRECTORY_PATH + " -> " + DESTINATION_DIRECTORY_PATH);
//    }

//    /// <summary>
//    /// ビルドした後に実行される
//    /// </summary>
//    public void OnPostprocessBuild(BuildReport _report)
//    {
//        Debug.Log("ビルド後処理");

//        //りりあん 必要なときに解禁
//        //移動したディレクトリを戻す
//        //AssetDatabase.MoveAsset(DESTINATION_DIRECTORY_PATH, TARGET_DIRECTORY_PATH);
//        //Debug.Log("[OnPostprocessBuild][MoveAsset]" + DESTINATION_DIRECTORY_PATH + " -> " + TARGET_DIRECTORY_PATH);


//#if UNITY_ANDROID
//        //Editor上ではSandboxでないと困るのでSandboxのものに戻す
//        //foreach (KeyValuePair<string, string> pair in REPLACE_LIST)
//        //{
//        //    //plugins内のxmlを削除
//        //    string remove_path = pair.Key;
//        //    Debug.Log("[OnPreprocessBuild][DeleteAsset]" + remove_path);
//        //    AssetDatabase.DeleteAsset(remove_path);

//        //    //コピーしてくる
//        //    string copy_path = SANDBOX_XML_PATH + pair.Value;
//        //    Debug.Log("[OnPreprocessBuild][CopyAsset]" + copy_path + " -- copy ->" + remove_path);
//        //    AssetDatabase.CopyAsset(copy_path, remove_path);
//        //}
//#endif

//    }
//#endif

//    /// <summary>
//    /// 実行順を指定(0がデフォルト、低いほど先に実行される
//    /// </summary>
//    public int callbackOrder { get { return 0; } }

}
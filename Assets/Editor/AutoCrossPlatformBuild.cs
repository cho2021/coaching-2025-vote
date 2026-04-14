using System.Collections;
using System.Reflection;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.Compilation;
using UnityEngine.UIElements;
using System.IO;
using System.IO.Compression;
using System;

public class AutoCrossPlatformBuild : EditorWindow
{
    //りりあん用
    private static string BuildToolVer = "1.0";

    private enum BUILD_PLATFORM : int
    {
        Android,
        WebGL
    };
    private enum BUILD_ENV : int
    {
        Dev,
        Res
    };
    private struct BuildSetting
    {
        public bool Android;
        public bool WebGL;

        public bool Dev;
        public bool Res;

        public string path;
    }
    private static BuildSetting buildOption;
    private static string KeyStoreName = "dieselmine.keystore";
    private static string KeyStorePass = "manurewa";
    
    private static string WebGLBuildName = "dmm4_build";
    private Vector2 _scrPos = Vector2.zero;

    private bool isInit = false;
    private const string ApplicationIdentifier = "com.MadeComGame.LilyAnge";
    private const string ApplicationIdentifier_SB = "com.MadeComGame.LilyAngeSB";




    //Android版用 xmlを切り替える
    public static Dictionary<string, string> REPLACE_LIST = new Dictionary<string, string>()
        {
            { "Assets/Resources/DMM/Android/res/values-ja/string.xml",            "res/values-ja/string.xml"},
            { "Assets/Resources/DMM/Android/res/xml/dmm_asdk_configuration.xml",  "res/xml/dmm_asdk_configuration.xml"},
        };
    public const string RELEASE_XML_PATH = "Assets/Editor/xmlspace/release/";
    public const string SANDBOX_XML_PATH = "Assets/Editor/xmlspace/sandbox/";







    [MenuItem("DMM4/ビルド")]
    static void OpenWindow()
    {
        EditorWindow.GetWindow<AutoCrossPlatformBuild>("ビルドツール");
    }
    void OnGUI()
    {
        if (!isInit)
        {
            isInit = true;
            GetInputData();
        }

        using (var scrollScope = new EditorGUILayout.ScrollViewScope(_scrPos))
        {
            _scrPos = scrollScope.scrollPosition;



            using (new EditorGUILayout.VerticalScope())
            {

                using (new EditorGUILayout.VerticalScope())
                {

                    EditorGUILayout.LabelField("ビルドツール", $"<{BuildToolVer}>", GUILayout.Height(15f));

                }
                //線
                GUILayout.Box("", GUILayout.Height(2), GUILayout.ExpandWidth(true));

                using (new EditorGUILayout.VerticalScope())
                {
                    
                    EditorGUILayout.LabelField("CompanyName", PlayerSettings.companyName, GUILayout.Height(15f));
                    EditorGUILayout.LabelField("PackageName<本番>", $"{ApplicationIdentifier}", GUILayout.Height(15f));
                    EditorGUILayout.LabelField("PackageName<SB>", $"{ApplicationIdentifier_SB}", GUILayout.Height(15f));

                }
                //線
                GUILayout.Box("", GUILayout.Height(2), GUILayout.ExpandWidth(true));

                using (new EditorGUILayout.HorizontalScope())
                {
                    using (new EditorGUILayout.VerticalScope())
                    {
                        EditorGUILayout.LabelField("バージョン", GUILayout.Height(20f));
                        EditorGUILayout.LabelField("表示Version", "v" + DefineDataVersion.Version, GUILayout.Height(15f));
                        EditorGUILayout.LabelField("プロジェクトVersion", PlayerSettings.bundleVersion, GUILayout.Height(15f));
                        EditorGUILayout.LabelField("Bundle Version Code", PlayerSettings.Android.bundleVersionCode.ToString(), GUILayout.Height(15f));
                    }


                    using (new EditorGUILayout.VerticalScope())
                    {
                        EditorGUILayout.LabelField("アイコン", GUILayout.Height(20f));
                        Texture[] ts = PlayerSettings.GetIconsForTargetGroup(BuildTargetGroup.Android);
                        Texture t = (ts.Length > 0) ? ts[0] : null;
                        GUILayout.Box(t, GUILayout.Width(64), GUILayout.Height(64));
                    }
                }

                GUILayout.Box("", GUILayout.Height(2), GUILayout.ExpandWidth(true));

                using (new EditorGUILayout.HorizontalScope())
                {
                    EditorGUILayout.LabelField("▼以下ビルド設定", GUILayout.Height(20f));
                }

                //線
                GUILayout.Box("", GUILayout.Height(2), GUILayout.ExpandWidth(true));

                using (new EditorGUILayout.VerticalScope())
                {

                    EditorGUILayout.LabelField("【必須】 プラットフォーム", GUILayout.Height(20f));
                    buildOption.Android = EditorGUILayout.Toggle("Android", buildOption.Android, GUILayout.Height(15f));
                    buildOption.WebGL = EditorGUILayout.Toggle("WebGL", buildOption.WebGL, GUILayout.Height(15f));
                }

                //線
                GUILayout.Box("", GUILayout.Height(2), GUILayout.ExpandWidth(true));

                //EditorGUILayout.Space();

                using (new EditorGUILayout.VerticalScope())
                {

                    EditorGUILayout.LabelField("【必須】 書き出し環境", GUILayout.Height(20f));
                    buildOption.Dev = EditorGUILayout.Toggle("サンドボックス", buildOption.Dev, GUILayout.Height(15f));
                    buildOption.Res = EditorGUILayout.Toggle("本番", buildOption.Res, GUILayout.Height(15f));
                }

                //線
                GUILayout.Box("", GUILayout.Height(2), GUILayout.ExpandWidth(true));

                using (new EditorGUILayout.VerticalScope())
                {

                    EditorGUILayout.LabelField("【必須】 書き出し先: " + buildOption.path, GUILayout.Height(20f));
                    if (GUILayout.Button("選択"))
                    {
                        buildOption.path = EditorUtility.SaveFolderPanel("Save", "Assets", "りりあん_ビルド");
                    }
                }

                //GUILayout.FlexibleSpace();
                //線
                GUILayout.Box("", GUILayout.Height(2), GUILayout.ExpandWidth(true));

                EditorGUILayout.LabelField("Keystoreはこれを使用", KeyStoreName, GUILayout.Height(20f));
                EditorGUILayout.LabelField("※パスワード自動入力", $"{KeyStorePass}", GUILayout.Height(15f));
                PlayerSettings.keyaliasPass = KeyStorePass;
                PlayerSettings.keystorePass = KeyStorePass;

                //線
                GUILayout.Box("", GUILayout.Height(2), GUILayout.ExpandWidth(true));
                EditorGUILayout.Space();

                if (GUILayout.Button("ビルド開始", GUILayout.Height(30f)))
                {
                    //Debug.Log($"buildCheck:{buildCheck()}");
                    //Debug.Log($"buildOption.Android:{buildOption.Android}");
                    //Debug.Log($"buildOption.WebGL:{buildOption.WebGL}");
                    //Debug.Log($"buildOption.Dev:{buildOption.Dev}");
                    //Debug.Log($"buildOption.Res:{buildOption.Res}");
                    //Debug.Log($"buildOption.path:{buildOption.path}:{string.IsNullOrEmpty(buildOption.path)}");
                    if (buildCheck())
                    {
                        //Consoleログをクリア
                        ClearConsole();

                        //入力保存
                        SetInputData();

                        //ビルドスタート
                        BuildStart();
                    }
                    else if (DefineDataVersion.Version != PlayerSettings.bundleVersion)
                    {
                        bool isOK = EditorUtility.DisplayDialog("ビルドできません", "表示VersionとプロジェクトVersionを合わせてください", "OK");
                    }
                    else
                    {
                        string t = "";
                        if (!buildOption.Android && !buildOption.WebGL) t = t + "\n・プラットフォーム";
                        if (!buildOption.Dev && !buildOption.Res) t = t + "\n・書き出し環境";
                        if (string.IsNullOrEmpty(buildOption.path)) t = t + "\n・書き出し先";
                        bool isOK = EditorUtility.DisplayDialog("ビルドできません", "入力していない項目があります" + t, "OK");
                    }
                }
            }

        }

    }

    /// <summary>
    /// ビルド可能チェック
    /// </summary>
    private bool buildCheck()
    {
        if (buildOption.Android || buildOption.WebGL)
        {
            if (buildOption.Dev || buildOption.Res)
            {
                if (!string.IsNullOrEmpty(buildOption.path))
                {
                    return true;
                }
            }
        }
        return false;
    }


    /// <summary>
    /// ビルド
    /// </summary>
    private void BuildStart()
    {

        Debug.Log("==================ビルド開始==================");

        //チェック入れたぶんだけ繰り返す
        List<BUILD_PLATFORM> _build_platform_list = new List<BUILD_PLATFORM>();
        if (buildOption.Android) _build_platform_list.Add(BUILD_PLATFORM.Android);
        if (buildOption.WebGL) _build_platform_list.Add(BUILD_PLATFORM.WebGL);

        List<BUILD_ENV> _build_target_list = new List<BUILD_ENV>();
        if (buildOption.Res) _build_target_list.Add(BUILD_ENV.Res);
        if (buildOption.Dev) _build_target_list.Add(BUILD_ENV.Dev);

        BUILD_ENV last_target = BUILD_ENV.Res;
        bool result = true;
        foreach (BUILD_PLATFORM _p in _build_platform_list)
        {
            foreach (BUILD_ENV _t in _build_target_list)
            {
                BuildPlayerOptions buildPlayerOptions = GetBuildPlayerOptions(_p, _t);
                result = BuildProc(buildPlayerOptions, _t);
                last_target = _t;
                if (!result) break;
            }
            if (!result) break;
        }
        if (result)
        {
            Debug.Log("======ビルド終了======");

            //Sandboxに戻す
            if (last_target == BUILD_ENV.Res)
            {
                //SetXML(BUILD_ENV.Dev);
            }

            bool isOK = EditorUtility.DisplayDialog("ビルド終了", "ビルド出力フォルダを開きますか？", "開く", "開かない");
            if (isOK) OpenBuildDataDir();
        }
        else
        {
            EditorUtility.DisplayDialog("ビルド終了", "ビルドに失敗しました", "OK");
            Debug.Log("エラーがの場合はAddressableBinデータの削除もお試しください");
        }
    }

    /// <summary>
    /// ビルドオプション作成
    /// </summary>
    private BuildPlayerOptions GetBuildPlayerOptions(BUILD_PLATFORM _platform, BUILD_ENV _buildTarget)
    {
        BuildPlayerOptions buildPlayerOptions = new BuildPlayerOptions();

        //シーン
        buildPlayerOptions.scenes = GetScenes();
        
        //プラットフォーム
        switch (_platform) {
            case BUILD_PLATFORM.Android: buildPlayerOptions.target = BuildTarget.Android; break;
            case BUILD_PLATFORM.WebGL: buildPlayerOptions.target = BuildTarget.WebGL; break;
        }

        buildPlayerOptions.options = BuildOptions.None;

        //パス
        switch (_platform)
        {
            case BUILD_PLATFORM.Android:
                buildPlayerOptions.locationPathName = $"{buildOption.path}/{_platform.ToString()}/{PlayerSettings.productName}_{_buildTarget.ToString()}_v{(DefineDataVersion.Version.Replace(".", "_"))}.apk";
                break;
            case BUILD_PLATFORM.WebGL:
                buildPlayerOptions.locationPathName = $"{buildOption.path}/{_platform.ToString()}_{_buildTarget.ToString()}_{(DefineDataVersion.Version.Replace(".", "_"))}/{WebGLBuildName}";
                break;
        }

        return buildPlayerOptions;
    }
    /// <summary>
    /// シーン取得
    /// </summary>
    static string[] GetScenes()
    {
        List<string> sceneList = new List<string>();
        EditorBuildSettingsScene[] scenes = EditorBuildSettings.scenes;
        foreach (EditorBuildSettingsScene scene in scenes)
        {
            if (scene.path.IndexOf("Test") != -1) continue;
            if (scene.path.IndexOf("_bu") != -1) continue;
            sceneList.Add(scene.path);
            //Debug.Log($"GetScenes:{scene.path}");
        }
        return sceneList.ToArray();
    }

    /// <summary>
    /// ビルド処理
    /// </summary>
    private bool BuildProc(BuildPlayerOptions buildPlayerOptions, BUILD_ENV _t)
    {
        string _platformName = "";
        if (buildPlayerOptions.target == BuildTarget.Android) _platformName = BuildTarget.Android.ToString();
        if (buildPlayerOptions.target == BuildTarget.WebGL) _platformName = BuildTarget.WebGL.ToString();
        string _targetName = "";
        if (_t == BUILD_ENV.Dev) _targetName = BUILD_ENV.Dev.ToString();
        if (_t == BUILD_ENV.Res) _targetName = BUILD_ENV.Res.ToString();
        Debug.Log($"{_platformName}({_t}) ビルド開始");



        //プラットフォーム切り替え
        if ((Application.platform != RuntimePlatform.Android) && (buildPlayerOptions.target == BuildTarget.Android))
        {
            Debug.Log($"To Android {Application.platform} - {RuntimePlatform.Android}");
            EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Android, BuildTarget.Android);
        }
        if ((Application.platform != RuntimePlatform.WebGLPlayer) && (buildPlayerOptions.target == BuildTarget.WebGL))
        {
            Debug.Log($"To WebGL {Application.platform} - {RuntimePlatform.WebGLPlayer}");
            EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.WebGL, BuildTarget.WebGL);
        }



        //ビルド前処理
        if (buildPlayerOptions.target == BuildTarget.Android)
        {
            SetXML(_t);
        }


        BuildTargetGroup buildTargetGroup = BuildTargetGroup.Android;
        switch (buildPlayerOptions.target) {
            case BuildTarget.Android:
                buildTargetGroup = BuildTargetGroup.Android;

                if (_t == BUILD_ENV.Dev)
                {
                    PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Android, ApplicationIdentifier_SB);
                }
                else
                {
                    PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Android, ApplicationIdentifier);
                }
                Debug.Log($"ApplicationIdentifier:{PlayerSettings.GetApplicationIdentifier(BuildTargetGroup.Android)}");

                break;
            case BuildTarget.WebGL:
                buildTargetGroup = BuildTargetGroup.WebGL;
                break;
        }

        //DefineSymbol処理
        UpdateDefineSymbol(buildTargetGroup, _t);



        /*
        bool result = true;
        */

        //ビルド
        BuildReport report = BuildPipeline.BuildPlayer(buildPlayerOptions);
        BuildSummary summary = report.summary;

        bool result = true;
        if (summary.result == BuildResult.Succeeded)
        {
            Debug.Log("Build succeeded: " + summary.totalSize + " bytes");
            Debug.Log($"({_t}) {BuildTarget.WebGL.ToString()} ビルド完了");
        }

        // 一回でも失敗しらた残りのビルドはなしにする
        else if (summary.result == BuildResult.Failed)
        {
            result = false;
            Debug.Log("Build failed");
        }

        return result;
    }



    /// <summary>
    /// define
    /// </summary>
    /// <param name="_buildTargetGroup"></param>
    /// <param name="_t"></param>
    private void UpdateDefineSymbol(BuildTargetGroup _buildTargetGroup, BUILD_ENV _t)
    {
        string[] DefineStrings;
        PlayerSettings.GetScriptingDefineSymbolsForGroup(_buildTargetGroup, out DefineStrings);

        bool sb = false;
        string str = "";
        for (int i=0; i<DefineStrings.Length; i++)
        {
            if (DefineStrings[i] == "SB")
            {
                sb = true;//SBがあるかどうか

                if (_t == BUILD_ENV.Res) continue;
            }

            str = (str == "") ? DefineStrings[i] : str + ";" + DefineStrings[i];
        }
        Debug.Log($"UpdateDifineSymbol before:{str}");


        //DevならSBが必要
        if (_t == BUILD_ENV.Dev && (!sb))
        {
            str = (str == "") ? "SB" : str + ";" + "SB";
        }

        Debug.Log($"UpdateDifineSymbol after:{str}");

        string[] newDefineStrings = str.Split(';');

        PlayerSettings.SetScriptingDefineSymbolsForGroup(_buildTargetGroup, newDefineStrings);
    }



    /// <summary>
    /// 入力内容読み書き
    /// </summary>
    private void SetInputData()
    {
        Debug.Log("SetInputData");
        EditorPrefs.SetBool("buildOption.Android", buildOption.Android);
        EditorPrefs.SetBool("buildOption.WebGL", buildOption.WebGL);
        EditorPrefs.SetBool("buildOption.Dev", buildOption.Dev);
        EditorPrefs.SetBool("buildOption.Res", buildOption.Res);
        EditorPrefs.SetString("buildOption.path", buildOption.path);
    }
    private void GetInputData()
    {
        Debug.Log("GetInputData");
        buildOption.Android = EditorPrefs.GetBool("buildOption.Android", buildOption.Android);
        buildOption.WebGL = EditorPrefs.GetBool("buildOption.WebGL", buildOption.WebGL);
        buildOption.Dev = EditorPrefs.GetBool("buildOption.Dev", buildOption.Dev);
        buildOption.Res = EditorPrefs.GetBool("buildOption.Res", buildOption.Res);
        buildOption.path = EditorPrefs.GetString("buildOption.path");
    }


    /// <summary>
    /// XML配置
    /// </summary>
    private void SetXML(BUILD_ENV _t)
    {
        foreach (KeyValuePair<string, string> pair in REPLACE_LIST)
        {
            //plugins内のxmlを削除
            string remove_path = pair.Key;
            Debug.Log("[OnPreprocessBuild][DeleteAsset]" + remove_path);
            AssetDatabase.DeleteAsset(remove_path);

            //コピーしてくる
            string copy_path = RELEASE_XML_PATH + pair.Value;
            if (_t == BUILD_ENV.Dev) copy_path = SANDBOX_XML_PATH + pair.Value;

            Debug.Log("[OnPreprocessBuild][CopyAsset]" + copy_path + " -- copy ->" + remove_path);
            AssetDatabase.CopyAsset(copy_path, remove_path);
        }

        //dmm用 aar
        GenerateResourceAars();
    }










    /// <summary>
    /// コンソールクリア
    /// </summary>
    void ClearConsole()
    {
        var type = System.Reflection.Assembly
            .GetAssembly(typeof(SceneView))
#if UNITY_2017_1_OR_NEWER
            .GetType("UnityEditor.LogEntries")
#else
            .GetType( "UnityEditorInternal.LogEntries" )
#endif
        ;
        var method = type.GetMethod("Clear", BindingFlags.Static | BindingFlags.Public);
        method.Invoke(null, null);
    }




    /// <summary>
    /// フォルダ開く
    /// </summary>
    void OpenBuildDataDir()
    {
        string openPath = buildOption.path;
        openPath = openPath.Replace('/', '\\');
        Debug.Log("openPath:" + openPath);
        System.Diagnostics.Process.Start("explorer.exe", openPath);
    }












    /// <summary>
    /// ※DMM SdkToolsより移植
    /// 実機でビルドするためのres.aarを生成する
    /// </summary>
    private void GenerateResourceAars()
    {
        // 生成ファイル
        var targetFile = "/Plugins/Android/dmm-games-sdk-res.aar";
        // コピー元ディレクトリ
        var sourcePath = Application.dataPath + "/Resources/DMM/Android";
        // 一時格納先ディレクトリ
        var tmpDirPath = Application.temporaryCachePath + "/DMM/Android/res";
        // キー：ファイル名、値：格納ディレクトリ
        var fileList = new Dictionary<string, string>();
        fileList.Add("AndroidManifest.xml", "");
        fileList.Add("dmm_asdk_configuration.xml", "/res/xml");
        fileList.Add("string.xml", "/res/values-ja");//[石井] アプリ名追加

        if (!CopyConfigurationResourceToTemporaryDirectory(tmpDirPath, sourcePath, fileList))
        {
            return;
        }

        // res.aarが存在していたら消す
        if (File.Exists("Assets" + targetFile))
        {
            AssetDatabase.DeleteAsset("Assets" + targetFile);
            AssetDatabase.Refresh();
        }

        try
        {
            ZipFile.CreateFromDirectory(tmpDirPath, Application.dataPath + targetFile);
            //EditorUtility.DisplayDialog("Info", "Plugins/Android/dmm-games-sdk-res.aar created.", "OK");
            Debug.Log($"Plugins/Android/dmm-games-sdk-res.aar created. OK");
        }
        catch (Exception e)
        {
            UnityEngine.Debug.LogError(e);
        }
        finally
        {
            AssetDatabase.ImportAsset("Assets" + targetFile);
            AssetDatabase.Refresh();
        }
    }
    static bool CopyConfigurationResourceToTemporaryDirectory(string tmpDirPath, string sourcePath, Dictionary<string, string> fileList)
    {
        if (!CleanupDirectory(tmpDirPath))
        {
            return false;
        }

        foreach (string filePath in fileList.Keys)
        {
            if (!File.Exists(sourcePath + fileList[filePath] + "/" + filePath))
            {
                EditorUtility.DisplayDialog("Error", sourcePath + fileList[filePath] + "/" + filePath + " is not found.", "OK");
                return false;
            }

            if (!Directory.Exists(tmpDirPath + "/" + fileList[filePath]))
            {
                Directory.CreateDirectory(tmpDirPath + "/" + fileList[filePath]);
            }
            File.Copy(sourcePath + fileList[filePath] + "/" + filePath, tmpDirPath + fileList[filePath] + "/" + filePath);
        }

        return true;
    }
    static bool CleanupDirectory(string path)
    {
        if (File.Exists(path))
        {
            EditorUtility.DisplayDialog("Error", path + " is File. please delete this.", "OK");
            return false;
        }

        if (Directory.Exists(path))
        {
            DeleteDirectory(path);
            if (Directory.Exists(path))
            {
                EditorUtility.DisplayDialog("Error", path + " can not delete.", "OK");
                return false;
            }
        }
        Directory.CreateDirectory(path);
        return true;
    }
    static void DeleteDirectory(string directory)
    {
        string[] files = Directory.GetFiles(directory);
        foreach (string file in files)
        {
            if (File.Exists(file))
            {
                File.Delete(file);
            }
            else if (Directory.Exists(file))
            {
                DeleteDirectory(file);
            }
        }

        string[] directories = Directory.GetDirectories(directory);
        foreach (string dir in directories)
        {
            DeleteDirectory(dir);
        }

        Directory.Delete(directory);
    }






}

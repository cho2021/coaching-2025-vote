using Spine.Unity;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEditor.AddressableAssets;
using UnityEditor.AddressableAssets.Settings;
using UnityEditor.Timeline;
using UnityEngine;
using UnityEngine.Timeline;

public class AutoEntrySpineAddressable : EditorWindow
{
    private GameObject targetGo_;
    
    //とりあえずローカル用に入れる
    static string groupName = "BattleAssetsLocal";


    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }

    //private void OnGUI()
    //{
    //    using (new GUILayout.HorizontalScope())
    //    {
    //        targetGo_ = Selection.activeGameObject;

    //        if (GUILayout.Button("CreateAttackBaseTimeline"))
    //        {
    //            CreateAttackBaseTimeline();
    //        }
    //    }
    //}

    //
    [MenuItem("Assets/AutoEntryAddressable/Spine", false, 1)]
    static void Set()
    {
        string currentDirectory = GetCurrentDirectory(); // カレントディレクトリ

        //// カレントディレクトリ直下のファイルのパスを取得
        //int depth = currentDirectory.Split('/').Length;
        //string path = AssetDatabase.GetAllAssetPaths()
        //.Where(assetPath => assetPath.Contains(currentDirectory)) // カレントディレクトリのファイルかどうか
        //.FirstOrDefault(assetPath => assetPath.Split('/').Length == depth + 1); // カレントディレクトリ直下のファイルかどうか

        //if (string.IsNullOrEmpty(path)) // カレントディレクトリにファイルが存在しない場合
        //{
        //    FrameObjectInTwoColumnMode(GetInstanceID(currentDirectory), true, false);
        //    EditorApplication.delayCall += () =>
        //    {
        //        ShowFolderContents(GetInstanceID(currentDirectory), true);
        //    };
        //}
        //else // カレントディレクトリにファイルが存在する場合
        //{
        //    FrameObjectInTwoColumnMode(GetInstanceID(path), true, true);
        //}

        AssetsEntryLoop(currentDirectory);






    }


    static void AssetsEntryLoop(string DirectoryName)
    {
        string[] dirs = Directory.GetDirectories(DirectoryName);
        foreach (string s in dirs)
        {
            AssetsEntryLoop(s);
        }
        string[] files = Directory.GetFiles(DirectoryName);
       
        foreach (string asset in files)
        {
            //ファイルの形式からタイプ毎取得して設定
            { 
                string extension = Path.GetExtension(asset).ToLower();
                switch (extension)
                {
                    case ".atlas":
                       
                        break;
                    case ".skel":
                        
                        break;
                    case ".txt":
                       
                        break;
                    case ".png":
                    case ".jpg":
                        
                        break;
                    case ".json":
                        
                            break;
                    case ".bytes":
                        
                            break;
                    case ".asset":
                        var a = (SkeletonDataAsset)AssetDatabase.LoadAssetAtPath(asset, typeof(SkeletonDataAsset));
                        if(a!=null)
                        {
                            AssetsEntry(asset, DirectoryName, "SkeletonDataAsset");
                        }
                        break;
                }
            }

        }
    }

    static void AssetsEntry(string asset, string DirectoryName, string label)
    {

        var settings = AddressableAssetSettingsDefaultObject.Settings;
        if (asset.IndexOf(DirectoryName) < 0)
        {
            return;
        }
        string name = asset.Remove(0, asset.IndexOf(DirectoryName) + DirectoryName.Length + 1);
        {
            string assetname = name.Remove(0, name.IndexOf("/") + 1);
            var group = settings.FindGroup(groupName);
            if (group == null)
            {
                var groupTemplate = settings.GetGroupTemplateObject(0) as AddressableAssetGroupTemplate;

                // Group entry
                AddressableAssetGroup newGroup = settings.CreateGroup(groupName, false, false, true, null, groupTemplate.GetTypes());
                groupTemplate.ApplyToAddressableAssetGroup(newGroup);

                AssetDatabase.SaveAssets();

                group = settings.FindGroup(groupName);
                if (group == null)
                {
                    Debug.LogError($"グループの作成に失敗. {groupName}");
                    return;
                }
            }
            //string label = Path.GetDirectoryName(assetname).Replace('\\', '/');
            // Addressable entry
            var guid = AssetDatabase.AssetPathToGUID(asset);
            settings.CreateOrMoveEntry(guid, group);
            AssetDatabase.SaveAssets();
            var entry = group.GetAssetEntry(guid);
            // Simplify addressable name
            entry.SetAddress(Path.GetFileNameWithoutExtension(assetname));
            // Set Label
            if (string.IsNullOrEmpty(label) == false)
            {
                entry.SetLabel(label, true, true);
            }
            AssetDatabase.SaveAssets();
        }
    }
    //開いているディレクトリ取得　できるらしい
    static string GetCurrentDirectory()
    {
        var flag = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static | BindingFlags.Instance;
        var asm = Assembly.Load("UnityEditor.dll");
        var typeProjectBrowser = asm.GetType("UnityEditor.ProjectBrowser");
        var projectBrowserWindow = EditorWindow.GetWindow(typeProjectBrowser);
        return (string)typeProjectBrowser.GetMethod("GetActiveFolderPath", flag).Invoke(projectBrowserWindow, null);
    }
}

using UnityEditor;
using UnityEngine;
using System.IO.Compression;
using System;
using System.IO;
using System.Collections.Generic;

namespace DMM.Unity
{
    /// <summary>
    /// DMM Game Platform Unity SDKのエディター拡張.
    /// </summary>
    public static class SdkTools
    {
        /// <summary>
        /// Unity Editorでの実行時にPCに保存してあるログイン情報を削除する.
        /// </summary>
        [MenuItem("DMM Tools/Delete Login Info")]
        static void DeleteLoginInfo()
        {
            PlayerPrefs.DeleteKey(SandboxLoginView.RrefKeyExploitId);
            PlayerPrefs.DeleteKey(SandboxLoginView.PrefKeySaveUserIdToggle);
            PlayerPrefs.DeleteKey(SandboxLoginView.PrefKeyUserId);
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
                } else if (Directory.Exists(file))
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

        /// <summary>
        /// 実機でビルドするためのres.aarを生成する
        /// </summary>
        [MenuItem("DMM Tools/Generate Configuration XML")]
        static void GenerateResourceAars()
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
                EditorUtility.DisplayDialog("Info", "Plugins/Android/dmm-games-sdk-res.aar created.", "OK");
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
    }
}

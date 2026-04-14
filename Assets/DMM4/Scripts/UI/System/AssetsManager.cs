using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Web;
using UnityEngine;
using UnityEngine.UI;

public class AssetsManager : MonoBehaviour
{
    //SDKに固有のディレクトリ名
    public static string sdkDirectoryName = "assets/";

    //ドメイン判断
    public static string DomainWord = "cloudfront.net";//CloudFront経由

    public static string ApplicationPersistentDataPath
    {
        get { return Application.persistentDataPath; }
    }
    public static string ApplicationTemporaryCachePath
    {
        get { return Application.temporaryCachePath; }
    }
    //SDKに固有の永続的なデータディレクトリ名（セーブデータとかはこっちを使う）
    public static string SdkPersistentDataPath { get { return FilePathUtil.Combine(ApplicationPersistentDataPath, sdkDirectoryName); } }

    //SDKに固有のキャッシュディレクトリ名（DLしたテクスチャファイルとかはこっちを使う）
    public static string SdkTemporaryCachePath { get { return FilePathUtil.Combine(ApplicationTemporaryCachePath, sdkDirectoryName); } }





    /// <summary>
    /// URLを整理してストレージ上での永続データパスに変換
    /// </summary>
    public static void UrlToResPathServerFile(string path, out string strage_path, out string strage_path_dir, string extension = "", string query = "")
    {

        path = path.Replace(" ", "");
        string[] path_list = path.Split('/');

        string file_name = "";
        string dir_path = "";
        for (int i = path_list.Length - 1; i >= 0; i--)
        {
            //DebugLogger.Log("UrlToResPathServerFile "+ path_list[i]);
            if (path_list[i].Contains(DomainWord)) break;

            if (file_name == "")
            {
                string[] file_names = path_list[i].Split('.');//デフォでは拡張子を消すことにしてみる
                file_name = file_names[0] + extension + (query != "" ? "_"+ query : "");
            }
            else
            {
                dir_path = "/" + dir_path;
                dir_path = path_list[i] + dir_path;
            }

            //if (path_list[i] == "sound") break;
            //if (path_list[i] == "img") break;
        }
//#if UNITY_ANDROID
        strage_path_dir = FilePathUtil.Combine(SdkPersistentDataPath, "res", dir_path);
//#else
//        strage_path_dir = FilePathUtil.Combine(SdkTemporaryCachePath, "res", dir_path);
//#endif
        strage_path = FilePathUtil.Combine(strage_path_dir, file_name);
    }



    //ディレクトリ作成
    public static void CreateDirectory(string path)
    {
        if (!Directory.Exists(path))
        {
            Directory.CreateDirectory(path);
        }
    }



}

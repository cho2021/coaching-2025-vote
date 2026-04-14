using UnityEngine;
using UnityEditor;
using System.Reflection;
using System.Collections.Generic;

public sealed class Importer : AssetPostprocessor
{

    //returnの値が小さいほど優先される
    public override int GetPostprocessOrder()
    {
        return 0;
    }

    void OnPreprocessAnimation()
    {
    }

    //==================================================================
    //Audio設定
    //==================================================================

    //Audioファイルのインポート設定 Audioファイルがインポートされる直前に呼び出される
    void OnPreprocessAudio()
    {
        ////インポート時のAudioファイルを設定するクラス
        //AudioImporter audioImporter = assetImporter as AudioImporter;
        //
        ///*
        //パス名にBGMが含まれているか
        //これを利用してSEとBGMの初期設定を分けるとか
        //if(audioImporter.assetPath.Contains("BGM")){
        //}
        //*/
        //
        ////各設定
        //audioImporter.forceToMono = true;           //モノラルにするか
        //audioImporter.format = AudioImporterFormat.Compressed;  //フォーマット設定 Native or Compressed
        //audioImporter.threeD = false;               //3Dサウンドにするか
        //audioImporter.compressionBitrate = 96000;       //ビットレートの設定[kbps]
        //audioImporter.hardware = true;              //iOS上でオーディオを圧縮するか
        //audioImporter.loopable = false;             //AndroidまたはiOS上でループを保持するか
        //
        //
        ////読み込み時設定
        ////DecompressOnLoad ロード中にサウンドを解凍．圧縮されたサウンドを解凍する時１０倍以上のメモリを使用．大きいファイルには不向き．
        ////CompressedInMemory メモリ上に圧縮したサウンドを保持，再生中に解凍．オーバヘッドが小さい．サイズが大きいファイル向き
        ////StreamFromDisc 直接オーディデータを流す。こ非常に長い曲向き。
        //audioImporter.loadType = AudioClipLoadType.DecompressOnLoad;

    }

    //==================================================================
    //Texture設定
    //==================================================================

    //Textureファイルのインポート設定 Textureファイルがインポートされる直前に呼び出される
    void OnPreprocessTexture()
    {
        //インポート時のTextureファイルを設定するクラス
        TextureImporter importer = assetImporter as TextureImporter;

        //if (importer.assetPath.Contains("StreamingAsset"))
        //{
        //    //調整しない
        //    return;
        //}

        //各設定
        importer.mipmapEnabled = false; //MipMapはオフに
        importer.textureCompression = TextureImporterCompression.Compressed;//Normal圧縮
        importer.alphaIsTransparency = true;                                //アルファの透明設定
        if (importer.assetPath.Contains("Assets/DMM4"))//
        {
            importer.wrapMode = TextureWrapMode.Clamp;                          //Clamp設定
        }
        importer.npotScale = TextureImporterNPOTScale.None;                 //Non Power of 2
        if (importer.assetPath.Contains("Assets/DMM4/Texture/Rule"))
        {
            importer.textureType = TextureImporterType.Default;
            importer.alphaSource = TextureImporterAlphaSource.FromGrayScale;
        }
        else if (importer.assetPath.Contains("Assets/DMM4/Texture"))
        {
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
        }
        if (importer.assetPath.Contains("Utage/DMM4/Resources") || importer.assetPath.Contains("StreamingAssetsResources"))
        {
            //importer.textureCompression = TextureImporterCompression.CompressedHQ;//Normal圧縮
            importer.textureCompression = TextureImporterCompression.Uncompressed;
        }

        //-----------------------------------------------
        //圧縮サイズ自動化
        //ファイルサイズ取得
        var size = new object[2] { 0, 0 };
        var method = typeof(TextureImporter).GetMethod("GetWidthAndHeight", BindingFlags.NonPublic | BindingFlags.Instance);
        method.Invoke(importer, size);
        var width = (int)size[0];
        var height = (int)size[1];

        //最適にする
        List<int> sizeList = new List<int>() { 2048, 1024, 512, 256, 128, 64, 32 };
        if (importer.assetPath.Contains("Game/Resources/Game") || importer.assetPath.Contains("Game/Dicing"))
        {
            //Debug.Log("Utage");
            importer.maxTextureSize = 4096;//ひとまず指定しておく
            //大きいのも含める
            sizeList = new List<int>() { 4096, 2048, 1024, 512, 256, 128, 64, 32 };
        }
        else
        {
            //Debug.Log("No Utage");
            importer.maxTextureSize = 1024;//ひとまず指定しておく
        }

        //サイズ比較で決定
        if (width >= height)
        {
            for (int i = 0; i < sizeList.Count; i++)
            {
                if (width <= sizeList[i])
                {
                    importer.maxTextureSize = sizeList[i];
                }
                else
                {
                    break;
                }
            }
        }
        else
        {
            for (int i = 0; i < sizeList.Count; i++)
            {
                if (height <= sizeList[i])
                {
                    importer.maxTextureSize = sizeList[i];
                }
                else
                {
                    break;
                }
            }
        }
        if (width > 1024 || height > 1024)
        {
            Debug.LogError(importer.assetPath + " " + width + "*" + height + " = TexSize:" + importer.maxTextureSize + " ＼とても大きいよ！／");
        }
        else if (width > 512 || height > 512)
        {
            Debug.Log(importer.assetPath + " " + width + "*" + height + " = TexSize:" + importer.maxTextureSize + " ＼少し大きいよ！／");
        }
        else
        {
            Debug.Log(importer.assetPath + " " + width + "*" + height + " = TexSize:" + importer.maxTextureSize);
        }
        //-----------------------------------------------

    }

    static void OnPostprocessAllAssets(string[] importedAssets, string[] deletedAssets, string[] movedAssets, string[] movedFromAssetPaths)
    {
        //ログに出力しなくていいもの
        List<string> noLogList = new List<string>() {
            "Assets/Game/Game.unity",
            "Assets/Game/Game.xls"
        };

        // インポートされたものリストをチェック
        foreach (string path in importedAssets)
        {
            if (noLogList.Contains(path))
            {

            }
            else
            {
                Debug.Log("# 「" + path + "」がインポートされたよ！");

                // パス文字列に thumbs.db が含まれていたら削除！
                if (path.ToLower().IndexOf("thumbs.db") >= 0)
                {
                    if (AssetDatabase.DeleteAsset(path))
                    {
                        Debug.LogError("# thumbs.dbを削除したよ！ (" + path + ")");
                    }
                }
            }
        }
        
    }
}

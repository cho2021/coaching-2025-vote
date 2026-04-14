using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EncryptionManager : MonoBehaviour
{
    //暗号化用key（非公開）
    //ここを変える場合はphp側も変える
    private static string AES_KEY = "hgululfubbuuhucm";


    // AES128ビット(CBCモード)による暗号化
    // ※このメソッドでは最大16byteの文字列(src)に対応
    private static string AES128_Encode(string src, string key, string iv)
    {
        Debug.Log("[EncryptionManager]AES128_Encode" + " src:" + src + " key:" + key + " iv:" + iv);

        // 文字列をバイト型配列へ
        byte[] input = System.Text.Encoding.UTF8.GetBytes(src);

        // AES暗号化
        System.Security.Cryptography.AesManaged AES = new System.Security.Cryptography.AesManaged();
        AES.KeySize = 128;   // 鍵の長さ  
        AES.BlockSize = 128; // ブロックサイズ(srcは16byteまで) 
        AES.Mode = System.Security.Cryptography.CipherMode.CBC; // CBCモード
        AES.IV = System.Text.Encoding.UTF8.GetBytes(iv);        // 初期化ベクトル(公開)
        AES.Key = System.Text.Encoding.UTF8.GetBytes(key);      // 共有キー(非公開)
        AES.Padding = System.Security.Cryptography.PaddingMode.PKCS7;
        byte[] output = AES.CreateEncryptor().TransformFinalBlock(input, 0, input.Length);

        // BASE64
        return System.Convert.ToBase64String(output);
    }


    //暗号化
    public static Dictionary<string, string> addAESEncordString(string push_txt = "")
    { 
        // IV(公開)
        // ※16桁のランダムな英数字を生成
        string iv = Guid.NewGuid().ToString("N").Substring(0, 16);
        Debug.Log("[EncryptionManager]addAESEncordString"+" iv:"+iv);

        Dictionary<string, string> t = new Dictionary<string, string>();
        t.Add("text", AES128_Encode(push_txt, AES_KEY, iv));
        t.Add("iv", iv);

        return t;
    }
}

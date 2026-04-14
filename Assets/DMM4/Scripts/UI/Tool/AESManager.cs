using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Security.Cryptography;
using System.Text;
using System;

public class AESManager : MonoBehaviour
{
    private const string AES_PW = "RkBixyx5";
    private const string AES_KEY = "zNck9u3Y";

    /// <summary>
    /// AES暗号化
    /// </summary>
    public static byte[] AESEncord(byte[] src)
    {
        try
        {
            RijndaelManaged rijndael = new RijndaelManaged();
            rijndael.KeySize = 128;
            rijndael.BlockSize = 128;

            // パスワードから共有キーと初期化ベクターを作成
            string pw = AES_PW;
            string salt = AES_KEY;

            byte[] bSalt = Encoding.UTF8.GetBytes(salt);
            Rfc2898DeriveBytes deriveBytes = new Rfc2898DeriveBytes(pw, bSalt);
            deriveBytes.IterationCount = 1000;        // 反復回数

            rijndael.Key = deriveBytes.GetBytes(rijndael.KeySize / 8);
            rijndael.IV = deriveBytes.GetBytes(rijndael.BlockSize / 8);

            // 暗号化
            ICryptoTransform encryptor = rijndael.CreateEncryptor();
            byte[] encrypted = encryptor.TransformFinalBlock(src, 0, src.Length);

            encryptor.Dispose();

            DebugLogger.Log("AESEncord success");
            return encrypted;
        }
        catch (Exception e)
        {
            //失敗した場合はそのまま返すことにする
            DebugLogger.Log("AESEncord miss");
            return src;
        }
    }


    /// <summary>
    /// AES復号化
    /// </summary>
    public static byte[] AESDecord(byte[] src)
    {
        try
        {
            RijndaelManaged rijndael = new RijndaelManaged();
            rijndael.KeySize = 128;
            rijndael.BlockSize = 128;

            // パスワードから共有キーと初期化ベクターを作成
            string pw = AES_PW;
            string salt = AES_KEY;

            byte[] bSalt = Encoding.UTF8.GetBytes(salt);
            Rfc2898DeriveBytes deriveBytes = new Rfc2898DeriveBytes(pw, bSalt);
            deriveBytes.IterationCount = 1000;        // 反復回数

            rijndael.Key = deriveBytes.GetBytes(rijndael.KeySize / 8);
            rijndael.IV = deriveBytes.GetBytes(rijndael.BlockSize / 8);

            // 復号化
            ICryptoTransform decryptor = rijndael.CreateDecryptor();
            byte[] plain = decryptor.TransformFinalBlock(src, 0, src.Length);

            decryptor.Dispose();

            DebugLogger.Log("AESDecord success");
            return plain;
        }
        catch (Exception e)
        {
            //失敗した場合はそのまま返すことにする
            DebugLogger.Log("AESDecord miss");
            return src;
        }
    }

}

using UnityEngine;
using UnityEditor;

public class CustomMenu : EditorWindow
{

    [MenuItem("DMM4/CustomButton", false, 1)]
    private static void Init()
    {
        GetWindow<CustomMenu>().Show();
    }

    private void OnGUI()
    {
        if (GUILayout.Button("AddressableBinデータ(Android/WebGL/Windows)", GUILayout.Height(30f)))
        {
            OpenDirAddressableBin();
        }
        if (GUILayout.Button("AddrressableServerData", GUILayout.Height(30f)))
        {
            OpenDirAddrressableServerData();
        }
        if (GUILayout.Button("Documentフォルダ", GUILayout.Height(30f)))
        {
            OpenDirDoc();
        }
        if (GUILayout.Button("Tempフォルダ", GUILayout.Height(30f)))
        {
            OpenDirTemp();
        }
    }
    void OpenDirDoc()
    {
        string openPath = Application.persistentDataPath;
        openPath = openPath.Replace('/', '\\');
        Debug.Log("openPath:" + openPath);
        System.Diagnostics.Process.Start("explorer.exe", openPath);
    }
    void OpenDirTemp()
    {
        string openPath = Application.temporaryCachePath;
        openPath = openPath.Replace('/', '\\');
        Debug.Log("openPath:" + openPath);
        System.Diagnostics.Process.Start("explorer.exe", openPath);
    }
    void OpenDirAddrressableServerData()
    {
        string openPath = Application.dataPath + "/../ServerData";
        openPath = openPath.Replace('/', '\\');
        Debug.Log("openPath:" + openPath);
        System.Diagnostics.Process.Start("explorer.exe", openPath);
    }
    void OpenDirAddressableBin()
    {
        string openPath = Application.dataPath + "/AddressableAssetsData";
        openPath = openPath.Replace('/', '\\');
        Debug.Log("openPath:" + openPath);
        System.Diagnostics.Process.Start("explorer.exe", openPath);
    }

}
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ManagerSceneLoader : MonoBehaviour
{
    public static ManagerSceneLoader Instance { get; private set; }


    private static bool Loaded { get; set; }

    void Awake()
    {
        if (Loaded) return;

        Loaded = true;

        Instance = this;

        if (GameObject.Find("ScreenCanvasManager") == null)
        {
            SceneManager.LoadScene("ManagerScene", LoadSceneMode.Additive);
        }
    }
}
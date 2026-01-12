using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneChange : MonoBehaviour
{
    public void nextScene()
    {
        SceneManager.LoadScene(1);
    }
    public void prevScene()
    {
        SceneManager.LoadScene(0);
    }
}

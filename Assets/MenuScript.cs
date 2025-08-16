using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuScript : MonoBehaviour
{
    
    public void level01()
    {
        SceneManager.LoadScene("Level01");
    }

    public void LevelMenu()
    {
        SceneManager.LoadScene("LevelMenu");
    }

    public void Quit()
    {
        Debug.Log("Game Quit!");
        Application.Quit();
    }
}

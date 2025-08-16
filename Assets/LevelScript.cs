using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelScript : MonoBehaviour
{
    public void Level01()
    {
        SceneManager.LoadScene("Level01");
    }
    public void Level02() 
    {
        SceneManager.LoadScene("Level02");
    }

    public void MainMenu() 
    {
        SceneManager.LoadScene("MainMenu");
    }

}

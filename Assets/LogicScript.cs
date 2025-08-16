using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LogicScript : MonoBehaviour
{
    [SerializeField] private Text Score;
    [SerializeField] private GameObject gameoverscreen;
    private float score = 0f;
    private int CurrentScore;
    void Start()
    {
        // Lock the framerate to 60 fps
        Application.targetFrameRate = 60;
    }

    public void restartgame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void MainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }
    public void addtoScore()
    {
        score += Time.deltaTime;
        CurrentScore = Mathf.RoundToInt(score);
        Score.text = CurrentScore.ToString();
    }

    public void gameover() 
    { 
        gameoverscreen.SetActive(true);
    }
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public List <GameObject> targets;

    private float spawnRate = 1.0f;
    
    public TextMeshProUGUI scoreText;
    private int score;
    
    private int lives;
    public TextMeshProUGUI livesText;
    
    public TextMeshProUGUI gameover;
    public bool IsGameActive;
    public Button restartButton;
    
    public GameObject Title;
    
    public GameObject pausescreen;
    private bool pause;

    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
    
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void StartGame(int difficulty)
    {
        spawnRate/= difficulty;
        Title.SetActive(false);
        score = 0;
        IsGameActive = true;
        StartCoroutine(SpawnTarget());
        UpdateScore(0);

        lives = 0;
        UpdateLives(3);

    }

    private void PauseGame()
    {
        if (!pause)
        {
            pause = true;
            pausescreen.SetActive(true);
            Time.timeScale = 0;
        }
        else
        {
            pause = false;
            pausescreen.SetActive(false);
            Time.timeScale = 1;
        }
    }

    public void GameOver()
    {
        IsGameActive = false;
        gameover.gameObject.SetActive(true);
        restartButton.gameObject.SetActive(true);
    }

    public void UpdateLives(int livestoclear)
    {
        lives += livestoclear;
        livesText.text = "Lives:" + lives;
        if (lives <=0)
        {
            GameOver();
        }
    }

    public void UpdateScore(int scoreToAdd)
    {
        score += scoreToAdd;
        scoreText.text = "Score:" + score;
    }

    IEnumerator SpawnTarget()
    {
        while (IsGameActive)
        {
            yield return new WaitForSeconds(spawnRate);
            int randomIndex = Random.Range(0, targets.Count);
            Instantiate(targets[randomIndex]);
            
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.P))
        {
            PauseGame();
        }
    }
}

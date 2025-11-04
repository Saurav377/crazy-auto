using UnityEngine;
using TMPro; // Make sure TextMeshPro is included
using System.Collections;
using UnityEngine.SceneManagement;

public class MoneyManager : MonoBehaviour
{
    public int currentBalance = 0; // Stores current money
    public TextMeshProUGUI moneyText, timerText; // Assign in Inspector
    public float timer=30f;
    public bool gameOver;
    public GameObject auto, gameOverText, mainCamera,gameOverCamera;
    public bool gameplay = true;
    AudioSource music;
    bool mute,pause;
    public GameObject pauseMenu;

    void Start()
    {
        UpdateMoneyDisplay();
        music = GetComponent<AudioSource>();
    }

    void Update()
    {
        if (timer > 0)
        {
            if (gameplay)
            {
                timer -= Time.deltaTime;
                timerText.text = ((int)timer).ToString();
            }
        }
        else
        {
            if(!gameOver)
            {
                gameOver = true;
                Debug.Log("Game Over");
                StartCoroutine(GameOver());
            }
        }
        if(Input.GetKeyDown(KeyCode.M))
        {
            if (!mute)
            {
                mute = true;
                music.volume = 0;
            }
            else
            {
                mute = false;
                music.volume = 0.5f;
            }
        }
        if(Input.GetKeyDown(KeyCode.Escape))
        {
            if (!pause)
            {
                pause = true;
                Time.timeScale = 0;
                pauseMenu.SetActive(true);
            }
            else
            {
                pause = false;
                Time.timeScale = 1;
                pauseMenu.SetActive(false);
            }
        }
    }

    public void IncreaseMoney(int amount)
    {
        currentBalance += amount;
        UpdateMoneyDisplay();
    }

    public void DecreaseMoney(int amount)
    {
        currentBalance -= amount;
        UpdateMoneyDisplay();
    }

    private void UpdateMoneyDisplay()
    {
        if (moneyText != null)
        {
            moneyText.text = currentBalance.ToString();
        }
    }

    public void IncreaseTime(float increase)
    {
        timer += increase;
    }

    IEnumerator GameOver()
    {
        auto.GetComponent<Rigidbody>().isKinematic = true;
        auto.GetComponent<AutoRickshawScript>().enabled = false;
        mainCamera.SetActive(false);
        gameOverCamera.SetActive(true);
        gameOverText.SetActive(true);
        yield return new WaitForSeconds(5f);
        SceneManager.LoadScene("Game");
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}

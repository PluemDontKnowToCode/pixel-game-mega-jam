using System.Collections;
using UnityEditor.Rendering.LookDev;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
using JetBrains.Annotations;
using UnityEngine.InputSystem;
using Unity.VectorGraphics;

public class GameManager : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //Hello world
        //ลาบอีสาน
        Debug.Log("Welcome to my game!");
        if (pausePanel != null)
        {
            pausePanel.SetActive(false);
        }
        isPaused = false;
        Time.timeScale = 1f;
        if (fadeOnStart == true)
        {
            fadePanel.alpha = 1f;
            fadePanel.blocksRaycasts = true;

            StartCoroutine(FadeIn());
        }
        else
        {
            fadePanel.alpha = 0f;
            fadePanel.blocksRaycasts = false;
        }


    }

    // Update is called once per frame
    void Update()
    {
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            if (SceneManager.GetActiveScene().name == "GameScene" && isTransitioning == false)
            {
                if (isPaused == false)
                {
                    PauseGame();
                }
                else
                {
                    ResumeGame();
                }
            }
        }

        //ระบบทดสอบเเพ้ชนะ นะครับ ใช้ลองซีน
        if (Keyboard.current.wKey.wasPressedThisFrame)
        {
            WinGame();
        }
        else if (Keyboard.current.gKey.wasPressedThisFrame)
        {
            LoseGame();
        }
    }

    public CanvasGroup fadePanel;
    public float fadeDuration = 1f;
    public bool fadeOnStart = true;
    private bool isTransitioning = false;

    public GameObject pausePanel;
    private bool isPaused = false;

    public void PlayGame()
    {
        if (isTransitioning == false)
        {
            isTransitioning = true;
            StartCoroutine(FadeOut("GameScene"));
        }


    }

    public void WinGame()
    {
        if (isTransitioning == false)
            isTransitioning = true;
        StartCoroutine(FadeOut("WinScene"));
    }

    public void LoseGame()
    {
        if (isTransitioning == false)
            isTransitioning = true;
        StartCoroutine(FadeOut("LoseScene"));
    }

    public void BackToMenu()
    {
        if (isTransitioning == false)
        {
            isTransitioning = true;
            StartCoroutine(FadeOut("MainMenu"));

        }
    }

    IEnumerator FadeOut(string sceneName)
    {
        yield return
             StartCoroutine(FadeToBlack());
        Time.timeScale = 1f;
        SceneManager.LoadScene(sceneName);
    }

    IEnumerator FadeAndQuit()
    {
        yield return StartCoroutine(FadeToBlack());

        Time.timeScale = 1f;
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    IEnumerator FadeToBlack()
    {
        fadePanel.blocksRaycasts = true;

        while (fadePanel.alpha < 1f)
        {
            fadePanel.alpha += Time.unscaledDeltaTime / Mathf.Max(fadeDuration, 0.01f);
            yield return null;
        }
        fadePanel.alpha = 1f;
       
    }

    IEnumerator FadeIn()
    {
        fadePanel.blocksRaycasts = true;

        while (fadePanel.alpha > 0f)
        {
            fadePanel.alpha -= Time.unscaledDeltaTime / Mathf.Max(fadeDuration, 0.01f);
            yield return null;
        }
        fadePanel.alpha = 0f;
        fadePanel.blocksRaycasts = false;
    }
    public void OpenSettings()
    {
        Debug.Log("Settings");
    }

    public void ExitGame()
    {
        Debug.Log("ออกเกมเเล้ว");
        if (isTransitioning == false)
        {
            isTransitioning = true;
            StartCoroutine(FadeAndQuit());
        }
    }

    public void PauseGame()
    {
        pausePanel.SetActive(true);
        Time.timeScale = 0f;
        isPaused = true;
    }

    public void ResumeGame()
    {
        pausePanel.SetActive(false);
        Time.timeScale = 1f;
        isPaused = false; 
    }

}


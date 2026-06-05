using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MenuManager  : MonoBehaviour
{
    public static MenuManager Instance;

    void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
        LevelProgress.SetCurrentLevel(1);
        PlayerPrefs.SetInt("HighestLevelUnlocked", 1);
    }

    //[SerializeField] private GameObject pauseMenu;

    public SceneTransitionManager sceneManager;
    public GameObject nextLevelButton;
    public GameObject previousLevelButton;
    public GameObject soundBtn;
    public GameObject poinFinish;

    public bool isPaused = false;
    public bool canPause = false;


    public bool canClickGame = true;


    private void Update()
    {
        Inputs();
    }


    public void Pause()
    {
        Time.timeScale = 0f;
        canClickGame = false; 
    }

    public void Resume()
    {
        Time.timeScale = 1f;
        canClickGame = true; 

    }

    private void Inputs()
    {
        if (!canPause) return;

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (!isPaused)
            {
                PauseMenus(true);
                Pause();
            }
            else
            {
                PauseMenus(false);
                Resume();
            }
        }
    }

    public void SetCanPause(bool check)
    {
        canPause = check;
    }


    public void DieukienBatButton()
    {
        int level = LevelProgress.GetCurrentLevel();
        Debug.Log(level);
        previousLevelButton.SetActive(level > 1);
        nextLevelButton.SetActive(level < LevelProgress.GetUnlockedLevel());
    }

    public void PlayGame()
    {
        sceneManager.RequestMapTransition(-1);
    }

    public void NextLevel()
    {
        SetCanPause(false);

        int level = LevelProgress.GetCurrentLevel();
        LevelProgress.SetCurrentLevel(level + 1);
        sceneManager.RequestMapTransition(-1);
        DieukienBatButton();

        if (soundBtn.activeSelf)
        {
            PauseMenus(false);
            SetMusicAndRestart(false);
        }
        this.SetPointFinish(false);
    }

    public void PreviousLevel()
    {
        SetCanPause(false);

        int level = LevelProgress.GetCurrentLevel();
        LevelProgress.SetCurrentLevel(level - 1);

        sceneManager.RequestMapTransition(1);
        DieukienBatButton();

        if (soundBtn.activeSelf)
        {
            PauseMenus(false);
            SetMusicAndRestart(false);
        }
        this.SetPointFinish(false);
    }

    public void FinishGame()
    {
        if (isPaused) return;

        int level = LevelProgress.GetCurrentLevel();
        LevelProgress.SetCurrentLevel(level + 1);
        LevelProgress.UnlockLevel(level + 1);

        sceneManager.RequestMapTransition(-1);
        poinFinish.SetActive(false);
    }

    private void SetMusicAndRestart(bool check)
    {
        soundBtn.SetActive(check);
    }

    public void SetNextButtonAndPreviousButton(bool check)
    {
        if (check)
            DieukienBatButton();
        else
        {
            previousLevelButton.SetActive(false);
            nextLevelButton.SetActive(false);
        }
    }

    public void PauseMenus(bool check)
    {
        if (check)
        {
            SetMusicAndRestart(true);
            SetNextButtonAndPreviousButton(true);
            isPaused = true;
            Time.timeScale = 0f;
            canClickGame = false;
        }
        else
        {
            SetMusicAndRestart(false);
            SetNextButtonAndPreviousButton(false);
            isPaused = false;
            Time.timeScale = 1f;
            canClickGame = true;
        }
    }

    public void SetPointFinish(bool check)
    {
        poinFinish.SetActive(check);
    }
    public void Music()
    {
        Debug.Log("Mussic");
    }
    public void Replay()
    {

        if (isPaused)
            PauseMenus(false);

 
        Time.timeScale = 1f;
        canClickGame = true;
        isPaused = false;

        SetCanPause(false);
        SetPointFinish(false);
        SetMusicAndRestart(false);

        sceneManager.ReplayScene();
    }
}

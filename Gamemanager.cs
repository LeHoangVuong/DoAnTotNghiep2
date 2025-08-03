using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Gamemanager : MonoBehaviour
{
    [SerializeField] GameObject gameover;
    [SerializeField] GameObject pausepanel;
    [SerializeField] Button menubutton;
    [SerializeField] Button restart;
    [SerializeField] GameObject winPanel;
    [SerializeField] GameObject settingsPanel;
    private bool gamerunning =true;
    private bool ispaused = false;
    public static Gamemanager instance;
    private void Awake()
    {
        if (instance == null)
            instance = this;
    }
    private void Start()
    {
        menubutton.onClick.AddListener(BackToMenu);
        restart.onClick.AddListener(restartgame);
        Time.timeScale = 1f;
        if (pausepanel != null)
            pausepanel.SetActive(false);
    }
    private void Update()
    {
        if (gamerunning && Input.GetKeyDown(KeyCode.Escape))
        {
            pausegame();
        }
    }
    public void OpenSettings()
    {
        if (settingsPanel != null)
        {
            settingsPanel.SetActive(true);
            pausepanel.SetActive(false);
            Time.timeScale = 0f;
        }
    }

    public void CloseSettingsAndResume()
    {
        if (settingsPanel != null)
        {
            settingsPanel.SetActive(false);
            Time.timeScale = 1f;
        }
    }
    public void BackToMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("Menu");
    }
    void pausegame()
    {
        ispaused = !ispaused;
        if (pausepanel != null)
            pausepanel.SetActive(ispaused);
        Time.timeScale = ispaused ? 0f : 1f;
    }
    public void restartgame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("SampleScene");
    }
    public bool Gamerunning()
    {
        return gamerunning;
    }
    public void Gameover()
    {
        gamerunning = false;
        gameover.SetActive(true);
        audiomanager.Instance.PlayGameOver();
        Time.timeScale = 0f;
    }
    public void winpanel()
    {
        winPanel.SetActive(true);
    }
}

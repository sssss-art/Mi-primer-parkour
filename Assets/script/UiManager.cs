using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class UiManager : MonoBehaviour
{
    public static UiManager Inst;

    public TextMeshProUGUI TimeCounterGameplay;
    public TextMeshProUGUI TimeCounterWin;
    private float TimeSeconds;
    private int TimeMinutes;

    public Button RetryButtom;
    public Button MainMenuButtomPause;
    public Button MainMenuButtom;
    public Button ContinueButtom;

    private bool Win;
    public bool Pause;

    public GameObject WinScreen;
    public GameObject PauseScreen;

    void Awake()
    {
        Inst = this;

        RetryButtom.onClick.AddListener(() =>
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        });

        MainMenuButtom.onClick.AddListener(() => 
        {
            SceneManager.LoadScene(0);

        });

        MainMenuButtomPause.onClick.AddListener(() =>
        {
            SceneManager.LoadScene(0);

        });


        ContinueButtom.onClick.AddListener(() => 
       {
            Pause = false;
           PauseScreen.SetActive(false);
           TimeCounterGameplay.gameObject.SetActive(true);
              Cursor.lockState = CursorLockMode.Locked;
              Cursor.visible = false;
       });
     }

    public void ShowWinScreen()
    {
        WinScreen.SetActive(true);
        Win = true;
        TimeCounterWin.text = "tiempo : " + TimeMinutes + ":" + Mathf.Ceil(TimeSeconds);
        TimeCounterGameplay.gameObject.SetActive(false);
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void ShowPauseScreen()
    {
        PauseScreen.SetActive(true);
        Cursor.lockState = CursorLockMode.None;
        TimeCounterGameplay.gameObject.SetActive(false);
        Cursor.visible = true;
        Pause = true;
    }

    void Update()
    {
        if (!Win &&  !Pause)
        {
            TimeSeconds += Time.deltaTime;

             if (TimeSeconds >= 59)
             {
                  TimeMinutes++;
                  TimeSeconds = 0;
             }

                TimeCounterGameplay.text = "Tiempo: " + TimeMinutes + ":" + Mathf.Ceil(TimeSeconds);
        }
       
    }
}

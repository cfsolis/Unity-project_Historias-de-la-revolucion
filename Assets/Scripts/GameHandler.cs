
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;
using UnityEngine.Audio;

public class GameHandler : MonoBehaviour
{
    public static int avance = 3;

    public static int playerStat1;

    public static int heroico = 0;

    public static bool GameisPaused = false;

    public GameObject Intro;

    public static float volumeLevel = 1.0f;
    private Slider sliderVolumeCtrl;

    //void Awake()
    //{

    //}

    void Start()
    {

    }

    //void Update()
    //{
    //    if (Input.GetKeyDown(KeyCode.Escape))
    //    {
    //        if (GameisPaused) { Resume(); }
    //        else { Pause(); }
    //    }

    //}

    //public void Pause()
    //{
    //    pauseMenuUI.SetActive(true);
    //    Time.timeScale = 0f;
    //    GameisPaused = true;
    //}

    //public void Resume()
    //{
    //    pauseMenuUI.SetActive(false);
    //    Time.timeScale = 1f;
    //    GameisPaused = false;
    //}

    public void SetLevel(float sliderValue)
    {
        //mixer.SetFloat("MusicVolume", Mathf.Log10(sliderValue) * 20);
        volumeLevel = sliderValue;
    }


    public void StartGame()
    {
        SceneManager.LoadScene(1);
    }

    public void OpenCredits()
    {
        SceneManager.LoadScene("Logros");
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
        // Please also reset all static variables here, for new games!
    }

    public void QuitGame()
    {
        SceneManager.LoadScene(0);
        /*
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
                Application.Quit();
#endif
        */
    } 
    
    public void CargarEscena(string nombre)
    {
        Debug.Log("Cargando escena: " + nombre);
        SceneManager.LoadScene(nombre);
    }

    public void setprogreso(int progreso)
    {
        avance = progreso;
    }

}

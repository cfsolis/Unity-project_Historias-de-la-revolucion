using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuPausa : MonoBehaviour
{
    public static bool JuegoPausado = false;
    public GameObject UI;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        UI.SetActive(false);
        JuegoPausado = false;
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (JuegoPausado) { Resumir(); }
            else { Pausar(); }
        }
    }

    public void Pausar()
    {
        UI.SetActive(true);
        Time.timeScale = 0f;
        JuegoPausado = true;
    }

    public void Resumir()
    {
        UI.SetActive(false);
        Time.timeScale = 1f;
        JuegoPausado = false;
    }

    public void Salir()
    {
        SceneManager.LoadScene("MainMenu");
    }
}

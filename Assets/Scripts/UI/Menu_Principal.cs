using DG.Tweening;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Menu_Principal : MonoBehaviour
{
    // [SerializeField] private GameObject principalUI; // UI del menu principal
    [SerializeField] private GameObject[] UIs;
    [SerializeField] private CanvasGroup fadePanel; // Fade para transiciones

    [SerializeField] private AudioSource backgroundMusic;

    [System.Serializable]
    public class InfoHistoria // Descripcion e imagen de cada historias, asignar en Inspector
    {
        [TextArea(3, 10)]
        public string descripcion;        
    }
    public InfoHistoria[] historias; // Asignas esto desde el Inspector
    public TMP_Text descripcionText; // Campo de texto para descripcion

    private int historiaSeleccionadaID = -1; // int para saber que historia se ha seleccionado

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    public void MostrarInfo(int id)
    {
        if (id >= 0 && id < historias.Length)
        {
            historiaSeleccionadaID = id;
            descripcionText.text = historias[id].descripcion;            
        }
        else
        {
            Debug.LogWarning("ID fuera de rango en MostrarInfoPersonaje");
        }
    }

    public void SeleccionarHistoria(int id)
    {
        historiaSeleccionadaID = id;
        MostrarInfo(id);
    }

    public void ComenzarHistoriaSeleccionada()
    {
        if (historiaSeleccionadaID != -1)
        {

            fadePanel.alpha = 0f;
            fadePanel.gameObject.SetActive(true);

            Sequence s = DOTween.Sequence();
            s.Append(fadePanel.DOFade(1f, 1f));
            s.Join(backgroundMusic.DOFade(0f, 1.0f));
            s.AppendInterval(1f);
            s.AppendCallback(() =>
            {
                switch (historiaSeleccionadaID)
                {
                    case 0:
                        SceneManager.LoadScene("01_Juego");
                        break;

                    case 1:
                        SceneManager.LoadScene("02_Juego");
                        break;

                    case 2:
                        SceneManager.LoadScene("03_Juego");
                        break;

                    case 3:
                        SceneManager.LoadScene("04_Intro");
                        break;

                    case 4:
                        SceneManager.LoadScene("05_Intro");
                        break;
                }
                
            });

        }
    }

    public void aMenu(GameObject TargetMenu)
    {
        fadePanel.alpha = 0f;
        fadePanel.gameObject.SetActive(true);

        Sequence s = DOTween.Sequence();
        s.Append(fadePanel.DOFade(1f, 1f));
        s.AppendInterval(1f);
        s.AppendCallback(() =>
        {
            foreach (GameObject MenuUi in UIs)
            {
                MenuUi.gameObject.SetActive(false);
            }
            TargetMenu.SetActive(true);
        });
        s.Append(fadePanel.DOFade(0f, 1f));
        s.AppendCallback(() =>
        {
            fadePanel.gameObject.SetActive(false);
        });
    }

    public void Salir()
    {
        Debug.Log("El jugador ha intentado salir del juego.");

        // Esta parte del código SOLO se ejecutará si estás en el Editor de Unity
#if UNITY_EDITOR
        EditorApplication.isPlaying = false;
#endif

        // Esta parte del código SOLO se ejecutará en el juego compilado (PC, Mac, etc.)
        Application.Quit();
    }

}

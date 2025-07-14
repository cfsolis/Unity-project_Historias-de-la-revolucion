using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;
using DG.Tweening;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;

public abstract class GuionBase : MonoBehaviour
{
    //########## Referencias a la UI de dialogo ##########//
    public TMP_Text CharName; //Texto de nombre
    public TMP_Text CharSpeech; //Texto de dialogo
    public GameObject[] Opciones; //Botones de menu de opciones
    // public GameObject nextButton; //Boton siguiente (QUITAR)
    public GameObject NameBox; //Cuadro para el nombre
    public GameObject UIDialogo; //Interfaz de dialogo entera

    //############## Graficos ###############//


    //########## Variables para funcionalidad ##########//
    public int indiceGuion; //Indice para el guion
    private bool escribiendo = false; //Esta en en animacion de escribir?
    protected bool permitirAvance = false; //Variable para restringir la navegacion en menu y animaciones

    public GameObject[] activables;

    public GameObject[] SubEscenas;

    public GameObject fadepanel;

    public GameHandler gameHandler;

    public AchievementRenderer logros;
   
    protected virtual void Start() //Inicializar la escena
    {
        foreach (GameObject Opcion in Opciones)
        {
            Opcion.SetActive(false);
        }
        NameBox.SetActive(false);
        UIDialogo.SetActive(false);
        UIDialogo.GetComponent<CanvasGroup>().alpha = 0.0f;

        SubEscena(0);

    } // Fin de Start

    void Update()
    {
        // Detectar input para avanzar (Espacio click o enter)
        if (permitirAvance && (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Return)))
        {
            AvanzarDialogo();
        }

    } // Fin de Update

    public void ComenzarDialogo(int id)
    {
        indiceGuion = id;
        UIDialogo.SetActive(true);
        UIDialogo.GetComponent<CanvasGroup>().DOFade(1f, 1f);
        Guion();
        permitirAvance = true;
    }

    public void AvanzarDialogo()
    {
        if (escribiendo)
        {
            escribiendo = false;
        }
        else if (permitirAvance)
        {
            Guion();
        }
    }

    public void FinDialogo()
    {
        permitirAvance = false;
        Sequence seq = DOTween.Sequence();
        seq.Append(UIDialogo.GetComponent<CanvasGroup>().DOFade(0f, 1f));
        seq.AppendCallback(() =>
        {
            UIDialogo.SetActive(false);
        });
    }

    public abstract void Guion(); //Metodo donde iran los guiones

    protected void Menu(params (int id, string text)[] opciones) //Metodo usado para generar menus del guion
    {
        //No se permite next al ser una eleccion
        // nextButton.SetActive(false);
        permitirAvance = false;
        for (int i = 0; i < opciones.Length; i++)
        {
            Opciones[i].SetActive(true);
            Opciones[i].GetComponentInChildren<TMP_Text>().text = opciones[i].text;

            int opcionId = opciones[i].id; // Guarda la ID localmente

            // Remueve listeners anteriores para evitar duplicaciones
            Opciones[i].GetComponent<Button>().onClick.RemoveAllListeners();

            // Agrega el evento al botón con la ID correcta
            Opciones[i].GetComponent<Button>().onClick.AddListener(() => seleccionarOpcion(opcionId));
        }
    }

    private void seleccionarOpcion(int id) //Una vez que el usuario elige una opcion del menu
    {
        indiceGuion = id;
        foreach (GameObject Option in Opciones)
        {
            Option.SetActive(false);
        }
        permitirAvance = true;
        // nextButton.SetActive(true);
        Guion();
    }

    protected void Display(string name, string texto) //Metodo para mostrar dialogos del guion
    {
        if (name != "")
        {
            NameBox.SetActive(true);
            CharName.text = name;
        }
        else
        {
            NameBox.SetActive(false);
        }

        CharSpeech.text = texto;

    }

    public void SubEscena(int indice)
    {
        CharName.gameObject.SetActive(false);
        CharSpeech.gameObject.SetActive(false);

        fadepanel.SetActive(true);

        Sequence seq = DOTween.Sequence();

        seq.Append(fadepanel.GetComponent<Image>().DOFade(1f, 1f));
        seq.AppendCallback(() =>
        {
            foreach (GameObject subescena in SubEscenas)
            {
                subescena.SetActive(false);
            }

            SubEscenas[indice].SetActive(true);
        });
        seq.Append(fadepanel.GetComponent<Image>().DOFade(0f, 1f));
        seq.AppendCallback(() =>
        {
            CharName.gameObject.SetActive(true);
            CharSpeech.gameObject.SetActive(true);
            fadepanel.SetActive(false);
        });
    }

    protected void endit(string escena)
    {
        fadepanel.SetActive(true);
        Sequence seq = DOTween.Sequence();
        seq.Append(fadepanel.GetComponent<Image>().DOFade(1f, 3f));
        seq.AppendInterval(2f);
        seq.AppendCallback(() =>
        {
            SceneManager.LoadScene(escena);
        });
    }
}

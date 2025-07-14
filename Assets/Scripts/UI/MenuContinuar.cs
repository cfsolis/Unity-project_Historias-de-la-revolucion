using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class MenuContinuar : MonoBehaviour
{
    public GameObject BotonContinuar; // Boton en menu principal, desactivar si no hay progreso
    public GameObject UI; // UI de menu de continuar
    public GameHandler GameHandler; // Referencia al script que contiene el progreso
    public Button[] botonesCaps; // Lista de los botones de capitulos

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        UI.SetActive(false);
        foreach(Button boton in botonesCaps)
        {
            boton.interactable = false;
        }

        leerAvance();
    }

    public void Mostrar()
    {
        UI.SetActive(true);
    }

    public void Ocultar()
    {
        UI.SetActive(false);
    }

    private void leerAvance()
    {
        int avance = GameHandler.avance;

        if (avance == 0)
        {
            BotonContinuar.SetActive(false);
        } else
        {
            for (int i = 0; i < avance; i++)
            {
                botonesCaps[i].interactable = true;
                botonesCaps[i+1].interactable = true;
            }
        }
    }
}

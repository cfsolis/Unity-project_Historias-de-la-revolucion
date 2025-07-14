using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class InfoBoxManager : MonoBehaviour
{
    [System.Serializable]
    public class InfoHistoria
    {
        [TextArea(3, 10)]
        public string descripcion;
        // public Sprite imagen;
    }

    public InfoHistoria[] historias; // Asignas esto desde el Inspector
    public TMP_Text descripcionText;
    private int historiaSeleccionadaID = -1;
    // public Image imagenDisplay;

    public void MostrarInfo(int id)
    {
        if (id >= 0 && id < historias.Length)
        {
            historiaSeleccionadaID = id;
            descripcionText.text = historias[id].descripcion;
            // imagenDisplay.sprite = historias[id].imagen;
        }
        else
        {
            Debug.LogWarning("ID fuera de rango en MostrarInfoPersonaje");
        }
    }

    public void ComenzarHistoriaSeleccionada()
    {
        switch (historiaSeleccionadaID)
        {
            case 0:
                SceneManager.LoadScene("01_Intro"); // nombre real de tu escena
                break;
            case 1:
                SceneManager.LoadScene("02_Intro");
                break;
            case 2:
                SceneManager.LoadScene("03_Intro");
                break;
            default:
                Debug.LogWarning("No has seleccionado ninguna historia.");
                break;
        }
    }
}

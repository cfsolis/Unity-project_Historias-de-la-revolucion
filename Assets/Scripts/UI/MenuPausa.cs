using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class MenuPausa : MonoBehaviour
{
    public static bool JuegoPausado = false;

    [SerializeField] private GameObject UI;
    [SerializeField] private RectTransform poppableUI;
    [SerializeField] private CanvasGroup fadeableUI;
    [SerializeField] private Image fadePanel;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        UI.SetActive(false);
        JuegoPausado = false;
    }

    // Update is called once per frame
    void Update()
    {

    }

    public void Pausar()
    {
        if (JuegoPausado)
        {
            Resumir();
        }
        else
        {
            cinematicIN();
            // Time.timeScale = 0f;
            JuegoPausado = true;
        }
    }

    public void Resumir()
    {
        UI.SetActive(false);
        Time.timeScale = 1f;
        JuegoPausado = false;
    }

    public void Salir()
    {
        // 1. Nos aseguramos de que el panel esté activo pero sea totalmente transparente.
        fadePanel.gameObject.SetActive(true);
        fadePanel.color = new Color(fadePanel.color.r, fadePanel.color.g, fadePanel.color.b, 0f);

        // 2. Creamos una Secuencia para ejecutar las acciones en orden.
        Sequence mySequence = DOTween.Sequence();

        // 3. AÑADIMOS LA ANIMACIÓN: El panel se vuelve negro en 1 segundo.
        mySequence.Append(fadePanel.DOFade(1f, 3.0f));

        // 4. AÑADIMOS LA ESPERA: La secuencia espera medio segundo después de terminar la animación.
        mySequence.AppendInterval(1f);

        // 5. AÑADIMOS LA ACCIÓN FINAL: Se ejecuta el cambio de escena.
        mySequence.AppendCallback(() => {
            SceneManager.LoadScene("MainMenu");
        });
    }

    public void cinematicIN()
    {
        poppableUI.localScale = Vector3.zero;
        fadeableUI.alpha = 0f;

        UI.SetActive(true);

        Sequence anim = DOTween.Sequence();
        anim.Append(poppableUI.DOScale(Vector3.one, 0.6f).SetEase(Ease.OutBack));
        anim.Append(fadeableUI.DOFade(1f, 1f));
    }
}

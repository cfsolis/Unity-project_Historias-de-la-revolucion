using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class IntroCap3 : MonoBehaviour
{
    [SerializeField] TMP_Text texto;
    [SerializeField] Image[] imagenes; // Asigna aquí las imágenes que acompañarán a cada texto
    [SerializeField] Image fadePanel; // Panel negro para fundido
    [SerializeField] GameHandler gameHandler;

    void Start()
    {
        Animacion();
    }

    void Animacion()
    {
        Sequence seq = DOTween.Sequence();

        float tiempoEntreTextos = 6f;

        string[] textos = new string[]
        {
            "Octubre de 1911 – Ciudad de México",
            "Tomás había sido trasladado a la capital.",
            "Sin noticias de su madre ni de su hermano, solo podía esperar.",
            "Mientras tanto, el país vivía un momento histórico: por primera vez en décadas, se celebraban elecciones libres.",
            "Entre la agitada multitud, un joven periodista llamado Gabriel buscaba testigos y relatos de aquellos días de cambio.",
            "Pronto, sus caminos se cruzarían... y Gabriel se convertiría en un aliado inesperado en la búsqueda de un futuro mejor."
        };

        for (int i = 0; i < textos.Length; i++)
        {
            int index = i;

            if (i >= 0)
            {
                seq.AppendCallback(() =>
                {
                    if (index < imagenes.Length)
                    {
                        imagenes[index].gameObject.SetActive(true);
                        imagenes[index].DOFade(1f, 1f);
                        imagenes[index].transform.DOScale(1.05f, tiempoEntreTextos).SetEase(Ease.Linear);
                    }
                });
            }

            seq.AppendCallback(() =>
            {
                texto.text = textos[index];
            });

            seq.AppendInterval(tiempoEntreTextos);
        }

        // Fundido a negro
        seq.AppendCallback(() =>
        {
            texto.text = "";
        });
        seq.Append(fadePanel.DOFade(1f, 2f));
        seq.AppendInterval(2f);
        seq.AppendCallback(() =>
        {
            fin(); // <- Recuerda ajustar aquí
        });
    }

    public void fin()
    {
        DOTween.KillAll();
        gameHandler.CargarEscena("03_Elecciones");
    }
}


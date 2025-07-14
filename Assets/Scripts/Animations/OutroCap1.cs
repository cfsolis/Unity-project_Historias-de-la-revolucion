using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class OutroCap1 : MonoBehaviour
{
    [SerializeField] TMP_Text Texto;

    [SerializeField] Image[] imagenes; // Asigna aquí las imágenes que se irán mostrando
    [SerializeField] Image fadePanel; // Panel negro para fundido final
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
            "Aquel día, las tropas federales sofocaron la huelga con sangre y acero",
            "Muchos obreros perdieron la vida",
            "Otros, como Tomás, fueron detenidos",
            "Y mientras el silencio volvía a la plaza, una pregunta quedó flotando en el aire, sin respuesta...",
            "¿Dónde estás, Julián?"
        };

        for (int i = 0; i < textos.Length; i++)
        {
            int index = i;

            // Activar imagen y animar (excepto la primera que puede estar ya activa)
            if (i >= 0)
            {
                seq.AppendCallback(() =>
                {
                    imagenes[index].gameObject.SetActive(true);
                    imagenes[index].DOFade(1f, 1f);
                    imagenes[index].transform.DOScale(1.05f, tiempoEntreTextos).SetEase(Ease.Linear);
                });
            }

            // Mostrar texto
            seq.AppendCallback(() =>
            {
                Texto.text = textos[index];
            });

            seq.AppendInterval(tiempoEntreTextos);
        }

        // Fundido a negro y transición
        seq.AppendCallback(() =>
        {
            Texto.text = "";
        });
        seq.Append(fadePanel.DOFade(1f, 2f));
        seq.AppendInterval(2f);
        seq.AppendCallback(() =>
        {
            fin();
        });
    }

    public void fin()
    {
        DOTween.KillAll();
        gameHandler.CargarEscena("MainMenu");
    }
}


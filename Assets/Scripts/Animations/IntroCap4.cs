using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class IntroCap4 : MonoBehaviour
{
    [SerializeField] TMP_Text texto;
    [SerializeField] Image[] imagenes; // Asigna las imágenes que acompañarán cada texto
    [SerializeField] Image fadePanel; // Panel negro para fundido inicial o final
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
            "Febrero de 1913 — Ciudad de México",
            "Habían pasado poco más de dos años desde que Tomás y Julián llegaron a la capital.",
            "La ciudad les ofreció trabajo, amistades y, por un tiempo, la ilusión de un futuro mejor.",
            "Con Francisco I. Madero en la presidencia, México soñó con la democracia; pero pronto, las promesas se tornaron en desencanto.",
            "Rebeliones, traiciones y antiguas heridas abiertas fragmentaron al país: el Plan de Ayala en el sur, el levantamiento de Orozco en el norte.",
            "Aislado y rodeado de enemigos, el gobierno de Madero se debilitaba ante la mirada de todos.",
            "En las plazas, en las cantinas, en los cuarteles, corrían susurros de conspiraciones.",
            "Nadie lo sabía aún, pero la calma que envolvía la ciudad estaba a punto de romperse."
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
            fin(); // <- Ajustar nombre real de la escena
        });
    }

    public void fin()
    {
        DOTween.KillAll();
        gameHandler.CargarEscena("04_Decena");
    }
}


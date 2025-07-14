using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class OutroCap3 : MonoBehaviour
{
    [SerializeField] TMP_Text texto;
    [SerializeField] Image[] imagenes; // Asigna aquí las imágenes correspondientes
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
            "Madero ganó las elecciones de 1911 con un aplastante 99% de los votos.",
            "Gracias a la ayuda de Gabriel, Tomás fue liberado poco después.",
            "No tardó en reencontrarse con Julián, aunque el reencuentro fue amargo pues su madre ya no los esperaba en casa.",
            "Sin un hogar al cual regresar, los hermanos decidieron comenzar de nuevo en la Ciudad de México.",
            "Gabriel, ahora su aliado y amigo, seguiría formando parte de su historia.",
            "Por un instante, México pareció despertar de una larga pesadilla, aunque la sombra de los tiempos por venir aún permanecía oculta."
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
            fin(); // <- Acomódalo al nombre que siga
        });
    }

    public void fin()
    {
        DOTween.KillAll();
        gameHandler.CargarEscena("MainMenu");
    }
}


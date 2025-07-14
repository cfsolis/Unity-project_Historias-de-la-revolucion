using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class OutroCap2 : MonoBehaviour
{
    [SerializeField] TMP_Text texto;
    [SerializeField] Image[] imagenes; // Asigna aquí las imágenes correspondientes
    [SerializeField] Image fadePanel; // Panel negro para el fundido final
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
            "10 de mayo de 1911 - La batalla por Ciudad Juárez había terminado.",
            "Para Julián, la derrota fue amarga; había peleado con honor, pero las órdenes eran claras: rendirse era la única opción que quedaba.",
            "Pocos días después, los Tratados de Ciudad Juárez dieron fin al viejo régimen.",
            "Por fin, Porfirio Díaz anunció su renuncia, dejando la presidencia en manos de un interino.",
            "Con la guerra en pausa, Julián emprendió el largo camino de regreso a su hogar.",
            "Pero cuando llegó, encontró solo silencio.",
            "Su madre había muerto en su ausencia, y Tomás... Tomás había desaparecido.",
            "Sin dudarlo, Julián partió de nuevo, decidido a encontrarlo, sin importar lo que le costara."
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

        // Fundido final
        seq.AppendCallback(() =>
        {
            texto.text = "";
        });
        seq.Append(fadePanel.DOFade(1f, 2f));
        seq.AppendInterval(2f);
        seq.AppendCallback(() =>
        {
            fin(); // <- Acordarte de cambiar esto
        });
    }

    public void fin()
    {
        DOTween.KillAll();
        gameHandler.CargarEscena("MainMenu");
    }
}


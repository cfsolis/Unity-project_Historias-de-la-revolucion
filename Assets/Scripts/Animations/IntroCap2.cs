using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class IntroCap2 : MonoBehaviour
{
    [SerializeField] TMP_Text texto;
    [SerializeField] Image[] imagenes; // Asigna aquí las imágenes de fondo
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
            "9 de mayo de 1911 - A las afueras de Ciudad Juárez, Chihuahua",
            "Las fuerzas revolucionarias habían puesto sitio a Ciudad Juárez.",
            "Los federales, cansados y desorganizados, apenas lograban resistir.",
            "El batallón de Julián fue enviado como refuerzo.",
            "No sabía exactamente qué encontraría.",
            "Solo sabía que cada paso hacia la ciudad era un paso más lejos de su hogar..."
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

        // Fundido a negro y carga de siguiente escena
        seq.AppendCallback(() =>
        {
            texto.text = "";
        });
        seq.Append(fadePanel.DOFade(1f, 2f));
        seq.AppendInterval(2f);
        seq.AppendCallback(() =>
        {
            fin(); // <- Cambia esto por el nombre real
        });
    }

    public void fin()
    {
        DOTween.KillAll();
        gameHandler.CargarEscena("02_Juarez");
    }
}


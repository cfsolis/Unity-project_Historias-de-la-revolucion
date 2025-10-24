using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GenericAnimation : MonoBehaviour
{
    [SerializeField] string scene = "MainMenu";
    [SerializeField] TMP_Text texto; // Campo de texto
    [TextArea(3, 5)]
    [SerializeField] string[] textos; // Ingresar los textos
    [SerializeField] Image[] imagenes; // Asigna aquí las imágenes correspondientes
    [SerializeField] Image fadePanel; // Panel negro para el fundido final

    [SerializeField] private AudioSource backgroundMusic;
    // Textos siempre deben ser en igual cantidad a imagenes

    private float tiempoEntreTextos = 10f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Animacion();
    }

    void Animacion()
    {
        Sequence seq = DOTween.Sequence();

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
                        imagenes[index].transform.DOScale(1.10f, tiempoEntreTextos).SetEase(Ease.Linear);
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
        seq.Join(backgroundMusic.DOFade(0f, 2.0f));
        seq.AppendInterval(2f);
        seq.AppendCallback(() =>
        {
            fin(); // <- Acordarte de cambiar esto
        });
    }

    public void fin()
    {
        SceneManager.LoadScene(scene);
    }
}

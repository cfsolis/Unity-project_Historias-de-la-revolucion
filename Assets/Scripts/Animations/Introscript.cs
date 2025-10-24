using UnityEngine;
using DG.Tweening;
using UnityEngine.UI;

public class IntroScript : MonoBehaviour
{
    [SerializeField] CanvasGroup Cita;
    [SerializeField] CanvasGroup Creditos;
    [SerializeField] Image Fadepanel;

    public static bool playedIntro = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Cita.alpha = 0f;
        Creditos.alpha = 0f;

        Color color = Fadepanel.color;
        color.a = 1f;
        Fadepanel.color = color;

        if (playedIntro)
        {
            Cita.gameObject.SetActive(false);
            Creditos.gameObject.SetActive(false);
            Fadepanel.gameObject.SetActive(false);
        }
        else
        {
            Intro();
            playedIntro = true;
        }


    }

    void Intro()
    {
        Sequence seq = DOTween.Sequence();
        seq.AppendInterval(3f);
        seq.Append(Creditos.DOFade(1f, 2f));
        seq.AppendInterval(4f);
        seq.Append(Creditos.DOFade(0f, 2f));
        seq.AppendInterval(2f);
        seq.Append(Cita.DOFade(1f, 2f));
        seq.AppendInterval(4f);
        seq.Append(Cita.DOFade(0f, 2f));
        seq.AppendInterval(2f);
        seq.Append(Fadepanel.DOFade(0f, 2f));
        seq.AppendCallback(() =>
        {
            gameObject.SetActive(false);
        });
    }
}

using UnityEngine;
using DG.Tweening;
using UnityEngine.UI;

public class MenuLogros : MonoBehaviour
{
    [SerializeField] private Image[] achievementIcons; // 20 iconos de logros
    [SerializeField] private Color lockedColor = Color.black; // color para logros bloqueados - negro

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        InicializarLogros();
    }

    private void InicializarLogros()
    {
        for (int i = 0; i < achievementIcons.Length; i++)
        {
            // Por defecto todos se ponen en negro
            achievementIcons[i].color = lockedColor;
        }
    }

    //public void Mostrar()
    //{        
    //    Poppable.localScale = Vector3.zero;
    //    UI.SetActive(true);
    //    Poppable.DOScale(Vector3.one, .3f).SetEase(Ease.OutBack).OnComplete(() =>
    //    {
    //        Fadeable.gameObject.SetActive(true);
    //        Fadeable.DOFade(1f, .5f).SetEase(Ease.Linear);
    //    });
    //}

    //public void Ocultar()
    //{
    //    Fadeable.DOFade(0f, 0f).SetEase(Ease.Linear);
    //    UI.SetActive(false);
    //}
}

using System;
using System.Reflection;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static UnityEngine.GraphicsBuffer;

public class SistemaDeLogros : MonoBehaviour
{
    [SerializeField] private Image[] logros; // 15 iconos de logros
    [SerializeField] private Color colorBloqueado = Color.black; // color para logros bloqueados - negro

    private SaveData data;

    [SerializeField] private GameObject UI;
    [SerializeField] private RectTransform poppableUI;
    [SerializeField] private CanvasGroup fadeableUI;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // Cargar los datos guardados 
        InicializarLogros();
    }

    public void InicializarLogros()
    {
        data = SaveSystem.LoadGame();

        // Inicializar cada logro en su modo bloqueado
        for (int i = 0; i < logros.Length; i++)
        {
            // Por defecto todos se ponen en negro
            logros[i].color = colorBloqueado;
        }

        RefrescarLogros();
    }

    public void RefrescarLogros()
    {
        Debug.Log("refrescando...");

        // Desbloquear logros ya completados
        for (int i = 0; i < logros.Length; i++)
        {
            if (data.normalAchievements[i])
            {
                logros[i].color = Color.white;
            }
            else
            {
                logros[i].color = Color.black;
            }
        }

    }

    public void DesbloquearNormal(int i)
    {
        if (!data.normalAchievements[i])
        {
            data.normalAchievements[i] = true;
            SaveSystem.SaveGame(data);
            RefrescarLogros();
        }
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

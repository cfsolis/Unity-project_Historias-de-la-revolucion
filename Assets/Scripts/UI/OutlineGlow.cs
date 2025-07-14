using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class OutlineGlow : MonoBehaviour
{
    [SerializeField] private Outline outline;

    void Start()
    {
        // outline.enabled = false; // Desactivado por defecto
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        outline.enabled = true;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        outline.enabled = false;
    }
}

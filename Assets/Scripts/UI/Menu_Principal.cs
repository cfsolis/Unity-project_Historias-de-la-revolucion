using UnityEngine;

public class Menu_Principal : MonoBehaviour
{
    public GameObject UI; // UI del menu

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void Mostrar()
    {
        UI.SetActive(true);
    }

    public void Ocultar()
    {
        UI.SetActive(false);
    }
}

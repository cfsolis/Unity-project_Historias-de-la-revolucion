using UnityEngine;
using UnityEngine.UI; // Necesario si tu fondo es un elemento de la UI

public class ParallaxBackground : MonoBehaviour
{
    // La intensidad del movimiento. Un valor más alto hace que se mueva más.
    [SerializeField] private float moveIntensity = 0.05f;

    // La suavidad del movimiento. Un valor más bajo es más suave.
    [SerializeField] private float smoothness = 0.1f;

    private RectTransform backgroundTransform;
    private Vector2 initialPosition;
    private Vector2 targetPosition;

    void Start()
    {
        // Obtenemos el componente RectTransform de nuestra imagen de fondo
        backgroundTransform = GetComponent<RectTransform>();

        // Guardamos la posición inicial del fondo para usarla como referencia (el centro)
        initialPosition = backgroundTransform.anchoredPosition;
    }

    void Update()
    {
        // 1. Obtenemos la posición del ratón en la pantalla
        Vector2 mousePosition = Input.mousePosition;

        // 2. Calculamos la distancia del ratón desde el centro de la pantalla
        //    El resultado será un valor como (-960 a 960) en X y (-540 a 540) en Y
        float offsetX = (mousePosition.x - Screen.width / 2f);
        float offsetY = (mousePosition.y - Screen.height / 2f);

        // 3. Calculamos la posición objetivo del fondo
        //    Movemos la imagen en la dirección OPUESTA al cursor, multiplicando por la intensidad
        targetPosition = new Vector2(
            initialPosition.x - (offsetX * moveIntensity),
            initialPosition.y - (offsetY * moveIntensity)
        );

        // 4. Suavizamos el movimiento usando Lerp
        //    En lugar de saltar directamente a la posición, se moverá suavemente hacia ella
        backgroundTransform.anchoredPosition = Vector2.Lerp(
            backgroundTransform.anchoredPosition,
            targetPosition,
            smoothness
        );
    }
}

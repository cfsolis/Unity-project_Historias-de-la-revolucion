using DG.Tweening;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI; // Necesario para Text y Button

public class Menu_Tutorial : MonoBehaviour
{
    [Header("Componentes del Tutorial")]
    public List<TutorialSlide> slides; // Arrastra aquí todas tus diapositivas en orden
    public Button nextButton;
    public Button previousButton;
    public TMP_Text pageCounterText;
    [SerializeField] private TMP_Text tutorialDescriptionText; // Arrastra aquí tu objeto de texto

    [Header("Parámetros de Animación")]
    public float slideDuration = 0.5f; // Medio segundo para la transición
    public Ease slideEase = Ease.OutQuad; // Tipo de animación, ¡experimenta con otras!

    private int currentIndex = 0;
    private Vector2 slideOutPositionLeft;  // Posición a la izquierda, fuera de pantalla
    private Vector2 slideInPositionRight; // Posición a la derecha, fuera de pantalla
    private Vector2 centerPosition = Vector2.zero; // El centro del contenedor

    [System.Serializable] // <-- ¡Esto es crucial para que se vea en el Inspector!
    public class TutorialSlide
    {
        public GameObject slideImageObject; // Para arrastrar la imagen de la diapositiva

        [TextArea(3, 10)] // <-- Este atributo hace que el campo de texto sea más grande y cómodo
        public string slideText;      // Para escribir la descripción de esa diapositiva
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.LeftArrow))
        {
            GoToPreviousSlide();
        }

        if (Input.GetKeyDown(KeyCode.RightArrow))
        {
            GoToNextSlide();
        }
    }

    void Start()
    {
        // Calculamos las posiciones fuera de pantalla basándonos en el ancho del contenedor.
        RectTransform containerRect = GetComponent<RectTransform>();
        float width = containerRect.rect.width;

        slideOutPositionLeft = new Vector2(-width, 0);
        slideInPositionRight = new Vector2(width, 0);

        // Preparamos el estado inicial del tutorial.
        SetupInitialState();

        // Asignamos las funciones a los botones.
        nextButton.onClick.AddListener(GoToNextSlide);
        previousButton.onClick.AddListener(GoToPreviousSlide);
    }

    void SetupInitialState()
    {
        // Colocamos todas las diapositivas fuera de la pantalla, excepto la primera.
        for (int i = 0; i < slides.Count; i++)
        {
            RectTransform slideRect = slides[i].slideImageObject.GetComponent<RectTransform>();
            if (i == 0)
            {
                slideRect.anchoredPosition = centerPosition; // La primera está en el centro
            }
            else
            {
                slideRect.anchoredPosition = slideInPositionRight; // Las demás esperan a la derecha
            }
        }
        UpdateUI();
    }

    public void GoToNextSlide()
    {
        if (currentIndex < slides.Count - 1)
        {
            // La diapositiva actual se va por la izquierda.
            slides[currentIndex].slideImageObject.GetComponent<RectTransform>()
                .DOAnchorPos(slideOutPositionLeft, slideDuration)
                .SetEase(slideEase);

            // La nueva diapositiva entra desde la derecha.
            currentIndex++;
            slides[currentIndex].slideImageObject.GetComponent<RectTransform>()
                .DOAnchorPos(centerPosition, slideDuration)
                .SetEase(slideEase);

            UpdateUI();
        }
    }

    public void GoToPreviousSlide()
    {
        if (currentIndex > 0)
        {
            // La diapositiva actual se va por la derecha (animación inversa).
            slides[currentIndex].slideImageObject.GetComponent<RectTransform>()
                .DOAnchorPos(slideInPositionRight, slideDuration)
                .SetEase(slideEase);

            // La diapositiva anterior vuelve desde la izquierda.
            currentIndex--;
            slides[currentIndex].slideImageObject.GetComponent<RectTransform>()
                .DOAnchorPos(centerPosition, slideDuration)
                .SetEase(slideEase);

            UpdateUI();
        }
    }

    void UpdateUI()
    {
        // Actualizamos el contador de página.
        pageCounterText.text = $"{currentIndex + 1} / {slides.Count}";

        // ¡NUEVO! Actualizamos el texto de la descripción
        tutorialDescriptionText.text = slides[currentIndex].slideText;

        // Desactivamos el botón "anterior" si estamos en la primera página.
        previousButton.interactable = (currentIndex > 0);

        // Desactivamos el botón "siguiente" si estamos en la última página.
        nextButton.interactable = (currentIndex < slides.Count - 1);
    }
}

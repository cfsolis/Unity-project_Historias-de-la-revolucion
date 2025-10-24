using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DG.Tweening;
using UnityEngine.SceneManagement;

public abstract class GuionBase : MonoBehaviour
{
    //########## Referencias a la UI de dialogo ##########//
    [SerializeField] private TMP_Text CharName; //Texto de nombre
    [SerializeField] private TMP_Text CharSpeech; //Texto de dialogo
    [SerializeField] private GameObject[] Opciones; //Botones de menu de opciones
    [SerializeField] private GameObject TextBox; //Cuadro para el texto
    [SerializeField] private GameObject UIDialogo; //Interfaz de dialogo entera
    [SerializeField] private GameObject[] Sprites; //Imagenes para mostrar

    //########## Referencias a la UI externa ##########//
    [SerializeField] private GameObject[] interactables; // Botones interactables para el usuario
    [SerializeField] private GameObject[] SubEscenas; // Subdivisiones del capitulo
    [SerializeField] protected GameObject[] activables; // Objetos que por x o y razon necesitan ser activados (referencia directa en guion)
    [SerializeField] private CanvasGroup FinalText;
    [SerializeField] private CanvasGroup FinalDescText;
    [SerializeField] private TMP_Text EndingText;
    [SerializeField] private TMP_Text NotificationText;
    [SerializeField] private GameObject Notification;

    //############## Graficos ###############//
    [SerializeField] private GameObject OpcionesUI;
    private float OpcionesXinit;
    [SerializeField] private GameObject fadepanel;

    //########## Variables para funcionalidad ##########//
    [SerializeField] protected int indiceGuion; //Indice para el guion

    [SerializeField] protected SistemaDeLogros Logros;

    private bool PermitirTecla = false; //Permitir continuar los dialogos con teclazo
    private int DialogoSiguiente;

    protected virtual void Start() //Inicializar la escena
    {
        foreach (GameObject Opcion in Opciones) // Inicializar opciones como inactivas
        {
            Opcion.SetActive(false);
        }

        UIDialogo.SetActive(false);
        UIDialogo.GetComponent<CanvasGroup>().alpha = 0.0f;

        OpcionesXinit = OpcionesUI.transform.position.x; // Guardar posicion de opciones para animacion

        Notification.gameObject.SetActive(false);

        SubEscena(0);

    } // Fin de Start

    private void Update()
    {
        // Si estamos esperando input Y el jugador presiona Espacio o Enter
        if (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Return))
        {
            if(PermitirTecla)
            {                
                seleccionarOpcion(DialogoSiguiente);
            }
            // IMPORTANTE: Desactivamos el flag al instante
            // para evitar que se llame múltiples veces.
            // Llamamos a la misma función que el botón habría llamado            
        }
    }

    public abstract void Guion(); //Metodo donde iran los guiones

    public void ComenzarDialogo(int id) // Abrir la interfaz de dialogo
    {
        CharName.text = "";
        CharSpeech.text = ""; // Limpiar texto antes de comenzar
        UIDialogo.GetComponent<CanvasGroup>().alpha = 0f;
        UIDialogo.SetActive(true); // Mostrar la UI

        foreach (GameObject i in interactables) //Desactivar interactables de UI
        {
            i.SetActive(false);
        }

        Sequence seq = DOTween.Sequence(); // Animacion de fade para aparecer
        seq.Append(UIDialogo.GetComponent<CanvasGroup>().DOFade(1f,0.4f));
        seq.AppendCallback(() =>
        {
            indiceGuion = id;
            Guion();
        });  
    }

    protected void FinDialogo()
    {
        Sequence seq = DOTween.Sequence();
        seq.Append(UIDialogo.GetComponent<CanvasGroup>().DOFade(0f, .4f));
        seq.AppendCallback(() =>
        {
            foreach (GameObject sprite in Sprites)
            {
                sprite.SetActive(false);
            }

            UIDialogo.SetActive(false);
            foreach(GameObject i in interactables)
            {
                i.SetActive(true);
            }
        });
    }

    protected void Menu(params (int id, string text)[] textoOpciones) //Metodo usado para generar menus del guion
    {        
        for (int i = 0; i < Opciones.Length; i++)
        {
            Opciones[i].SetActive(false);
        }

        for (int i = 0; i < textoOpciones.Length; i++)
        {
            Opciones[i].SetActive(true);
            Opciones[i].GetComponentInChildren<TMP_Text>().text = textoOpciones[i].text;

            int opcionId = textoOpciones[i].id; // Guarda la ID localmente

            // Remueve listeners anteriores para evitar duplicaciones
            Opciones[i].GetComponent<Button>().onClick.RemoveAllListeners();

            // Agrega el evento al botón con la ID correcta
            Opciones[i].GetComponent<Button>().onClick.AddListener(() => seleccionarOpcion(opcionId));
        }

        Sequence seq = DOTween.Sequence();
        seq.Append(OpcionesUI.transform.DOMoveX(OpcionesXinit, .2f));
        seq.AppendCallback(() =>
        {
            if (textoOpciones.Length == 1)
            {
                PermitirTecla = true;
                DialogoSiguiente = textoOpciones[0].id;
            }
        });
    }

    private void seleccionarOpcion(int id) //Una vez que el usuario elige una opcion del menu
    {
        PermitirTecla = false;
        Sequence seq = DOTween.Sequence();
        seq.Append(OpcionesUI.transform.DOMoveX(OpcionesXinit + 900, .2f));
        seq.AppendCallback(() =>
        {
            indiceGuion = id;
            Guion();
        });        
    }

    protected void Display(string name, string texto) //Metodo para mostrar dialogos del guion
    {
        CharSpeech.text = texto;

        CharName.text = name;
    }

    public void SubEscena(int indice)
    {
        fadepanel.SetActive(true);
        CharName.gameObject.SetActive(false);
        CharSpeech.gameObject.SetActive(false);        

        Sequence seq = DOTween.Sequence();
        seq.Append(fadepanel.GetComponent<Image>().DOFade(1f, .2f));
        seq.AppendCallback(() =>
        {
            foreach (GameObject subescena in SubEscenas)
            {
                subescena.SetActive(false);
            }

            SubEscenas[indice].SetActive(true);
            Debug.Log("SubEscena " + indice);
        });
        seq.Append(fadepanel.GetComponent<Image>().DOFade(0f, .2f));
        seq.AppendCallback(() =>
        {
            CharName.gameObject.SetActive(true);
            CharSpeech.gameObject.SetActive(true);
            fadepanel.SetActive(false);
        });
    }

    protected void show(int id)
    {
        // 1. Verificamos si el objeto ya está activo.
        if (Sprites[id].activeInHierarchy)
        {
            return;
        }

        GameObject spriteObject = Sprites[id];
        Transform spriteTransform = spriteObject.transform;

        // Obtenemos el componente Image directamente.
        Image uiImage = spriteObject.GetComponent<Image>();

        // 2. Preparamos el estado inicial (invisible y un poco más pequeño).
        spriteTransform.localScale = Vector3.one * 0.9f;
        uiImage.color = new Color(uiImage.color.r, uiImage.color.g, uiImage.color.b, 0f);

        // Activamos el objeto.
        spriteObject.SetActive(true);

        // 3. Ejecutamos las animaciones de escala y fundido al mismo tiempo.
        spriteTransform.DOScale(1f, 0.2f).SetEase(Ease.OutBack);
        uiImage.DOFade(1f, 0.15f);
    }

    protected void hide(int id)
    {
        // Si el objeto ya está inactivo, no hacemos nada.
        if (!Sprites[id].activeInHierarchy)
        {
            return;
        }

        GameObject spriteObject = Sprites[id];
        Transform spriteTransform = spriteObject.transform;
        Image uiImage = spriteObject.GetComponent<Image>();

        // 1. Ejecutamos las animaciones para encoger y desaparecer.
        spriteTransform.DOScale(0.9f, 0.2f).SetEase(Ease.InBack);

        // 2. El fundido de salida se encargará de desactivar el objeto al terminar.
        uiImage.DOFade(0f, 0.15f)
            .OnComplete(() => {
                spriteObject.SetActive(false);
            });
    }

    protected void endit(string escena, string finaltext)
    {
        FinalText.gameObject.SetActive(true);
        FinalDescText.gameObject.SetActive(true);
        FinalDescText.alpha = 0f;
        FinalText.alpha = 0f;

        EndingText.text = finaltext;
        fadepanel.SetActive(true);

        Sequence seq = DOTween.Sequence();
        seq.Append(fadepanel.GetComponent<Image>().DOFade(1f, 3f));
        seq.AppendInterval(2f);
        seq.Append(FinalText.DOFade(1f, 1f));
        seq.AppendInterval(1f);
        seq.Append(FinalDescText.DOFade(1f, 1f));
        seq.AppendInterval(5f);
        seq.Append(FinalText.DOFade(0f, 2f));
        seq.Join(FinalDescText.DOFade(0f, 2f));
        seq.AppendInterval(5f);
        seq.AppendCallback(() =>
        {
            SceneManager.LoadScene(escena);
        });
    }

    protected void notification(string text)
    {
        Notification.GetComponent<CanvasGroup>().alpha = 0;
        Notification.gameObject.SetActive(true);
        NotificationText.text = text;

        Sequence seq = DOTween.Sequence();
        seq.Append(Notification.GetComponent<CanvasGroup>().DOFade(1f, 1f));
        seq.AppendInterval(4f);
        seq.Append(Notification.GetComponent<CanvasGroup>().DOFade(0f, 1f));
        seq.AppendCallback(() =>
        {
            Notification.gameObject.SetActive(false);
        });
    }
}

/*
 * ################ Documentacion documentosa: ###################
 * 
 * Metodos para usar en guion
 * --------------------------
 * Display: Mostrar texto y nombre
 * Menu: Mostrar las opciones disponibles para el jugador
 * 
 * Si, ambos metodos siempre van juntos
 * 
 * FinDialogo: Para terminar el dialogo y cerrar interfaz (duh)
 * Subescena: Cambiar el fondo con animacion de fade
 * notification: Notificar al jugador que ha hecho una eleccion importante
 * endit: Secuencia para finalizar capitulos, usar solo en finales
 * show / hide: Mostrar y ocultar sprites varias
 * 
 * Mas codigo para usar en guion
 * -----------------------------
 * Logros.DesbloquearSecreto(): Llamar sistema de logros para desbloquear secretos
 * Logros.DesbloquearNormal(): Llamar sistema de logros para desbloquar finales
 * Activables[]: Con setactive, activar y desactivar desde guion objetos que lo necesiten
 * Variables e ifs: Para ramificaciones en toma de decisiones
 * 
 * Para que un guion sea minimamente funcional debe:
 * -Estar escrito (obviamente)
 * -Tener tres finales
 * -Tener un secreto
 * -Tener notificaciones en decisiones clave
 * -Tener navegacion correcta entre dialogos
 * 
 * Queda como secundario en un capitulo:
 * -Graficos activables
 * -Sprites
 * -Efectos de sonido
 */

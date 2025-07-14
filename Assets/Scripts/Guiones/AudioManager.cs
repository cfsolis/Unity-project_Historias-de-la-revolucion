using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    //Canales de audio
    public AudioSource musicSource; //Canal para musica de fondo
    public AudioSource clickSource; //Canal para clicks de UI

    //clips de audio
    public AudioClip uiClickSound;

    //----------------Metodos de reproduccion--------------//
    public void PlayUIButtonClick()
    {
        clickSource.Play();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}

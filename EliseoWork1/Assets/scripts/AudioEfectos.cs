using UnityEngine;

public class AudioEfectos : MonoBehaviour
{

    private static AudioEfectos _instance;
    private AudioSource audioSource;

    //Esto es un "getter", permite que otros scripts puedan acceder a la variable
    //Pero, no pueden modificar el valor de la instancia por ellos mismos
    public static AudioEfectos Instance { get { return _instance;} }

    private void Awake()
    {
        if (_instance == null)
        {
            AudioEfectos._instance = this;
            if (GetComponent<AudioSource>() != null )
            {
                audioSource = GetComponent<AudioSource>();
            }
            else
            {
                audioSource = gameObject.AddComponent<AudioSource>();
            }
        }
        else
        {
            Destroy( _instance );
        }
    }
    public void PlaySound()
    {
        audioSource.Play();
    }
}

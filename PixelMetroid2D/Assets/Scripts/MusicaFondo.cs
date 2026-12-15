using UnityEngine;

// misma musica en las escenas que cuentan 
[RequireComponent(typeof(AudioSource))]
public class MusicaFondo : MonoBehaviour
{
    public static MusicaFondo Instancia { get; private set; }

    private void Awake()
    {
        if (Instancia != null && Instancia != this)
        {
            Destroy(gameObject);
            return;
        }

        Instancia = this;
        DontDestroyOnLoad(gameObject);
    }

    // cortar musica
    public void Parar()
    {
        Instancia = null;
        Destroy(gameObject);
    }
}

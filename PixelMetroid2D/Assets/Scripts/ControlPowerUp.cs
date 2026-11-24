using UnityEngine;

public class ControlPowerUp : MonoBehaviour
{
    [SerializeField, Range(1, 10)] private int cantidad = 1;
    [SerializeField] private AudioClip recogerSonido;

    private void OnTriggerExit2D(Collider2D collision)
    {
        
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.CompareTag("Player")) return;

        if(collision.gameObject.TryGetComponent(out MovimientoJugador jugador))
        {
            // llamar metodo publico que sube la puntuacion
            jugador.IncrementarPuntos(cantidad);

            bool esUltimo = GameObject.FindGameObjectsWithTag("PowerUp").Length == 1;

            AudioSource audioJugador = jugador.GetComponent<AudioSource>();
            if(recogerSonido!=null && audioJugador!=null) audioJugador.PlayOneShot(recogerSonido);

            Destroy(gameObject);

            if (esUltimo)
            {
                jugador.Victoria();
            }
        } else
        {
            Debug.LogError("El objeto player necesita un componente MovimientoJugador.");
        }
    }
}

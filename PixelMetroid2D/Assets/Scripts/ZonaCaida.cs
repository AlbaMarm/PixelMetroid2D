using UnityEngine;

// quita vida y al spawn si se cae
public class ZonaCaida : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.CompareTag("Player")) return;

        if (collision.gameObject.TryGetComponent(out MovimientoJugador jugador))
        {
            jugador.QuitarVidas();
            jugador.ReaparecerJugador();
        }
    }
}
using UnityEngine;

// llave interruptor que abre el muro
public class Interruptor : MonoBehaviour
{
    [SerializeField] private GameObject puerta;
    [SerializeField] private AudioClip pulsarSonido;

    [Header("Brillo al tocarla")] // parpadeo de color
    [SerializeField] private Color colorBrillo = new Color(1f, 1f, 1f, 0.3f);
    [SerializeField, Min(0.1f)] private float segundosBrillo = 0.6f;
    [SerializeField, Min(0.02f)] private float intervaloParpadeo = 0.08f;
    [SerializeField, Min(1f)] private float escalaBrillo = 1.3f;

    private bool pulsado = false;
    private SpriteRenderer renderizador;
    private Color colorOriginal;
    private bool brillando = false;
    private float siguienteParpadeo;

    private void Awake()
    {
        renderizador = GetComponentInChildren<SpriteRenderer>();

        if (renderizador != null)
        {
            colorOriginal = renderizador.color;
        }
    }

    void Start()
    {
        if (puerta == null)
        {
            Debug.LogError("Asigna la puerta que abre este interruptor", this);
        }
    }

    void Update()
    {
        if (!pulsado || renderizador == null) return;

        // parpadeo: cambia de color cada intervaloParpadeo segundos
        if (Time.time >= siguienteParpadeo)
        {
            brillando = !brillando;
            renderizador.color = brillando ? colorBrillo : colorOriginal;
            siguienteParpadeo = Time.time + intervaloParpadeo;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (pulsado || puerta == null) return;
        if (!collision.CompareTag("Player")) return;

        pulsado = true;
        puerta.SetActive(false);

        // sonidito
        AudioSource audioJugador = collision.GetComponent<AudioSource>();
        if (pulsarSonido != null && audioJugador != null) audioJugador.PlayOneShot(pulsarSonido);

        // mini efecto para la llave
        transform.localScale = transform.localScale * escalaBrillo;
        siguienteParpadeo = Time.time;

        Invoke(nameof(Desaparecer), segundosBrillo);
    }

    private void Desaparecer()
    {
        Destroy(gameObject);
    }
}

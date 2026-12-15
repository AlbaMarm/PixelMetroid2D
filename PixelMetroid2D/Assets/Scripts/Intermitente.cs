using UnityEngine;

public class Intermitente : MonoBehaviour
{
    [Header("Objeto que aparece y desaparece")]
    [SerializeField] private GameObject objeto;

    [Header("Patrón")]
    [SerializeField, Min(0.1f)] private float segundosActivo = 2f;
    [SerializeField, Min(0.1f)] private float segundosInactivo = 2f;
    // retraso inicial para que varias plataformas no vayan a la vez
    [SerializeField, Min(0f)] private float desfase = 0f;

    [Header("Aviso antes de desaparecer")]
    [SerializeField, Min(0f)] private float segundosAviso = 0.5f;
    [SerializeField] private Color colorAviso = new Color(1f, 1f, 1f, 0.4f);

    private bool activo = true;
    private float siguienteCambio;
    private SpriteRenderer renderizador;
    private Color colorOriginal;

    void Start()
    {
        if (objeto == null)
        {
            Debug.LogError("Asigna el objeto que tiene que aparecer y desaparecer", this);
            enabled = false;
            return;
        }

        renderizador = objeto.GetComponent<SpriteRenderer>();
        if (renderizador != null)
        {
            colorOriginal = renderizador.color;
        }

        objeto.SetActive(true);
        siguienteCambio = Time.time + desfase + segundosActivo;
    }

    void Update()
    {
        // aviso: poco antes de desaparecer se vuelve semitransparente
        if (activo && renderizador != null)
        {
            bool avisando = siguienteCambio - Time.time <= segundosAviso;
            renderizador.color = avisando ? colorAviso : colorOriginal;
        }

        if (Time.time >= siguienteCambio)
        {
            activo = !activo;
            objeto.SetActive(activo);

            siguienteCambio = Time.time + (activo ? segundosActivo : segundosInactivo);
        }
    }
}

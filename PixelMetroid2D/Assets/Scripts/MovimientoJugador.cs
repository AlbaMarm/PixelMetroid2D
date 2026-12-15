using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using UnityEngine.Rendering.PostProcessing;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(Rigidbody2D))]
public class MovimientoJugador : MonoBehaviour
{
    [Header("Movimiento")]
    public float velocity;

    [SerializeField] private InputActionReference accionMover;

    [Header("Salto")]
    [SerializeField] private InputActionReference accionSaltar;

    public float fuerzaImpulso = 5f;
    [SerializeField] private LayerMask capaSuelo;

    private Rigidbody2D rb;
    private Vector2 entradaX;
    private bool saltoPendiente;
    private bool estaTocandoSuelo;

    [Header("Doble salto (llave)")]
    private bool dobleSaltoActivo = false;
    private bool saltoExtraDisponible = false;
    private float finDobleSalto;
    [SerializeField] private Color colorDobleSalto = Color.yellow;

    [SerializeField]
    private float longitudRaycast = 1.6f;
    private float umbrallCarrera = 0.1f;

    [Header("Animations")]
    private SpriteRenderer renderizador;
    private Animator animador;

    [Header("Reparicion")]
    [SerializeField] private Transform spawnPoint;

    [Header("Puntuacion")]
    [SerializeField] private int puntuacion;

    [Header("Salud")]
    [SerializeField] private int vidas = 3;
    // se puede hacer esto para acceder al private vidas o con un método get
    public int Vidas => vidas;

    public Color colorOriginal = Color.white;
    private bool vulnerable = true;
    public bool Vulnerable => vulnerable;

    [SerializeField, UnityEngine.Min(0.01f)] private float segundosInvulnerable = 1f;

    [Header("Tiempo")]
    [SerializeField] private int tiempoEmpleado;

    [SerializeField, UnityEngine.Min(1)] private int tiempoLimiteNivel = 100;
    private float tiempoInicio;
    private float tiempoReal;

    [Header("Canvas")]
    [SerializeField] private Canvas canvasInterfaz;
    private ControlHUD hud;

    //24/11
    private ControlDatosJuego controlDatosJuego;

    [Header("Audio")]
    [SerializeField] private AudioClip saltoSonido;
    [SerializeField] private AudioClip vidasSonido;
    private AudioSource efectoSonido;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        renderizador = GetComponent<SpriteRenderer>();
        animador = GetComponent<Animator>();
        efectoSonido = GetComponent<AudioSource>();
    }

    // 10/11
    void Start()
    {
        if (renderizador != null)
        {
            colorOriginal = renderizador.color;
        } else
        {
            Debug.LogError("El jugador no tiene asignado el objeto Sprite Renderer.");
        }

        tiempoInicio = Time.time;

        controlDatosJuego = ControlDatosJuego.Instancia;
        if(controlDatosJuego == null)
        {
            Debug.LogError("Añade Datos Juego al nivel");
        } else
        {
            controlDatosJuego.ReiniciarPartida();
        }

        //17/11
        IniciarHud();

    }

    // Update is called once per frame
    void Update()
    {
        entradaX = accionMover.action.ReadValue<Vector2>();


        ComprobarFinJuegoTiempo();
        SaltoJugador();

        AnimarJugador();
    }

    private void IniciarHud()
    {
        if (canvasInterfaz != null)
        {
            hud = canvasInterfaz.GetComponent<ControlHUD>();
        }
        else Debug.LogError("Asigna el objeto Canvas con el componente ControlHUD al atributo Canvas del jugador.");

        if (hud != null)
        {
            hud.SetVidas(vidas);
            hud.SetTime(tiempoLimiteNivel);
            hud.SetPowerup(GameObject.FindGameObjectsWithTag("PowerUp").Length);
        }
        else Debug.LogError("Asigna el objeto Canvas con el componente ControlHUD al atributo Canvas del jugador.");
    }

    private void ComprobarFinJuegoTiempo()
    {
        //int tiempoLimite;

        tiempoReal = Time.time - tiempoInicio;
        tiempoEmpleado = Mathf.FloorToInt(tiempoReal);
        int segundosRestantes = Mathf.CeilToInt(tiempoLimiteNivel-tiempoReal);

        hud.SetTime(segundosRestantes);
        hud.SetPowerup(GameObject.FindGameObjectsWithTag("PowerUp").Length);

        if (tiempoEmpleado >= tiempoLimiteNivel)
        {
            FinJuego();
            return;
        }
    }

    private void SaltoJugador()
    {
        RaycastHit2D hit = Physics2D.Raycast(transform.position, Vector2.down, longitudRaycast, capaSuelo);

        estaTocandoSuelo = hit.collider != null;

        Color colorRayo = estaTocandoSuelo ? Color.green : Color.red;

        Debug.DrawRay(transform.position, Vector2.down * longitudRaycast, colorRayo);

        // se acaba el tiempo del doble salto
        if (dobleSaltoActivo && Time.time >= finDobleSalto)
        {
            dobleSaltoActivo = false;
            if (renderizador != null && vulnerable) renderizador.color = colorOriginal;
        }

        // al tocar el suelo se recupera el salto extra
        if (estaTocandoSuelo)
        {
            saltoExtraDisponible = true;
        }

        if (accionSaltar.action.WasPressedThisFrame())
        {
            if (estaTocandoSuelo)
            {
                saltoPendiente = true;
            }
            else if (dobleSaltoActivo && saltoExtraDisponible)
            {
                // segundo salto en el aire
                saltoPendiente = true;
                saltoExtraDisponible = false;
            }
        }
    }
    public void ActivarDobleSalto(float segundos)
    {
        dobleSaltoActivo = true;
        finDobleSalto = Time.time + segundos;

        if (renderizador != null) renderizador.color = colorDobleSalto;
    }
    public void Rebotar(float fuerza)
    {
        // se quita la velocidad vertical para que el rebote sea siempre igual
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0f);
        rb.AddForce(Vector2.up * fuerza, ForceMode2D.Impulse);
    }

    private void AnimarJugador()
    {
        if(animador == null) return;

        if (!estaTocandoSuelo)
        {
            animador.Play("JugadorSaltando");
        }
        else if (Mathf.Abs(rb.linearVelocity.x) > umbrallCarrera)
        {
            animador.Play("JugadorCaminando");
        }
        else
        {
            animador.Play("JugadorParado");
        }

    }

    private void OnEnable()
    {
        if(accionMover == null || accionMover.action == null)
        {
            Debug.Log("Asigna mapa de acción Player/Mover en Acción mover");
            enabled = false;
            return;
        }

        accionMover.action.Enable();

        if (accionSaltar == null || accionSaltar.action == null)
        {
            Debug.Log("Asigna mapa de acción Player/Saltar en Acción saltar");
            enabled = false;
            return;
        }

        accionSaltar.action.Enable();
    }

    private void OnDisable()
    {
        if (accionMover != null && accionMover.action != null)
        {
            accionMover.action.Disable();
        }

        if (accionSaltar != null && accionSaltar.action != null)
        {
            accionSaltar.action.Disable();
        }

    }

    private void FixedUpdate()
    {
        MoverJugador();

        OrientarSprite();

    }

    private void MoverJugador()
    {
        rb.linearVelocity = new Vector2(entradaX.x * velocity, rb.linearVelocity.y);
        if (saltoPendiente)
        {
            // se quita la velocidad vertical para que el segundo salto tenga la misma altura que el primero
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0f);
            rb.AddForce(Vector2.up * fuerzaImpulso, ForceMode2D.Impulse);

            if (saltoSonido != null) efectoSonido.PlayOneShot(saltoSonido);
        }


        saltoPendiente = false;
    }

    private void OrientarSprite()
    {
        if (renderizador == null) return;

        if (rb.linearVelocity.x > 0)
        {
            renderizador.flipX = false;
        } else if (rb.linearVelocity.x < 0) {
            renderizador.flipX =true;
        }
    }

    public void ReaparecerJugador()
    {
        if (spawnPoint == null)
        {
            Debug.Log("Asigna un SpawnPoint al objeto jugador", this);
            enabled = false;
            return;
        }


        rb.position = (Vector2)spawnPoint.position;
        rb.linearVelocity = Vector2.zero;
    }

    public void IncrementarPuntos(int cantidad)
    {
        if (cantidad <= 0) return;

        puntuacion += cantidad;
    }

    public void QuitarVidas()
    {
        if (!vulnerable) return;

        vulnerable = false;
        vidas--;

        if (vidasSonido != null)
        {
            efectoSonido.PlayOneShot(vidasSonido);
        }

        hud.SetVidas(vidas);

        if (renderizador != null)
        {
            renderizador.color = Color.blue;
        }

        if (vidas <= 0)
        {
            FinJuego();
            return;
        }

        Invoke(nameof(HacerVulnerable), segundosInvulnerable);


    }

    private void HacerVulnerable()
    {
        vulnerable = true;
        if (renderizador != null)
        {
            // si todavía tiene el doble salto, vuelve al color del doble salto
            renderizador.color = dobleSaltoActivo ? colorDobleSalto : colorOriginal;
        }
    }

    private void FinJuego()
    {
        if(controlDatosJuego == null)
        {
            Debug.LogError("Falta el objeto Control Datos Juego para poder guardar el resultado de la partida", this);
            return;
        }

        controlDatosJuego.GuardarResultado(false, 0);
        SceneManager.LoadScene("FinNivel");
    }

    public void Victoria()
    {
        puntuacion = vidas * 100 + Mathf.Max(0, tiempoLimiteNivel - tiempoEmpleado);
        saltoPendiente = false;
        rb.linearVelocity = Vector2.zero;

        controlDatosJuego.GuardarResultado(true, puntuacion);
        SceneManager.LoadScene("FinNivel");

    }
}

using System;
using UnityEngine;
using UnityEngine.InputSystem;


[RequireComponent(typeof(Rigidbody2D))]
public class ControlEnemigo : MonoBehaviour
{
    public float velocidad = 2f;
    private Rigidbody2D rb;

    [Header("Movimiento")]
    private Vector2 posInicial;
    public Vector2 posFinal;
    private Vector2 posObjetivo;
    private bool movimientoArriba = true;

    [SerializeField] private float tolerancia = 0.1f;

    [Header("Sprite")]
    [SerializeField] private SpriteRenderer renderizador;
    // márcalo si el sprite original mira a la izquierda (el cangrejo sí)
    [SerializeField] private bool spriteMiraIzquierda = true;

    [Header("Pisotón")]
    [SerializeField, Min(0f)] private float fuerzaRebote = 6f;
    [SerializeField] private AudioClip muerteSonido;
    private Collider2D colisionador;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        colisionador = GetComponent<Collider2D>();

        if (renderizador == null)
        {
            renderizador = GetComponent<SpriteRenderer>();
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        posInicial = rb.position;
        posObjetivo = posFinal;
    }

    private void FixedUpdate()
    {
        if (velocidad <= 0) return;

        //if (movimientoArriba) 
        //{
        //    posObjetivo = posFinal;
        //} else
        //{
        //    posObjetivo = posInicial;
        //}

        posObjetivo = movimientoArriba ? posFinal : posInicial;

        if (Vector2.Distance(rb.position, posObjetivo) <= tolerancia) 
        {
            // esto se denomina centinela 
            movimientoArriba = !movimientoArriba;
            posObjetivo = movimientoArriba ? posFinal : posInicial;

            // rb.MovePosition(posObjetivo); <- esto haria un saltillo
            
        }
        rb.MovePosition(Vector2.MoveTowards(rb.position, posObjetivo, velocidad * Time.deltaTime));
        OrientarSprite();
    }

    private void OrientarSprite()
    {
        if (renderizador == null) return;

        float direccionX = posObjetivo.x - rb.position.x;

        if (direccionX > 0.01f)
        {
            renderizador.flipX = spriteMiraIzquierda;
        }
        else if (direccionX < -0.01f)
        {
            renderizador.flipX = !spriteMiraIzquierda;
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!collision.gameObject.CompareTag("Player")) return;

        if (!collision.gameObject.TryGetComponent(out MovimientoJugador jugador)) return;

        // pies del jugador = parte de abajo de su collider
        // si los pies están por encima del centro del enemigo, le ha caído encima
        float piesJugador = collision.collider.bounds.min.y;
        float centroEnemigo = colisionador.bounds.center.y;

        if (piesJugador >= centroEnemigo)
        {
            jugador.Rebotar(fuerzaRebote);
            Morir(jugador);
        }
        else if (jugador.Vulnerable)
        {
            // contacto lateral: el jugador pierde una vida y vuelve al spawn
            jugador.QuitarVidas();
            jugador.ReaparecerJugador();
        }
    }

    private void Morir(MovimientoJugador jugador)
    {
        AudioSource audioJugador = jugador.GetComponent<AudioSource>();
        if (muerteSonido != null && audioJugador != null) audioJugador.PlayOneShot(muerteSonido);

        Destroy(gameObject);
    }

}

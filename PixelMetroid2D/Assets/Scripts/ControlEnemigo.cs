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

    private bool movimientoArriba = true;

    [SerializeField] private float tolerancia = 0.1f;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        posInicial = rb.position;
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

        Vector2 posObjetivo = movimientoArriba ? posFinal : posInicial;

        if (Vector2.Distance(rb.position, posObjetivo) <= tolerancia) 
        {
            // esto se denomina centinela 
            movimientoArriba = !movimientoArriba;
            posObjetivo = movimientoArriba ? posFinal : posInicial;

            // rb.MovePosition(posObjetivo); <- esto haria un saltillo
            
        }
        rb.MovePosition(Vector2.MoveTowards(rb.position, posObjetivo, velocidad * Time.deltaTime));

    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!collision.gameObject.CompareTag("Player")) return;

        if (collision.gameObject.TryGetComponent(out MovimientoJugador jugador)) { 
            jugador.ReaparecerJugador();
            jugador.QuitarVidas();
        }
    }
}

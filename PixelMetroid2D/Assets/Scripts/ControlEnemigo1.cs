using System;
using UnityEngine;
using UnityEngine.InputSystem;


[RequireComponent(typeof(Rigidbody2D))]
public class ControlEnemigo1 : MonoBehaviour
{
    public float velocidad = 2f;
    private Rigidbody2D rb;

    [Header("Movimiento")]
    private Vector2 posInicial;
    public Vector2 posFinal;

    private Vector2 posObjetivo;
    private bool movimientoArriba = true;

    [SerializeField]
    private SpriteRenderer renderizador;

    [SerializeField] private float tolerancia = 0.1f;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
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
            renderizador.flipX = true;
        }
        else if (direccionX < -0.01f)
        {
            renderizador.flipX = false;
        }
    }
}

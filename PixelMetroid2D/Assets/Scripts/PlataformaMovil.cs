using UnityEngine;
using UnityEngine.Rendering.PostProcessing;


[RequireComponent(typeof(Rigidbody2D))]
public class PlataformaMovil : MonoBehaviour
{
    [Header("Puntos de movimiento")]
    [SerializeField] private Transform puntoA;
    [SerializeField] private Transform puntoB;

    [SerializeField, UnityEngine.Min(0f)] private float velocidad = 2f;

    private Rigidbody2D rb;
    private bool haciaB = true;
    private float tolerancia = 0.01f;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    public Vector2 Velocidad { get; private set; }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (puntoA == null || puntoB == null) {
            Debug.LogError("Asigna el puntoA y el puntoB a la plataforma móvil", this);
            return;
        }

        // punto origen plataforma
        rb.position = (Vector2)puntoA.position;
    }

    private void FixedUpdate()
    {
        Vector2 destino = haciaB ? (Vector2)puntoB.position : (Vector2)puntoA.position;

        if(Vector2.Distance(rb.position, destino) <= tolerancia)
        {
            haciaB = !haciaB;
            destino = haciaB ? (Vector2)puntoB.position : (Vector2)puntoA.position;
        }

        Vector2 siguiente = Vector2.MoveTowards(rb.position, destino, velocidad*Time.fixedDeltaTime);
        rb.MovePosition(siguiente);
    }

    private void OnDrawGizmos()
    {
        if(puntoA == null || puntoB == null || rb == null)
        {
            return;
        }

        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(puntoA.position, puntoB.position);
    }
}

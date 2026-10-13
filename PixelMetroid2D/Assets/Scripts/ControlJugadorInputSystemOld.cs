using UnityEngine;

public class ControlJugadorInputSystemOld : MonoBehaviour
{

    public float velocity;
    private Rigidbody2D rb;

    private float x;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void FixedUpdate()
    {
        x = Input.GetAxis("Horizontal");
        if (rb != null)
        {
            rb.linearVelocity = new Vector2(x * velocity, rb.linearVelocityY);
        } else Debug.LogError("GameObject no tiene Rigidbody2D necesario para moverlo.");
        
  
    }


    // Update is called once per frame
    //void Update()
    //{
    //    Vector2 position = transform.position;
    //    position.x = position.x + 0.1f;
    //    transform.position = position;

    //}




}

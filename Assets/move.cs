using UnityEngine;

public class BoxMove : MonoBehaviour
{
    public float speed = 8f;
    Rigidbody2D rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void FixedUpdate()
    {
        float dir = 0f;
        if (Input.GetKey(KeyCode.A)) dir = -1f;
        if (Input.GetKey(KeyCode.D)) dir = 1f;

        rb.velocity = new Vector2(dir * speed, 0);
    }
}

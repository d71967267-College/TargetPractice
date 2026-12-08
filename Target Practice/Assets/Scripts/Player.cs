using UnityEngine;

public class Player : MonoBehaviour
{
    private const float V = 5f;
    private Rigidbody2D rb;

    void Start()
    {
        
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        float MoveSpeed = 5f;

        if (!Input.GetKey(KeyCode.W))
        {
            if (Input.GetKey(KeyCode.D))
            {
                transform.Translate(0, MoveSpeed * T  ime.deltaTime * Vector2.down, Space.World);
            }
        }
        else
        {
            transform.Translate(0, Vector2.up * MoveSpeed * Time.deltaTime, Space.World);
        }
        Vector2 newVelocity = new Vector2(transform.Translate * moveSpeed, rb.linearVelocity.y);
    }
        
}


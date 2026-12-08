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
        const float V1 = 5f;
        float moveSpeed = V1;

        if (!Input.GetKey(KeyCode.W))
        {
            if (Input.GetKey(KeyCode.D))
            {
                transform.Translate(0, Vector2.down * moveSpeed * Time.deltaTime, Space.World); ;
            }
        }
        else
        {
            transform.Translate(0, Vector2.up * moveSpeed * Time.deltaTime, Space.World);
        }
        Vector2 newVelocity = new Vector2(moveInput * moveSpeed, rb.linearVelocity.y);
    }
        
}


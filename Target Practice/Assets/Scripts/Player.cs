using UnityEngine;

public class Player : MonoBehaviour
{
    private Rigidbody2D rb;

    void Start()
    {
        
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        float moveSpeed = 5f;
        float moveInput = 0f;
        if (Input.GetKey(KeyCode.A))
        {
            moveInput = -1f; // moves the player left
        }
        else if (Input.GetKey(KeyCode.D))
        {
            moveInput = 1f; // moves right
        }
        Vector2 newVelocity = new Vector2(moveInput * moveSpeed, rb.linearVelocity.y);
    }
        
}


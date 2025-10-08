using UnityEngine;

public class PlayerControllerOld : MonoBehaviour
{
    public float speed = 5f; // kecepatan gerak
    private Rigidbody2D rb;
    private Vector2 moveInput;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();

        // pastikan tidak ada gravitasi
        rb.gravityScale = 0;
        rb.freezeRotation = true;
    }

    void Update()
    {
        // Ambil input WASD atau arrow key
        float moveX = Input.GetAxisRaw("Horizontal");
        float moveY = Input.GetAxisRaw("Vertical");

        moveInput = new Vector2(moveX, moveY).normalized;
    }

    void FixedUpdate()
    {
        // Gerakkan pakai velocity → otomatis tabrakan tidak bisa ditembus
        rb.linearVelocity = moveInput * speed;
    }
}

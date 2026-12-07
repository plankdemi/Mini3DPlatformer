using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    Vector2 playerInput;

    Rigidbody rb;


    [SerializeField]
    private GameObject playerBody;
    private int speed = 7;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        rb = playerBody.GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        rb.linearVelocity = new Vector3(playerInput.x * speed, rb.linearVelocity.y, playerInput.y * speed);
    }
    void OnMove(InputValue input)
    {
        playerInput = input.Get<Vector2>();
    }
}

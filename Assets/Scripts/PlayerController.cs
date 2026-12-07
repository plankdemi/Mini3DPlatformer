using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    Vector2 playerInput;

    Rigidbody playerRb;


    [SerializeField]
    private GameObject playerBody;
    private int speed = 7;

    void Awake()
    {
        playerRb = playerBody.GetComponent<Rigidbody>();
    }

    void Update()
    {
        Vector3 movementDirection = new Vector3(playerInput.x, 0f, playerInput.y);
        if (movementDirection.sqrMagnitude > 0.001f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(movementDirection);
            playerBody.transform.rotation = Quaternion.RotateTowards(
                playerBody.transform.rotation,
                targetRotation,
                360f * Time.deltaTime
                );
        }
    }



    void FixedUpdate()
    {
        playerRb.linearVelocity = new Vector3(playerInput.x * speed, playerRb.linearVelocity.y, playerInput.y * speed);
    }
    void OnMove(InputValue input)
    {
        playerInput = input.Get<Vector2>().normalized;
    }
}

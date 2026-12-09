using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class BoatMovement : MonoBehaviour
{
    [SerializeField] private float acceleration = 15f;
    [SerializeField] private float maxSpeed = 10f;
    [SerializeField] private float turnSpeed = 50f;

    private Rigidbody rb;

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    private void FixedUpdate()
    {
        Vector2 moveInput = InputManager.Instance.MoveInput;
        float turn = moveInput.x * turnSpeed * Time.fixedDeltaTime;
        Quaternion turnRotation = Quaternion.Euler(0f, turn, 0f);

        if (rb.linearVelocity.magnitude <= maxSpeed)
        {
            rb.AddForce(transform.forward * moveInput.y * acceleration, ForceMode.Force);
        }
        rb.MoveRotation(rb.rotation * turnRotation);
    }
}

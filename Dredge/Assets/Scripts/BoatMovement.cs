using UnityEngine;
using UnityEngine.TextCore.LowLevel;

[RequireComponent(typeof(Rigidbody))]
public class BoatMovement : MonoBehaviour
{
    [SerializeField] private float acceleration = 15f;
    [SerializeField] private float maxSpeed = 10f;
    [SerializeField] private float minSpeed = 2f;
    [SerializeField] private float turnSpeed = 50f;

    private Rigidbody rb;

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    private void FixedUpdate()
    {
        Vector2 moveInput = InputManager.Instance.MoveInput;
        float turn = moveInput.x * turnSpeed;
        Quaternion turnRotation = Quaternion.Euler(0f, turn * Time.deltaTime, 0f);

        if (CheckSpeed(maxSpeed))
        {
            rb.AddForce(transform.forward * moveInput.y * acceleration * Time.deltaTime, ForceMode.Force);
        }
        if (InputManager.Instance.MoveInput.x != 0)
        {
            rb.MoveRotation(rb.rotation * turnRotation);
            if (CheckSpeed(minSpeed))
            {
                if (moveInput.y < 0)
                {
                    rb.AddForce(transform.forward * -acceleration * Time.deltaTime, ForceMode.Force);
                }
                else
                {
                    rb.AddForce(transform.forward * acceleration * Time.deltaTime, ForceMode.Force);
                }
            }
        }
    }

    private bool CheckSpeed(float maxSpeed_)
    {
        return rb.linearVelocity.magnitude <= maxSpeed_;
    }
}

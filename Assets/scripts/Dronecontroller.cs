using UnityEngine;

public class DroneController : MonoBehaviour
{
    [Header("Flugparameter")]
    public float thrust = 9.81f;
    public float speed = 3f;
    public float rotationSpeed = 60f;

    [Header("Sensordaten (read-only)")]
    public float altitude;
    public float verticalSpeed;
    public Vector3 acceleration;

    private Rigidbody rb;
    private Vector3 lastVelocity;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.useGravity = true;
        rb.linearDamping = 2f;
        rb.angularDamping = 5f;
        lastVelocity = Vector3.zero;
    }

    void Update()
    {
        // Sensordaten berechnen
        altitude = transform.position.y;
        verticalSpeed = rb.linearVelocity.y;
        acceleration = (rb.linearVelocity - lastVelocity) / Time.deltaTime;
        lastVelocity = rb.linearVelocity;
    }

    void FixedUpdate()
    {
        float vertical = 0f;

        // Steuerung
        // if (Input.GetKey(KeyCode.Space)) vertical = 1f;
        // if (Input.GetKey(KeyCode.LeftShift)) vertical = -1f;

        Vector3 move = new Vector3(
            Input.GetAxis("Horizontal"),
            // vertical,
            Input.GetAxis("Vertical")
        );

        // Schwerkraft ausgleichen + Bewegung
        rb.AddForce(Vector3.up * thrust * rb.mass);
        rb.AddForce(transform.TransformDirection(move) * speed, ForceMode.Acceleration);

        // Rotation (Q/E)
        if (Input.GetKey(KeyCode.Q))
            rb.AddTorque(Vector3.up * -rotationSpeed * Time.fixedDeltaTime);
        if (Input.GetKey(KeyCode.E))
            rb.AddTorque(Vector3.up * rotationSpeed * Time.fixedDeltaTime);
    }
}
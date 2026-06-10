using UnityEngine;

public class DronePathFollower : MonoBehaviour
{
    [Header("Wegpunkte")]
    public Vector3 pointA = new Vector3(0f, 5f, -10f);
    public Vector3 pointB = new Vector3(0f, 5f, 10f);

    [Header("Flugparameter")]
    public float speed      = 3f;
    public float dodgeSpeed = 2f;
    public float arrivalThreshold = 0.2f;

    private Rigidbody rb;
    private DroneSubscriber subscriber;
    private Vector3 currentTarget;

    void Start()
    {
        rb         = GetComponent<Rigidbody>();
        subscriber = GetComponent<DroneSubscriber>();
        transform.position = pointA;
        currentTarget      = pointB;
    }

    void FixedUpdate()
    {
        if (subscriber != null && subscriber.IsAvoiding)
            AvoidanceMove();
        else
            PathMove();
    }

    private void PathMove()
    {
        Vector3 newPos = Vector3.MoveTowards(transform.position, currentTarget, speed * Time.fixedDeltaTime);
        rb.MovePosition(newPos);

        if (Vector3.Distance(transform.position, currentTarget) <= arrivalThreshold)
            currentTarget = currentTarget == pointA ? pointB : pointA;
    }

    private void AvoidanceMove()
    {
        // Vorwärts entlang des Pfades (gedrosselt durch ForwardFactor)
        Vector3 pathDir  = (currentTarget - transform.position).normalized;
        Vector3 forward  = pathDir * subscriber.ForwardFactor * speed * Time.fixedDeltaTime;

        // Seitlich ausweichen (links/rechts relativ zur Drohne)
        float   dodgeDir = Mathf.Sign(subscriber.LateralInput);
        Vector3 lateral  = transform.right * dodgeDir * dodgeSpeed * Time.fixedDeltaTime;

        // Höhe halten (VerticalInput = 0 → keine Änderung)
        Vector3 vertical = Vector3.up * subscriber.VerticalInput * dodgeSpeed * Time.fixedDeltaTime;

        rb.MovePosition(transform.position + forward + lateral + vertical);
    }

    void OnDrawGizmos()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawSphere(pointA, 0.3f);
        Gizmos.color = Color.red;
        Gizmos.DrawSphere(pointB, 0.3f);
        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(pointA, pointB);
    }
}

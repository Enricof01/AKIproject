using UnityEngine;
using Unity.Robotics.ROSTCPConnector;
using RosMessageTypes.Geometry;
using RosMessageTypes.Std;

public class SensorPublisher : MonoBehaviour
{
    ROSConnection ros;
    DroneController drone;

    public float publishRate = 10f; // Hz
    private float timer;
    private Rigidbody rb;


    void Start()
    {
        ros = ROSConnection.GetOrCreateInstance();
        ros.RegisterPublisher<Vector3Msg>("/drone/altitude", 10);
        ros.RegisterPublisher<Vector3Msg>("/drone/velocity", 10);
        ros.RegisterPublisher<Vector3Msg>("/drone/acceleration", 10);

        drone = GetComponent<DroneController>();
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        timer += Time.deltaTime;
        if (timer < 1f / publishRate) return;
        timer = 0f;

        // Altitude als Vector3 (x = altitude)
        ros.Publish("/drone/altitude", new Vector3Msg(
            drone.altitude, 0, 0
        ));

        // Velocity
        ros.Publish("/drone/velocity", new Vector3Msg(
            rb.linearVelocity.x,
            rb.linearVelocity.y,
            rb.linearVelocity.z
        ));

        // Acceleration
        ros.Publish("/drone/acceleration", new Vector3Msg(
            drone.acceleration.x,
            drone.acceleration.y,
            drone.acceleration.z
        ));
    }
}
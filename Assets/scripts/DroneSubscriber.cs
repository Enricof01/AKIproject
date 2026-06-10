using UnityEngine;
using Unity.Robotics.ROSTCPConnector;
using RosMessageTypes.Geometry;

public class DroneSubscriber : MonoBehaviour
{
    [Header("Timeout bis PathFollower wieder übernimmt (Sekunden)")]
    public float avoidanceTimeout = 2.0f;

    public bool IsAvoiding { get; private set; }

    // Werte aus dem letzten cmd_vel: -1..+1 normalisiert
    public float ForwardFactor  { get; private set; }   // 0 = stopp, 1 = volle Fahrt
    public float LateralInput   { get; private set; }   // neg = links, pos = rechts
    public float VerticalInput  { get; private set; }   // neg = runter, pos = hoch

    private float _lastMsgTime = -999f;

    void Start()
    {
        ROSConnection.GetOrCreateInstance()
            .Subscribe<TwistMsg>("/drone/cmd_vel", OnCmdVel);
    }

    void Update()
    {
        bool recentMsg   = (Time.time - _lastMsgTime) < avoidanceTimeout;
        bool hasMovement = Mathf.Abs(LateralInput) > 0.01f || ForwardFactor < 0.99f;
        IsAvoiding = recentMsg && hasMovement;
    }

    private void OnCmdVel(TwistMsg msg)
    {
        ForwardFactor = Mathf.Clamp01((float)msg.linear.x);
        LateralInput  = Mathf.Clamp((float)msg.linear.y, -3f, 3f);
        VerticalInput = Mathf.Clamp((float)msg.linear.z, -3f, 3f);
        _lastMsgTime  = Time.time;
    }
}

using UnityEngine;
using Unity.Robotics.ROSTCPConnector;
using RosMessageTypes.Sensor;
using RosMessageTypes.Std;

public class CameraPublisher : MonoBehaviour
{
    ROSConnection ros;
    public Camera droneCamera;
    public int width = 320;
    public int height = 240;
    public float publishRate = 10f;

    private RenderTexture renderTexture;
    private Texture2D texture2D;
    private float timer;

    void Start()
    {
        ros = ROSConnection.GetOrCreateInstance();
        ros.RegisterPublisher<ImageMsg>("/drone/camera/image_raw", 1);

        renderTexture = new RenderTexture(width, height, 24);
        texture2D = new Texture2D(width, height, TextureFormat.RGB24, false);
        droneCamera.targetTexture = renderTexture;
    }

    void Update()
    {
        timer += Time.deltaTime;
        if (timer < 1f / publishRate) return;
        timer = 0f;

        droneCamera.Render();

        RenderTexture.active = renderTexture;
        texture2D.ReadPixels(new Rect(0, 0, width, height), 0, 0);
        texture2D.Apply();
        RenderTexture.active = null;

        byte[] imageData = texture2D.GetRawTextureData();

        var msg = new ImageMsg();
        msg.header = new HeaderMsg();
        msg.header.stamp.sec = (int)Time.time;
        msg.width = (uint)width;
        msg.height = (uint)height;
        msg.encoding = "rgb8";
        msg.step = (uint)(width * 3);
        msg.data = imageData;

        ros.Publish("/drone/camera/image_raw", msg);
    }
}
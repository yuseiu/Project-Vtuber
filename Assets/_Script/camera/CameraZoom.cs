using Cinemachine;
using UnityEngine;

public class CameraZoom : MonoBehaviour
{
    [SerializeField] private CinemachineVirtualCamera vcam;

    private float zoom;
    public float zoomMultiplier = 5f;
    public float minZoom = 3f;
    public float maxZoom = 20f;

    private float velocity = 0f;
    public float smoothTime = 0.3f;

    void Start()
    {
        zoom = vcam.m_Lens.OrthographicSize;
    }
    void Update()
    {
        if (Time.timeScale == 0f)
            return;

        float scroll = Input.GetAxis("Mouse ScrollWheel");
        if (Mathf.Abs(scroll) < 0.01f) return;

        zoom -= scroll * zoomMultiplier;
        zoom = Mathf.Clamp(zoom, minZoom, maxZoom);

        float smoothZoom = Mathf.SmoothDamp(
            vcam.m_Lens.OrthographicSize,
            zoom,
            ref velocity,
            smoothTime
        );

        vcam.m_Lens.OrthographicSize = smoothZoom;
    }

    //void Update()
    //{
    //    float scroll = Input.GetAxis("Mouse ScrollWheel");

    //    zoom -= scroll * zoomMultiplier;
    //    zoom = Mathf.Clamp(zoom, minZoom, maxZoom);

    //    float smoothZoom = Mathf.SmoothDamp(
    //        vcam.m_Lens.OrthographicSize,
    //        zoom,
    //        ref velocity,
    //        smoothTime
    //    );

    //    vcam.m_Lens.OrthographicSize = smoothZoom;
    //}
}

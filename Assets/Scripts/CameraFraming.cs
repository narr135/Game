using UnityEngine;

[RequireComponent(typeof(Camera))]
public class CameraFraming : MonoBehaviour
{
    [SerializeField] private float arenaHalfWidth = 3.1f;
    [SerializeField] private float minHalfHeight = 1.55f;

    private Camera targetCamera;

    private void Awake()
    {
        targetCamera = GetComponent<Camera>();
    }

    private void LateUpdate()
    {
        if (targetCamera == null)
            return;

        float aspect = Mathf.Max(0.01f, targetCamera.aspect);
        float requiredHeight = arenaHalfWidth / aspect;

        targetCamera.orthographic = true;
        targetCamera.orthographicSize = Mathf.Max(minHalfHeight, requiredHeight);
    }
}

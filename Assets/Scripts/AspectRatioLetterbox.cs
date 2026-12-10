using UnityEngine;

[RequireComponent(typeof(Camera))]
public class AspectRatioLetterbox : MonoBehaviour
{
    [Tooltip("기준 가로 비율 (예: 16)")]
    public float targetWidth = 16f;

    [Tooltip("기준 세로 비율 (예: 9)")]
    public float targetHeight = 9f;

    private Camera cam;

    void Awake()
    {
        cam = GetComponent<Camera>();
        UpdateViewport();
    }

    void OnRectTransformDimensionsChange()
    {
        if (cam != null)
        {
            UpdateViewport();
        }
    }

    public void UpdateViewport()
    {
        float targetAspect = targetWidth / targetHeight;
        float windowAspect = (float)Screen.width / Screen.height;
        float scaleHeight = windowAspect / targetAspect;

        if (scaleHeight < 1.0f)
        {
            // 화면이 기준 비율보다 세로로 더 길거나 좁은 경우(상하 레터박스)
            Rect rect = cam.rect;
            rect.width = 1.0f;
            rect.height = scaleHeight;
            rect.x = 0;
            rect.y = (1.0f - scaleHeight) / 2.0f;
            cam.rect = rect;
        }
        else
        {
            // 화면이 기준 비율보다 가로로 더 넓은 경우(좌우 검정 여백 / 필러박스)
            float scaleWidth = 1.0f / scaleHeight;
            Rect rect = cam.rect;
            rect.width = scaleWidth;
            rect.height = 1.0f;
            rect.x = (1.0f - scaleWidth) / 2.0f;
            rect.y = 0;
            cam.rect = rect;
        }
    }
}
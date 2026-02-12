using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(RectTransform))]
public class SafeAreaFitter : MonoBehaviour
{
    [Header("Optional paddings (pixels)")]
    public int paddingLeft = 0;
    public int paddingRight = 0;
    public int paddingTop = 0;
    public int paddingBottom = 0;

    Rect lastSafeArea = Rect.zero;
    ScreenOrientation lastOrientation = ScreenOrientation.AutoRotation;
    RectTransform rectTransform;

    void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        ApplySafeArea();
    }

    void OnEnable()
    {
        lastSafeArea = Rect.zero;
        lastOrientation = Screen.orientation;
        ApplySafeArea();
    }

    void Update()
    {
        if (Screen.safeArea != lastSafeArea || Screen.orientation != lastOrientation)
        {
            ApplySafeArea();
        }
    }

    void ApplySafeArea()
    {
        Rect safe = Screen.safeArea;

        lastSafeArea = safe;
        lastOrientation = Screen.orientation;

        Vector2 anchorMin = safe.position;
        Vector2 anchorMax = safe.position + safe.size;

        float w = Screen.width;
        float h = Screen.height;

        anchorMin.x = (anchorMin.x + paddingLeft) / w;
        anchorMin.y = (anchorMin.y + paddingBottom) / h;
        anchorMax.x = (anchorMax.x - paddingRight) / w;
        anchorMax.y = (anchorMax.y - paddingTop) / h;

        anchorMin.x = Mathf.Clamp01(anchorMin.x);
        anchorMin.y = Mathf.Clamp01(anchorMin.y);
        anchorMax.x = Mathf.Clamp01(anchorMax.x);
        anchorMax.y = Mathf.Clamp01(anchorMax.y);

        rectTransform.anchorMin = anchorMin;
        rectTransform.anchorMax = anchorMax;

        rectTransform.offsetMin = Vector2.zero;
        rectTransform.offsetMax = Vector2.zero;

    }
}

using UnityEngine;
using UnityEngine.UI;

public class ProgressBarFill : MonoBehaviour
{
    [Header("UI Elements")]
    public RectTransform backgroundBar;
    public RectTransform fillBar;       // Thanh fill chạy
    public RectTransform startIcon;     // Icon nhân vật chạy theo
    public RectTransform endIcon;       // Icon đích (cố định)

    [Header("Settings")]
    public float totalTime = 120f;

    private float timer = 0f;
    private float fullWidth;

    void Start()
    {
        // Lấy chiều dài đầy đủ của thanh
        fullWidth = backgroundBar.sizeDelta.x;

        // Ẩn fill ban đầu
        fillBar.sizeDelta = new Vector2(0, fillBar.sizeDelta.y);
    }

    void Update()
    {
        timer += Time.deltaTime;
        float t = Mathf.Clamp01(timer / totalTime);

        UpdateFill(t);
        UpdateStartIconPosition(t);
    }

    void UpdateFill(float t)
    {
        // Thanh fill lớn dần từ 0 → fullWidth
        float newWidth = Mathf.Lerp(0, fullWidth, t);
        fillBar.sizeDelta = new Vector2(newWidth, fillBar.sizeDelta.y);
    }

    void UpdateStartIconPosition(float t)
    {
        // Lấy điểm start và end bằng localPosition
        float startX = backgroundBar.localPosition.x - fullWidth / 2f;
        float endX = backgroundBar.localPosition.x + fullWidth / 2f;

        // Icon chạy theo đúng tiến độ
        float newX = Mathf.Lerp(startX, endX, t);

        Vector2 iconPos = startIcon.anchoredPosition;
        iconPos.x = newX;
        startIcon.anchoredPosition = iconPos;
    }
}

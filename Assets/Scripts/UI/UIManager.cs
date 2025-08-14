using UnityEngine;

public class ScoreUI : MonoBehaviour
{
    private RectTransform rectTransform;

    [Header("Portrait Settings")]
    public Vector2 anchorMinPortrait = new Vector2(0, 1);
    public Vector2 anchorMaxPortrait = new Vector2(0, 1);
    public Vector2 pivotPortrait = new Vector2(0, 1);
    public Vector2 anchoredPositionPortrait = new Vector2(10, -10);

    [Header("Landscape Settings")]
    public Vector2 anchorMinLandscape = new Vector2(0, 1);
    public Vector2 anchorMaxLandscape = new Vector2(0, 1);
    public Vector2 pivotLandscape = new Vector2(0, 1);
    public Vector2 anchoredPositionLandscape = new Vector2(10, -10);

    void Start()
    {
        rectTransform = GetComponent<RectTransform>();
        UpdatePosition();
    }

    void Update()
    {
        UpdatePosition();
    }

    void UpdatePosition()
    {
        bool isPortrait = Screen.width < Screen.height;

        if (isPortrait)
        {
            rectTransform.anchorMin = anchorMinPortrait;
            rectTransform.anchorMax = anchorMaxPortrait;

            rectTransform.pivot = pivotPortrait;

            rectTransform.anchoredPosition = anchoredPositionPortrait;
        }
        else
        {
            rectTransform.anchorMin = anchorMinLandscape;
            rectTransform.anchorMax = anchorMaxLandscape;

            rectTransform.pivot = pivotLandscape;
            
            rectTransform.anchoredPosition = anchoredPositionLandscape;
        }
    }

    
}

using UnityEngine;
using DG.Tweening;
using System.Collections;

public class MonkeyController : MonoBehaviour
{
    public float currentLimitX;
    public float limitXPortrait = 3.5f;
    public float limitXLandscape = 7f;
    public float moveSpeed = 5f;
    public float moveSpeedPortrait = 3f;
    public float moveSpeedLandscape = 5f;

    public Vector3 scalePortrait = new Vector3(0.8f, 0.8f, 1f);
    public Vector3 scaleLandscape = new Vector3(1f, 1f, 1f);

    private int moveDirection = 0;
    private SpriteRenderer spriteRenderer;

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        bool isPortrait = Screen.width < Screen.height;

        currentLimitX = isPortrait ? limitXPortrait : limitXLandscape;
        transform.localScale = isPortrait ? scalePortrait : scaleLandscape;

        moveSpeed = isPortrait ? moveSpeedPortrait : moveSpeedLandscape;

        // Xác định giới hạn theo hướng màn hình
        if (Screen.width < Screen.height)
            currentLimitX = limitXPortrait;
        else
            currentLimitX = limitXLandscape;

        // PC - Chuột
        if (Application.isEditor || Application.platform == RuntimePlatform.WindowsPlayer)
        {
            if (Input.GetMouseButton(0))
            {
                Vector3 mouseWorld = Camera.main.ScreenToWorldPoint(Input.mousePosition);
                float screenMiddle = Camera.main.ScreenToWorldPoint(new Vector3(Screen.width / 2f, 0, 0)).x;

                if (mouseWorld.x < screenMiddle)
                    moveDirection = -1;
                else
                    moveDirection = 1;
            }
            else
            {
                moveDirection = 0;
            }
        }
        // Mobile - Cảm ứng
        else if (Input.touchCount > 0)
        {
            Touch touch = Input.GetTouch(0);
            Vector3 touchWorld = Camera.main.ScreenToWorldPoint(touch.position);
            float screenMiddle = Camera.main.ScreenToWorldPoint(new Vector3(Screen.width / 2f, 0, 0)).x;

            if (touch.phase == TouchPhase.Began || touch.phase == TouchPhase.Stationary || touch.phase == TouchPhase.Moved)
            {
                if (touchWorld.x < screenMiddle)
                    moveDirection = -1;
                else
                    moveDirection = 1;
            }
            else if (touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled)
            {
                moveDirection = 0;
            }
        }
        else
        {
            moveDirection = 0;
        }

        // Di chuyển
        Vector3 pos = transform.position;
        pos.x += moveDirection * moveSpeed * Time.deltaTime;
        pos.x = Mathf.Clamp(pos.x, -currentLimitX, currentLimitX);
        transform.position = pos;

        // Lật sprite khi đổi hướng
        if (moveDirection != 0)
            spriteRenderer.flipX = moveDirection > 0;
    }

    public void ShakeMonkey()
    {
        // Dừng tween cũ nếu đang chạy
        transform.DOKill();

        // Lắc nhẹ
        transform.DOShakePosition(
            duration: 0.3f,   // thời gian rung
            strength: new Vector3(0.1f, 0.1f, 0), // biên độ rung
            vibrato: 10,      // số lần rung trong duration
            randomness: 90    // độ ngẫu nhiên
        ).OnComplete(() =>
        {
        });
    }
}




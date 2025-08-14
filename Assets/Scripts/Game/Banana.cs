using UnityEngine;

public class Banana : MonoBehaviour
{
    private GameManager gameManager;

    public Vector3 scalePortrait = new Vector3(0.8f, 0.8f, 1f);
    private Vector3 originalScale;

    public float rotationSpeed = 180f;

    private void Awake()
    {
        gameManager = Object.FindFirstObjectByType<GameManager>();

        if (gameManager == null)
        {
            Debug.LogError("Không tìm thấy GameManager trong scene!");
        }

        originalScale = transform.localScale;

        UpdateScale();
    }

    private void Update()
    {
        transform.Rotate(0f, 0f, rotationSpeed * Time.deltaTime);
    }

    void UpdateScale()
    {
        bool isPortrait = Screen.width < Screen.height;

        transform.localScale = isPortrait ? scalePortrait : originalScale;
    }


    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Monkey"))
        {
            SoundManager.Instance.PlaySFX("Tick");

            gameManager.AddScore(1);

            EffectManager.instance.SpawnStars(collision.transform.position + new Vector3(0.5f, 1.3f, 0));

            Destroy(gameObject);
        }
        else if (collision.CompareTag("Ground"))
        {
            Destroy(gameObject);
        }
    }
}

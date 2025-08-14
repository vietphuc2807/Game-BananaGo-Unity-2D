using UnityEngine;

public class Bomb : MonoBehaviour
{
    private GameManager gameManager;

    public float rotationSpeed = 180f; 
    public Vector3 scalePortrait = new Vector3(0.8f, 0.8f, 1f); 
    private Vector3 originalScale; 

    private void Awake()
    {
        gameManager = FindFirstObjectByType<GameManager>();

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
            SoundManager.Instance.PlaySFX("explosion_dull");
            
            gameManager.AddScore(-2);

            gameManager.LoseHeart();

            EffectManager.instance.SpawnBombEffect(transform.position);

            MonkeyController monkey = collision.GetComponent<MonkeyController>();
            if (monkey != null) 
            {
                monkey.ShakeMonkey();
            }

            Destroy(gameObject);
        }
        else if (collision.CompareTag("Ground"))
        {
            Destroy(gameObject);
        }
    }
}

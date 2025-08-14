using UnityEngine;
using DG.Tweening;

public class StarEffect : MonoBehaviour
{
     public float spreadRadius = 0.5f; // Độ rộng sao bay ra
    public float moveUpDistance = 1f; // Bay cao
    public float duration = 0.8f;     // Thời gian bay
    public float fadeDuration = 0.3f; // Mờ dần

    private SpriteRenderer sr;

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
    }

    public void PlayEffect()
    {
        // Random hướng bay
        float randomX = Random.Range(-spreadRadius, spreadRadius);
        Vector3 targetPos = transform.position + new Vector3(randomX, moveUpDistance, 0);

        // Bay lên
        transform.DOMove(targetPos, duration).SetEase(Ease.OutQuad);

        // Mờ dần
        sr.DOFade(0, fadeDuration).SetDelay(duration - fadeDuration);

        // Xoá object
        Destroy(gameObject, duration);
    }
}

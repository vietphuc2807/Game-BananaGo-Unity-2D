using UnityEngine;
using DG.Tweening;

public class BombEffect : MonoBehaviour
{
    public float scaleUp = 1.5f; // phóng to khi nổ
    public float duration = 0.5f; // thời gian nổ

    public void PlayEffect()
    {
        // Reset scale về 0 để hiệu ứng phóng to rõ ràng
        transform.localScale = Vector3.zero;

        // Phóng to rồi biến mất
        transform.DOScale(scaleUp, duration / 2).SetEase(Ease.OutBack)
                 .OnComplete(() =>
                 {
                     transform.DOScale(0, duration / 2).SetEase(Ease.InBack)
                              .OnComplete(() =>
                              {
                                  Destroy(gameObject);
                              });
                 });
    }
}

using UnityEngine;

public class EffectManager : MonoBehaviour
{
    public static EffectManager instance;

    public GameObject starPrefab;
    public GameObject bombEffectPrefab;

    void Awake()
    {
        instance = this;
    }

    public void SpawnStars(Vector3 position, int count = 5)
    {
        for (int i = 0; i < count; i++)
        {
            GameObject star = Instantiate(starPrefab, position, Quaternion.identity);
            star.GetComponent<StarEffect>().PlayEffect();
        }
    }

    public void SpawnBombEffect(Vector3 position)
    {
        GameObject bomb = Instantiate(bombEffectPrefab, position, Quaternion.identity);
        bomb.GetComponent<BombEffect>().PlayEffect();
    }
}

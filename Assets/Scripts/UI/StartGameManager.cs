using UnityEngine;
using TMPro;
using DG.Tweening;
using UnityEngine.EventSystems;

public class StartGameManager : MonoBehaviour
{
    public GameObject logoGame;
    public GameObject message;
    public TextMeshProUGUI countText;
    public GameObject monkey;
    public GameObject scoreText;
    public GameObject heartPopup;
    public BananaSpawner bananaSpawner;
    public GameObject buttonSettings;

    // Vi tri cua countText lam animation 
    private Vector3 middlePos;
    private Vector3 leftPos;
    private Vector3 rightPos;

    private bool isCounting = false;

    void Start()
    {
        // Lay vi tri cua countText
        middlePos = countText.transform.position;

        // Tinh toan vi tri ben trai va ben phai
        leftPos = middlePos + Vector3.left * 1000;

        rightPos = middlePos + Vector3.right * 1000;

        // Dat text countText o ngoai man hinh ben trai 
        countText.transform.position = leftPos;

        logoGame.gameObject.SetActive(true);

        message.gameObject.SetActive(true);

        countText.gameObject.SetActive(false);

        monkey.gameObject.SetActive(false);

        SoundManager.Instance.PlayMusic("Caketown 1", true);
    }

    public void StartGame()
    {   
        if (!isCounting)
        {
            StartCoroutine(StartCountdown());
        }
    }

    private System.Collections.IEnumerator StartCountdown()
    {
        SoundManager.Instance.StopMusic("Caketown 1");

        isCounting = true;

        buttonSettings.SetActive(false);

        // An logo game va message di 
        logoGame.SetActive(false);

        message.SetActive(false);

        monkey.gameObject.SetActive(true);

        // Hien text dem 1 2 3
        countText.gameObject.SetActive(true);

        for (int i = 3; i > 0; i--)
        {
            SoundManager.Instance.PlaySFX("game-start-317318");

            countText.rectTransform.DOKill();

            countText.rectTransform.position = leftPos;

            countText.text = i.ToString();

            Sequence seq = DOTween.Sequence();

            // 1. Bay vào giữa
            seq.Append(countText.rectTransform.DOMove(middlePos, 0.5f).SetEase(Ease.OutBack));

            // 2. Giữ 0.3s
            seq.AppendInterval(0.5f);

            // Đợi sequence chạy xong
            yield return seq.WaitForCompletion();
        }

        SoundManager.Instance.PlaySFX("Start");
        
        countText.rectTransform.position = leftPos;
        countText.text = "START";

        Sequence startSeq = DOTween.Sequence();
        startSeq.Append(countText.rectTransform.DOMove(middlePos, 0.5f).SetEase(Ease.OutBack));
        startSeq.AppendInterval(0.5f);
        yield return startSeq.WaitForCompletion();

        SoundManager.Instance.PlayMusic("monkey_island_band_loop", true);

        // An countdown va bat dau game 
        countText.gameObject.SetActive(false);

        scoreText.gameObject.SetActive(true);

        heartPopup.gameObject.SetActive(true);
        
        bananaSpawner.StartSpawning();
        }
    }

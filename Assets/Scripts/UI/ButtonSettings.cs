using UnityEngine;

public class ButtonSettings : MonoBehaviour
{
    public GameObject popupSetting;
    public GameObject logoGame;

    public void OpenSetting()
    {
        SoundManager.Instance.PlaySFX("click");

        popupSetting.SetActive(true);

        logoGame.SetActive(false);

        popupSetting.transform.SetAsLastSibling();
    }

    public void CloseSetting()
    {
        SoundManager.Instance.PlaySFX("click");

        popupSetting.SetActive(false);

        logoGame.SetActive(true);
    }
}

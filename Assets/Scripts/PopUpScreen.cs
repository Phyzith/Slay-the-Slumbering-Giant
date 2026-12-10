using UnityEngine;

public class PopUpScreen : MonoBehaviour
{
    public GameObject popup;
    [SerializeField] private UIManager uiManager;

    void Update()
    {
        if (Input.anyKeyDown && uiManager.prologueUI.alpha <= 0)
        {
                popup.SetActive(false);
        }
    }
}

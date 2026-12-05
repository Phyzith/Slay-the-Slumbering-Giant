using UnityEngine;

public class PopUpScreen : MonoBehaviour
{
    public GameObject popup;

    void Update()
    {
        if (Input.anyKeyDown)
        {
            popup.SetActive(false);
        }
    }
}

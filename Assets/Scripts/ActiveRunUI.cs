using UnityEngine;

public class ActiveRunUI : MonoBehaviour
{
    public DataManager dataManager;

    void Start()
    {
        if (dataManager.isRunActive)
        {
            gameObject.SetActive(true);
        } else {
            gameObject.SetActive(false);
        }
    }
}

using UnityEngine;
using UnityEngine.EventSystems;
using DG.Tweening;

public class MoveRibbonUI : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public AudioManager audioManager;
    public float moveDistance = 25f;
    private RectTransform rectTransform;
    private Vector2 origPos;

    void Start()
    {
        rectTransform = transform.GetComponent<RectTransform>();

        rectTransform.anchoredPosition -= new Vector2(moveDistance, 0f);
        origPos = rectTransform.anchoredPosition;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        Debug.Log("Button Entered");
        audioManager.PlayAudio("Cloth1");
        rectTransform.DOKill();
        rectTransform.DOAnchorPos(origPos + new Vector2(moveDistance, 0f), 1f).SetUpdate(true);;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        Debug.Log("Button Exited");
        audioManager.PlayAudio("Cloth2");
        rectTransform.DOKill();
        rectTransform.DOAnchorPos(origPos, .25f).SetUpdate(true);;
    }
}
using UnityEngine;
using UnityEngine.EventSystems;
using DG.Tweening;

public class MoveRibbonUI : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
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
        rectTransform.DOKill();
        rectTransform.DOAnchorPos(origPos + new Vector2(moveDistance, 0f), 1f);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        Debug.Log("Button Exited");
        rectTransform.DOKill();
        rectTransform.DOAnchorPos(origPos, .25f);
    }
}
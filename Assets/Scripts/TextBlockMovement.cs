
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
using TMPro;

/*

public class TextBlockMovement : MonoBehaviour
{
    private const float NORMAL_DURATION = 80f;
    private const float FAST_DURATION = 5f;

    private RectTransform rectTransform;
    private Tween scrollTween;

    void Start()
    {
        rectTransform = GetComponent<RectTransform>();
        Vector2 targetPos = rectTransform.anchoredPosition + new Vector2(0, rectTransform.rect.height * 1f);

        scrollTween = rectTransform
            .DOAnchorPos(targetPos, NORMAL_DURATION)
            .SetEase(Ease.Linear)   // default is OutQuad, which slows to a crawl at the end
            .SetLink(gameObject);   // auto-kills the tween if this object is destroyed
    }

    void Update()
    {
        // speeds up while the mouse button is held
        scrollTween.timeScale = Input.GetMouseButton(0)
            ? NORMAL_DURATION / FAST_DURATION   // about 8.3x faster
            : 1f;
    }
}
*/

public class TextBlockMovement : MonoBehaviour
{
    [SerializeField] private RectTransform button;    // the Venture Forth button
    [SerializeField] private RectTransform viewport;  // the visible area: the Canvas or a masked panel
    [SerializeField] private float bottomMargin = 50f; // gap between the button and the bottom of the view
    [SerializeField] private float scrollSpeed = 40f;  // units per second
    [SerializeField] private float fastMultiplier = 8f;

    private RectTransform rectTransform;
    private Tween scrollTween;

    void Start()
    {
        rectTransform = GetComponent<RectTransform>();

        // makes sure TMP and the Content Size Fitter have their final sizes before measuring
        foreach (var t in GetComponentsInChildren<TMP_Text>()) t.ForceMeshUpdate();
        LayoutRebuilder.ForceRebuildLayoutImmediate(rectTransform);
        Canvas.ForceUpdateCanvases();

        // measures in the parent's space so the distance matches anchoredPosition
        RectTransform parent = (RectTransform)rectTransform.parent;
        float buttonBottom   = BottomY(button, parent);
        float viewportBottom = BottomY(viewport, parent);

        float distance = (viewportBottom + bottomMargin) - buttonBottom;
        if (distance <= 0f) return; // the button is already visible, so there's nothing to scroll

        Vector2 targetPos = rectTransform.anchoredPosition + new Vector2(0, distance);

        scrollTween = rectTransform
            .DOAnchorPos(targetPos, scrollSpeed)
            .SetSpeedBased(true)
            .SetEase(Ease.Linear)
            .SetLink(gameObject);
    }

    void Update()
    {
        if (scrollTween == null || !scrollTween.IsActive()) return;

        scrollTween.timeScale = Input.GetMouseButton(0) ? fastMultiplier : 1f; // speeds up while the mouse button is held
    }

    // the bottom edge of a RectTransform, expressed in another RectTransform's local space
    private static float BottomY(RectTransform rect, RectTransform space)
    {
        Vector3[] corners = new Vector3[4];
        rect.GetWorldCorners(corners); // [0] = bottom left
        return space.InverseTransformPoint(corners[0]).y;
    }
}

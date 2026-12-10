using UnityEngine;
using DG.Tweening;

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
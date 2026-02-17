using UnityEngine;
using DG.Tweening;

public class TextAnimation : MonoBehaviour
{
    [SerializeField] private float moveDistance = 30f;
    [SerializeField] private float duration = 1f;
    private RectTransform rectTransform;
    private Vector2 originalPos;

    private void Start()
    {
        rectTransform = GetComponent<RectTransform>();
        originalPos = rectTransform.anchoredPosition;

        rectTransform.DOAnchorPosY(originalPos.y + moveDistance, duration)
            .SetEase(Ease.InOutSine)
            .SetLoops(-1, LoopType.Yoyo);
    }
}
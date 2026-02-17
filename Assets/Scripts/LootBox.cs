using DG.Tweening;
using Scroll;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(EndlessScroll))]
public class LootBox : MonoBehaviour
{
    [SerializeField] private RectTransform itemsRect;
    [SerializeField] private float scrollingMaxSpeed;
    [SerializeField] private float accelDuration;
    [SerializeField] private float stopPosition;
    [SerializeField] private float startStopPosition;
    [SerializeField] private float overShootAmount;
    [SerializeField] private float overShootDuration;
    [SerializeField] private float backDuration;
    [SerializeField] private ChestAnimation chestAnimation;
    [SerializeField] private ParticleSystem beam;
    [SerializeField] private ParticleSystem chestGlow;
    [SerializeField] private ParticleSystem portal;
    [SerializeField] private ParticleSystem orb;
    [SerializeField] private TextMeshProUGUI rewardText;
    [SerializeField] private Image itemSlot;

    private bool rolling;
    private bool stopping;
    private float currentSpeed;
    private EndlessScroll endlessScroll;


    private void Awake()
    {
        endlessScroll = GetComponent<EndlessScroll>();
    }

    public void StartRolling()
    {
        endlessScroll.enabled = true;
     
        orb.Stop();
        rewardText.DOFade(0f, 0.4f);
        itemSlot.DOFade(1f, 0.4f);
        var vector2 = itemsRect.anchoredPosition;
        vector2.y = 0;
        itemsRect.anchoredPosition = vector2;

        chestAnimation.PlayOpen();
        DOVirtual.DelayedCall(0.5f, () =>
        {
            beam.Play();
            chestGlow.Play();
            portal.Play();
        });
        rolling = true;
        DOTween.To(
                () => 0,
                x => currentSpeed = x,
                scrollingMaxSpeed,
                accelDuration
            )
            .SetEase(Ease.InCubic);
    }

    public void StopRolling()
    {
        stopping = true;
        rolling = false;
    }


    private void Update()
    {
        if (rolling)
        {
            ScrollWithCurrentSpeed();
        }

        if (stopping && itemsRect.anchoredPosition.y > stopPosition && itemsRect.anchoredPosition.y < startStopPosition)
        {
            ScrollWithCurrentSpeed();
        }
        else if (stopping)
        {
            print(itemsRect.anchoredPosition.y);
            endlessScroll.enabled = false;
            DOTween.To(
                () => itemsRect.anchoredPosition.y,
                y => itemsRect.anchoredPosition = new Vector2(itemsRect.anchoredPosition.x, y),
                stopPosition,
                overShootDuration
            ).SetEase(Ease.OutBack, overShootAmount).OnComplete(() =>
            {
                orb.Play();
                beam.Play();
                chestGlow.Stop();
                portal.Stop();
            });
            stopping = false;
        }
    }

    private void ScrollWithCurrentSpeed()
    {
        var vector2 = itemsRect.anchoredPosition;
        vector2.y += Time.deltaTime * currentSpeed;
        itemsRect.anchoredPosition = vector2;
    }
}
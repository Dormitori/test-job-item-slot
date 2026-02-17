using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Scroll
{
    public class EndlessScroll : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private List<Sprite> itemSprites;
        [SerializeField] private Image imagePrefab;
        [SerializeField] private RectTransform itemsRect;
        [SerializeField] private AudioSource clickSound;

        [Header("Settings")]
        [SerializeField] private int firstImagesScrollCount;

        private readonly List<Image> pooledImages = new();
        private float oneImageScrollAmount;
        private float nextImageScrollAmount;
        private int scrolledImagesCount;

        private void Start()
        {
            foreach (var itemSprite in itemSprites)
            {
                var image = Instantiate(imagePrefab, transform);
                image.sprite = itemSprite;
                pooledImages.Add(image);
            }

            var verticalLayoutGroup = GetComponent<VerticalLayoutGroup>();
            var spacing = verticalLayoutGroup.spacing;
            var imageHeight = imagePrefab.GetComponent<RectTransform>().rect.size.y;
            oneImageScrollAmount = imageHeight + spacing;
            nextImageScrollAmount = oneImageScrollAmount;
        }

        private void OnEnable()
        {
            nextImageScrollAmount = oneImageScrollAmount;
            scrolledImagesCount = 0;
        }

        private void Update()
        {
            var position = itemsRect.anchoredPosition;

            if (position.y > nextImageScrollAmount)
            {
                scrolledImagesCount++;
                nextImageScrollAmount += oneImageScrollAmount;
                clickSound.PlayOneShot(clickSound.clip);

                if (scrolledImagesCount >= firstImagesScrollCount)
                {
                    RecycleTopItem();
                    position.y -= oneImageScrollAmount;
                    nextImageScrollAmount -= oneImageScrollAmount;
                }
            }

            itemsRect.anchoredPosition = position;
        }

        private void RecycleTopItem()
        {
            var topImage = pooledImages[0];
            topImage.transform.SetAsLastSibling();
            pooledImages.Add(topImage);
            pooledImages.RemoveAt(0);
        }
    }
}

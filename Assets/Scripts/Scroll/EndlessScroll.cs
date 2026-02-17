using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Image = UnityEngine.UI.Image;

namespace Scroll
{
    public class EndlessScroll : MonoBehaviour
    {
        [SerializeField] private List<Sprite> itemSprites;
        [SerializeField] private Image imagePrefab;
        [SerializeField] private RectTransform itemsRect;
        [SerializeField] private int firstImagesScrollCount;
        [SerializeField] private AudioSource clickSound;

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
            var imageSize = imagePrefab.GetComponent<RectTransform>().rect.size.y;
            oneImageScrollAmount = imageSize + spacing;
            nextImageScrollAmount = oneImageScrollAmount;
        }

        private void OnEnable()
        {
            nextImageScrollAmount = oneImageScrollAmount;
            scrolledImagesCount = 0;
        }

        private void Update()
        {
            var vector2 = itemsRect.anchoredPosition;
            var scrollAmount = vector2.y;
            if (scrollAmount > nextImageScrollAmount)
            {
                scrolledImagesCount += 1;
                nextImageScrollAmount += oneImageScrollAmount;
                clickSound.PlayOneShot(clickSound.clip);
                if (scrolledImagesCount >= firstImagesScrollCount)
                {
                    pooledImages[0].transform.SetAsLastSibling();
                    pooledImages.Add(pooledImages[0]);
                    pooledImages.RemoveAt(0);
                    vector2.y -= oneImageScrollAmount;
                    nextImageScrollAmount -= oneImageScrollAmount;
                }
            }

            itemsRect.anchoredPosition = vector2;
        }
    }
}
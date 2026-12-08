using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace KurirRobot
{
    internal static class CourierVolumeControl
    {
        internal static Slider Add(RectTransform parent, string name, Rect position, Sprite trackSprite,
            Sprite fillSprite, Sprite thumbSprite, float value, UnityAction<float> onChange)
        {
            var area = Object(parent, name);
            area.anchorMin = area.anchorMax = new Vector2(0, 1);
            area.pivot = new Vector2(0, 1);
            area.anchoredPosition = new Vector2(position.x, -position.y);
            area.sizeDelta = position.size;

            var track = Stretch(area, "Track", new Vector2(0, 9), new Vector2(0, -9)).gameObject.AddComponent<Image>();
            track.sprite = trackSprite;
            track.type = trackSprite != null && trackSprite.border != Vector4.zero ? Image.Type.Sliced : Image.Type.Simple;
            track.pixelsPerUnitMultiplier = 3.6f;
            if (trackSprite == null)
                track.color = new Color32(28, 45, 65, 255);

            var fillArea = Stretch(track.rectTransform, "FillArea", new Vector2(10, 4), new Vector2(-10, -4));
            var fill = Stretch(fillArea, "Fill", Vector2.zero, Vector2.zero).gameObject.AddComponent<RawImage>();
            fill.raycastTarget = false;
            if (fillSprite != null)
            {
                // Use the straight center of the sprite so the rounded caps never stretch into the bar.
                var texture = fillSprite.texture;
                var strip = fillSprite.textureRect;
                fill.texture = texture;
                fill.uvRect = new Rect((strip.center.x - 1f) / texture.width, strip.yMin / texture.height,
                    2f / texture.width, strip.height / texture.height);
            }
            else
            {
                fill.color = new Color32(82, 199, 184, 255);
            }

            var handleArea = Stretch(area, "HandleArea", new Vector2(15, 0), new Vector2(-15, 0));
            var handleRect = Object(handleArea, "Thumb");
            handleRect.anchorMin = handleRect.anchorMax = new Vector2(0, 0.5f);
            handleRect.sizeDelta = new Vector2(36, 36);
            handleRect.anchoredPosition = Vector2.zero;
            var handle = handleRect.gameObject.AddComponent<Image>();
            handle.sprite = thumbSprite;
            handle.preserveAspect = true;
            if (thumbSprite == null)
                handle.color = new Color32(247, 194, 83, 255);

            var slider = area.gameObject.AddComponent<Slider>();
            slider.targetGraphic = handle;
            slider.fillRect = fill.rectTransform;
            slider.handleRect = handleRect;
            slider.SetValueWithoutNotify(value);
            slider.onValueChanged.AddListener(onChange);
            return slider;
        }

        private static RectTransform Object(Transform parent, string name)
        {
            var rect = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
            rect.SetParent(parent, false);
            return rect;
        }

        private static RectTransform Stretch(Transform parent, string name, Vector2 min, Vector2 max)
        {
            var rect = Object(parent, name);
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = min;
            rect.offsetMax = max;
            return rect;
        }
    }
}

using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace CountyMystery.UI
{
    public sealed class MenuHoverLight : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
        private Image lightStreak;
        private Image glow;
        private Button button;
        private Text menuLabel;
        private Color labelColor;
        private Vector3 labelScale;
        private bool isPrimary;
        private bool hovered;
        private float visibility;
        private float phase;
        private Vector2 center;
        private float travel;

        public static void Attach(Transform menu)
        {
            var source = menu.Find("Start/Water Glimmer")?.GetComponent<Image>();
            if (source == null || source.sprite == null) return;

            foreach (Button item in menu.GetComponentsInChildren<Button>(true))
            {
                var label = item.GetComponentInChildren<Text>();
                if (label == null) continue;

                var effect = item.gameObject.AddComponent<MenuHoverLight>();
                effect.Initialize(item, label, source.sprite, item.transform == source.transform.parent);
            }
        }

        private void Initialize(Button item, Text label, Sprite sprite, bool primary)
        {
            button = item;
            menuLabel = label;
            labelColor = label.color;
            labelScale = label.rectTransform.localScale;
            isPrimary = primary;
            label.raycastTarget = true;
            float textWidth = Mathf.Max(label.preferredWidth, label.fontSize * 2f);
            center = new Vector2(primary ? 0f : label.rectTransform.rect.xMin + textWidth * .5f, primary ? -23f : -15f);
            travel = textWidth * .46f;

            var layer = new GameObject("Hover Light", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            lightStreak = layer.GetComponent<Image>();
            lightStreak.sprite = sprite;
            lightStreak.raycastTarget = false;
            var rect = lightStreak.rectTransform;
            rect.SetParent(transform, false);
            rect.SetSiblingIndex(label.transform.GetSiblingIndex());
            rect.sizeDelta = new Vector2(primary ? 280f : 155f, primary ? 42f : 36f);
            glow = Instantiate(lightStreak, transform);
            glow.name = "Warm Hover Glow";
            glow.rectTransform.SetSiblingIndex(rect.GetSiblingIndex());
            glow.rectTransform.sizeDelta = new Vector2(primary ? 365f : 208f, primary ? 132f : 112f);
            glow.color = Color.clear;
            lightStreak.color = Color.clear;
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            if (!button.IsInteractable()) return;
            hovered = true;
            phase = 0f;
        }

        public void OnPointerExit(PointerEventData eventData) => hovered = false;

        private void Update()
        {
            float delta = Mathf.Min(Time.unscaledDeltaTime, .05f);
            visibility = Mathf.MoveTowards(visibility, hovered ? 1f : 0f, delta * (hovered ? 9f : 6f));
            if (!isPrimary) SetLabelEmphasis(visibility);
            if (visibility <= 0f)
            {
                lightStreak.color = Color.clear;
                glow.color = Color.clear;
                return;
            }

            phase = Mathf.Min(2f, phase + delta / .72f);
            float leg = phase <= 1f ? phase : 2f - phase;
            float sweep = Mathf.SmoothStep(-travel, travel, leg);
            lightStreak.rectTransform.anchoredPosition = center + Vector2.right * sweep;
            float pulse = 1f - Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(1.65f, 2f, phase));
            lightStreak.color = new Color(1f, 1f, 1f, visibility * pulse);
            glow.rectTransform.anchoredPosition = lightStreak.rectTransform.anchoredPosition;
            glow.color = new Color(1f, .74f, .30f, visibility * pulse * .91f);
        }

        private void SetLabelEmphasis(float amount)
        {
            if (menuLabel == null) return;
            menuLabel.rectTransform.localScale = labelScale * Mathf.Lerp(1f, 1.12f, amount);
            menuLabel.color = Color.Lerp(labelColor, new Color32(86, 152, 193, 255), amount);
        }

        private void OnDisable()
        {
            hovered = false;
            visibility = 0f;
            if (!isPrimary) SetLabelEmphasis(0f);
            if (lightStreak != null) lightStreak.color = Color.clear;
            if (glow != null) glow.color = Color.clear;
        }
    }
}






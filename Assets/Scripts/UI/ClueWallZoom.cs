using UnityEngine;
using UnityEngine.EventSystems;

namespace CountyMystery.UI
{
    public sealed class ClueWallZoom : MonoBehaviour, IScrollHandler
    {
        private const float MinimumScale = .45f;
        private const float MaximumScale = 1.55f;
        private const float ScrollFactor = 1.15f;

        [SerializeField] private RectTransform viewport;
        [SerializeField] private RectTransform content;

        internal Vector2 Position => content.anchoredPosition;

        public void Configure(RectTransform view, RectTransform board)
        {
            viewport = view;
            content = board;
        }

        internal Vector2 ScrollLimits(Vector2 viewportSize)
        {
            Vector2 scaledSize = Vector2.Scale(content.rect.size, content.localScale);
            float horizontalLimit = Mathf.Max(viewportSize.x * .42f, scaledSize.x * .5f - viewportSize.x * .08f);
            float verticalLimit = Mathf.Max(viewportSize.y * .38f, scaledSize.y * .5f);
            return new Vector2(horizontalLimit, verticalLimit);
        }

        internal void MoveTo(Vector2 position)
        {
            Vector2 limit = ScrollLimits(viewport.rect.size);
            content.anchoredPosition = new Vector2(Mathf.Clamp(position.x, -limit.x, limit.x),
                Mathf.Clamp(position.y, -limit.y, limit.y));
        }

        public void OnScroll(PointerEventData eventData)
        {
            float steps = eventData.scrollDelta.y;
            if (Mathf.Approximately(steps, 0f)) return;

            float previous = content.localScale.x;
            float next = Mathf.Clamp(previous * Mathf.Pow(ScrollFactor, steps), MinimumScale, MaximumScale);
            if (Mathf.Approximately(previous, next)) return;

            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(viewport, eventData.position,
                    eventData.enterEventCamera, out Vector2 pointer)) return;

            Vector2 offset = Position - pointer;
            content.localScale = new Vector3(next, next, 1f);
            MoveTo(pointer + offset * (next / previous));
            eventData.Use();
        }
    }
}

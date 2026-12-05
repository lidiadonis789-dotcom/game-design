using UnityEngine;
using UnityEngine.EventSystems;

namespace CountyMystery.UI
{
    public sealed class ClueWallPan : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
    {
        private RectTransform viewport;
        private ClueWallZoom navigation;

        private int? activePointer;
        private Vector2 startPointer;
        private Vector2 startPosition;

        internal void Configure(RectTransform view, ClueWallZoom wall)
        {
            viewport = view;
            navigation = wall;
        }

        public void OnBeginDrag(PointerEventData eventData)
        {
            if (navigation == null || activePointer.HasValue || eventData.button != PointerEventData.InputButton.Left) return;
            if (!TryGetLocalPointer(eventData.pressPosition, eventData.pressEventCamera, out startPointer)) return;

            activePointer = eventData.pointerId;
            startPosition = navigation.Position;
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (activePointer != eventData.pointerId || !TryGetLocalPointer(eventData.position, eventData.pressEventCamera, out Vector2 pointer)) return;

            navigation.MoveTo(startPosition + pointer - startPointer);
        }

        public void OnEndDrag(PointerEventData eventData)
        {
            if (activePointer == eventData.pointerId) activePointer = null;
        }

        private void OnDisable() => activePointer = null;

        private bool TryGetLocalPointer(Vector2 screenPosition, Camera eventCamera, out Vector2 position)
        {
            return RectTransformUtility.ScreenPointToLocalPointInRectangle(viewport, screenPosition,
                eventCamera, out position);
        }
    }
}


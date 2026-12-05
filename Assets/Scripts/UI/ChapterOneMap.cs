using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace CountyMystery.UI
{
    internal sealed class ChapterOneMap
    {
        internal const float RailWidth = 218f;
        private const float ThumbnailWidth = 112f;
        private const float ThumbnailHeight = 68f;
        private const float RowSpacing = 96f;
        private const float ChapterGap = 40f;
        private const float BoardPadding = 34f;
        private const float InitialScale = .75f;
        private const float AlignDuration = .24f;
        private const float TimelineX = 53f;
        private static readonly Color Ink = new Color32(47, 41, 38, 255);
        private static readonly Color Thread = new Color32(146, 34, 34, 255);
        private static readonly Color Selection = new Color32(244, 217, 188, 255);
        private readonly Button[] thumbnails = new Button[StoryRoute.Nodes.Length];
        private readonly Image[] photographs = new Image[StoryRoute.Nodes.Length];
        private readonly RectTransform[] threads = new RectTransform[StoryRoute.Nodes.Length];
        private readonly float[] rowOffsets = new float[StoryRoute.Nodes.Length];
        private readonly TimelineDay[] dayByNode = new TimelineDay[StoryRoute.Nodes.Length];
        private readonly List<TimelineDay> days = new List<TimelineDay>();
        private readonly RectTransform viewport, board, timeline;
        private readonly Image timelineLine;
        private readonly CanvasGroup newBadge;
        private readonly ClueWallZoom navigation;
        private float firstRowY;
        private int visibleDayCount;
        private Vector2 framedSize;
        private int lastCompleted = -1;
        private bool showingAll;
        private int selected = -1;

        internal ChapterOneMap(Transform map, GameUiController controller, Font font, Sprite pin)
        {
            var rail = (RectTransform)map.Find("Timeline Rail");
            rail.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, RailWidth);
            rail.Find("Header")?.gameObject.SetActive(false);
            rail.Find("Chapter Entry")?.gameObject.SetActive(false);
            viewport = (RectTransform)map.Find("Clue Viewport");
            viewport.offsetMin = new Vector2(RailWidth, viewport.offsetMin.y);
            board = (RectTransform)viewport.Find("Clue Board");
            board.Find("Chapter Clipping")?.gameObject.SetActive(false);
            board.Find("Chapter Pin")?.gameObject.SetActive(false);

            navigation = viewport.GetComponent<ClueWallZoom>();
            navigation.Configure(viewport, board);
            var oldPan = viewport.Find("Background").GetComponent<ClueWallPan>();
            if (oldPan != null) oldPan.enabled = false;
            var pan = viewport.GetComponent<ClueWallPan>();
            if (pan == null) pan = viewport.gameObject.AddComponent<ClueWallPan>();
            pan.Configure(viewport, navigation);

            timeline = new GameObject("Timeline Viewport", typeof(RectTransform), typeof(RectMask2D))
                .GetComponent<RectTransform>();
            timeline.SetParent(rail, false);
            timeline.anchorMin = Vector2.zero;
            timeline.anchorMax = Vector2.one;
            timeline.offsetMin = timeline.offsetMax = Vector2.zero;
            timelineLine = new GameObject("Timeline Line", typeof(RectTransform), typeof(Image)).GetComponent<Image>();
            timelineLine.transform.SetParent(timeline, false);
            timelineLine.rectTransform.anchorMin = timelineLine.rectTransform.anchorMax = new Vector2(0, .5f);
            timelineLine.color = new Color32(178, 151, 137, 255);
            timelineLine.raycastTarget = false;

            for (int i = 1; i < StoryRoute.Nodes.Length; i++)
            {
                bool chapterChange = !StoryRoute.IsSameChapter(i - 1, i);
                rowOffsets[i] = rowOffsets[i - 1] + RowSpacing + (chapterChange ? ChapterGap : 0);
            }
            string previousDay = null;
            for (int i = 0; i < StoryRoute.Nodes.Length; i++)
            {
                int index = i;
                ChapterOne.Node node = StoryRoute.Nodes[i];
                var card = new GameObject("Clipping " + node.Id, typeof(RectTransform), typeof(Image), typeof(Button))
                    .GetComponent<Button>();
                var cardRect = (RectTransform)card.transform;
                cardRect.SetParent(board, false);
                cardRect.sizeDelta = new Vector2(ThumbnailWidth, ThumbnailHeight);
                card.targetGraphic = card.GetComponent<Image>();
                card.onClick.AddListener(() => controller.OpenClue(index));
                thumbnails[i] = card;

                var photo = new GameObject("Clipping Photograph", typeof(RectTransform), typeof(Image)).GetComponent<Image>();
                photo.rectTransform.SetParent(cardRect, false);
                photo.rectTransform.anchorMin = Vector2.zero;
                photo.rectTransform.anchorMax = Vector2.one;
                photo.rectTransform.offsetMin = new Vector2(2, 2);
                photo.rectTransform.offsetMax = new Vector2(-2, -2);
                photo.sprite = ChapterOneView.Load(node.Thumbnail);
                photo.preserveAspect = true;
                photo.raycastTarget = false;
                photographs[i] = photo;

                if (i > 0) threads[i] = BuildThread(rowOffsets[i] - rowOffsets[i - 1] - ThumbnailHeight);

                string day = node.Time.Length >= 2 && node.Time[0] == '周' ? node.Time.Substring(0, 2) : node.Time;
                if (day == "周六" || day == "周日") day = "周末";
                if (day != previousDay)
                {
                    days.Add(BuildDay(day, i, font, pin));
                    previousDay = day;
                }
                dayByNode[i] = days[days.Count - 1];
            }
            newBadge = BuildNewBadge(font);
            Canvas.willRenderCanvases += Layout;
        }

        internal void Dispose() => Canvas.willRenderCanvases -= Layout;

        internal void Refresh(int completed, bool showAll)
        {
            if (completed == lastCompleted && showAll == showingAll) return;
            lastCompleted = completed;
            showingAll = showAll;
            int lastVisible = showAll ? thumbnails.Length - 1 : Mathf.Min(completed, thumbnails.Length - 1);
            firstRowY = rowOffsets[lastVisible] * .5f;
            board.sizeDelta = new Vector2(ThumbnailWidth + BoardPadding * 2,
                rowOffsets[lastVisible] + ThumbnailHeight + BoardPadding * 2);

            for (int i = 0; i < thumbnails.Length; i++)
            {
                bool visible = i <= lastVisible;
                Button card = thumbnails[i];
                card.gameObject.SetActive(visible);
                if (i > 0) threads[i].gameObject.SetActive(visible);
                if (!visible) continue;

                ((RectTransform)card.transform).anchoredPosition = new Vector2(0, RowY(i));
                card.image.color = Thread;
                if (i > 0) threads[i].anchoredPosition = new Vector2(0, (RowY(i - 1) + RowY(i)) * .5f);
            }

            visibleDayCount = 0;
            foreach (TimelineDay day in days)
            {
                bool visible = day.FirstNode <= lastVisible;
                day.Row.gameObject.SetActive(visible);
                if (visible) visibleDayCount++;
            }
            timelineLine.enabled = visibleDayCount > 1;

            newBadge.gameObject.SetActive(completed < thumbnails.Length);
            if (newBadge.gameObject.activeSelf)
            {
                var badgeRect = (RectTransform)newBadge.transform;
                badgeRect.SetParent(thumbnails[completed].transform, false);
                badgeRect.anchoredPosition = new Vector2(0, -ThumbnailHeight * .5f - 13);
            }
            if (framedSize != Vector2.zero) FocusOnProgress();
        }

        internal void Select(int index)
        {
            float now = Time.unscaledTime;
            TimelineDay day = dayByNode[index];
            int previous = selected;
            selected = index;
            if (previous >= 0)
            {
                thumbnails[previous].image.color = Thread;
                TimelineDay oldDay = dayByNode[previous];
                if (oldDay != day)
                {
                    oldDay.Highlight(false);
                    oldDay.Reset(now);
                }
            }
            thumbnails[index].image.color = Selection;
            day.Highlight(true);
            day.MoveTo(-rowOffsets[index], now);
        }

        internal Sprite Photograph(int index) => photographs[index].sprite;

        private float RowY(int index) => firstRowY - rowOffsets[index];

        private void Layout()
        {
            if (!viewport.gameObject.activeInHierarchy) return;
            Vector2 size = viewport.rect.size;
            if (size.x <= 0 || size.y <= 0) return;
            if (size != framedSize)
            {
                Vector2 previousSize = framedSize;
                framedSize = size;
                if (previousSize == Vector2.zero)
                {
                    board.localScale = new Vector3(InitialScale, InitialScale, 1);
                    FocusOnProgress();
                }
                else
                {
                    Vector2 position = board.anchoredPosition;
                    float oldLimit = navigation.ScrollLimits(previousSize).y;
                    if (Mathf.Approximately(Mathf.Abs(position.y), oldLimit))
                        position.y = Mathf.Sign(position.y) * navigation.ScrollLimits(size).y;
                    navigation.MoveTo(position);
                }
            }

            float now = Time.unscaledTime;
            for (int i = 0; i < visibleDayCount; i++)
            {
                TimelineDay day = days[i];
                day.Row.anchoredPosition = new Vector2(0, board.anchoredPosition.y + (firstRowY + day.YAt(now)) * board.localScale.y);
            }

            if (newBadge.gameObject.activeSelf)
                newBadge.alpha = Mathf.Lerp(.48f, 1f, Mathf.PingPong(now * 2.6f, 1f));

            if (timelineLine.enabled)
            {
                float top = days[0].Row.anchoredPosition.y;
                float bottom = days[visibleDayCount - 1].Row.anchoredPosition.y;
                timelineLine.rectTransform.anchoredPosition = new Vector2(TimelineX, (top + bottom) * .5f);
                timelineLine.rectTransform.sizeDelta = new Vector2(2, top - bottom);
            }
        }

        private void FocusOnProgress()
        {
            int row = Mathf.Clamp(lastCompleted, 0, StoryRoute.Nodes.Length - 1);
            navigation.MoveTo(new Vector2(0, -RowY(row) * board.localScale.y));
            if (selected < 0) return;
            dayByNode[selected].Highlight(false);
            dayByNode[selected].Reset(Time.unscaledTime);
            thumbnails[selected].image.color = Thread;
            selected = -1;
        }

        private TimelineDay BuildDay(string title, int index, Font font, Sprite pin)
        {
            var row = new GameObject("Timeline Day", typeof(RectTransform)).GetComponent<RectTransform>();
            row.SetParent(timeline, false);
            row.anchorMin = row.anchorMax = new Vector2(0, .5f);
            row.sizeDelta = Vector2.zero;

            var marker = new GameObject("Timeline Marker", typeof(RectTransform), typeof(Image)).GetComponent<Image>();
            marker.rectTransform.SetParent(row, false);
            marker.rectTransform.anchoredPosition = new Vector2(TimelineX, 0);
            marker.rectTransform.sizeDelta = new Vector2(15, 15);
            marker.sprite = pin;
            marker.raycastTarget = false;

            var label = new GameObject("Label", typeof(RectTransform), typeof(Text)).GetComponent<Text>();
            label.rectTransform.SetParent(row, false);
            label.rectTransform.anchoredPosition = new Vector2(133, 0);
            label.rectTransform.sizeDelta = new Vector2(110, 30);
            label.font = font;
            label.fontSize = 23;
            label.color = Ink;
            label.alignment = TextAnchor.MiddleLeft;
            label.text = title;
            label.raycastTarget = false;
            return new TimelineDay(row, label, index, -rowOffsets[index]);
        }

        private CanvasGroup BuildNewBadge(Font font)
        {
            var badge = new GameObject("NEW Badge", typeof(RectTransform), typeof(Image), typeof(CanvasGroup));
            var background = badge.GetComponent<Image>();
            background.rectTransform.SetParent(board, false);
            background.rectTransform.sizeDelta = new Vector2(50, 20);
            background.color = new Color32(183, 30, 37, 255);
            background.raycastTarget = false;

            var label = new GameObject("Label", typeof(RectTransform), typeof(Text)).GetComponent<Text>();
            label.rectTransform.SetParent(background.rectTransform, false);
            label.rectTransform.anchorMin = Vector2.zero;
            label.rectTransform.anchorMax = Vector2.one;
            label.rectTransform.offsetMin = label.rectTransform.offsetMax = Vector2.zero;
            label.font = font;
            label.fontSize = 15;
            label.fontStyle = FontStyle.Bold;
            label.color = Color.white;
            label.alignment = TextAnchor.MiddleCenter;
            label.text = "NEW";
            label.raycastTarget = false;

            var group = badge.GetComponent<CanvasGroup>();
            group.blocksRaycasts = false;
            badge.SetActive(false);
            return group;
        }

        private RectTransform BuildThread(float height)
        {
            var thread = new GameObject("Chapter Thread", typeof(RectTransform), typeof(Image)).GetComponent<Image>();
            thread.transform.SetParent(board, false);
            thread.transform.SetAsFirstSibling();
            thread.rectTransform.sizeDelta = new Vector2(2, height);
            thread.color = Thread;
            thread.raycastTarget = false;
            return thread.rectTransform;
        }

        private sealed class TimelineDay
        {
            internal readonly RectTransform Row;
            internal readonly int FirstNode;
            private readonly Text label;
            private readonly float startY;
            private float from, to, startedAt;

            internal TimelineDay(RectTransform row, Text label, int firstNode, float startY)
            {
                Row = row;
                FirstNode = firstNode;
                this.label = label;
                this.startY = startY;
                from = to = startY;
            }

            internal float YAt(float now) => Mathf.SmoothStep(from, to, (now - startedAt) / AlignDuration);

            internal void Reset(float now) => MoveTo(startY, now);

            internal void MoveTo(float y, float now)
            {
                from = YAt(now);
                to = y;
                startedAt = now;
            }

            internal void Highlight(bool active)
            {
                label.color = active ? Thread : Ink;
                label.fontStyle = active ? FontStyle.Bold : FontStyle.Normal;
            }
        }
    }
}

using UnityEngine;
using UnityEngine.UI;

namespace CountyMystery.UI
{
    internal sealed class CodexSection
    {
        private static readonly Color Ink = new Color32(37, 52, 71, 255);
        private static readonly Color Paper = new Color32(253, 251, 243, 255);
        private static readonly Color Blue = new Color32(219, 237, 245, 255);
        private static readonly Color Selected = new Color32(190, 220, 236, 255);
        private readonly RectTransform root;
        private readonly Font font;
        private readonly Button template;
        private readonly CodexProgress progress;

        internal GameObject Page => root.gameObject;

        internal CodexSection(Transform parent, Font font, Button template, CodexProgress progress)
        {
            this.font = font;
            this.template = template;
            this.progress = progress;
            root = Rect(parent, "Category Content", 1150, 515, 0, -45);
            Page.SetActive(false);
        }

        internal void Display(CodexCategory category, bool showAll)
        {
            for (int i = root.childCount - 1; i >= 0; i--)
            {
                Transform child = root.GetChild(i);
                child.gameObject.SetActive(false);
                child.SetParent(null, false);
                UnityEngine.Object.Destroy(child.gameObject);
            }
            Page.SetActive(true);

            var index = Block(root, "Entry Index", 344, 488, -390, 0, Paper);
            var detail = Block(root, "Entry Detail", 748, 488, 181, 0, Paper);
            var list = ScrollList(index.transform);
            var content = list.content;
            Text title = Label(detail.transform, "Entry Title", "", 350, 64, -160, 158, 33);
            Text body = Label(detail.transform, "Entry Description", "", 350, 255, -160, -19, 23);
            body.alignment = TextAnchor.UpperLeft;
            body.lineSpacing = 1.16f;
            var art = Block(detail.transform, "Entry Artwork", 326, 397, 183, 0, Color.white);
            art.preserveAspect = true;
            art.enabled = false;
            Text hint = Label(detail.transform, "Entry Hint", "选择一条记录查看详情", 560, 50, 0, 0, 25);
            hint.alignment = TextAnchor.MiddleCenter;

            Button selected = null;
            int row = 0;
            foreach (var entry in CodexCatalog.Entries)
            {
                if (entry.Category != category) continue;
                CodexCatalog.Revision revision = showAll
                    ? entry.Revisions[entry.Revisions.Length - 1]
                    : progress.Latest(entry);
                if (revision == null) continue;

                Button button = Entry(content, entry, row++);
                GameObject badge = CreateBadge(button.transform, font, new Vector2(114, 0));
                badge.SetActive(progress.IsUnread(entry));
                button.onClick.AddListener(() =>
                {
                    if (selected != null) selected.image.color = Blue;
                    selected = button;
                    button.image.color = Selected;
                    hint.gameObject.SetActive(false);
                    title.text = entry.Title;
                    body.text = revision.Description;
                    art.sprite = ChapterOneView.Load(revision.Artwork ?? entry.Artwork);
                    art.enabled = art.sprite != null;
                    progress.MarkRead(entry);
                    badge.SetActive(false);
                });
            }

            content.sizeDelta = new Vector2(0, row * 58 + 8);
            if (row == 0) hint.text = "条目会随剧情逐步解锁";
        }

        private static ScrollRect ScrollList(Transform parent)
        {
            var view = Block(parent, "List Viewport", 316, 458, 0, 0, Color.clear);
            view.raycastTarget = true;
            view.gameObject.AddComponent<RectMask2D>();
            var content = Rect(view.transform, "Rows", 0, 0, 0, 0);
            content.anchorMin = new Vector2(0, 1);
            content.anchorMax = Vector2.one;
            content.pivot = new Vector2(.5f, 1);
            content.anchoredPosition = Vector2.zero;
            var scroll = view.gameObject.AddComponent<ScrollRect>();
            scroll.viewport = view.rectTransform;
            scroll.content = content;
            scroll.horizontal = false;
            scroll.movementType = ScrollRect.MovementType.Clamped;
            scroll.scrollSensitivity = 36;
            return scroll;
        }

        private Button Entry(Transform parent, CodexCatalog.Entry entry, int row)
        {
            var button = UnityEngine.Object.Instantiate(template, parent, false);
            button.name = entry.Title;
            var rect = (RectTransform)button.transform;
            rect.anchorMin = rect.anchorMax = new Vector2(.5f, 1);
            rect.pivot = new Vector2(.5f, .5f);
            rect.sizeDelta = new Vector2(292, 49);
            rect.anchoredPosition = new Vector2(0, -30 - row * 58);
            button.image.sprite = null;
            button.image.color = Blue;
            button.transition = Selectable.Transition.ColorTint;
            var colors = ColorBlock.defaultColorBlock;
            colors.highlightedColor = new Color32(221, 245, 255, 255);
            colors.pressedColor = new Color32(155, 199, 227, 255);
            button.colors = colors;
            var label = button.GetComponentInChildren<Text>();
            label.fontSize = 22;
            label.text = entry.Title;
            label.alignment = TextAnchor.MiddleLeft;
            label.rectTransform.anchoredPosition = new Vector2(-24, 0);
            label.rectTransform.sizeDelta = new Vector2(214, 36);
            button.onClick = new Button.ButtonClickedEvent();
            return button;
        }

        internal static GameObject CreateBadge(Transform parent, Font font, Vector2 position)
        {
            var badge = Block(parent, "NEW Badge", 49, 23, position.x, position.y, new Color32(174, 37, 44, 255));
            var label = Rect(badge.transform, "Label", 49, 23, 0, 0).gameObject.AddComponent<Text>();
            label.font = font;
            label.fontSize = 14;
            label.fontStyle = FontStyle.Bold;
            label.alignment = TextAnchor.MiddleCenter;
            label.color = Color.white;
            label.text = "NEW";
            label.raycastTarget = false;
            return badge.gameObject;
        }

        private Text Label(Transform parent, string name, string value, float w, float h, float x, float y, int size)
        {
            var text = Rect(parent, name, w, h, x, y).gameObject.AddComponent<Text>();
            text.font = font;
            text.fontSize = size;
            text.color = Ink;
            text.alignment = TextAnchor.MiddleLeft;
            text.text = value;
            text.raycastTarget = false;
            return text;
        }

        private static Image Block(Transform parent, string name, float w, float h, float x, float y, Color color)
        {
            var image = Rect(parent, name, w, h, x, y).gameObject.AddComponent<Image>();
            image.color = color;
            image.raycastTarget = false;
            return image;
        }

        private static RectTransform Rect(Transform parent, string name, float w, float h, float x, float y)
        {
            var rect = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
            rect.SetParent(parent, false);
            rect.sizeDelta = new Vector2(w, h);
            rect.anchoredPosition = new Vector2(x, y);
            return rect;
        }
    }
}

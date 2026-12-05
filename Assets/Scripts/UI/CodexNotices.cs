using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace CountyMystery.UI
{
    internal sealed class CodexNotices
    {
        private const float Duration = 2.5f;
        private static readonly Vector2 Position = new Vector2(-28, -86);
        private readonly Queue<(string caption, string title)> pending = new Queue<(string, string)>();
        private readonly MonoBehaviour host;
        private readonly CanvasGroup group;
        private readonly RectTransform rect;
        private readonly Text caption, title;
        private Coroutine playback;

        internal CodexNotices(Transform dialogue, MonoBehaviour host, Font font)
        {
            this.host = host;
            var panel = new GameObject("Codex Notice", typeof(RectTransform), typeof(Image), typeof(CanvasGroup));
            group = panel.GetComponent<CanvasGroup>();
            group.blocksRaycasts = false;
            group.interactable = false;
            rect = (RectTransform)panel.transform;
            rect.SetParent(dialogue, false);
            rect.anchorMin = rect.anchorMax = rect.pivot = Vector2.one;
            rect.anchoredPosition = Position;
            rect.sizeDelta = new Vector2(348, 72);
            var background = panel.GetComponent<Image>();
            background.color = new Color32(29, 35, 44, 240);
            background.raycastTarget = false;

            var accent = new GameObject("Accent", typeof(RectTransform), typeof(Image)).GetComponent<Image>();
            accent.rectTransform.SetParent(rect, false);
            accent.rectTransform.anchorMin = new Vector2(0, 0);
            accent.rectTransform.anchorMax = new Vector2(0, 1);
            accent.rectTransform.pivot = new Vector2(0, .5f);
            accent.rectTransform.sizeDelta = new Vector2(4, 0);
            accent.rectTransform.anchoredPosition = Vector2.zero;
            accent.color = new Color32(229, 165, 117, 255);
            accent.raycastTarget = false;

            caption = Label("Notice Type", font, 16, 17, new Color32(249, 199, 158, 255));
            title = Label("Notice Title", font, 23, -10, new Color32(255, 247, 228, 255));
            panel.SetActive(false);
        }

        internal void Enqueue(CodexCatalog.Entry entry, bool isNew)
        {
            string category = CodexCatalog.CategoryNames[(int)entry.Category];
            string message = isNew ? "事典 · 解锁了新的" + category : "事典 · 已更新" + category + "记录";
            pending.Enqueue((message, entry.Title));
            if (playback == null) playback = host.StartCoroutine(Play());
        }

        internal void Clear()
        {
            if (playback != null) host.StopCoroutine(playback);
            playback = null;
            pending.Clear();
            group.gameObject.SetActive(false);
        }

        private IEnumerator Play()
        {
            while (pending.Count > 0)
            {
                (caption.text, title.text) = pending.Dequeue();
                group.alpha = 0;
                group.gameObject.SetActive(true);
                float elapsed = 0;
                while (elapsed < Duration)
                {
                    if (group.gameObject.activeInHierarchy)
                    {
                        elapsed += Time.unscaledDeltaTime;
                        float visibility = Mathf.Clamp01(Mathf.Min(elapsed / .17f, (Duration - elapsed) / .24f));
                        group.alpha = visibility;
                        rect.anchoredPosition = Position + Vector2.right * (1 - visibility) * 28;
                    }
                    yield return null;
                }
            }
            group.gameObject.SetActive(false);
            playback = null;
        }

        private Text Label(string name, Font font, int size, float y, Color color)
        {
            var text = new GameObject(name, typeof(RectTransform), typeof(Text)).GetComponent<Text>();
            text.rectTransform.SetParent(rect, false);
            text.rectTransform.sizeDelta = new Vector2(310, 28);
            text.rectTransform.anchoredPosition = new Vector2(1, y);
            text.font = font;
            text.fontSize = size;
            text.alignment = TextAnchor.MiddleLeft;
            text.color = color;
            text.raycastTarget = false;
            return text;
        }
    }
}

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace CountyMystery.UI
{
    internal sealed class GallerySection
    {
        private const int PageSize = 6;
        private static readonly Color Paper = new Color32(244, 225, 195, 255);
        private static readonly Color Ink = new Color32(47, 41, 38, 255);
        private static readonly Color Muted = new Color32(113, 105, 96, 255);
        private static readonly Color Selected = new Color32(219, 205, 185, 255);
        private static readonly Color Surface = new Color32(253, 251, 244, 232);
        private static readonly Color PreviewSurface = new Color32(18, 26, 33, 235);
        private static readonly Color PreviewMuted = new Color32(190, 181, 168, 255);
        private readonly GameUiController controller;
        private readonly GalleryProgress progress;
        private readonly Font font;
        private readonly RectTransform parent, root;
        private readonly GameObject overview, preview;
        private readonly Text collection, pageLabel, hint, previewTitle, previewDescription, previewCount, missingArt;
        private readonly Button previousPage, nextPage, previousArt, nextArt, closePreview;
        private readonly Image previewArt;
        private readonly Text musicTitle, musicPauseLabel;
        private readonly Button[] tabs = new Button[5];
        private readonly Card[] cards = new Card[PageSize];
        private readonly List<GalleryCatalog.Entry> entries = new List<GalleryCatalog.Entry>();
        private int chapter, page, selected = -1;
        private bool showAll;

        private sealed class Card
        {
            internal Button Button;
            internal Image Art, Frame;
            internal GameObject Lock;
            internal Text Caption;
        }

        internal GallerySection(Transform parent, Font font, GameUiController controller, GalleryProgress progress)
        {
            this.parent = (RectTransform)parent;
            this.font = font;
            this.controller = controller;
            this.progress = progress;
            // Support the checked-in scene as well as newly generated demo scenes.
            foreach (string name in new[] { "Title", "Alley", "Black Cat", "Back" })
            {
                Transform old = parent.Find(name);
                if (old != null) old.gameObject.SetActive(false);
            }
            Image background = parent.Find("Background")?.GetComponent<Image>();
            if (background != null && controller.galleryBackground != null)
            {
                background.sprite = controller.galleryBackground;
                var fit = background.gameObject.AddComponent<AspectRatioFitter>();
                fit.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
                fit.aspectRatio = background.sprite.rect.width / background.sprite.rect.height;
            }

            root = Rect(parent, "Gallery Content", Vector2.zero, new Vector2(1280, 720));
            overview = Rect(root, "Collection", Vector2.zero, new Vector2(1280, 720)).gameObject;
            Label(overview.transform, "Title", "画廊", new Vector2(-454, 294), new Vector2(270, 70), 52, Ink, TextAnchor.MiddleLeft);
            collection = Label(overview.transform, "Collection Count", "", new Vector2(420, 300), new Vector2(330, 38), 26, Ink, TextAnchor.MiddleRight);
            hint = Label(overview.transform, "Collection Hint", "", new Vector2(320, 263), new Vector2(530, 34), 18, Muted, TextAnchor.MiddleRight);
            Block(overview.transform, "Header Rule", new Vector2(0, 249), new Vector2(1160, 1), new Color32(166, 151, 133, 170));

            string[] names = { "全部影像", "第一章", "第二章", "第三章", "第四章" };
            for (int i = 0; i < tabs.Length; i++)
            {
                int category = i;
                tabs[i] = Control(overview.transform, "Chapter " + i, names[i],
                    new Vector2(-464 + i * 232, 220), new Vector2(216, 38), () => SelectChapter(category));
            }
            for (int i = 0; i < cards.Length; i++)
            {
                int slot = i;
                var surface = Block(overview.transform, "Artwork " + i,
                    new Vector2((i % 3 - 1) * 382, i < 3 ? 83 : -146), new Vector2(354, 214), Surface);
                surface.raycastTarget = true;
                var button = surface.gameObject.AddComponent<Button>();
                var art = Block(surface.transform, "Image", new Vector2(0, 15), new Vector2(334, 166), Color.white);
                art.preserveAspect = true;
                var frame = Block(surface.transform, "Frame", new Vector2(0, 15), new Vector2(354, 184), Color.white);
                frame.sprite = controller.galleryFrame;
                if (frame.sprite == null) frame.color = Color.clear;
                button.targetGraphic = frame;
                button.transition = Selectable.Transition.SpriteSwap;
                button.spriteState = new SpriteState
                {
                    highlightedSprite = controller.galleryFrameHighlight,
                    selectedSprite = controller.galleryFrameHighlight,
                    pressedSprite = controller.galleryFrameHighlight,
                    disabledSprite = controller.galleryFrame
                };
                var lockIcon = Block(surface.transform, "Lock", new Vector2(0, 15), new Vector2(40, 46), Ink);
                lockIcon.sprite = controller.galleryLock;
                lockIcon.preserveAspect = true;
                if (lockIcon.sprite == null)
                {
                    lockIcon.color = Color.clear;
                    Label(lockIcon.transform, "Lock Label", "未解锁", Vector2.zero, new Vector2(150, 40), 22, Muted);
                }
                cards[i] = new Card
                {
                    Button = button, Art = art, Frame = frame, Lock = lockIcon.gameObject,
                    Caption = Label(surface.transform, "Caption", "", new Vector2(0, -91), new Vector2(328, 30), 20, Ink)
                };
                button.onClick.AddListener(() => OpenPreview(page * PageSize + slot));
            }
            previousPage = Control(overview.transform, "Previous Page", "上一页", new Vector2(-170, -297), new Vector2(140, 42), () => ChangePage(-1));
            nextPage = Control(overview.transform, "Next Page", "下一页", new Vector2(170, -297), new Vector2(140, 42), () => ChangePage(1));
            pageLabel = Label(overview.transform, "Page Count", "", new Vector2(0, -297), new Vector2(170, 42), 21, Ink);
            Control(overview.transform, "Back To Menu", "返回主菜单", new Vector2(-490, -297), new Vector2(190, 46), controller.ShowMainMenu);
            Label(overview.transform, "Controls", "画面随剧情收藏  ·  ← / → 切换大图  ·  Esc 返回",
                new Vector2(-200, -343), new Vector2(750, 30), 17, Muted);
            Control(overview.transform, "Previous Music", "‹", new Vector2(355, -297), new Vector2(50, 42), () => controller.Music?.NextTrack(-1));
            Button musicPause = Control(overview.transform, "Pause Music", "暂停", new Vector2(433, -297), new Vector2(90, 42), () => controller.Music?.TogglePause());
            musicPauseLabel = musicPause.GetComponentInChildren<Text>();
            Control(overview.transform, "Next Music", "›", new Vector2(511, -297), new Vector2(50, 42), () => controller.Music?.NextTrack(1));
            musicTitle = Label(overview.transform, "Music Title", "", new Vector2(433, -343), new Vector2(310, 30), 16, Muted);

            preview = Block(root, "Preview", Vector2.zero, new Vector2(1280, 720), new Color32(10, 15, 20, 255)).gameObject;
            preview.GetComponent<Image>().raycastTarget = true;
            previewTitle = Label(preview.transform, "Artwork Title", "", new Vector2(-260, 324), new Vector2(650, 42), 27, Paper, TextAnchor.MiddleLeft);
            previewCount = Label(preview.transform, "Artwork Count", "", new Vector2(285, 324), new Vector2(230, 42), 21, PreviewMuted);
            closePreview = Control(preview.transform, "Close Preview", "返回画廊", new Vector2(510, 324), new Vector2(170, 42), () => ClosePreview(), true);
            previewArt = Block(preview.transform, "Full Artwork", new Vector2(0, 12), new Vector2(1080, 550), Color.white);
            previewArt.preserveAspect = true;
            missingArt = Label(preview.transform, "Missing Artwork", "图片暂不可用，请稍后重新打开画廊。", Vector2.zero, new Vector2(850, 60), 26, Paper);
            previewDescription = Label(preview.transform, "Description", "", new Vector2(0, -300), new Vector2(1050, 58), 22, PreviewMuted);
            previousArt = Control(preview.transform, "Previous Artwork", "‹", new Vector2(-588, 12), new Vector2(64, 88), () => MovePreview(-1), true);
            nextArt = Control(preview.transform, "Next Artwork", "›", new Vector2(588, 12), new Vector2(64, 88), () => MovePreview(1), true);
            // Arrow keys are handled below so a key press advances exactly one image.
            foreach (Button button in new[] { previousArt, nextArt })
                button.navigation = new Navigation { mode = Navigation.Mode.None };
            preview.SetActive(false);
            Fit();
        }

        internal void Display(bool unlockAll)
        {
            showAll = unlockAll;
            selected = -1;
            preview.SetActive(false);
            overview.SetActive(true);
            Refresh();
            Fit();
            UpdateMusicControls();
        }

        private void SelectChapter(int value)
        {
            chapter = value;
            page = 0;
            Refresh();
        }

        private bool Available(GalleryCatalog.Entry entry) => showAll || progress.IsUnlocked(entry);

        private void Refresh()
        {
            entries.Clear();
            int collected = 0, totalCollected = 0;
            foreach (GalleryCatalog.Entry entry in GalleryCatalog.Entries)
            {
                if (progress.IsUnlocked(entry)) totalCollected++;
                if (chapter != 0 && entry.Chapter != chapter) continue;
                entries.Add(entry);
                if (progress.IsUnlocked(entry)) collected++;
            }
            int pages = Mathf.Max(1, (entries.Count + PageSize - 1) / PageSize);
            page = Mathf.Clamp(page, 0, pages - 1);
            collection.text = "已收藏 " + totalCollected + " / " + GalleryCatalog.Entries.Length;
            hint.text = showAll ? "全节点预览已开启 · 预览不会计入收藏" :
                chapter == 0 ? "随剧情重拾那些难忘的瞬间" : "本章已收藏 " + collected + " / " + entries.Count;
            pageLabel.text = (page + 1) + " / " + pages;
            previousPage.interactable = page > 0;
            nextPage.interactable = page + 1 < pages;
            for (int i = 0; i < tabs.Length; i++)
                tabs[i].image.color = chapter == i ? Selected : Surface;

            for (int i = 0; i < cards.Length; i++)
            {
                int index = page * PageSize + i;
                Card card = cards[i];
                card.Button.gameObject.SetActive(index < entries.Count);
                if (index >= entries.Count) continue;
                GalleryCatalog.Entry entry = entries[index];
                bool unlocked = Available(entry);
                card.Button.interactable = unlocked;
                card.Lock.SetActive(!unlocked);
                // Never load or expose a locked image or its story title.
                card.Art.sprite = unlocked ? ChapterOneView.Load(entry.Id) : null;
                card.Art.enabled = card.Art.sprite != null;
                card.Frame.sprite = controller.galleryFrame;
                card.Caption.text = unlocked ? entry.Title : "未解锁 · 第" + entry.Chapter + "章";
                card.Caption.color = unlocked ? Ink : Muted;
            }
        }

        private void ChangePage(int direction)
        {
            int pages = Mathf.Max(1, (entries.Count + PageSize - 1) / PageSize);
            int destination = Mathf.Clamp(page + direction, 0, pages - 1);
            if (page == destination) return;
            page = destination;
            Refresh();
        }

        private int NextAvailable(int from, int direction)
        {
            for (int i = from + direction; i >= 0 && i < entries.Count; i += direction)
                if (Available(entries[i])) return i;
            return -1;
        }

        private void OpenPreview(int index)
        {
            if (index < 0 || index >= entries.Count || !Available(entries[index])) return;
            selected = index;
            overview.SetActive(false);
            preview.SetActive(true);
            GalleryCatalog.Entry entry = entries[index];
            previewArt.sprite = ChapterOneView.Load(entry.Id);
            previewArt.enabled = previewArt.sprite != null;
            missingArt.gameObject.SetActive(previewArt.sprite == null);
            previewTitle.text = entry.Title;
            previewDescription.text = "第" + entry.Chapter + "章  ·  " + entry.Description;
            int ordinal = 0, total = 0;
            for (int i = 0; i < entries.Count; i++)
            {
                if (!Available(entries[i])) continue;
                total++;
                if (i <= index) ordinal++;
            }
            previewCount.text = ordinal + " / " + total;
            previousArt.interactable = NextAvailable(index, -1) >= 0;
            nextArt.interactable = NextAvailable(index, 1) >= 0;
            if (EventSystem.current != null) closePreview.Select();
        }

        private void MovePreview(int direction)
        {
            if (selected < 0) return;
            int next = NextAvailable(selected, direction);
            if (next >= 0) OpenPreview(next);
        }

        internal bool ClosePreview()
        {
            if (selected < 0) return false;
            page = selected / PageSize;
            int slot = selected % PageSize;
            selected = -1;
            previewArt.sprite = null;
            preview.SetActive(false);
            overview.SetActive(true);
            Refresh();
            if (EventSystem.current != null) cards[slot].Button.Select();
            return true;
        }

        internal void HandleInput()
        {
            Fit();
            UpdateMusicControls();
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                if (!ClosePreview()) controller.ShowMainMenu();
            }
            else if (selected >= 0)
            {
                if (Input.GetKeyDown(KeyCode.LeftArrow)) MovePreview(-1);
                else if (Input.GetKeyDown(KeyCode.RightArrow)) MovePreview(1);
            }
            else
            {
                if (Input.GetKeyDown(KeyCode.PageUp)) ChangePage(-1);
                else if (Input.GetKeyDown(KeyCode.PageDown)) ChangePage(1);
            }
        }

        private void Fit()
        {
            float scale = Mathf.Min(parent.rect.width / 1280f, parent.rect.height / 720f);
            if (scale > 0) root.localScale = new Vector3(scale, scale, 1);
        }

        private void UpdateMusicControls()
        {
            BackgroundMusic music = controller.Music;
            if (music == null) return;
            string caption = "BGM " + music.TrackNumber + "/" + music.TrackCount + " · " + music.NowPlaying;
            if (musicTitle.text != caption) musicTitle.text = caption;
            string action = music.IsPaused ? "播放" : "暂停";
            if (musicPauseLabel.text != action) musicPauseLabel.text = action;
        }

        private static RectTransform Rect(Transform parent, string name, Vector2 position, Vector2 size)
        {
            var rect = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
            rect.SetParent(parent, false);
            rect.anchorMin = rect.anchorMax = new Vector2(.5f, .5f);
            rect.sizeDelta = size;
            rect.anchoredPosition = position;
            return rect;
        }

        private static Image Block(Transform parent, string name, Vector2 position, Vector2 size, Color color)
        {
            var image = Rect(parent, name, position, size).gameObject.AddComponent<Image>();
            image.color = color;
            image.raycastTarget = false;
            return image;
        }

        private Text Label(Transform parent, string name, string text, Vector2 position, Vector2 size,
            int fontSize, Color color, TextAnchor alignment = TextAnchor.MiddleCenter)
        {
            var label = Rect(parent, name, position, size).gameObject.AddComponent<Text>();
            label.font = font;
            label.text = text;
            label.fontSize = fontSize;
            label.color = color;
            label.alignment = alignment;
            label.raycastTarget = false;
            label.supportRichText = false;
            return label;
        }

        private Button Control(Transform parent, string name, string text, Vector2 position, Vector2 size, UnityAction action, bool onDark = false)
        {
            Image surface = Block(parent, name, position, size, onDark ? PreviewSurface : Surface);
            surface.raycastTarget = true;
            var button = surface.gameObject.AddComponent<Button>();
            button.targetGraphic = surface;
            button.transition = Selectable.Transition.ColorTint;
            var colors = ColorBlock.defaultColorBlock;
            colors.highlightedColor = onDark ? new Color32(240, 195, 145, 255) : new Color32(236, 222, 200, 255);
            colors.selectedColor = colors.highlightedColor;
            colors.pressedColor = onDark ? new Color32(185, 134, 104, 255) : new Color32(207, 187, 156, 255);
            colors.disabledColor = new Color(.55f, .55f, .55f, .55f);
            button.colors = colors;
            Label(surface.transform, "Label", text, Vector2.zero, size - new Vector2(10, 4), 21, onDark ? Paper : Ink);
            button.onClick.AddListener(action);
            return button;
        }
    }
}

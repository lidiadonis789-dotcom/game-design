using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace CountyMystery.UI
{
    internal sealed class ChapterOneView
    {
        private static readonly Color Ink = new Color32(35, 40, 49, 255);
        private static readonly Color Paper = new Color32(248, 239, 218, 255);
        private static readonly Color Gold = new Color32(238, 197, 137, 255);
        private static readonly Vector2 LeftPosition = new Vector2(12, 33);
        private static readonly Vector2 RightPosition = new Vector2(-12, 33);

        private readonly GameUiController controller;
        private readonly Font font;
        private readonly Image background, leftPortrait, rightPortrait;
        private readonly Image fade;
        private readonly RectTransform illustration;
        private readonly AspectRatioFitter backgroundFit;
        private readonly Text location, speaker, body, progress, advanceLabel;
        private readonly GameObject chapterBar, dialoguePanel;
        private readonly CanvasGroup ending;
        private readonly Text endingTitle;
        private readonly Button endingReturn;
        private readonly Button advanceButton, firstChoiceButton, secondChoiceButton;
        private readonly Text firstChoiceLabel, secondChoiceLabel;
        private readonly AudioSource audio;
        private Coroutine fadeAnimation, portraitAnimation;

        internal ChapterOneView(Transform parent, Font font, GameUiController controller)
        {
            this.controller = controller;
            this.font = font;

            var world = Fill(parent, "Illustration", new Color32(10, 13, 19, 255));
            illustration = world.rectTransform;
            background = Fill(world.transform, "Background Art", Color.white);
            backgroundFit = background.gameObject.AddComponent<AspectRatioFitter>();
            backgroundFit.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
            leftPortrait = Portrait(world.transform, "Left Portrait", .31f, LeftPosition);
            rightPortrait = Portrait(world.transform, "Right Portrait", .69f, RightPosition);
            fade = Fill(world.transform, "Fade", Color.clear);

            var top = Block(parent, "Chapter Bar", new Color32(17, 21, 28, 233), Vector2.up, Vector2.one,
                new Vector2(.5f, 1), Vector2.zero, new Vector2(0, 68));
            chapterBar = top.gameObject;
            location = Label(top.transform, "Location", new Vector2(0, .5f), new Vector2(0, .5f),
                new Vector2(26, 0), new Vector2(540, 56), 23, Gold, TextAnchor.MiddleLeft);
            Control(top.transform, "流程图", new Vector2(1, .5f), new Vector2(-230, 0), new Vector2(112, 42), controller.ExitStory);
            Control(top.transform, "事典", new Vector2(1, .5f), new Vector2(-124, 0), new Vector2(94, 42), controller.OpenCodex);
            Control(top.transform, "设置", new Vector2(1, .5f), new Vector2(-22, 0), new Vector2(94, 42), controller.OpenSettings);

            var panel = Block(parent, "Dialogue Panel", Paper, new Vector2(0, 0), new Vector2(1, 0),
                new Vector2(.5f, 0), new Vector2(0, 22), new Vector2(-52, 164));
            dialoguePanel = panel.gameObject;
            Block(panel.transform, "Top Rule", new Color32(158, 99, 65, 255), Vector2.up, Vector2.one,
                new Vector2(.5f, 1), Vector2.zero, new Vector2(0, 3));
            speaker = Label(panel.transform, "Speaker", Vector2.up, new Vector2(0, 1),
                new Vector2(25, -12), new Vector2(285, 38), 24, new Color32(122, 67, 49, 255), TextAnchor.MiddleLeft);
            body = Label(panel.transform, "Dialogue Text", new Vector2(0, .5f), new Vector2(0, .5f),
                new Vector2(25, -16), new Vector2(0, 100), 28, Ink, TextAnchor.MiddleLeft);
            body.rectTransform.anchorMax = new Vector2(1, .5f);
            body.rectTransform.offsetMax = new Vector2(-205, body.rectTransform.offsetMax.y);
            body.resizeTextForBestFit = true;
            body.resizeTextMinSize = 20;
            body.resizeTextMaxSize = 28;

            advanceButton = Control(panel.transform, "继续", new Vector2(1, 0), new Vector2(-20, 20),
                new Vector2(164, 48), controller.Advance);
            advanceLabel = advanceButton.GetComponentInChildren<Text>();
            firstChoiceButton = Control(panel.transform, "First Choice", new Vector2(1, 0), new Vector2(-20, 70),
                new Vector2(234, 42), () => controller.Choose(false));
            secondChoiceButton = Control(panel.transform, "Second Choice", new Vector2(1, 0), new Vector2(-20, 20),
                new Vector2(234, 42), () => controller.Choose(true));
            foreach (Button choice in new[] { firstChoiceButton, secondChoiceButton })
            {
                ColorBlock colors = choice.colors;
                colors.fadeDuration = 0f;
                choice.colors = colors;
            }
            firstChoiceLabel = firstChoiceButton.GetComponentInChildren<Text>();
            secondChoiceLabel = secondChoiceButton.GetComponentInChildren<Text>();
            foreach (Text label in new[] { firstChoiceLabel, secondChoiceLabel })
            {
                label.resizeTextForBestFit = true;
                label.resizeTextMinSize = 15;
                label.resizeTextMaxSize = 22;
            }
            firstChoiceButton.gameObject.SetActive(false);
            secondChoiceButton.gameObject.SetActive(false);
            progress = Label(panel.transform, "Progress", new Vector2(1, 1), Vector2.one,
                new Vector2(-25, -15), new Vector2(155, 30), 18, Ink, TextAnchor.MiddleRight);

            var endScreen = Fill(parent, "Ending", new Color32(12, 16, 23, 255));
            ending = endScreen.gameObject.AddComponent<CanvasGroup>();
            Vector2 center = new Vector2(.5f, .5f);
            endingTitle = Label(endScreen.transform, "Ending Title", center, center,
                new Vector2(0, 38), new Vector2(950, 122), 49, Gold, TextAnchor.MiddleCenter);
            endingTitle.resizeTextForBestFit = true;
            endingTitle.resizeTextMinSize = 28;
            endingTitle.resizeTextMaxSize = 49;
            endingReturn = Control(endScreen.transform, "返回流程图", center, new Vector2(104, -108),
                new Vector2(208, 50), controller.Advance);
            endScreen.gameObject.SetActive(false);

            audio = world.gameObject.AddComponent<AudioSource>();
            audio.playOnAwake = false;
            audio.volume = .65f;
        }

        internal void ShowBeat(ChapterOne.Node node, ChapterOne.Shot shot, ChapterOne.Beat beat, bool newShot, string action, int number, int total)
        {
            if (fadeAnimation != null) controller.StopCoroutine(fadeAnimation);
            if (portraitAnimation != null) controller.StopCoroutine(portraitAnimation);
            bool showingEnding = beat.Voice == ChapterOne.Voice.EndingTitle;
            chapterBar.SetActive(!showingEnding);
            dialoguePanel.SetActive(!showingEnding);
            ending.gameObject.SetActive(showingEnding);

            if (newShot)
            {
                background.sprite = Load(shot.Background);
                background.enabled = background.sprite != null;
                if (background.enabled)
                    backgroundFit.aspectRatio = background.sprite.rect.width / background.sprite.rect.height;
                background.color = shot.Grade;
                SetPortrait(leftPortrait, shot.LeftPortrait);
                SetPortrait(rightPortrait, shot.RightPortrait);
                PositionRightPortrait(shot.RightReflection);
            }

            bool speakingOnRight = beat.Voice == ChapterOne.Voice.XiaoGang || beat.Voice == ChapterOne.Voice.Shopkeeper ||
                beat.Voice == ChapterOne.Voice.Officer || beat.Voice == ChapterOne.Voice.LivingRoom ||
                beat.Voice == ChapterOne.Voice.XiangQing || beat.Voice == ChapterOne.Voice.XuLi ||
                beat.Voice == ChapterOne.Voice.BellyGhost || beat.Voice == ChapterOne.Voice.Father ||
                (beat.Voice == ChapterOne.Voice.FrontDesk && shot.RightPortrait == "ChapterThree/FrontDesk");
            bool speakingOnLeft = beat.Voice == ChapterOne.Voice.Thought || beat.Voice == ChapterOne.Voice.XiaoMing;
            Color light = Color.Lerp(Color.white, shot.Grade, .65f);
            Color tone = shot.RightPortrait == "SmokeGhost" ? light * new Color(.69f, .73f, .83f) : light;
            if (shot.RightReflection.HasValue) tone *= new Color(.75f, .80f, .84f, .96f);
            leftPortrait.color = speakingOnRight ? light * new Color(.67f, .69f, .73f) : light;
            rightPortrait.color = speakingOnLeft ? tone * new Color(.72f, .75f, .8f, 1f) : tone;
            leftPortrait.rectTransform.anchoredPosition = LeftPosition;
            rightPortrait.rectTransform.anchoredPosition = shot.RightReflection.HasValue ? Vector2.zero : RightPosition;
            rightPortrait.rectTransform.localScale = Vector3.one;
            illustration.anchoredPosition = Vector2.zero;
            fade.color = Color.clear;

            if (newShot && !showingEnding) fadeAnimation = controller.StartCoroutine(Reveal(shot.Background == null ? .22f : .34f));
            if (beat.Motion != ChapterOne.Motion.None)
            {
                bool rightMoves = beat.Motion == ChapterOne.Motion.FriendStumble || beat.Motion == ChapterOne.Motion.RightLurch ||
                    beat.Motion == ChapterOne.Motion.RightRecoil || beat.Motion == ChapterOne.Motion.RightHop;
                Image actor = rightMoves ? rightPortrait : leftPortrait;
                bool screenMoves = beat.Motion == ChapterOne.Motion.ScreenShake || beat.Motion == ChapterOne.Motion.ScreenJolt;
                if (screenMoves || actor.enabled)
                    portraitAnimation = controller.StartCoroutine(Move(screenMoves ? illustration : actor.rectTransform,
                        beat.Motion == ChapterOne.Motion.FriendStumble ? ChapterOne.Motion.Stumble : beat.Motion));
            }

            audio.Stop();
            if (beat.Sound != null)
            {
                AudioClip cue = Resources.Load<AudioClip>(ResolvePath(beat.Sound, ChapterOne.Art + "Sfx/"));
                if (cue != null) audio.PlayOneShot(cue);
            }

            if (showingEnding)
            {
                endingTitle.text = beat.Text;
                fadeAnimation = controller.StartCoroutine(RevealEnding());
                return;
            }

            location.text = node.Id + "  " + node.Title + "    /    " + shot.Place;
            speaker.text = VoiceName(beat.Voice);
            body.text = beat.Text;
            progress.text = number + " / " + total;
            SetAdvanceAction(action);
            ShowDecision(beat.Decision);
        }

        internal void SetAdvanceAction(string action) => advanceLabel.text = action;

        private void ShowDecision(ChapterOne.Decision decision)
        {
            bool hasSecond = decision?.Second != null;
            advanceButton.gameObject.SetActive(decision == null);
            firstChoiceButton.gameObject.SetActive(decision != null);
            secondChoiceButton.gameObject.SetActive(hasSecond);
            body.rectTransform.offsetMax = new Vector2(decision == null ? -205 : -274, body.rectTransform.offsetMax.y);
            if (decision == null) return;

            ((RectTransform)firstChoiceButton.transform).anchoredPosition = new Vector2(-20, hasSecond ? 70 : 20);
            firstChoiceButton.interactable = !decision.ContinueWithSecond;
            secondChoiceButton.interactable = decision.ContinueWithSecond;
            firstChoiceLabel.text = firstChoiceButton.interactable ? decision.First : decision.First + "（待补）";
            secondChoiceLabel.text = !hasSecond || secondChoiceButton.interactable ? decision.Second : decision.Second + "（待补）";
            firstChoiceLabel.color = firstChoiceButton.interactable ? Color.white : Ink;
            secondChoiceLabel.color = secondChoiceButton.interactable ? Color.white : Ink;
            SelectAction();
        }

        internal void SelectAction()
        {
            if (ending.gameObject.activeSelf)
                endingReturn.Select();
            else if (firstChoiceButton.gameObject.activeSelf)
                (firstChoiceButton.interactable ? firstChoiceButton : secondChoiceButton).Select();
            else
                advanceButton.Select();
        }

        private static string VoiceName(ChapterOne.Voice voice)
        {
            switch (voice)
            {
                case ChapterOne.Voice.XiaoMing: return "小明";
                case ChapterOne.Voice.Thought: return "小明 · 心里";
                case ChapterOne.Voice.XiaoGang: return "小刚";
                case ChapterOne.Voice.Shopkeeper: return "店主";
                case ChapterOne.Voice.Officer: return "值班民警";
                case ChapterOne.Voice.LivingRoom: return "客厅里";
                case ChapterOne.Voice.ClassmateA: return "同学甲";
                case ChapterOne.Voice.ClassmateB: return "同学乙";
                case ChapterOne.Voice.ClassMonitor: return "课代表";
                case ChapterOne.Voice.FrontDesk: return "前桌";
                case ChapterOne.Voice.XiangQing: return "向青";
                case ChapterOne.Voice.XiangQingCorridor: return "向青 · 走廊";
                case ChapterOne.Voice.XuLi: return "徐莉";
                case ChapterOne.Voice.ClassmateACorridor: return "同学甲 · 走廊";
                case ChapterOne.Voice.ClassmateBCorridor: return "同学乙 · 走廊";
                case ChapterOne.Voice.BellyGhost: return "大肚鬼";
                case ChapterOne.Voice.XiangQingStairs: return "向青 · 楼梯口";
                case ChapterOne.Voice.BreakfastVendor: return "早点摊老板";
                case ChapterOne.Voice.ShopkeeperOutside: return "店主 · 巷外";
                case ChapterOne.Voice.XiangQingDoor: return "向青 · 门口";
                case ChapterOne.Voice.XiangQingKitchen: return "向青 · 厨房";
                case ChapterOne.Voice.NearbyTeacher: return "隔壁桌老师";
                case ChapterOne.Voice.EquipmentPupil: return "负责收器材的同学";
                case ChapterOne.Voice.Pupil: return "同学";
                case ChapterOne.Voice.News: return "电视新闻";
                case ChapterOne.Voice.SchoolNurse: return "校医";
                case ChapterOne.Voice.Letter: return "信里的字";
                case ChapterOne.Voice.Father: return "爸爸";
                case ChapterOne.Voice.FatherDoor: return "爸爸 · 门外";
                case ChapterOne.Voice.FatherKitchen: return "爸爸 · 厨房";
                case ChapterOne.Voice.OfficerInside: return "值班民警 · 屋内";
                case ChapterOne.Voice.Police: return "民警";
                case ChapterOne.Voice.XiaoGangInside: return "小刚 · 屋内";
                case ChapterOne.Voice.ShopkeeperInside: return "店主 · 店内";
                default: return "";
            }
        }

        internal static Sprite Load(string path) =>
            path == null ? null : Resources.Load<Sprite>(ResolvePath(path, ChapterOne.Art));

        private static string ResolvePath(string path, string defaultFolder) =>
            path.IndexOf('/') < 0 ? defaultFolder + path : path;

        private static void SetPortrait(Image portrait, string path)
        {
            portrait.sprite = Load(path);
            portrait.enabled = portrait.sprite != null;
        }

        private void PositionRightPortrait(Rect? reflection)
        {
            RectTransform rect = rightPortrait.rectTransform;
            if (reflection.HasValue)
            {
                rect.SetParent(background.transform, false);
                rect.anchorMin = reflection.Value.min;
                rect.anchorMax = reflection.Value.max;
                rect.sizeDelta = Vector2.zero;
            }
            else
            {
                rect.SetParent(background.transform.parent, false);
                rect.SetSiblingIndex(leftPortrait.transform.GetSiblingIndex() + 1);
                rect.anchorMin = rect.anchorMax = new Vector2(.69f, 0);
                rect.sizeDelta = new Vector2(505, 605);
            }
        }

        private IEnumerator Reveal(float duration)
        {
            for (float elapsed = 0f; elapsed < duration; elapsed += Time.unscaledDeltaTime)
            {
                fade.color = new Color(0, 0, 0, 1f - elapsed / duration);
                yield return null;
            }
            fade.color = Color.clear;
            fadeAnimation = null;
        }

        private IEnumerator RevealEnding()
        {
            ending.interactable = false;
            const float duration = .72f;
            for (float elapsed = 0; elapsed < duration; elapsed += Time.unscaledDeltaTime)
            {
                ending.alpha = elapsed / duration;
                yield return null;
            }
            ending.alpha = 1f;
            ending.interactable = true;
            fadeAnimation = null;
            SelectAction();
        }

        private IEnumerator Move(RectTransform portrait, ChapterOne.Motion motion)
        {
            Vector2 origin = portrait.anchoredPosition;
            const float duration = .42f;
            for (float elapsed = 0f; elapsed < duration; elapsed += Time.unscaledDeltaTime)
            {
                float t = elapsed / duration;
                float pulse = Mathf.Sin(t * Mathf.PI);
                Vector2 offset;
                switch (motion)
                {
                    case ChapterOne.Motion.Step: offset = new Vector2(27f * t, 4f * pulse); break;
                    case ChapterOne.Motion.Retreat: offset = new Vector2(-24f * t, 0); break;
                    case ChapterOne.Motion.Run: offset = new Vector2(75f * t, 9f * Mathf.Sin(t * 5 * Mathf.PI)); break;
                    case ChapterOne.Motion.Stumble: offset = new Vector2(14f * Mathf.Sin(t * 5 * Mathf.PI) * (1f - t), -10f * pulse); break;
                    case ChapterOne.Motion.RightLurch: offset = new Vector2(-40f * pulse, 8f * pulse); break;
                    case ChapterOne.Motion.RightHop: offset = new Vector2(20f * t, 45f * pulse); break;
                    case ChapterOne.Motion.RightRecoil:
                        offset = new Vector2(170f * t, -15f * t);
                        portrait.localScale = Vector3.one * Mathf.Lerp(1f, .76f, t);
                        break;
                    case ChapterOne.Motion.ScreenShake:
                        offset = new Vector2(8f * Mathf.Sin(t * 8f * Mathf.PI) * (1f - t), 0);
                        break;
                    case ChapterOne.Motion.ScreenJolt:
                        offset = new Vector2(0, 24f * Mathf.Sin(Mathf.Sqrt(t) * Mathf.PI));
                        break;
                    default: offset = new Vector2(6f * pulse, -5f * pulse); break;
                }
                portrait.anchoredPosition = origin + offset;
                yield return null;
            }
            portraitAnimation = null;
        }

        private static Image Portrait(Transform parent, string name, float x, Vector2 position)
        {
            var image = Block(parent, name, Color.white, new Vector2(x, 0), new Vector2(x, 0),
                new Vector2(.5f, 0), position, new Vector2(505, 605));
            image.preserveAspect = true;
            return image;
        }

        private static Image Fill(Transform parent, string name, Color color) =>
            Block(parent, name, color, Vector2.zero, Vector2.one, new Vector2(.5f, .5f), Vector2.zero, Vector2.zero);

        private static Image Block(Transform parent, string name, Color color, Vector2 min, Vector2 max, Vector2 pivot,
            Vector2 position, Vector2 size)
        {
            var image = Rect(parent, name, min, max, pivot, position, size).gameObject.AddComponent<Image>();
            image.color = color;
            image.raycastTarget = false;
            return image;
        }

        private Text Label(Transform parent, string name, Vector2 anchor, Vector2 pivot, Vector2 position,
            Vector2 size, int fontSize, Color color, TextAnchor alignment)
        {
            var label = Rect(parent, name, anchor, anchor, pivot, position, size).gameObject.AddComponent<Text>();
            label.font = font;
            label.fontSize = fontSize;
            label.color = color;
            label.alignment = alignment;
            label.raycastTarget = false;
            return label;
        }

        private Button Control(Transform parent, string title, Vector2 anchor, Vector2 position, Vector2 size,
            UnityEngine.Events.UnityAction action)
        {
            var face = Block(parent, title, new Color32(58, 66, 77, 255), anchor, anchor, new Vector2(1, anchor.y), position, size);
            face.raycastTarget = true;
            var button = face.gameObject.AddComponent<Button>();
            button.targetGraphic = face;
            var colors = button.colors;
            colors.highlightedColor = new Color(1f, .87f, .68f);
            colors.selectedColor = colors.highlightedColor;
            colors.pressedColor = new Color(.79f, .69f, .57f);
            button.colors = colors;
            if (action != null) button.onClick.AddListener(action);
            var label = Label(face.transform, "Label", new Vector2(.5f, .5f), new Vector2(.5f, .5f),
                Vector2.zero, size, 22, Color.white, TextAnchor.MiddleCenter);
            label.text = title;
            return button;
        }

        private static RectTransform Rect(Transform parent, string name, Vector2 min, Vector2 max, Vector2 pivot, Vector2 position, Vector2 size)
        {
            var rect = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
            rect.SetParent(parent, false);
            rect.anchorMin = min;
            rect.anchorMax = max;
            rect.pivot = pivot;
            rect.sizeDelta = size;
            rect.anchoredPosition = position;
            return rect;
        }
    }
}

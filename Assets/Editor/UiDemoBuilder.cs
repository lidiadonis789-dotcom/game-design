using System;
using CountyMystery.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace CountyMystery.Editor
{
    public static class UiDemoBuilder
    {
        private const string Art = "Assets/ArtAssets/";
        private const string ScenePath = "Assets/Scenes/UIDemo.unity";
        private const string Board = "Shared/ClueWall/";
        private const float TimelineWidth = 218f;
        private const string CommonButton = Board + "Button";
        private static readonly Color Ink = new Color32(47, 41, 38, 255);
        private static Canvas canvas;
        private static Font font;

        [MenuItem("Tools/County Mystery/Create UI Demo")]
        public static void Create()
        {
            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath) != null)
            {
                EditorSceneManager.OpenScene(ScenePath);
                return;
            }
            if (!Application.isBatchMode && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            ImportSprites();

            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            var root = new GameObject("Game UI", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster), typeof(AudioListener));
            canvas = root.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.pixelPerfect = true;
            var scaler = root.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1280, 720);
            scaler.matchWidthOrHeight = .5f;
            var camera = new GameObject("Main Camera", typeof(Camera)).GetComponent<Camera>();
            camera.tag = "MainCamera";
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = Color.black;
            camera.cullingMask = 0;
            camera.orthographic = true;
            camera.transform.position = new Vector3(0, 0, -10);

            new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));

            var ui = root.AddComponent<GameUiController>();
            ui.mainMenu = Page("MainMenu");
            ui.storyMap = Page("StoryMap");
            ui.dialogue = Page("Dialogue", false);
            ui.codex = Page("Codex");
            ui.settings = Page("Settings");
            ui.gallery = Page("Gallery");
            ui.achievements = Page("Achievements");

            Transform menu = ui.mainMenu.transform;
            string[] menuAssets = { "Start", "NewGame", "Codex", "Settings", "Gallery", "Achievements", "Quit" };
            string[] menuLabels = { "开始游戏", "新游戏", "事典", "设置", "画廊", "成就", "退出游戏" };
            UnityAction[] menuActions = { ui.BeginPrologue, ui.NewGame, ui.OpenCodex, ui.OpenSettings, ui.ShowGallery, ui.ShowAchievements, ui.Quit };
            for (int i = 0; i < menuAssets.Length; i++)
            {
                bool isStart = i == 0;
                var button = MakeButton(menu, menuAssets[i], menuLabels[i], "MainMenu/Components/StationButton",
                    isStart ? 320 : 165, isStart ? 72 : 34, 0, isStart ? -190 : 56 - (i - 1) * 38, menuActions[i]);
                var label = button.GetComponentInChildren<Text>();
                label.fontStyle = FontStyle.Normal;
                label.fontSize = isStart ? 44 : 25;
                label.color = isStart ? Color.white : new Color32(12, 48, 85, 255);
                button.image.sprite = null;
                button.image.color = Color.clear;
                button.image.canvasRenderer.cullTransparentMesh = false;
                button.spriteState = default;
                button.targetGraphic = label;
                button.transition = Selectable.Transition.ColorTint;
                var colors = ColorBlock.defaultColorBlock;
                colors.highlightedColor = isStart ? new Color32(196, 245, 255, 255) : new Color32(65, 128, 172, 255);
                colors.selectedColor = colors.highlightedColor;
                colors.pressedColor = new Color32(153, 205, 231, 255);
                button.colors = colors;
                if (isStart)
                {
                    var shadow = label.gameObject.AddComponent<Shadow>();
                    shadow.effectColor = new Color32(19, 79, 112, 180);
                    shadow.effectDistance = new Vector2(1.5f, -1.5f);
                    ImageAt(button.transform, "Water Glimmer", "MainMenu/Components/MenuGlimmer", 490, 25, 0, -21)
                        .transform.SetAsFirstSibling();
                }
                else
                {
                    label.alignment = TextAnchor.MiddleLeft;
                    var rect = button.GetComponent<RectTransform>();
                    rect.anchorMin = rect.anchorMax = new Vector2(0, .5f);
                    rect.pivot = new Vector2(0, .5f);
                    rect.anchoredPosition = new Vector2(31, rect.anchoredPosition.y);
                }
            }

            BuildClueWall(ui);

            Transform codex = ui.codex.transform;
            Label(codex, "Title", "事典", 420, 85, 0, 280, 58);
            ImageAt(codex, "EvidencePanel", Board + "Paper", 710, 365, 0, 0);
            ui.evidenceText = Label(codex, "Evidence", "", 620, 240, 0, 0, 32);
            Action(codex, "Back", "返回", 0, -260, ui.Back);

            Transform settings = ui.settings.transform;
            ImageAt(settings, "SettingsPanel", Board + "Paper", 720, 505, 0, 0);
            Label(settings, "Title", "设置", 500, 80, 0, 157, 54);
            Label(settings, "VolumeLabel", "主音量", 120, 55, -200, 51, 28);
            ui.masterVolume = VolumeSlider(settings);
            Label(settings, "FullscreenLabel", "全屏", 120, 50, -200, -34, 28);
            ui.fullscreen = FullscreenToggle(settings);
            Action(settings, "Back", "返回", -138, -155, ui.Back);
            Action(settings, "Apply", "应用", 138, -155, ui.ApplySettings);

            Transform gallery = ui.gallery.transform;
            ui.galleryBackground = SpriteAt(Board + "Wall");
            ui.galleryFrame = SpriteAt("Gallery/Components/ThumbnailFrame_Normal");
            ui.galleryFrameHighlight = SpriteAt("Gallery/Components/ThumbnailFrame_Highlight");
            ui.galleryFrameLocked = SpriteAt("Gallery/Components/ThumbnailFrame_Locked");
            ui.galleryLock = SpriteAt("Shared/Icons/Lock_Normal");
            Label(gallery, "Title", "画廊", 420, 85, 0, 262, 56);
            Action(gallery, "Back", "返回", 0, -255, ui.ShowMainMenu);

            Transform achievements = ui.achievements.transform;
            Label(achievements, "Title", "成就", 420, 85, 0, 262, 56);
            ImageAt(achievements, "LockedRow", Board + "Paper", 570, 90, 0, 30);
            Label(achievements, "LockedLabel", "未解锁", 440, 68, 0, 30, 30);
            Action(achievements, "Back", "返回", 0, -255, ui.ShowMainMenu);

            ui.ShowMainMenu();
            EditorSceneManager.SaveScene(root.scene, ScenePath);
            Selection.activeGameObject = root;
            Debug.Log("UI demo created at " + ScenePath);
        }

        private static void BuildClueWall(GameUiController ui)
        {
            Transform wall = ui.storyMap.transform;
            var inkRed = new Color32(168, 42, 42, 255);
            BuildTimelineRail(wall, ui);

            RectTransform viewport = Rect(wall, "Clue Viewport", 1280, 720, 0, 0);
            Stretch(viewport);
            viewport.offsetMin = new Vector2(TimelineWidth, 0);
            viewport.gameObject.AddComponent<RectMask2D>();
            viewport.SetSiblingIndex(1);

            Image dragSurface = wall.Find("Background").GetComponent<Image>();
            dragSurface.rectTransform.SetParent(viewport, false);
            Stretch(dragSurface.rectTransform);
            dragSurface.raycastTarget = true;
            Rect(viewport, "Clue Board", 1440, 1050, 0, 0);
            viewport.gameObject.AddComponent<ClueWallPan>();
            viewport.gameObject.AddComponent<ClueWallZoom>();

            Action(wall, "Codex", "事典", 484, -283, ui.OpenCodex);

            RectTransform modal = Rect(wall, "Clue Details", 1280, 720, 0, 0);
            Stretch(modal);
            var shade = ColorBlockImage(modal, "Input Shield", 1280, 720, 0, 0, new Color(0.15f, 0.12f, 0.11f, .39f));
            Stretch(shade.rectTransform);
            shade.raycastTarget = true;
            ImageAt(modal, "Detail Paper", Board + "Paper", 640, 447, 0, 0);
            ImageAt(modal, "Detail Pin", Board + "Pushpin", 36, 36, 0, 203);
            ui.clueTitle = Label(modal, "Detail Title", "", 480, 76, 0, 118, 43);
            ColorBlockImage(modal, "Detail Rule", 442, 2, 0, 67, inkRed);
            ui.clueSummary = Label(modal, "Detail Summary", "", 470, 144, 0, -20, 27);
            ui.closeClue = Action(modal, "Close", "关闭", -132, -146, ui.CloseClue);
            ui.enterClue = Action(modal, "Enter", "进入节点", 132, -146, ui.BeginStory);
            ui.closeClue.navigation = new Navigation { mode = Navigation.Mode.Explicit, selectOnRight = ui.enterClue };
            ui.enterClue.navigation = new Navigation { mode = Navigation.Mode.Explicit, selectOnLeft = ui.closeClue };
            ui.clueDetails = modal.gameObject;
            ui.clueDetails.SetActive(false);
        }

        private static void BuildTimelineRail(Transform wall, GameUiController ui)
        {
            var rail = ColorBlockImage(wall, "Timeline Rail", TimelineWidth, 720, 0, 0, new Color32(239, 235, 227, 255)).rectTransform;
            rail.anchorMin = new Vector2(0, 0);
            rail.anchorMax = new Vector2(0, 1);
            rail.pivot = new Vector2(0, .5f);
            rail.sizeDelta = new Vector2(TimelineWidth, 0);
            rail.anchoredPosition = Vector2.zero;

            var edge = ColorBlockImage(rail, "Rail Border", 2, 720, 0, 0, new Color32(192, 178, 165, 255)).rectTransform;
            edge.anchorMin = new Vector2(1, 0);
            edge.anchorMax = new Vector2(1, 1);
            edge.pivot = new Vector2(1, .5f);
            edge.sizeDelta = new Vector2(2, 0);
            edge.anchoredPosition = Vector2.zero;

            var back = Action(rail, "Back", "返回主菜单", 0, 0, ui.ShowMainMenu).GetComponent<RectTransform>();
            back.anchorMin = back.anchorMax = new Vector2(.5f, 0);
            back.pivot = new Vector2(.5f, 0);
            back.anchoredPosition = new Vector2(0, 16);
        }

        private static void Stretch(RectTransform rect)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = rect.offsetMax = Vector2.zero;
        }

        private static Image ColorBlockImage(Transform parent, string name, float width, float height, float x, float y, Color color)
        {
            var image = Rect(parent, name, width, height, x, y).gameObject.AddComponent<Image>();
            image.color = color;
            image.raycastTarget = false;
            return image;
        }

        private static void ImportSprites()
        {
            foreach (string guid in AssetDatabase.FindAssets("t:Texture2D", new[] { "Assets/ArtAssets" }))
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                var importer = AssetImporter.GetAtPath(path) as TextureImporter;
                if (importer == null || importer.textureType == TextureImporterType.Sprite) continue;
                UiArtImporter.Configure(importer);
                importer.SaveAndReimport();
            }
        }

        private static GameObject Page(string name, bool hasBackground = true)
        {
            RectTransform page = Rect(canvas.transform, name, 1280, 720, 0, 0);
            page.anchorMin = Vector2.zero;
            page.anchorMax = Vector2.one;
            page.offsetMin = page.offsetMax = Vector2.zero;
            if (!hasBackground) return page.gameObject;
            string background = name == "MainMenu" ? "MainMenu/Backgrounds/StationBackground" : Board + "Wall";
            RectTransform bg = ImageAt(page, "Background", background, 1280, 720, 0, 0).rectTransform;
            bg.anchorMin = Vector2.zero;
            bg.anchorMax = Vector2.one;
            bg.offsetMin = bg.offsetMax = Vector2.zero;
            return page.gameObject;
        }

        private static RectTransform Rect(Transform parent, string name, float width, float height, float x, float y)
        {
            var rect = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
            rect.SetParent(parent, false);
            rect.sizeDelta = new Vector2(width, height);
            rect.anchoredPosition = new Vector2(x, y);
            return rect;
        }

        private static Sprite SpriteAt(string path) => AssetDatabase.LoadAssetAtPath<Sprite>(Art + path + ".png");

        private static Image ImageAt(Transform parent, string name, string path, float width, float height, float x, float y, bool keepAspect = false)
        {
            var image = Rect(parent, name, width, height, x, y).gameObject.AddComponent<Image>();
            image.sprite = SpriteAt(path);
            image.preserveAspect = keepAspect;
            image.raycastTarget = false;
            return image;
        }

        private static Text Label(Transform parent, string name, string value, float width, float height, float x, float y, int size,
            TextAnchor align = TextAnchor.MiddleCenter)
        {
            var label = Rect(parent, name, width, height, x, y).gameObject.AddComponent<Text>();
            label.font = font;
            label.fontSize = size;
            label.color = Ink;
            label.alignment = align;
            label.text = value;
            label.raycastTarget = false;
            return label;
        }

        private static Button Action(Transform parent, string name, string title, float x, float y, UnityAction callback)
        {
            return MakeButton(parent, name, title, CommonButton, 228, 63, x, y, callback);
        }

        private static Button MakeButton(Transform parent, string name, string title, string sprite, float width, float height,
            float x, float y, UnityAction callback)
        {
            var image = ImageAt(parent, name, sprite + "_Normal", width, height, x, y, title.Length == 0);
            image.raycastTarget = true;
            var button = image.gameObject.AddComponent<Button>();
            button.targetGraphic = image;
            button.transition = Selectable.Transition.SpriteSwap;
            Sprite highlight = SpriteAt(sprite + "_Highlight");
            button.spriteState = new SpriteState
            {
                highlightedSprite = highlight,
                selectedSprite = highlight,
                pressedSprite = SpriteAt(sprite + "_Pressed") ?? highlight,
                disabledSprite = SpriteAt(sprite + "_Locked")
            };
            if (title.Length > 0)
                Label(image.transform, "Label", title, width - 20, height - 10, 0, 0, 26);
            if (callback != null) UnityEditor.Events.UnityEventTools.AddPersistentListener(button.onClick, callback);
            return button;
        }

        private static Slider VolumeSlider(Transform parent)
        {
            RectTransform root = Rect(parent, "MasterVolume", 350, 48, 90, 51);
            var track = ImageAt(root, "Track", "Settings/Components/SliderTrack_Normal", 350, 24, 0, 0);
            track.raycastTarget = true;
            RectTransform handleArea = Rect(root, "HandleArea", 320, 42, 0, 0);
            var knob = ImageAt(handleArea, "Handle", "Settings/Components/SliderKnob_Normal", 40, 40, 0, 0);
            knob.raycastTarget = true;
            var slider = root.gameObject.AddComponent<Slider>();
            slider.handleRect = knob.rectTransform;
            slider.targetGraphic = knob;
            slider.transition = Selectable.Transition.SpriteSwap;
            var highlight = SpriteAt("Settings/Components/SliderKnob_Highlight");
            slider.spriteState = new SpriteState { highlightedSprite = highlight, selectedSprite = highlight, pressedSprite = highlight };
            slider.value = 1;
            return slider;
        }

        private static Toggle FullscreenToggle(Transform parent)
        {
            var off = ImageAt(parent, "Fullscreen", "Settings/Components/ToggleOff_Normal", 100, 48, -66, -34);
            off.raycastTarget = true;
            var on = ImageAt(off.transform, "On", "Settings/Components/ToggleOn_Normal", 100, 48, 0, 0);
            var toggle = off.gameObject.AddComponent<Toggle>();
            toggle.targetGraphic = off;
            toggle.graphic = on;
            toggle.transition = Selectable.Transition.SpriteSwap;
            var highlight = SpriteAt("Settings/Components/ToggleOff_Highlight");
            toggle.spriteState = new SpriteState { highlightedSprite = highlight, selectedSprite = highlight, pressedSprite = highlight };
            return toggle;
        }
    }

    public sealed class UiArtImporter : AssetPostprocessor
    {
        private void OnPreprocessTexture()
        {
            if (!assetPath.StartsWith("Assets/ArtAssets/", StringComparison.Ordinal) &&
                !assetPath.StartsWith("Assets/Resources/Prologue/", StringComparison.Ordinal) &&
                !assetPath.StartsWith("Assets/Resources/Codex/", StringComparison.Ordinal) &&
                !assetPath.StartsWith("Assets/Resources/ChapterOne/", StringComparison.Ordinal) &&
                !assetPath.StartsWith("Assets/Resources/ChapterTwo/", StringComparison.Ordinal) &&
                !assetPath.StartsWith("Assets/Resources/ChapterThree/", StringComparison.Ordinal) &&
                !assetPath.StartsWith("Assets/Resources/ChapterFour/", StringComparison.Ordinal)) return;
            Configure((TextureImporter)assetImporter);
        }

        internal static void Configure(TextureImporter importer)
        {
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.alphaIsTransparency = true;
            importer.mipmapEnabled = false;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            if (importer.assetPath.EndsWith("/StationBackground.png", StringComparison.Ordinal))
                importer.maxTextureSize = 4096;
        }
    }
}













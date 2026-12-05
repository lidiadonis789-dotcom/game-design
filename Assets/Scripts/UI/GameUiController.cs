using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace CountyMystery.UI
{
    public sealed class GameUiController : MonoBehaviour
    {
        public GameObject mainMenu, storyMap, dialogue, codex, settings, gallery, achievements;
        public Text evidenceText;
        public GameObject clueDetails;
        public Text clueTitle, clueSummary;
        public Button enterClue, closeClue;
        public Slider masterVolume;
        public Toggle fullscreen;
        public Sprite galleryBackground, galleryFrame, galleryFrameHighlight, galleryFrameLocked, galleryLock;
        private const string NewGameStartedKey = "CountyMystery.NewGameStarted";
        private const string PrologueCompleteKey = "CountyMystery.PrologueComplete";
        private const string ChapterOneProgressKey = "CountyMystery.ChapterOne.CompletedNodes";
        private const string UnlockAllNodesKey = "UI.UnlockAllNodes";
        private const float CluePanelWidth = 820f;
        private const float CluePanelHeight = 432f;
        private const float CluePanelMargin = 24f;
        private GameObject current;
        private GameObject returnScreen;
        private GameObject firstRunPrompt;
        private Button newGameButton;
        private bool unlockAllNodes;
        private Text unlockAllLabel;
        private RectTransform cluePanel;
        private Text clueMetadata;
        private Image cluePhotograph;
        private int completedNodes;
        private int selectedNode = -1;
        private int activeNode = -1;
        private int shotIndex, beatIndex, beatNumber, beatTotal;

        private Font systemFont;
        private Font menuFont;
        private StationPrologue prologue;
        private ChapterOneMap chapterMap;
        private ChapterOneView chapterView;
        private static readonly string[] CodexCategories = CodexCatalog.CategoryNames;
        private readonly Button[] codexCards = new Button[CodexCategories.Length];
        private readonly GameObject[] codexBadges = new GameObject[CodexCategories.Length];
        private int codexCategory = -1;
        private CodexSection codexSection;
        private CodexProgress codexProgress;
        private CodexNotices codexNotices;
        private GalleryProgress galleryProgress;
        private GallerySection gallerySection;
        private BackgroundMusic backgroundMusic;
        internal BackgroundMusic Music => backgroundMusic;

        public static Font CreateChineseFont()
        {
            string[] preferred = { "Microsoft YaHei", "SimHei", "Microsoft JhengHei", "PingFang SC", "Noto Sans CJK SC" };
            var available = new HashSet<string>(Font.GetOSInstalledFontNames(), StringComparer.OrdinalIgnoreCase);
            foreach (string name in preferred)
                if (available.Contains(name)) return Font.CreateDynamicFontFromOSFont(name, 32);

            return Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        }

        private void Awake()
        {
            MenuAtmosphere.Attach(mainMenu.transform.Find("Background") as RectTransform);
            systemFont = CreateChineseFont();
            Font fallback = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            foreach (Text label in GetComponentsInChildren<Text>(true))
                if (label.font == null || label.font == fallback) label.font = systemFont;
            foreach (string family in Font.GetOSInstalledFontNames())
            {
                if (!string.Equals(family, "SimSun", StringComparison.OrdinalIgnoreCase)) continue;
                menuFont = Font.CreateDynamicFontFromOSFont(family, 32);
                foreach (Text label in mainMenu.GetComponentsInChildren<Text>(true))
                    if (label.font == systemFont) label.font = menuFont;
                break;
            }
            MenuHoverLight.Attach(mainMenu.transform);
            completedNodes = Mathf.Clamp(PlayerPrefs.GetInt(ChapterOneProgressKey), 0, StoryRoute.Nodes.Length);
            codexProgress = new CodexProgress(completedNodes);
            galleryProgress = new GalleryProgress(completedNodes);
            BuildFirstRunPrompt();
            BuildCodexCards();
            PositionBackButtons();
            BuildUnlockAllSetting();
            Sprite cluePin = BuildCluePanel();
            Sprite station = mainMenu.transform.Find("Background").GetComponent<Image>().sprite;
            var clueBackground = storyMap.transform.Find("Clue Viewport/Background")?.GetComponent<Image>();
            Sprite clueWall = Resources.Load<Sprite>("Prologue/StationClueWall");
            if (clueBackground != null && clueWall != null) clueBackground.sprite = clueWall;
            Sprite wall = clueBackground != null ? clueBackground.sprite : null;
            Sprite interior = Resources.Load<Sprite>("Prologue/WaitingRoom");
            prologue = new StationPrologue(transform, systemFont, station, interior != null ? interior : wall, CompletePrologue);
            chapterMap = new ChapterOneMap(storyMap.transform, this, systemFont, cluePin);
            chapterView = new ChapterOneView(dialogue.transform, systemFont, this);
            codexNotices = new CodexNotices(dialogue.transform, this, systemFont);
            backgroundMusic = BackgroundMusic.Attach(transform);
            gallerySection = new GallerySection(gallery.transform, systemFont, this, galleryProgress);
        }

        private void Update()
        {
            if (current == gallery) gallerySection?.HandleInput();
        }

        private void OnDestroy()
        {
            masterVolume.onValueChanged.RemoveListener(PreviewMasterVolume);
            chapterMap?.Dispose();
            if (menuFont != null) Destroy(menuFont);
            if (systemFont != null && systemFont != Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf"))
                Destroy(systemFont);
        }

        private void Start()
        {
            masterVolume.SetValueWithoutNotify(PlayerPrefs.GetFloat("UI.MasterVolume", 1f));
            AudioListener.volume = masterVolume.value;
            masterVolume.onValueChanged.AddListener(PreviewMasterVolume);
            fullscreen.SetIsOnWithoutNotify(PlayerPrefs.GetInt("UI.Fullscreen", Screen.fullScreen ? 1 : 0) == 1);
            if (fullscreen.isOn || PlayerPrefs.HasKey("UI.Fullscreen")) SetFullscreen(fullscreen.isOn);
            ShowMainMenu();
        }

        private void Show(GameObject screen)
        {
            if (firstRunPrompt != null) firstRunPrompt.SetActive(false);
            if (screen == mainMenu || screen == storyMap) codexNotices?.Clear();
            foreach (GameObject page in new[] { mainMenu, storyMap, dialogue, codex, settings, gallery, achievements, prologue?.Page })
                if (page != null) page.SetActive(page == screen);
            current = screen;
            UpdateBackgroundMusic(screen);
        }

        private void UpdateBackgroundMusic(GameObject screen)
        {
            if (backgroundMusic == null || screen == settings) return;
            if (screen == gallery)
                backgroundMusic.PlayAlbum();
            else if (screen == mainMenu)
                backgroundMusic.Play(BackgroundMusic.Theme.Menu);
            else if (screen == prologue?.Page)
                backgroundMusic.Play(BackgroundMusic.Theme.Arrival);
            else if (screen == dialogue && activeNode >= 0)
            {
                ChapterOne.Node node = StoryRoute.Nodes[activeNode];
                ChapterOne.Shot shot = node.Shots[shotIndex];
                backgroundMusic.Play(MusicCatalog.ForStory(node, shot, shot.Beats[beatIndex]));
            }
            else
                backgroundMusic.Play(screen == storyMap ? BackgroundMusic.Theme.Mystery :
                    screen == achievements ? BackgroundMusic.Theme.Ending : BackgroundMusic.Theme.Memories);
        }

        private void PreviewMasterVolume(float value) => AudioListener.volume = Mathf.Clamp01(value);

        public void ShowMainMenu()
        {
            returnScreen = null;
            Show(mainMenu);
        }

        public void BeginPrologue()
        {
            if (unlockAllNodes || PlayerPrefs.GetInt(PrologueCompleteKey) == 1 || completedNodes > 0)
                ShowStoryMap();
            else if (PlayerPrefs.GetInt(NewGameStartedKey) == 1)
                PlayPrologue();
            else
            {
                firstRunPrompt.SetActive(true);
                newGameButton.Select();
            }
        }

        public void NewGame()
        {
            PlayerPrefs.DeleteKey(PrologueCompleteKey);
            PlayerPrefs.DeleteKey(ChapterOneProgressKey);
            codexProgress.Reset();
            codexNotices.Clear();
            PlayerPrefs.SetInt(NewGameStartedKey, 1);
            PlayerPrefs.Save();
            completedNodes = 0;
            activeNode = -1;
            returnScreen = null;
            CloseClue();
            PlayPrologue();
        }

        private void BuildFirstRunPrompt()
        {
            newGameButton = mainMenu.transform.Find("NewGame").GetComponent<Button>();
            firstRunPrompt = new GameObject("First Run Prompt", typeof(RectTransform), typeof(Image));
            var panel = firstRunPrompt.GetComponent<Image>();
            panel.rectTransform.SetParent(mainMenu.transform.Find("Start"), false);
            panel.rectTransform.anchoredPosition = new Vector2(0, -57);
            panel.rectTransform.sizeDelta = new Vector2(348, 43);
            panel.color = new Color32(255, 252, 241, 238);
            panel.raycastTarget = false;

            var label = new GameObject("Label", typeof(RectTransform), typeof(Text)).GetComponent<Text>();
            label.transform.SetParent(panel.transform, false);
            label.rectTransform.anchorMin = Vector2.zero;
            label.rectTransform.anchorMax = Vector2.one;
            label.rectTransform.offsetMin = label.rectTransform.offsetMax = Vector2.zero;
            label.font = systemFont;
            label.fontSize = 22;
            label.alignment = TextAnchor.MiddleCenter;
            label.color = new Color32(36, 54, 64, 255);
            label.text = "首次游玩，请先点击「新游戏」。";
            label.raycastTarget = false;
            firstRunPrompt.SetActive(false);
        }

        private void PlayPrologue()
        {
            prologue.Reset();
            Show(prologue.Page);
        }

        private void CompletePrologue()
        {
            PlayerPrefs.SetInt(PrologueCompleteKey, 1);
            PlayerPrefs.Save();
            ShowStoryMap();
        }

        public void ShowStoryMap()
        {
            CloseClue();
            returnScreen = null;
            Show(storyMap);
            chapterMap.Refresh(completedNodes, unlockAllNodes);
        }

        public void OpenClue(int clue)
        {
            if (current != storyMap || !CanOpenNode(clue)) return;
            selectedNode = clue;
            chapterMap.Select(clue);
            ChapterOne.Node node = StoryRoute.Nodes[clue];
            clueTitle.text = node.Title;
            string status = clue < completedNodes ? "已完成" : "可进入";
            clueMetadata.text = "第" + StoryRoute.ChapterNumber(node.Id) + "章  ·  节点 " + node.Id +
                "\n时间  " + node.Time + "\n状态  " + status;
            clueSummary.text = node.Summary;
            cluePhotograph.sprite = chapterMap.Photograph(clue);
            cluePhotograph.enabled = cluePhotograph.sprite != null;
            enterClue.interactable = true;
            clueDetails.SetActive(true);
            Vector2 size = ((RectTransform)clueDetails.transform).rect.size;
            float panelScale = Mathf.Clamp(Mathf.Min((size.x - ChapterOneMap.RailWidth - 2 * CluePanelMargin) / CluePanelWidth,
                (size.y - 2 * CluePanelMargin) / CluePanelHeight), .5f, 1f);
            cluePanel.localScale = new Vector3(panelScale, panelScale, 1);
            closeClue.Select();
        }

        private Sprite BuildCluePanel()
        {
            Transform modal = clueDetails.transform;
            modal.Find("Input Shield").GetComponent<Image>().color = new Color(.15f, .12f, .11f, .32f);
            cluePanel = new GameObject("Detail Panel", typeof(RectTransform)).GetComponent<RectTransform>();
            cluePanel.SetParent(modal, false);
            cluePanel.anchoredPosition = new Vector2(ChapterOneMap.RailWidth * .5f, 0);
            cluePanel.sizeDelta = new Vector2(CluePanelWidth, CluePanelHeight);

            PlaceClueDetail((RectTransform)modal.Find("Detail Paper"), CluePanelWidth, CluePanelHeight, 0, 0);
            var pin = modal.Find("Detail Pin").GetComponent<Image>();
            PlaceClueDetail(pin.rectTransform, 28, 28, 0, 201);
            PlaceClueDetail(clueTitle.rectTransform, 338, 48, -176, 143);
            clueTitle.fontSize = 34;
            clueTitle.alignment = TextAnchor.MiddleLeft;

            clueMetadata = new GameObject("Detail Metadata", typeof(RectTransform), typeof(Text)).GetComponent<Text>();
            PlaceClueDetail(clueMetadata.rectTransform, 338, 90, -176, 62);
            clueMetadata.font = systemFont;
            clueMetadata.fontSize = 20;
            clueMetadata.color = new Color32(81, 63, 56, 255);
            clueMetadata.alignment = TextAnchor.UpperLeft;
            clueMetadata.raycastTarget = false;

            cluePhotograph = new GameObject("Detail Photograph", typeof(RectTransform), typeof(Image)).GetComponent<Image>();
            PlaceClueDetail(cluePhotograph.rectTransform, 346, 224, 176, 29);
            cluePhotograph.preserveAspect = true;
            cluePhotograph.raycastTarget = false;

            PlaceClueDetail((RectTransform)modal.Find("Detail Rule"), 700, 2, 0, -118);
            PlaceClueDetail(clueSummary.rectTransform, 338, 104, -176, -46);
            clueSummary.fontSize = 22;
            clueSummary.alignment = TextAnchor.UpperLeft;
            PlaceClueDetail((RectTransform)enterClue.transform, 172, 50, -115, -160);
            PlaceClueDetail((RectTransform)closeClue.transform, 172, 50, 115, -160);
            enterClue.GetComponentInChildren<Text>().text = "进入";
            closeClue.GetComponentInChildren<Text>().text = "退出";
            enterClue.navigation = new Navigation { mode = Navigation.Mode.Explicit, selectOnRight = closeClue };
            closeClue.navigation = new Navigation { mode = Navigation.Mode.Explicit, selectOnLeft = enterClue };
            return pin.sprite;
        }

        private void PlaceClueDetail(RectTransform item, float width, float height, float x, float y)
        {
            item.SetParent(cluePanel, false);
            item.sizeDelta = new Vector2(width, height);
            item.anchoredPosition = new Vector2(x, y);
        }

        public void CloseClue()
        {
            selectedNode = -1;
            if (clueDetails != null) clueDetails.SetActive(false);
        }
        public void ShowGallery()
        {
            returnScreen = null;
            Show(gallery);
            gallerySection?.Display(unlockAllNodes);
        }
        public void ShowAchievements() => Show(achievements);

        public void OpenCodex()
        {
            returnScreen = current;
            SelectCodexCategory(-1);
            Show(codex);
        }

        private void BuildCodexCards()
        {
            var template = codex.transform.Find("Back").GetComponent<Button>();
            codexSection = new CodexSection(codex.transform, systemFont, template, codexProgress);
            var colors = new Color32[]
            {
                new Color32(120, 43, 48, 255), new Color32(29, 79, 70, 255),
                new Color32(35, 54, 87, 255), new Color32(118, 69, 33, 255)
            };
            string[] icons = { "Person", "Place", "Event", "Item" };
            for (int i = 0; i < CodexCategories.Length; i++)
            {
                int category = i;
                Button card = Instantiate(template, codex.transform, false);
                card.name = CodexCategories[i];
                var rect = (RectTransform)card.transform;
                rect.sizeDelta = new Vector2(508, 164);
                rect.anchoredPosition = new Vector2(i % 2 == 0 ? -276 : 276, i < 2 ? 83 : -112);
                Image surface = card.image;
                surface.sprite = null;
                surface.color = colors[i];
                var frame = surface.gameObject.AddComponent<Outline>();
                frame.effectColor = new Color32(255, 253, 239, 255);
                frame.effectDistance = new Vector2(2, 2);
                card.transition = Selectable.Transition.ColorTint;
                var states = ColorBlock.defaultColorBlock;
                states.colorMultiplier = 1.18f;
                states.normalColor = new Color(.85f, .85f, .85f);
                states.highlightedColor = Color.white;
                states.selectedColor = Color.white;
                states.pressedColor = new Color(.68f, .68f, .68f);
                card.colors = states;

                var label = card.GetComponentInChildren<Text>();
                label.text = CodexCategories[i];
                label.color = new Color32(255, 249, 229, 255);
                label.fontSize = 48;
                label.alignment = TextAnchor.MiddleLeft;
                label.rectTransform.sizeDelta = new Vector2(260, 85);
                label.rectTransform.anchoredPosition = new Vector2(-65, 0);
                label.transform.SetAsLastSibling();

                var icon = new GameObject("Category Icon", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image)).GetComponent<Image>();
                icon.transform.SetParent(card.transform, false);
                icon.sprite = Resources.Load<Sprite>("Codex/" + icons[i]);
                icon.preserveAspect = true;
                icon.color = new Color32(255, 240, 208, 176);
                icon.raycastTarget = false;
                icon.rectTransform.sizeDelta = new Vector2(135, 135);
                icon.rectTransform.anchoredPosition = new Vector2(161, 0);

                codexBadges[i] = CodexSection.CreateBadge(card.transform, systemFont, new Vector2(198, 51));
                codexBadges[i].SetActive(false);
                card.onClick = new Button.ButtonClickedEvent();
                card.onClick.AddListener(() => SelectCodexCategory(category));
                codexCards[i] = card;
            }
        }

        private void SelectCodexCategory(int category)
        {
            codexCategory = category;
            bool overview = category < 0;
            for (int i = 0; i < codexCards.Length; i++)
            {
                codexCards[i].gameObject.SetActive(overview);
                if (overview) codexBadges[i].SetActive(codexProgress.HasUnread((CodexCategory)i));
            }
            codex.transform.Find("Title").GetComponent<Text>().text = overview ? "事典" : CodexCategories[category];
            codex.transform.Find("EvidencePanel").gameObject.SetActive(false);
            evidenceText.gameObject.SetActive(false);
            if (overview)
                codexSection.Page.SetActive(false);
            else
                codexSection.Display((CodexCategory)category, unlockAllNodes);
        }

        private void PositionBackButtons()
        {
            foreach (GameObject page in new[] { storyMap, codex, settings, gallery, achievements })
            {
                Transform back = page.transform.Find("Back") ?? page.transform.Find("Timeline Rail/Back");
                if (back == null) continue;
                var rect = (RectTransform)back;
                rect.SetParent(page.transform, false);
                rect.SetAsLastSibling();
                if (page == storyMap) clueDetails.transform.SetAsLastSibling();
                rect.anchorMin = rect.anchorMax = Vector2.one;
                rect.pivot = Vector2.one;
                rect.anchoredPosition = new Vector2(-36, -28);
            }
        }

        public void OpenSettings()
        {
            returnScreen = current;
            masterVolume.SetValueWithoutNotify(PlayerPrefs.GetFloat("UI.MasterVolume", 1f));
            fullscreen.SetIsOnWithoutNotify(PlayerPrefs.GetInt("UI.Fullscreen", Screen.fullScreen ? 1 : 0) == 1);
            Show(settings);
        }

        private void BuildUnlockAllSetting()
        {
            unlockAllNodes = PlayerPrefs.GetInt(UnlockAllNodesKey) == 1;
            var template = settings.transform.Find("Apply").GetComponent<Button>();
            Button button = Instantiate(template, settings.transform, false);
            button.name = "Unlock All Nodes";
            var rect = (RectTransform)button.transform;
            rect.sizeDelta = new Vector2(292, 43);
            rect.anchoredPosition = new Vector2(0, -91);
            unlockAllLabel = button.GetComponentInChildren<Text>(true);
            unlockAllLabel.rectTransform.sizeDelta = new Vector2(268, 39);
            unlockAllLabel.rectTransform.anchoredPosition = new Vector2(0, 4);
            unlockAllLabel.fontSize = 23;
            UpdateUnlockAllLabel();
            button.onClick = new Button.ButtonClickedEvent();
            button.onClick.AddListener(ToggleUnlockAll);
        }

        private void ToggleUnlockAll()
        {
            unlockAllNodes = !unlockAllNodes;
            PlayerPrefs.SetInt(UnlockAllNodesKey, unlockAllNodes ? 1 : 0);
            PlayerPrefs.Save();
            UpdateUnlockAllLabel();
        }

        private void UpdateUnlockAllLabel()
        {
            unlockAllLabel.text = unlockAllNodes ? "全节点已解锁 · 点击关闭" : "解锁所有节点";
        }

        public void Back()
        {
            if (current == settings) AudioListener.volume = PlayerPrefs.GetFloat("UI.MasterVolume", 1f);
            if (current == gallery && gallerySection != null && gallerySection.ClosePreview()) return;
            if (current == codex && codexCategory >= 0)
            {
                SelectCodexCategory(-1);
                return;
            }

            GameObject destination = returnScreen;
            returnScreen = null;
            if (destination == storyMap)
                ShowStoryMap();
            else
                Show(destination != null ? destination : mainMenu);
            if (destination == dialogue)
            {
                chapterView.SetAdvanceAction(AdvanceAction());
                chapterView.SelectAction();
            }
        }

        private static void SetFullscreen(bool enabled)
        {
#if UNITY_STANDALONE && !UNITY_EDITOR
            if (enabled)
            {
                Resolution desktop = Screen.currentResolution;
                Screen.SetResolution(desktop.width, desktop.height, FullScreenMode.FullScreenWindow);
                return;
            }
#endif
            Screen.fullScreen = enabled;
        }

        public void ApplySettings()
        {
            AudioListener.volume = masterVolume.value;
            SetFullscreen(fullscreen.isOn);
            PlayerPrefs.SetFloat("UI.MasterVolume", masterVolume.value);
            PlayerPrefs.SetInt("UI.Fullscreen", fullscreen.isOn ? 1 : 0);
            PlayerPrefs.Save();
            Back();
        }

        public void BeginStory()
        {
            if (current != storyMap || !CanOpenNode(selectedNode)) return;
            int node = selectedNode;
            CloseClue();
            StartNode(node);
        }

        private bool CanOpenNode(int index) =>
            index >= 0 && index < StoryRoute.Nodes.Length && (unlockAllNodes || index <= completedNodes);

        private bool ContinuesWithinChapter()
        {
            int next = activeNode + 1;
            return next < StoryRoute.Nodes.Length && StoryRoute.IsSameChapter(activeNode, next) &&
                (unlockAllNodes || activeNode <= completedNodes);
        }

        private void StartNode(int node)
        {
            activeNode = node;
            shotIndex = beatIndex = 0;
            beatNumber = 1;
            beatTotal = 0;
            foreach (ChapterOne.Shot shot in StoryRoute.Nodes[node].Shots)
                beatTotal += shot.Beats.Length;
            Show(dialogue);
            RenderBeat(true);
            chapterView.SelectAction();
        }

        public void Advance()
        {
            if (current != dialogue || activeNode < 0 || CurrentShot.Beats[beatIndex].Decision != null) return;
            AdvanceBeat();
        }

        internal void Choose(bool second)
        {
            if (current != dialogue || activeNode < 0) return;
            ChapterOne.Decision decision = CurrentShot.Beats[beatIndex].Decision;
            if (decision == null || (second && decision.Second == null) || second != decision.ContinueWithSecond) return;
            AdvanceBeat();
            if (current == dialogue) chapterView.SelectAction();
        }

        private ChapterOne.Shot CurrentShot => StoryRoute.Nodes[activeNode].Shots[shotIndex];

        private void AdvanceBeat()
        {
            ChapterOne.Shot[] shots = StoryRoute.Nodes[activeNode].Shots;
            if (beatIndex + 1 < shots[shotIndex].Beats.Length)
            {
                beatIndex++;
                beatNumber++;
                RenderBeat(false);
            }
            else if (shotIndex + 1 < shots.Length)
            {
                shotIndex++;
                beatIndex = 0;
                beatNumber++;
                RenderBeat(true);
            }
            else
            {
                int next = activeNode + 1;
                SaveCompletion(next);
                if (ContinuesWithinChapter())
                    StartNode(next);
                else
                    ExitStory();
            }
        }

        private void SaveCompletion(int next)
        {
            if (next != completedNodes + 1) return;
            completedNodes = next;
            PlayerPrefs.SetInt(ChapterOneProgressKey, completedNodes);
            PlayerPrefs.Save();
        }

        public void ExitStory()
        {
            activeNode = -1;
            ShowStoryMap();
        }

        private void RenderBeat(bool newShot)
        {
            ChapterOne.Node node = StoryRoute.Nodes[activeNode];
            ChapterOne.Shot shot = node.Shots[shotIndex];
            ChapterOne.Beat beat = shot.Beats[beatIndex];
            backgroundMusic.Play(MusicCatalog.ForStory(node, shot, beat));
            if (beat.Voice == ChapterOne.Voice.EndingTitle) SaveCompletion(activeNode + 1);
            chapterView.ShowBeat(node, shot, beat, newShot, AdvanceAction(), beatNumber, beatTotal);
            if (newShot) galleryProgress.Discover(shot.Background);
            codexProgress.Discover(beat.Codex, codexNotices.Enqueue);
        }

        private string AdvanceAction() => beatNumber != beatTotal ? "继续"
            : ContinuesWithinChapter() ? "下一节点" : "返回流程图";

        public void Quit() => Application.Quit();
    }
}










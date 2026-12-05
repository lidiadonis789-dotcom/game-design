using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.UI;

namespace CountyMystery.Tests
{
    // The existing game uses Assembly-CSharp. Reflection keeps its implementation
    // internal without moving unrelated scripts into new assembly definitions.
    public sealed class GalleryTests
    {
        private const BindingFlags Members = BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;
        private string saveKey;
        private Assembly runtime;
        private readonly List<GameObject> objects = new List<GameObject>();

        [SetUp]
        public void SetUp()
        {
            runtime = AppDomain.CurrentDomain.GetAssemblies().Single(a => a.GetName().Name == "Assembly-CSharp");
            saveKey = "CountyMystery.Tests.Gallery." + Guid.NewGuid().ToString("N");
        }

        [TearDown]
        public void TearDown()
        {
            foreach (GameObject item in objects) UnityEngine.Object.DestroyImmediate(item);
            objects.Clear();
            PlayerPrefs.DeleteKey(saveKey);
            PlayerPrefs.Save();
        }

        private Type Type(string name) => runtime.GetType("CountyMystery.UI." + name, true);
        private static object Field(object value, string name) => value.GetType().GetField(name, Members).GetValue(value);
        private static object Call(object value, string name, params object[] args) => value.GetType().GetMethod(name, Members).Invoke(value, args);
        private object[] Entries => ((IEnumerable)Type("GalleryCatalog").GetField("Entries", Members).GetValue(null)).Cast<object>().ToArray();
        private object Progress(int completed = 0) => Activator.CreateInstance(Type("GalleryProgress"), Members, null, new object[] { completed, saveKey }, null);
        private bool Unlocked(object progress, int index) => (bool)Call(progress, "IsUnlocked", Entries[index]);
        private string Id(int index) => (string)Field(Entries[index], "Id");

        private object Section(object progress)
        {
            var page = new GameObject("Gallery Test Page", typeof(RectTransform));
            objects.Add(page);
            page.GetComponent<RectTransform>().sizeDelta = new Vector2(1280, 720);
            var host = new GameObject("Gallery Test Controller");
            host.SetActive(false); // Do not run the full game controller's Awake.
            objects.Add(host);
            Component controller = host.AddComponent(Type("GameUiController"));
            return Activator.CreateInstance(Type("GallerySection"), Members, null,
                new object[] { page.transform, Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf"), controller, progress }, null);
        }

        [Test]
        public void NewAlbumDoesNotUnlockUnseenArt()
        {
            object progress = Progress();
            Assert.That(Entries.All(entry => !(bool)Call(progress, "IsUnlocked", entry)), Is.True);
            Assert.That(PlayerPrefs.HasKey(saveKey), Is.False);
        }

        [Test]
        public void ViewedShotIsSavedImmediatelyAndRepeatedShotsShareOneEntry()
        {
            object progress = Progress();
            Assert.That(Call(progress, "Discover", "BlackCatCG"), Is.EqualTo(true));
            Assert.That(Call(progress, "Discover", "ChapterOne/BlackCatCG"), Is.EqualTo(false));
            Assert.That(Call(progress, "Discover", "ChapterOne/Park"), Is.EqualTo(false));
            Assert.That(Unlocked(Progress(), 0), Is.True);
            Assert.That(Unlocked(Progress(), 1), Is.False);
        }

        [Test]
        public void LegacySaveImportsCompletedNodesWithoutUnlockingTheNextNode()
        {
            object progress = Progress(1);
            Assert.That(Unlocked(progress, 0), Is.True);
            Assert.That(Unlocked(progress, 1), Is.False);
            Assert.That(Unlocked(Progress(0), 0), Is.True, "Collection must survive starting over.");
            object finished = Progress(int.MaxValue);
            Assert.That(Entries.All(entry => (bool)Call(finished, "IsUnlocked", entry)), Is.True);
        }

        [TestCase("{")]
        [TestCase("{}")]
        [TestCase("{\"entries\":[null,\"missing\"]}")]
        public void DamagedOrUnknownSavedEntriesDoNotPreventOpeningTheAlbum(string json)
        {
            PlayerPrefs.SetString(saveKey, json);
            object progress = null;
            Assert.DoesNotThrow(() => progress = Progress(1));
            Assert.That(Unlocked(progress, 0), Is.True, "Completed story should still be recovered.");
            Assert.That(Unlocked(progress, 1), Is.False);
        }

        [Test]
        public void EveryCatalogImageExistsAndCanActuallyBeSeenInTheStory()
        {
            object[] entries = Entries;
            Assert.That(entries.Select(e => Field(e, "Id")).Distinct().Count(), Is.EqualTo(entries.Length));
            var backgrounds = new HashSet<string>();
            IEnumerable nodes = (IEnumerable)Type("StoryRoute").GetField("Nodes", Members).GetValue(null);
            MethodInfo resourceId = Type("GalleryCatalog").GetMethod("ResourceId", Members);
            foreach (object node in nodes)
                foreach (object shot in (IEnumerable)Field(node, "Shots"))
                    backgrounds.Add((string)resourceId.Invoke(null, new[] { Field(shot, "Background") }));
            foreach (object entry in entries)
            {
                string id = (string)Field(entry, "Id");
                Assert.That(Resources.Load<Sprite>(id), Is.Not.Null, id);
                Assert.That(backgrounds.Contains(id), Is.True, id);
            }
        }

        [Test]
        public void LockedCardsDoNotExposeImagesOrStoryTitlesAndCannotOpen()
        {
            object section = Section(Progress());
            Call(section, "Display", false);
            foreach (object card in (Array)Field(section, "cards"))
            {
                Assert.That(((Image)Field(card, "Art")).sprite, Is.Null);
                Assert.That(((Button)Field(card, "Button")).interactable, Is.False);
                Assert.That(((Text)Field(card, "Caption")).text, Does.StartWith("未解锁"));
            }
            Call(section, "OpenPreview", 0);
            Assert.That(Field(section, "selected"), Is.EqualTo(-1));
            Assert.That(((GameObject)Field(section, "preview")).activeSelf, Is.False);
        }

        [Test]
        public void DebugPreviewDoesNotPermanentlyUnlockCollection()
        {
            object section = Section(Progress());
            Call(section, "Display", true);
            Call(section, "OpenPreview", 0);
            Assert.That(((Image)Field(section, "previewArt")).sprite, Is.Not.Null);
            Call(section, "ClosePreview");
            Call(section, "Display", false);
            Assert.That(Unlocked(Progress(), 0), Is.False);
            Assert.That(PlayerPrefs.HasKey(saveKey), Is.False);
        }

        [Test]
        public void PreviewSkipsLockedImagesAndStopsAtBothEnds()
        {
            object progress = Progress();
            Call(progress, "Discover", Id(0));
            Call(progress, "Discover", Id(2));
            object section = Section(progress);
            Call(section, "Display", false);
            Call(section, "OpenPreview", 0);
            Assert.That(((Button)Field(section, "previousArt")).interactable, Is.False);
            Call(section, "MovePreview", 1);
            Assert.That(Field(section, "selected"), Is.EqualTo(2));
            Assert.That(((Button)Field(section, "nextArt")).interactable, Is.False);
            Call(section, "MovePreview", 1);
            Assert.That(Field(section, "selected"), Is.EqualTo(2));
            Assert.That(Call(section, "ClosePreview"), Is.EqualTo(true));
            Assert.That(Call(section, "ClosePreview"), Is.EqualTo(false));
        }

        [Test]
        public void ChapterFilteringAndPartialLastPageHaveCorrectBounds()
        {
            object section = Section(Progress());
            Call(section, "Display", true);
            Call(section, "ChangePage", 100);
            Assert.That(((Text)Field(section, "pageLabel")).text, Is.EqualTo("4 / 4"));
            Assert.That(((Button)Field(section, "nextPage")).interactable, Is.False);
            Call(section, "SelectChapter", 2);
            Assert.That(Field(section, "page"), Is.EqualTo(0));
            Call(section, "ChangePage", 1);
            Array cards = (Array)Field(section, "cards");
            Assert.That(cards.Cast<object>().Count(card => ((Button)Field(card, "Button")).gameObject.activeSelf), Is.EqualTo(1));
            Call(section, "ChangePage", -100);
            Assert.That(((Button)Field(section, "previousPage")).interactable, Is.False);
        }

        [Test]
        public void ClosingPreviewReturnsToThePageOfTheLastViewedArtwork()
        {
            object section = Section(Progress());
            Call(section, "Display", true);
            Call(section, "OpenPreview", 6);
            Call(section, "ClosePreview");
            Assert.That(Field(section, "page"), Is.EqualTo(1));
            Assert.That(((GameObject)Field(section, "overview")).activeSelf, Is.True);
            Assert.That(((Image)Field(section, "previewArt")).sprite, Is.Null);
        }
    }
}

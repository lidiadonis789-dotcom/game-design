using System;
using System.Collections;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace CountyMystery.Tests
{
    public sealed class BackgroundMusicTests
    {
        private const BindingFlags Members = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
        private GameObject host;
        private Component music;
        private float previousVolume, previousTimeScale, savedVolume;
        private bool hadVolume;
        private Scene gameScene;
        private Assembly runtime;

        [SetUp]
        public void SetUp()
        {
            previousVolume = AudioListener.volume;
            previousTimeScale = Time.timeScale;
            hadVolume = PlayerPrefs.HasKey("UI.MasterVolume");
            savedVolume = PlayerPrefs.GetFloat("UI.MasterVolume", 1);
            runtime = AppDomain.CurrentDomain.GetAssemblies().Single(a => a.GetName().Name == "Assembly-CSharp");
            Type musicType = runtime.GetType("CountyMystery.UI.BackgroundMusic", true);
            host = new GameObject("BGM Test Host");
            if (UnityEngine.Object.FindObjectOfType<AudioListener>() == null) host.AddComponent<AudioListener>();
            music = host.AddComponent(musicType);
            AudioListener.volume = 1;
            Time.timeScale = 1;
        }

        [UnityTearDown]
        public IEnumerator TearDown()
        {
            if (host != null) UnityEngine.Object.Destroy(host);
            if (gameScene.IsValid() && gameScene.isLoaded)
            {
                Scene cleanup = SceneManager.CreateScene("BGM Cleanup " + Guid.NewGuid().ToString("N"));
                SceneManager.SetActiveScene(cleanup);
                yield return SceneManager.UnloadSceneAsync(gameScene);
            }
            Time.timeScale = previousTimeScale;
            AudioListener.volume = previousVolume;
            if (hadVolume) PlayerPrefs.SetFloat("UI.MasterVolume", savedVolume);
            else PlayerPrefs.DeleteKey("UI.MasterVolume");
            PlayerPrefs.Save();
            yield return null;
        }

        private void Play(string name)
        {
            MethodInfo method = music.GetType().GetMethod("Play", Members);
            object theme = Enum.Parse(method.GetParameters()[0].ParameterType, name);
            method.Invoke(music, new[] { theme });
        }

        private static object Call(object component, string name, params object[] args) =>
            component.GetType().GetMethod(name, Members).Invoke(component, args);

        private static string Theme(Component component) =>
            component.GetType().GetField("currentTheme", Members).GetValue(component).ToString();

        private Type Catalog => runtime.GetType("CountyMystery.UI.MusicCatalog", true);
        private static object Field(object item, string name) => item.GetType().GetField(name, Members).GetValue(item);
        private object[] Tracks => ((IEnumerable)Catalog.GetField("Entries", Members | BindingFlags.Static).GetValue(null)).Cast<object>().ToArray();

        [Test]
        public void FullSoundtrackIsUniqueAndAvailableAsStereoStreamingAudio()
        {
            object[] tracks = Tracks;
            Assert.That(tracks.Length, Is.EqualTo(15));
            Assert.That(tracks.Select(t => Field(t, "Resource")).Distinct().Count(), Is.EqualTo(tracks.Length));
            foreach (object entry in tracks)
            {
                string path = (string)Field(entry, "Resource");
                AudioClip clip = Resources.Load<AudioClip>(path);
                Assert.That(clip, Is.Not.Null, path);
                Assert.That(clip.channels, Is.EqualTo(2), path);
                Assert.That(clip.length, Is.GreaterThan(35), path);
                Assert.That(clip.loadType, Is.EqualTo(AudioClipLoadType.Streaming), path);
            }
        }

        private object[] Nodes => ((IEnumerable)runtime.GetType("CountyMystery.UI.StoryRoute", true)
            .GetField("Nodes", Members | BindingFlags.Static).GetValue(null)).Cast<object>().ToArray();

        private string Cue(object node, object shot, object beat) => Catalog.GetMethod("ForStory", Members | BindingFlags.Static)
            .Invoke(null, new[] { node, shot, beat }).ToString();

        [Test]
        public void EveryStoryNodeAndBeatHasAValidMusicCue()
        {
            var defaults = (IDictionary)Catalog.GetField("NodeThemes", Members | BindingFlags.Static).GetValue(null);
            string[] valid = Tracks.Select(t => Field(t, "Theme").ToString()).ToArray();
            var used = new System.Collections.Generic.HashSet<string>();
            foreach (object node in Nodes)
            {
                Assert.That(defaults.Contains(Field(node, "Id")), Is.True, Field(node, "Id").ToString());
                foreach (object shot in (IEnumerable)Field(node, "Shots"))
                    foreach (object beat in (IEnumerable)Field(shot, "Beats"))
                    {
                        string cue = Cue(node, shot, beat);
                        Assert.That(valid, Does.Contain(cue));
                        used.Add(cue);
                    }
            }
            foreach (string theme in new[] { "Daily", "Cat", "Chase", "Ghost", "Danger", "Letter", "Revelation", "Ending" })
                Assert.That(used.Contains(theme), Is.True, theme);
        }

        [Test]
        public void MajorStoryMomentsHaveDistinctMatchingMusic()
        {
            string[][] moments =
            {
                new[] { "1-1", "BlackCatCG", "Cat" }, new[] { "1-2", "ShopStreetNight", "Chase" },
                new[] { "1-3", "HomeFoyer", "Home" }, new[] { "2-5", "ChapterTwo/RooftopGrip", "Danger" },
                new[] { "3-1", "ChapterThree/TongueOnBook", "Ghost" },
                new[] { "3-6", "ChapterThree/LetterOpen", "Letter" },
                new[] { "4-2", "ChapterFour/HiddenRoom", "Revelation" },
                new[] { "4-4", "ChapterFour/CatFinal", "Ending" }
            };
            foreach (string[] moment in moments)
            {
                object node = Nodes.Single(n => (string)Field(n, "Id") == moment[0]);
                object shot = ((IEnumerable)Field(node, "Shots")).Cast<object>().First(s => (string)Field(s, "Background") == moment[1]);
                object beat = ((IEnumerable)Field(shot, "Beats")).Cast<object>().First();
                Assert.That(Cue(node, shot, beat), Is.EqualTo(moment[2]), moment[0] + " / " + moment[1]);
            }
        }

        [UnityTest]
        public IEnumerator AlbumAutomaticallyAdvancesNearTrackEnd()
        {
            Call(music, "PlayAlbum");
            yield return new WaitForSecondsRealtime(1.5f);
            AudioSource playing = host.GetComponents<AudioSource>().Single(v => v.isPlaying);
            Assert.That(playing.loop, Is.False);
            playing.time = playing.clip.length - .4f;
            yield return new WaitForSecondsRealtime(.3f);
            Assert.That(Theme(music), Is.EqualTo("Mystery"));
            yield return new WaitForSecondsRealtime(1.5f);
            Assert.That(host.GetComponents<AudioSource>().Count(v => v.isPlaying), Is.EqualTo(1));
        }

        [UnityTest]
        public IEnumerator AlbumCanWrapPauseResumeAndReturnToStoryMusic()
        {
            Call(music, "PlayAlbum");
            Call(music, "NextTrack", -1);
            Assert.That(Theme(music), Is.EqualTo("Menu"));
            Call(music, "NextTrack", -1);
            Assert.That(Theme(music), Is.EqualTo("Arrival"));
            yield return new WaitForSecondsRealtime(1.5f);
            AudioSource playing = host.GetComponents<AudioSource>().Single(v => v.isPlaying);
            Call(music, "TogglePause");
            Assert.That(music.GetType().GetProperty("IsPaused", Members).GetValue(music), Is.EqualTo(true));
            float position = playing.time;
            yield return new WaitForSecondsRealtime(.3f);
            Assert.That(playing.time, Is.EqualTo(position).Within(.05f));
            Call(music, "TogglePause");
            yield return new WaitForSecondsRealtime(.3f);
            Assert.That(playing.time, Is.GreaterThan(position));
            Call(music, "TogglePause");
            Play("Menu");
            Assert.That(music.GetType().GetProperty("IsPaused", Members).GetValue(music), Is.EqualTo(false));
            yield return new WaitForSecondsRealtime(1.5f);
            Assert.That(host.GetComponents<AudioSource>().Single(v => v.isPlaying).loop, Is.True);
        }

        [UnityTest]
        public IEnumerator RevisitingSameThemeDoesNotRestartOrDuplicateMusic()
        {
            Play("Menu");
            yield return new WaitForSecondsRealtime(1.5f);
            AudioSource[] voices = host.GetComponents<AudioSource>();
            Assert.That(voices.Length, Is.EqualTo(1));
            Assert.That(voices.Count(v => v.isPlaying), Is.EqualTo(1));
            AudioSource playing = voices.Single(v => v.isPlaying);
            float position = playing.time;
            Play("Menu");
            yield return new WaitForSecondsRealtime(.3f);
            Assert.That(playing.time, Is.GreaterThan(position));
            Assert.That(playing.loop, Is.True);
            Assert.That(playing.spatialBlend, Is.Zero);
        }

        [UnityTest]
        public IEnumerator RapidNavigationSettlesOnOneCorrectTrack()
        {
            foreach (string theme in new[] { "Menu", "Memories", "Mystery", "Menu" })
            {
                Play(theme);
                yield return new WaitForSecondsRealtime(.12f);
            }
            yield return new WaitForSecondsRealtime(1.5f);
            AudioSource[] voices = host.GetComponents<AudioSource>();
            Assert.That(voices.Count(v => v.isPlaying), Is.EqualTo(1));
            Assert.That(voices.Single(v => v.isPlaying).clip.name, Is.EqualTo("StationTide"));
            Assert.That(voices.All(v => v.volume >= 0 && v.volume <= .43f), Is.True);
        }

        [UnityTest]
        public IEnumerator EnteringGalleryAndChangingSongsNeverOverlapsMusic()
        {
            Play("Menu");
            yield return new WaitForSecondsRealtime(1);
            AudioSource[] sources = host.GetComponents<AudioSource>();
            Assert.That(sources.Length, Is.EqualTo(1));
            Call(music, "PlayAlbum");
            for (int frame = 0; frame < 90; frame++)
            {
                Assert.That(sources.Count(source => source.isPlaying), Is.LessThanOrEqualTo(1), "Frame " + frame);
                if (frame == 15) Call(music, "NextTrack", 1);
                if (frame == 30) Call(music, "TogglePause");
                if (frame == 35) Call(music, "TogglePause");
                if (frame == 45) Play("Menu");
                if (frame == 60) Call(music, "PlayAlbum");
                yield return null;
            }
            yield return new WaitForSecondsRealtime(1.2f);
            Assert.That(sources.Single().clip.name, Is.EqualTo("PaperMemories"));
        }

        [UnityTest]
        public IEnumerator RepeatedInitializationReusesPlayerAndDisablingItStopsMusic()
        {
            Type musicType = music.GetType();
            MethodInfo attach = musicType.GetMethod("Attach", Members | BindingFlags.Static);
            Assert.That(attach.Invoke(null, new object[] { host.transform }), Is.SameAs(music));
            Assert.That(attach.Invoke(null, new object[] { host.transform }), Is.SameAs(music));
            Assert.That(host.GetComponents<AudioSource>().Length, Is.EqualTo(1));
            var duplicateHost = new GameObject("Duplicate BGM Test");
            Component duplicate = duplicateHost.AddComponent(musicType);
            Assert.That(((Behaviour)duplicate).enabled, Is.False);
            Assert.That(duplicateHost.GetComponents<AudioSource>(), Is.Empty);
            UnityEngine.Object.Destroy(duplicateHost);
            Play("Menu");
            yield return new WaitForSecondsRealtime(1);
            ((Behaviour)music).enabled = false;
            Assert.That(host.GetComponent<AudioSource>().isPlaying, Is.False);
            Assert.That(host.GetComponent<AudioSource>().clip, Is.Null);
            ((Behaviour)music).enabled = true;
            Play("Menu");
            yield return new WaitForSecondsRealtime(1);
            Assert.That(host.GetComponent<AudioSource>().isPlaying, Is.True);
        }

        [UnityTest]
        public IEnumerator CrossfadeStillCompletesWhenGameTimeIsPaused()
        {
            Play("Menu");
            yield return new WaitForSecondsRealtime(.2f);
            Time.timeScale = 0;
            Play("Memories");
            yield return new WaitForSecondsRealtime(1.5f);
            AudioSource[] voices = host.GetComponents<AudioSource>();
            Assert.That(voices.Count(v => v.isPlaying), Is.EqualTo(1));
            Assert.That(voices.Single(v => v.isPlaying).clip.name, Is.EqualTo("PaperMemories"));
            Assert.That(voices.Single(v => v.isPlaying).volume, Is.EqualTo(.38f).Within(.001f));
        }

        [UnityTest]
        public IEnumerator GameRoutesMusicAndMasterVolumePreviewsCanBeSavedOrCancelled()
        {
            UnityEngine.Object.Destroy(host);
            host = null;
            yield return null;
            yield return SceneManager.LoadSceneAsync("Assets/Scenes/UIDemo.unity", LoadSceneMode.Single);
            gameScene = SceneManager.GetActiveScene();
            yield return null;
            Component controller = gameScene.GetRootGameObjects()
                .SelectMany(root => root.GetComponentsInChildren<MonoBehaviour>(true))
                .Single(component => component.GetType().FullName == "CountyMystery.UI.GameUiController");
            Component soundtrack = (Component)controller.GetType().GetField("backgroundMusic", Members).GetValue(controller);
            Assert.That(Theme(soundtrack), Is.EqualTo("Menu"));
            Call(controller, "ShowGallery");
            Assert.That(Theme(soundtrack), Is.EqualTo("Memories"));
            Call(controller, "OpenSettings");
            Assert.That(Theme(soundtrack), Is.EqualTo("Memories"));
            Slider slider = (Slider)controller.GetType().GetField("masterVolume").GetValue(controller);
            slider.value = .17f;
            Assert.That(AudioListener.volume, Is.EqualTo(.17f).Within(.001f));
            Call(controller, "Back");
            Assert.That(AudioListener.volume, Is.EqualTo(savedVolume).Within(.001f));
            Call(controller, "OpenSettings");
            slider.value = .23f;
            Call(controller, "ApplySettings");
            Assert.That(AudioListener.volume, Is.EqualTo(.23f).Within(.001f));
            Assert.That(PlayerPrefs.GetFloat("UI.MasterVolume"), Is.EqualTo(.23f).Within(.001f));
            GameObject gallery = (GameObject)controller.GetType().GetField("gallery").GetValue(controller);
            Transform album = gallery.transform.Find("Gallery Content/Collection");
            Assert.That(album.Find("Music Title").GetComponent<Text>().text, Does.Contain("/15"));
            album.Find("Next Music").GetComponent<Button>().onClick.Invoke();
            Assert.That(Theme(soundtrack), Is.EqualTo("Mystery"));
            album.Find("Pause Music").GetComponent<Button>().onClick.Invoke();
            Assert.That(soundtrack.GetType().GetProperty("IsPaused", Members).GetValue(soundtrack), Is.EqualTo(true));
            Call(controller, "ShowStoryMap");
            Assert.That(Theme(soundtrack), Is.EqualTo("Mystery"));
            Assert.That(soundtrack.GetType().GetProperty("IsPaused", Members).GetValue(soundtrack), Is.EqualTo(false));
            Call(controller, "ShowMainMenu");
            Assert.That(Theme(soundtrack), Is.EqualTo("Menu"));
        }
    }
}

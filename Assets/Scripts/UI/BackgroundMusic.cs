using System.Collections.Generic;
using UnityEngine;

namespace CountyMystery.UI
{
    [DisallowMultipleComponent]
    public sealed class BackgroundMusic : MonoBehaviour
    {
        internal enum Theme
        {
            None = -1, Menu, Memories, Mystery, Daily, Cat, Suspense, Chase, Home,
            School, Ghost, Danger, Letter, Revelation, Ending, Arrival
        }

        private enum Transition { None, FadeOut, FadeIn }
        private const float FadeOutSeconds = .3f;
        private const float FadeInSeconds = .6f;
        private static BackgroundMusic instance;
        private readonly Dictionary<Theme, AudioClip> clips = new Dictionary<Theme, AudioClip>();
        private AudioSource voice;
        private AudioClip pendingClip;
        private Theme currentTheme = Theme.None;
        private Transition transition;
        private float elapsed, startVolume, targetVolume;
        private int playlistIndex = -1;
        private bool playlistActive, isPaused, activeWasPlaying;

        internal bool IsPaused => isPaused;
        internal string NowPlaying => MusicCatalog.Get(currentTheme)?.Title ?? "";
        internal int TrackNumber => playlistIndex + 1;
        internal int TrackCount => MusicCatalog.Entries.Length;

        internal static BackgroundMusic Attach(Transform parent)
        {
            // Repeated UI initialization must reuse the one soundtrack player.
            if (instance != null) return instance;
            var host = new GameObject("Background Music");
            host.transform.SetParent(parent, false);
            return host.AddComponent<BackgroundMusic>();
        }

        private void Awake()
        {
            if (instance != null && instance != this)
            {
                enabled = false;
                return;
            }
            instance = this;
            // One source prevents soundtrack clips from overlapping in this player.
            voice = gameObject.AddComponent<AudioSource>();
            voice.playOnAwake = false;
            voice.loop = true;
            voice.spatialBlend = 0;
            voice.dopplerLevel = 0;
            voice.volume = 0;
            voice.priority = 192;
        }

        internal void Play(Theme theme)
        {
            if (voice == null) return;
            playlistActive = false;
            SetPaused(false);
            ChangeTheme(theme);
            voice.loop = true;
        }

        internal void PlayAlbum()
        {
            if (voice == null || playlistActive) return;
            playlistActive = true;
            playlistIndex = System.Array.FindIndex(MusicCatalog.Entries, entry => entry.Theme == Theme.Memories);
            SetPaused(false);
            ChangeTheme(Theme.Memories);
            voice.loop = false;
        }

        internal void NextTrack(int direction)
        {
            if (voice == null) return;
            if (!playlistActive) PlayAlbum();
            int count = MusicCatalog.Entries.Length;
            playlistIndex = (playlistIndex + (direction < 0 ? -1 : 1) + count) % count;
            SetPaused(false);
            ChangeTheme(MusicCatalog.Entries[playlistIndex].Theme);
            voice.loop = false;
        }

        internal void TogglePause() => SetPaused(!isPaused);

        private void SetPaused(bool paused)
        {
            if (voice == null || isPaused == paused) return;
            isPaused = paused;
            if (paused) voice.Pause(); else voice.UnPause();
        }

        private void ChangeTheme(Theme theme)
        {
            if (theme == currentTheme || theme == Theme.None) return;
            MusicCatalog.Entry entry = MusicCatalog.Get(theme);
            if (entry == null) return;
            if (!clips.TryGetValue(theme, out AudioClip clip))
            {
                clip = Resources.Load<AudioClip>(entry.Resource);
                clips.Add(theme, clip);
                if (clip == null) Debug.LogWarning("Background music is missing: " + entry.Resource, this);
            }
            if (clip == null) return;

            currentTheme = theme;
            targetVolume = entry.Gain;
            elapsed = 0;
            startVolume = voice.volume;
            if (voice.clip == clip && voice.isPlaying)
            {
                // Going back during a fade keeps the original song's position.
                pendingClip = null;
                transition = Transition.FadeIn;
            }
            else
            {
                pendingClip = clip;
                if (!voice.isPlaying || voice.volume <= .0001f) StartPendingClip();
                else transition = Transition.FadeOut;
            }
        }

        private void StartPendingClip()
        {
            // Stop and clear the old clip before the new clip can start.
            voice.Stop();
            voice.clip = null;
            voice.volume = 0;
            voice.clip = pendingClip;
            pendingClip = null;
            voice.loop = !playlistActive;
            voice.Play();
            startVolume = 0;
            elapsed = 0;
            activeWasPlaying = false;
            transition = Transition.FadeIn;
        }

        private void Update()
        {
            if (voice == null || isPaused) return;
            if (transition != Transition.None)
            {
                elapsed += Time.unscaledDeltaTime;
                bool fadingOut = transition == Transition.FadeOut;
                float duration = fadingOut ? FadeOutSeconds : FadeInSeconds;
                float blend = Mathf.SmoothStep(0, 1, Mathf.Clamp01(elapsed / duration));
                voice.volume = Mathf.Lerp(startVolume, fadingOut ? 0 : targetVolume, blend);
                if (elapsed >= duration)
                {
                    if (fadingOut) StartPendingClip();
                    else transition = Transition.None;
                }
            }
            if (!playlistActive || pendingClip != null || transition == Transition.FadeOut || voice.clip == null) return;
            bool ended = activeWasPlaying && !voice.isPlaying;
            activeWasPlaying |= voice.isPlaying;
            if (ended || (voice.isPlaying && voice.clip.length - voice.time <= FadeOutSeconds + .15f)) NextTrack(1);
        }

        private void OnDisable()
        {
            if (voice == null) return;
            voice.Stop();
            voice.clip = null;
            voice.volume = 0;
            pendingClip = null;
            transition = Transition.None;
            currentTheme = Theme.None;
            playlistActive = isPaused = activeWasPlaying = false;
            playlistIndex = -1;
        }

        private void OnDestroy()
        {
            if (instance == this) instance = null;
        }
    }
}

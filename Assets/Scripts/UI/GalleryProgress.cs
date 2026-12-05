using System;
using System.Collections.Generic;
using UnityEngine;

namespace CountyMystery.UI
{
    internal sealed class GalleryProgress
    {
        private const string SaveKey = "CountyMystery.Gallery.Discoveries";
        private readonly string saveKey;
        private readonly HashSet<string> discovered = new HashSet<string>(StringComparer.Ordinal);

        [Serializable]
        private sealed class SaveData
        {
            public List<string> entries;
        }

        internal GalleryProgress(int completedNodes, string saveKey = SaveKey)
        {
            this.saveKey = saveKey;
            string json = PlayerPrefs.GetString(saveKey, "");
            if (!string.IsNullOrEmpty(json))
            {
                try
                {
                    SaveData data = JsonUtility.FromJson<SaveData>(json);
                    if (data?.entries != null)
                        foreach (string id in data.entries) Record(id);
                }
                catch (ArgumentException)
                {
                    // A damaged album must not prevent opening the game.
                }
            }

            // Import old saves without guessing which shots in the current node were seen.
            bool changed = false;
            int count = Mathf.Clamp(completedNodes, 0, StoryRoute.Nodes.Length);
            for (int i = 0; i < count; i++)
                foreach (ChapterOne.Shot shot in StoryRoute.Nodes[i].Shots)
                    changed |= Record(shot.Background);
            if (changed) Save();
        }

        internal bool IsUnlocked(GalleryCatalog.Entry entry) => discovered.Contains(entry.Id);

        internal bool Discover(string background)
        {
            if (!Record(background)) return false;
            Save();
            return true;
        }

        private bool Record(string background)
        {
            GalleryCatalog.Entry entry = GalleryCatalog.Find(background);
            return entry != null && discovered.Add(entry.Id);
        }

        private void Save()
        {
            var data = new SaveData { entries = new List<string>() };
            foreach (GalleryCatalog.Entry entry in GalleryCatalog.Entries)
                if (discovered.Contains(entry.Id)) data.entries.Add(entry.Id);
            PlayerPrefs.SetString(saveKey, JsonUtility.ToJson(data));
            PlayerPrefs.Save();
        }
    }
}

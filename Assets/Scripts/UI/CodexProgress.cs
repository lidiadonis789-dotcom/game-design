using System;
using System.Collections.Generic;
using UnityEngine;

namespace CountyMystery.UI
{
    internal sealed class CodexProgress
    {
        private const string SaveKey = "CountyMystery.Codex.Discoveries";
        private readonly Dictionary<string, Discovery> entries = new Dictionary<string, Discovery>(StringComparer.Ordinal);

        [Serializable]
        private sealed class Discovery
        {
            public string id;
            public int revision;
            public int readRevision;
        }

        [Serializable]
        private sealed class SaveData
        {
            public List<Discovery> entries;
        }

        internal CodexProgress(int completedNodes)
        {
            string json = PlayerPrefs.GetString(SaveKey);
            if (!string.IsNullOrEmpty(json))
            {
                SaveData data = JsonUtility.FromJson<SaveData>(json);
                if (data?.entries != null)
                {
                    foreach (Discovery entry in data.entries) entries[entry.id] = entry;
                    return;
                }
            }

            // Existing story saves did not track individual discoveries.
            for (int i = 0; i < completedNodes; i++)
                foreach (ChapterOne.Shot shot in StoryRoute.Nodes[i].Shots)
                    foreach (ChapterOne.Beat beat in shot.Beats)
                        Record(beat.Codex, null);
            if (entries.Count > 0) Save();
        }

        internal void Discover(CodexCue cue, Action<CodexCatalog.Entry, bool> notify)
        {
            if (Record(cue, notify)) Save();
        }

        internal void Reset()
        {
            entries.Clear();
            PlayerPrefs.DeleteKey(SaveKey);
        }

        internal CodexCatalog.Revision Latest(CodexCatalog.Entry entry)
        {
            if (!entries.TryGetValue(entry.Id, out Discovery found) || found.revision <= 0) return null;
            return entry.Revisions[Mathf.Min(found.revision, entry.Revisions.Length) - 1];
        }

        internal bool IsUnread(CodexCatalog.Entry entry) =>
            entries.TryGetValue(entry.Id, out Discovery found) && found.readRevision < found.revision;

        internal bool HasUnread(CodexCategory category)
        {
            foreach (var entry in CodexCatalog.Entries)
                if (entry.Category == category && IsUnread(entry)) return true;
            return false;
        }

        internal void MarkRead(CodexCatalog.Entry entry)
        {
            if (!entries.TryGetValue(entry.Id, out Discovery found) || found.readRevision == found.revision) return;
            found.readRevision = found.revision;
            Save();
        }

        private bool Record(CodexCue cue, Action<CodexCatalog.Entry, bool> notify)
        {
            if (cue == CodexCue.None) return false;
            bool changed = false;
            foreach (var entry in CodexCatalog.Entries)
            {
                for (int i = 0; i < entry.Revisions.Length; i++)
                {
                    if (entry.Revisions[i].Cue != cue) continue;
                    int revision = i + 1;
                    bool isNew = !entries.TryGetValue(entry.Id, out Discovery found);
                    if (!isNew && found.revision >= revision) break;
                    if (isNew) entries.Add(entry.Id, found = new Discovery { id = entry.Id });
                    found.revision = revision;
                    changed = true;
                    notify?.Invoke(entry, isNew);
                    break;
                }
            }
            return changed;
        }

        private void Save()
        {
            var data = new SaveData { entries = new List<Discovery>(entries.Values) };
            PlayerPrefs.SetString(SaveKey, JsonUtility.ToJson(data));
            PlayerPrefs.Save();
        }
    }
}

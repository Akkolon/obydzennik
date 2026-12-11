using System;
using System.Collections.Generic;
using UnityEngine;

namespace Obydzennik
{
    [CreateAssetMenu(menuName = "Obydzennik/Sound Library", fileName = "SoundLibrary")]
    public sealed class SoundLibrary : ScriptableObject
    {
        [Serializable]
        public sealed class Entry
        {
            public string key;
            public AudioClip[] clips = Array.Empty<AudioClip>();
            [Range(0f, 1f)] public float volume = 1f;
            [Range(0f, 0.3f)] public float pitchJitter = 0.05f;
        }

        [SerializeField] private List<Entry> entries = new();

        private Dictionary<string, Entry> map;

        public bool TryGet(string key, out Entry entry)
        {
            map ??= Build();
            return map.TryGetValue(key, out entry);
        }

        private Dictionary<string, Entry> Build()
        {
            var result = new Dictionary<string, Entry>();
            foreach (var entry in entries)
            {
                if (!string.IsNullOrWhiteSpace(entry.key)) result[entry.key.Trim()] = entry;
            }

            return result;
        }

        private void OnValidate() => map = null;

#if UNITY_EDITOR
        public void EditorEnsureKeys(IEnumerable<string> keys)
        {
            foreach (var key in keys)
            {
                if (entries.Exists(e => e.key == key)) continue;
                entries.Add(new Entry { key = key });
            }

            map = null;
            UnityEditor.EditorUtility.SetDirty(this);
        }
#endif
    }
}

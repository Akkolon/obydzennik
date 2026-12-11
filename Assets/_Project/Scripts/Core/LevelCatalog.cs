using System.Collections.Generic;
using UnityEngine;

namespace Obydzennik
{
    [CreateAssetMenu(menuName = "Obydzennik/Level Catalog", fileName = "LevelCatalog")]
    public sealed class LevelCatalog : ScriptableObject
    {
        [SerializeField] private List<LevelData> levels = new();
        [SerializeField, Min(0)] private int totalLevels = 12;
        [SerializeField] private DifficultySettings difficulty = new();

        public int Count => levels.Count == 0 ? 0 : Mathf.Max(levels.Count, totalLevels);
        public DifficultySettings Difficulty => difficulty;

        public LevelData Get(int index)
        {
            if (levels.Count == 0) return null;
            index = Mathf.Clamp(index, 0, Count - 1);
            if (index < levels.Count) return levels[index];
            var loop = levels.Count - 1;
            return loop <= 0 ? levels[0] : levels[1 + (index - 1) % loop];
        }

        public LevelTuning TuningFor(int index) => difficulty.TuningFor(index, Get(index));

#if UNITY_EDITOR
        public void EditorSetLevels(IEnumerable<LevelData> data) => levels = new List<LevelData>(data);
#endif
    }
}

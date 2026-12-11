using System.Collections.Generic;
using UnityEngine;

namespace Obydzennik
{
    [CreateAssetMenu(menuName = "Obydzennik/Level Catalog", fileName = "LevelCatalog")]
    public sealed class LevelCatalog : ScriptableObject
    {
        [SerializeField] private List<LevelData> levels = new();

        public int Count => levels.Count;

        public LevelData Get(int index) => levels.Count == 0 ? null : levels[Mathf.Clamp(index, 0, levels.Count - 1)];

#if UNITY_EDITOR
        public void EditorSetLevels(IEnumerable<LevelData> data) => levels = new List<LevelData>(data);
#endif
    }
}

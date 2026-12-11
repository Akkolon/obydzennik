using UnityEngine;

namespace Obydzennik
{
    [CreateAssetMenu(menuName = "Obydzennik/Level Data", fileName = "LevelData")]
    public sealed class LevelData : ScriptableObject
    {
        [Header("Общее")]
        public string title = "Вёска";
        public DisasterType disaster;
        public Sprite disasterIcon;
        public Sprite villageGray;
        public Sprite villageColor;
        public DialogueData intro;

        [Header("Уборка")]
        public Sprite hutBackground;
        public GameObject clutterLayout;

        [Header("Сортировка")]
        [Min(1)] public int goodTowCount = 8;
        [Min(0)] public int badTowCount = 6;

        [Header("Расчёсывание")]
        [Min(1)] public int knotCount = 5;

        [Header("Прядение")]
        public BeatMap spinningBeatMap;

        [Header("Цевка")]
        [Min(5f)] public float spoolDuration = 20f;
        [Min(0f)] public float spoolDriftStrength = 1f;

        [Header("Ткачество")]
        public BeatMap weavingBeatMap;
        [Min(1)] public int rowsToWeave = 24;
        public Color[] stripePattern =
        {
            Color.white, Color.white, Color.white, Color.white,
            new(0.75f, 0.1f, 0.1f), new(0.75f, 0.1f, 0.1f)
        };

        [Header("Награда")]
        [Min(0)] public int coinsPerStar = 10;
    }
}

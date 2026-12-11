using System;
using UnityEngine;

namespace Obydzennik
{
    public sealed class StageContext
    {
        public Basket GoodBasket { get; set; }
        public Basket BadBasket { get; set; }
        public MascotHints Mascot { get; set; }
        public MissStats Stats { get; set; }
        public Camera Camera { get; set; }
        public Transform HutRoot { get; set; }
        public SpriteRenderer Background { get; set; }
        public bool IsFirstLevel { get; set; }
        public int LevelIndex { get; set; }
        public LevelTuning Tuning { get; set; }
        public Color[] WovenRows { get; set; } = Array.Empty<Color>();
    }
}

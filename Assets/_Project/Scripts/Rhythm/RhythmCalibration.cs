using UnityEngine;

namespace Obydzennik
{
    public static class RhythmCalibration
    {
        private const string Key = "rhythm_offset_ms";

        public static int OffsetMs
        {
            get => PlayerPrefs.GetInt(Key, 0);
            set
            {
                PlayerPrefs.SetInt(Key, Mathf.Clamp(value, -300, 300));
                PlayerPrefs.Save();
            }
        }

        public static double OffsetSeconds => OffsetMs / 1000d;
    }
}

using System.Collections.Generic;
using UnityEngine;

namespace Obydzennik
{
    public static class Voice
    {
        public const float MascotFrequency = 330f;
        public const float HeroineFrequency = 290f;
        public const float NarratorFrequency = 240f;

        private static readonly float[] Intonation = { 1f, 1.06f, 0.95f, 1.12f, 1.03f, 0.9f, 1.09f };
        private static readonly Dictionary<int, AudioClip[]> Cache = new();
        private static float nextAllowed;

        public static void Blip(char symbol, float baseFrequency, float minInterval = 0.05f)
        {
            if (baseFrequency <= 0f || !VoiceSynth.TryGetVowelIndex(symbol, out var index)) return;
            var now = Time.unscaledTime;
            if (now < nextAllowed) return;
            nextAllowed = now + minInterval;
            var pitch = Intonation[char.ToLowerInvariant(symbol) % Intonation.Length] * Random.Range(0.98f, 1.03f);
            AudioManager.PlayVoice(ClipsFor(baseFrequency)[index], 1f, pitch);
        }

        public static void Preview(float baseFrequency)
        {
            nextAllowed = 0f;
            Blip('а', baseFrequency, 0.15f);
        }

        private static AudioClip[] ClipsFor(float frequency)
        {
            var key = Mathf.RoundToInt(frequency);
            if (Cache.TryGetValue(key, out var clips) && clips[0] != null) return clips;
            clips = VoiceSynth.CreateVowelClips(key);
            Cache[key] = clips;
            return clips;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            Cache.Clear();
            nextAllowed = 0f;
        }
    }
}

using UnityEngine;

namespace Obydzennik
{
    public static class VoiceSynth
    {
        private const int SampleRate = 44100;
        private const float Duration = 0.075f;
        private const float MaxHarmonicFrequency = 4800f;

        private static readonly Vector2[] Formants =
        {
            new(900f, 1550f),
            new(600f, 2250f),
            new(350f, 2750f),
            new(560f, 1000f),
            new(380f, 900f),
            new(430f, 1750f)
        };

        public static int VowelCount => Formants.Length;

        public static bool TryGetVowelIndex(char symbol, out int index)
        {
            index = char.ToLowerInvariant(symbol) switch
            {
                'а' or 'я' or 'a' => 0,
                'е' or 'э' or 'e' => 1,
                'и' or 'і' or 'i' or 'y' => 2,
                'о' or 'ё' or 'o' => 3,
                'у' or 'ю' or 'u' => 4,
                'ы' => 5,
                _ => -1
            };
            return index >= 0;
        }

        public static AudioClip[] CreateVowelClips(float baseFrequency)
        {
            var clips = new AudioClip[Formants.Length];
            for (var i = 0; i < clips.Length; i++)
            {
                clips[i] = CreateBlip($"voice_{Mathf.RoundToInt(baseFrequency)}_{i}", baseFrequency, Formants[i]);
            }

            return clips;
        }

        private static AudioClip CreateBlip(string clipName, float baseFrequency, Vector2 formants)
        {
            var count = Mathf.CeilToInt(SampleRate * Duration);
            var samples = new float[count];
            var harmonics = Mathf.Max(1, Mathf.FloorToInt(MaxHarmonicFrequency / baseFrequency));
            var gains = new float[harmonics];
            for (var k = 0; k < harmonics; k++)
            {
                var frequency = baseFrequency * (k + 1);
                var envelope = Resonance(frequency, formants.x) + 0.7f * Resonance(frequency, formants.y) + 0.02f;
                gains[k] = envelope / Mathf.Pow(k + 1, 0.6f);
            }

            var phase = 0f;
            var peak = 0f;
            for (var i = 0; i < count; i++)
            {
                var t = i / (float)SampleRate;
                var progress = i / (float)count;
                var frequency = baseFrequency * (1.05f - 0.1f * progress) * (1f + 0.012f * Mathf.Sin(2f * Mathf.PI * 7f * t));
                phase += 2f * Mathf.PI * frequency / SampleRate;
                if (phase > 2f * Mathf.PI) phase -= 2f * Mathf.PI;

                var tone = 0f;
                for (var k = 0; k < harmonics; k++) tone += gains[k] * Mathf.Sin((k + 1) * phase);

                var attack = Mathf.Min(1f, t / 0.008f);
                var decay = Mathf.Exp(-t * 16f);
                var tail = Mathf.Min(1f, (count - i) / 240f);
                samples[i] = tone * attack * decay * tail;
                peak = Mathf.Max(peak, Mathf.Abs(samples[i]));
            }

            var scale = peak > 0f ? 0.45f / peak : 0f;
            for (var i = 0; i < count; i++) samples[i] *= scale;

            var clip = AudioClip.Create(clipName, count, 1, SampleRate, false);
            clip.SetData(samples, 0);
            return clip;
        }

        private static float Resonance(float frequency, float center)
        {
            var bandwidth = 70f + center * 0.1f;
            var x = (frequency - center) / bandwidth;
            return 1f / (1f + x * x);
        }
    }
}

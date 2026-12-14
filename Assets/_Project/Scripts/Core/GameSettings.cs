using System;
using UnityEngine;

namespace Obydzennik
{
    public enum Language
    {
        Belarusian = 0,
        Russian = 1,
        English = 2
    }

    public enum SpoolControl
    {
        Tilt,
        Swipe
    }

    public enum AudioChannel
    {
        Music,
        Sfx,
        Voice
    }

    public static class GameSettings
    {
        private const string LanguageKey = "settings_language";
        private const string HapticsKey = "settings_haptics";
        private const string SpoolControlKey = "settings_spool_control";
        private const string TiltSensitivityKey = "settings_tilt_sensitivity";
        private const string VolumePrefix = "settings_volume_";

        public static event Action Changed;

        public static Language Language
        {
            get => (Language)PlayerPrefs.GetInt(LanguageKey, (int)DetectLanguage());
            set => SetInt(LanguageKey, (int)value);
        }

        public static bool Haptics
        {
            get => PlayerPrefs.GetInt(HapticsKey, 1) == 1;
            set => SetInt(HapticsKey, value ? 1 : 0);
        }

        public static SpoolControl SpoolControl
        {
            get => (SpoolControl)PlayerPrefs.GetInt(SpoolControlKey, (int)SpoolControl.Tilt);
            set => SetInt(SpoolControlKey, (int)value);
        }

        public static float TiltSensitivity
        {
            get => PlayerPrefs.GetFloat(TiltSensitivityKey, 1f);
            set => SetFloat(TiltSensitivityKey, Mathf.Clamp(value, 0.5f, 2f));
        }

        public static float GetVolume(AudioChannel channel) =>
            PlayerPrefs.GetFloat(VolumePrefix + channel, channel == AudioChannel.Music ? 0.8f : 1f);

        public static void SetVolume(AudioChannel channel, float value)
        {
            PlayerPrefs.SetFloat(VolumePrefix + channel, Mathf.Clamp01(value));
            Changed?.Invoke();
        }

        public static void Save() => PlayerPrefs.Save();

        private static void SetInt(string key, int value)
        {
            PlayerPrefs.SetInt(key, value);
            PlayerPrefs.Save();
            Changed?.Invoke();
        }

        private static void SetFloat(string key, float value)
        {
            PlayerPrefs.SetFloat(key, value);
            PlayerPrefs.Save();
            Changed?.Invoke();
        }

        private static Language DetectLanguage() => Application.systemLanguage switch
        {
            SystemLanguage.Belarusian => Language.Belarusian,
            SystemLanguage.Russian or SystemLanguage.Ukrainian => Language.Russian,
            _ => Language.English
        };

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics() => Changed = null;
    }
}

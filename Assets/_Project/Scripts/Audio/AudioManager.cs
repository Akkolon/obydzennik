using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.Audio;

namespace Obydzennik
{
    public sealed class AudioManager : MonoBehaviour
    {
        [SerializeField] private SoundLibrary library;
        [SerializeField, Min(1)] private int sfxVoices = 10;
        [SerializeField, Min(1)] private int speechVoices = 3;
        [SerializeField, Range(0f, 1f)] private float musicBaseVolume = 0.7f;

        [Header("Микшер (необязательно)")]
        [SerializeField] private AudioMixer mixer;
        [SerializeField] private AudioMixerGroup musicGroup;
        [SerializeField] private AudioMixerGroup sfxGroup;
        [SerializeField] private AudioMixerGroup voiceGroup;
        [SerializeField] private string musicParameter = "MusicVolume";
        [SerializeField] private string sfxParameter = "SfxVolume";
        [SerializeField] private string voiceParameter = "VoiceVolume";

        private AudioSource music;
        private AudioSource[] sfxPool;
        private AudioSource[] voicePool;
        private int nextSfx;
        private int nextVoice;
        private float musicLevel;
        private Tween musicFade;

        public static AudioManager Instance { get; private set; }

        public static event Action VolumesChanged;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);

            music = CreateSource(musicGroup, false);
            music.loop = true;
            music.volume = 0f;
            sfxPool = CreatePool(sfxVoices, sfxGroup);
            voicePool = CreatePool(speechVoices, voiceGroup);
        }

        private void Start()
        {
            if (Instance != this) return;
            ApplyAll();
        }

        private void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }

        private void OnApplicationPause(bool paused)
        {
            if (paused) GameSettings.Save();
        }

        public static float Scale(AudioChannel channel)
        {
            if (Instance != null && Instance.mixer != null) return 1f;
            return GameSettings.GetVolume(channel);
        }

        public static void Route(AudioSource source, AudioChannel channel)
        {
            if (source == null || Instance == null) return;
            var group = Instance.GroupFor(channel);
            if (group != null) source.outputAudioMixerGroup = group;
        }

        public static void SetVolume(AudioChannel channel, float value)
        {
            GameSettings.SetVolume(channel, value);
            if (Instance != null) Instance.Apply(channel);
            VolumesChanged?.Invoke();
        }

        public static void PlaySfx(string key)
        {
            if (Instance != null) Instance.PlaySfxInternal(key);
        }

        public static void PlayClip(AudioClip clip, float volume = 1f, float pitch = 1f, float pitchJitter = 0.05f)
        {
            if (Instance == null || clip == null) return;
            Instance.PlayFromPool(Instance.sfxPool, ref Instance.nextSfx, clip, volume * Scale(AudioChannel.Sfx), pitch + UnityEngine.Random.Range(-pitchJitter, pitchJitter));
        }

        public static void PlayVoice(AudioClip clip, float volume = 1f, float pitch = 1f)
        {
            if (Instance == null || clip == null) return;
            Instance.PlayFromPool(Instance.voicePool, ref Instance.nextVoice, clip, volume * Scale(AudioChannel.Voice), pitch);
        }

        public static void PlayMusic(AudioClip clip, float fade = 0.5f)
        {
            if (Instance != null && clip != null) Instance.PlayMusicInternal(clip, fade);
        }

        public static void StopMusic(float fade = 0.5f)
        {
            if (Instance != null) Instance.StopMusicInternal(fade);
        }

        private void PlaySfxInternal(string key)
        {
            if (library == null || !library.TryGet(key, out var entry) || entry.clips.Length == 0) return;
            var clip = entry.clips[UnityEngine.Random.Range(0, entry.clips.Length)];
            if (clip == null) return;
            PlayFromPool(sfxPool, ref nextSfx, clip, entry.volume * Scale(AudioChannel.Sfx), 1f + UnityEngine.Random.Range(-entry.pitchJitter, entry.pitchJitter));
        }

        private void PlayFromPool(AudioSource[] pool, ref int next, AudioClip clip, float volume, float pitch)
        {
            var source = pool[next];
            next = (next + 1) % pool.Length;
            source.pitch = pitch;
            source.PlayOneShot(clip, volume);
        }

        private void PlayMusicInternal(AudioClip clip, float fade)
        {
            if (music.clip == clip && music.isPlaying) return;
            musicFade.KillSafe();
            musicFade = DOTween.Sequence()
                .SetLink(gameObject)
                .SetUpdate(true)
                .Append(FadeMusic(0f, music.isPlaying ? fade : 0f))
                .AppendCallback(() =>
                {
                    music.clip = clip;
                    music.Play();
                })
                .Append(FadeMusic(1f, fade));
        }

        private void StopMusicInternal(float fade)
        {
            if (!music.isPlaying) return;
            musicFade.KillSafe();
            musicFade = FadeMusic(0f, fade).SetLink(gameObject).SetUpdate(true).OnComplete(music.Stop);
        }

        private Tween FadeMusic(float target, float duration) =>
            DOTween.To(() => musicLevel, value =>
            {
                musicLevel = value;
                ApplyMusicVolume();
            }, target, duration);

        private void ApplyAll()
        {
            Apply(AudioChannel.Music);
            Apply(AudioChannel.Sfx);
            Apply(AudioChannel.Voice);
        }

        private void Apply(AudioChannel channel)
        {
            if (mixer != null) mixer.SetFloat(ParameterFor(channel), ToDecibels(GameSettings.GetVolume(channel)));
            if (channel == AudioChannel.Music) ApplyMusicVolume();
        }

        private void ApplyMusicVolume() => music.volume = musicBaseVolume * musicLevel * Scale(AudioChannel.Music);

        private AudioMixerGroup GroupFor(AudioChannel channel) => channel switch
        {
            AudioChannel.Music => musicGroup,
            AudioChannel.Voice => voiceGroup,
            _ => sfxGroup
        };

        private string ParameterFor(AudioChannel channel) => channel switch
        {
            AudioChannel.Music => musicParameter,
            AudioChannel.Voice => voiceParameter,
            _ => sfxParameter
        };

        private AudioSource[] CreatePool(int size, AudioMixerGroup group)
        {
            var pool = new AudioSource[Mathf.Max(1, size)];
            for (var i = 0; i < pool.Length; i++) pool[i] = CreateSource(group, true);
            return pool;
        }

        private AudioSource CreateSource(AudioMixerGroup group, bool ignorePause)
        {
            var source = gameObject.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.outputAudioMixerGroup = group;
            source.ignoreListenerPause = ignorePause;
            return source;
        }

        private static float ToDecibels(float value) => Mathf.Log10(Mathf.Max(value, 0.0001f)) * 20f;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics() => VolumesChanged = null;
    }
}

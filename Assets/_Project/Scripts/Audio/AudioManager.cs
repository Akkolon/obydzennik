using DG.Tweening;
using UnityEngine;

namespace Obydzennik
{
    public sealed class AudioManager : MonoBehaviour
    {
        [SerializeField] private SoundLibrary library;
        [SerializeField, Min(1)] private int poolSize = 10;
        [SerializeField, Range(0f, 1f)] private float musicVolume = 0.7f;
        [SerializeField, Range(0f, 1f)] private float sfxVolume = 1f;

        private AudioSource music;
        private AudioSource[] pool;
        private int next;
        private Tween musicFade;

        public static AudioManager Instance { get; private set; }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);

            music = gameObject.AddComponent<AudioSource>();
            music.loop = true;
            music.playOnAwake = false;
            music.volume = 0f;

            pool = new AudioSource[poolSize];
            for (var i = 0; i < poolSize; i++)
            {
                pool[i] = gameObject.AddComponent<AudioSource>();
                pool[i].playOnAwake = false;
            }
        }

        public static void PlaySfx(string key)
        {
            if (Instance != null) Instance.PlaySfxInternal(key);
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
            var clip = entry.clips[Random.Range(0, entry.clips.Length)];
            if (clip == null) return;
            var source = pool[next];
            next = (next + 1) % pool.Length;
            source.pitch = 1f + Random.Range(-entry.pitchJitter, entry.pitchJitter);
            source.PlayOneShot(clip, entry.volume * sfxVolume);
        }

        private void PlayMusicInternal(AudioClip clip, float fade)
        {
            if (music.clip == clip && music.isPlaying) return;
            musicFade.KillSafe();
            musicFade = DOTween.Sequence()
                .SetLink(gameObject)
                .Append(music.DOFade(0f, music.isPlaying ? fade : 0f))
                .AppendCallback(() =>
                {
                    music.clip = clip;
                    music.Play();
                })
                .Append(music.DOFade(musicVolume, fade));
        }

        private void StopMusicInternal(float fade)
        {
            if (!music.isPlaying) return;
            musicFade.KillSafe();
            musicFade = music.DOFade(0f, fade).SetLink(gameObject).OnComplete(music.Stop);
        }
    }
}

using System.Collections;
using UnityEngine;

namespace AkbarJahangir.MobileToolkit.Audio
{
    /// <summary>
    /// Music and sound effects with saved volume and mute settings.
    /// Sound effects use a small pool of AudioSources, so many sounds can play at once
    /// without creating new objects.
    /// <code>
    /// AudioManager.Instance.PlaySfx(tapClip);
    /// AudioManager.Instance.PlayMusic(menuMusic);
    /// </code>
    /// </summary>
    [AddComponentMenu("Mobile Toolkit/Audio Manager")]
    public sealed class AudioManager : MonoSingleton<AudioManager>
    {
        [SerializeField, Range(1, 32)] private int _sfxVoices = 8;
        [SerializeField, Min(0f)] private float _musicFadeSeconds = 0.6f;
        [SerializeField] private bool _vibrateOnHaptic = true;

        private const string MusicVolumeKey = "umt_music_volume";
        private const string SfxVolumeKey = "umt_sfx_volume";
        private const string HapticsKey = "umt_haptics";

        private AudioSource _music;
        private AudioSource[] _sfx;
        private int _nextVoice;
        private Coroutine _fade;

        public float MusicVolume
        {
            get => PlayerPrefs.GetFloat(MusicVolumeKey, 0.7f);
            set
            {
                PlayerPrefs.SetFloat(MusicVolumeKey, Mathf.Clamp01(value));
                if (_music != null) _music.volume = MusicVolume;
            }
        }

        public float SfxVolume
        {
            get => PlayerPrefs.GetFloat(SfxVolumeKey, 1f);
            set => PlayerPrefs.SetFloat(SfxVolumeKey, Mathf.Clamp01(value));
        }

        /// <summary>Turn haptics off for this game entirely (separate from the player's setting).</summary>
        public bool VibrationSupported { get => _vibrateOnHaptic; set => _vibrateOnHaptic = value; }

        public bool HapticsEnabled
        {
            get => PlayerPrefs.GetInt(HapticsKey, 1) == 1;
            set => PlayerPrefs.SetInt(HapticsKey, value ? 1 : 0);
        }

        protected override void OnSingletonAwake()
        {
            _music = gameObject.AddComponent<AudioSource>();
            _music.loop = true;
            _music.playOnAwake = false;
            _music.volume = MusicVolume;

            _sfx = new AudioSource[_sfxVoices];
            for (int i = 0; i < _sfx.Length; i++)
            {
                _sfx[i] = gameObject.AddComponent<AudioSource>();
                _sfx[i].playOnAwake = false;
            }
        }

        /// <param name="pitchVariation">Random pitch change (e.g. 0.05) so repeated sounds feel less robotic.</param>
        public void PlaySfx(AudioClip clip, float volume = 1f, float pitchVariation = 0f)
        {
            if (clip == null || SfxVolume <= 0f) return;

            AudioSource source = _sfx[_nextVoice];
            _nextVoice = (_nextVoice + 1) % _sfx.Length;

            source.pitch = 1f + Random.Range(-pitchVariation, pitchVariation);
            source.PlayOneShot(clip, volume * SfxVolume);
        }

        public void PlayMusic(AudioClip clip)
        {
            if (clip == null || _music.clip == clip) return;
            if (_fade != null) StopCoroutine(_fade);
            _fade = StartCoroutine(SwapMusic(clip));
        }

        public void StopMusic()
        {
            if (_fade != null) StopCoroutine(_fade);
            _fade = StartCoroutine(SwapMusic(null));
        }

        /// <summary>A short vibration for taps, wins and fails (respects the player's setting).</summary>
        public void Haptic()
        {
#if UNITY_ANDROID || UNITY_IOS
            if (_vibrateOnHaptic && HapticsEnabled) Handheld.Vibrate();
#endif
        }

        private IEnumerator SwapMusic(AudioClip next)
        {
            float start = _music.volume;
            for (float t = 0f; t < _musicFadeSeconds && _music.isPlaying; t += Time.unscaledDeltaTime)
            {
                _music.volume = Mathf.Lerp(start, 0f, t / _musicFadeSeconds);
                yield return null;
            }

            _music.Stop();
            _music.clip = next;
            if (next == null) yield break;

            _music.Play();
            for (float t = 0f; t < _musicFadeSeconds; t += Time.unscaledDeltaTime)
            {
                _music.volume = Mathf.Lerp(0f, MusicVolume, t / _musicFadeSeconds);
                yield return null;
            }
            _music.volume = MusicVolume;
        }
    }
}

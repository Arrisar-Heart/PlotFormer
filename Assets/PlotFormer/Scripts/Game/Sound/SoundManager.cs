using UnityEngine;
using System.Collections.Generic;
using PlotFormer.Game.Interfaces;

namespace PlotFormer.Game.Sound
{
    public class SoundManager : MonoBehaviour, IService
    {
        [SerializeField] private SoundsDataBase soundsDataBase;

        private readonly Dictionary<string, AudioSource> _singleSources = new();

        private SoundType _currentMusicType;

        private AudioSource _musicSource;
        private AudioSource _sfxSource;
        private AudioSource _uiSource;

        private void Awake()
        {
            _musicSource = gameObject.AddComponent<AudioSource>();
            _sfxSource = gameObject.AddComponent<AudioSource>();
            _uiSource = gameObject.AddComponent<AudioSource>();
        }

        public void PlaySFxSound(
            SoundType type, Vector3 location, string clipName = null, float volume = 1.0f)
        {
            if (!soundsDataBase.TryGetSound(out var sound, type, clipName)) return;

            var volumeScale = sound.volume * volume;

            AudioSource.PlayClipAtPoint(sound.clip, location, volumeScale);
        }

        public void PlaySFxSound(
            SoundType type, string clipName = null, float volume = 1.0f)
        {
            PlayOneShot(_sfxSource, type, clipName, volume);
        }

        public void PlayUISound(
            SoundType type, string clipName = null, float volume = 1.0f)
        {
            PlayOneShot(_uiSource, type, clipName, volume);
        }

        private void PlayOneShot(AudioSource source,
            SoundType type, string clipName = null, float volume = 1.0f)
        {
            if (!source || !soundsDataBase.TryGetSound(out var sound, type, clipName)) return;

            var volumeScale = sound.volume * volume;

            source.PlayOneShot(sound.clip, volumeScale);
        }

        public void PlayMusic(
            SoundType type, string clipName = null, float volume = 1.0f,
            float delay = 0f, bool loop = true, bool replay = false)
        {
            if (type == _currentMusicType && !replay) return;

            if (!soundsDataBase.TryGetSound(out var sound, type, clipName)) return;

            PlaySingleSound(_musicSource, sound, volume, delay, loop);

            _currentMusicType = type;
        }

        public void StopMusic()
        {
            _musicSource.Stop();
        }

        public void PlaySingleSound(
            SoundType type, string clipName = null, float volume = 1.0f,
            float delay = 0f, bool loop = false, bool replay = true)
        {
            if (!soundsDataBase.TryGetSound(out var sound, type, clipName)) return;

            var sourceName = type.ToString();
            if (!_singleSources.TryGetValue(sourceName, out var audioSource))
            {
                audioSource = gameObject.AddComponent<AudioSource>();
                _singleSources[sourceName] = audioSource;
            }
            else if (audioSource.isPlaying && !replay) return;

            PlaySingleSound(audioSource, sound, volume, delay, loop);
        }

        private void PlaySingleSound(AudioSource source, SoundWrapper sound,
            float volume = 1.0f, float delay = 0f, bool loop = false)
        {
            if (!source || !sound.clip) return;

            source.volume = sound.volume * volume;
            source.clip = sound.clip;
            source.loop = loop;

            source.PlayDelayed(delay);
        }

        public void StopSingleSound(SoundType soundType)
        {
            if (_singleSources.TryGetValue(soundType.ToString(), out var audioSource))
            {
                audioSource.Stop();
            }
        }

        public void PlayAllSingleSounds()
        {
            foreach (var key in _singleSources.Keys)
            {
                _singleSources[key].Play();
            }
        }

        public void StopAllSingleSounds()
        {
            foreach (var key in _singleSources.Keys)
            {
                _singleSources[key].Stop();
            }
        }
    }
}
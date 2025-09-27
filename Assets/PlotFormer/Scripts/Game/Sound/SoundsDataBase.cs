using System;
using UnityEngine;
using System.Linq;
using System.Collections.Generic;

namespace PlotFormer.Game.Sound
{
    [CreateAssetMenu(fileName = "SoundsDataBase", menuName = "ScriptableObjects/SoundsDataBase")]
    public class SoundsDataBase : ScriptableObject
    {
        [Serializable]
        private struct SoundPack
        {
            public SoundType type;
            public SoundWrapper[] clips;
        }

        [SerializeField] private SoundPack[] soundPacks;

        private Dictionary<SoundType, SoundWrapper[]> _typedSounds;

        public bool TryGetSound(out SoundWrapper result, SoundType type, string clipName = null)
        {
            _typedSounds ??= soundPacks.ToDictionary(x => x.type, x => x.clips);

            if (_typedSounds.TryGetValue(type, out var sounds) && sounds.Length != 0)
            {
                result = string.IsNullOrEmpty(clipName)
                    ? sounds[UnityEngine.Random.Range(0, sounds.Length)]
                    : sounds.FirstOrDefault(x => x.clip.name == clipName);

                if (result.clip) return true;

                Debug.LogError("AudioClip is missing in a SoundWrapper.");
            }

            result = default;
            return false;
        }
    }
}
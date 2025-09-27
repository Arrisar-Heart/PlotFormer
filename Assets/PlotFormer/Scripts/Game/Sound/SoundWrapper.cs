using System;
using UnityEngine;

namespace PlotFormer.Game.Sound
{
    [Serializable]
    public struct SoundWrapper
    {
        public AudioClip clip;
        public float volume;
    }
}
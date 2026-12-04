using Audio.Enums;
using EventBuses;
using System;
using System.Collections.Generic;
using System.Text;
using Unity.VisualScripting;
using UnityEngine;

namespace Assets.Scripts.Audio
{
    public class AudioBank
    {
        public int Value;
        public Dictionary<int, List<AudioClip>> List;

        public AudioBank(Dictionary<int, List<AudioClip>> list, int value = 0)
        {
            Value = value;
            List = list;
        }
    }
}

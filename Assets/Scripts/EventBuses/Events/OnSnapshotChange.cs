using EventBuses;
using NUnit.Framework;
using System.Collections;
using UnityEngine;

namespace Assets.Scripts.EventBuses.Events
{
    public struct OnSnapshotChange: IEvent
    {
        public float[] values;
        public float time;

        public OnSnapshotChange(float[]values,float time)
        {
            this.values = values;
            this.time = time;
        }
    }
}
using R3;
using System;
using UnityEngine;

public class MyLifetimeProbe : MonoBehaviour
{
    void Start()
    {
        Observable
            .Interval(TimeSpan.FromSeconds(5))
            .Subscribe(_ => Debug.Log($"MyLifetimeProbe Interval"))
            .AddTo(this);
    }
}

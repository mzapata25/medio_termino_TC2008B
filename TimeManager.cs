using UnityEngine;
using System;

public class TimeManager : MonoBehaviour
{
    public static Action OnSecondChanged;

    public static int Second { get; private set; }

    private float secondToRealTime = 1f;
    private float timer;

    void Start()
    {
        Second = 0;
        timer = secondToRealTime;
    }

    void Update()
    {
        timer -= Time.deltaTime;

        if (timer <= 0)
        {
            Second++;

            OnSecondChanged?.Invoke();

            
            timer = secondToRealTime;
        }
    }
}

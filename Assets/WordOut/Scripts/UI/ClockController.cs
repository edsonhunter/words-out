using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ClockController : MonoBehaviour
{
    [SerializeField]
    private Image _bar = null;
    private Image Bar => _bar;

    private int TotalTime { get; set; }
    private int RemainingTime { get; set; }

    public void Init(TimeSpan totalTime)
    {
        Debug.Log("caue");
        TotalTime = (int)totalTime.TotalSeconds;
        RemainingTime = (int)totalTime.TotalSeconds;
        InvokeRepeating("DecrementOneSecond", 0, 1);
    }

    private void DecrementOneSecond()
    {
        RemainingTime--;
        var fillAmmount = (float)RemainingTime / (float)TotalTime;
        Bar.fillAmount = fillAmmount;
    }
}

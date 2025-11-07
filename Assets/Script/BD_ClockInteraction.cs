using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BD_ClockInteraction : MonoBehaviour
{
    public RectTransform jarumJam;
    public RectTransform jarumMenit;
    public RectTransform jarumDetik;

    public float speedJam = 5f;
    public float speedMenit = 20f;
    public float speedDetik = 100f;

    private bool isRunning = true;

    void Update()
    {
        if (!isRunning) return;

        jarumJam.Rotate(0, 0, -speedJam * Time.deltaTime);
        jarumMenit.Rotate(0, 0, -speedMenit * Time.deltaTime);
        jarumDetik.Rotate(0, 0, -speedDetik * Time.deltaTime);
    }

    public void SetRunning(bool status)
    {
        isRunning = status;
        Debug.Log("SetRunning dipanggil: " + status);
    }

    public void ResumeClock()
    {
        SetRunning(true);
    }
}

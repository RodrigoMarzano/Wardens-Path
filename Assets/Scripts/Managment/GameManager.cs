using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    [SerializeField] private bool capFrameRate = true;
    [Range(30, 300)]
    [SerializeField] private int frameRateCap = 60;
    private void Start()
    {
        if (capFrameRate)
            Application.targetFrameRate = frameRateCap;
    }
}
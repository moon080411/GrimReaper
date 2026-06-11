using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RainbowEffect : MonoBehaviour
{
    private Renderer objectRenderer;
    private float duration = 5.0f;

    void Start()
    {
        objectRenderer = GetComponent<Renderer>();
    }

    void Update()
    {   
        float t = Mathf.PingPong(Time.time / duration, 1);
        Color rainbowColor = Color.Lerp(Color.red, Color.blue, t);

        rainbowColor.r = Mathf.Sin(Time.time * 2 * Mathf.PI / duration) * 0.5f + 0.5f;
        rainbowColor.g = Mathf.Sin(Time.time * 2 * Mathf.PI / duration + 2 * Mathf.PI / 3) * 0.5f + 0.5f;
        rainbowColor.b = Mathf.Sin(Time.time * 2 * Mathf.PI / duration + 4 * Mathf.PI / 3) * 0.5f + 0.5f;

        objectRenderer.material.color = rainbowColor;
    }
}

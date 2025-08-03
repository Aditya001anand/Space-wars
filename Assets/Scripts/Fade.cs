using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class Fade : MonoBehaviour
{
    [SerializeField] float fadeDuration = 2f;
    TextMeshProUGUI tmp;
    float timer = 0f;

    void Start()
    {
        tmp = GetComponent<TextMeshProUGUI>();
        Color c = tmp.color;
        c.a = 0f;
        tmp.color = c;
    }

    void Update()
    {
        if (timer < fadeDuration)
        {
            timer += Time.deltaTime;
            Color c = tmp.color;
            c.a = Mathf.Clamp01(timer / fadeDuration);
            tmp.color = c;
        }
    }
}
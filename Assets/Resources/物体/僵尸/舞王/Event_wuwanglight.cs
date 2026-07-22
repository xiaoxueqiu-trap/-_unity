using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Event_wuwang_light : MonoBehaviour
{
    public Color[] _light;
    private List<Color> new_light = new List<Color>();
    private SpriteRenderer SpriteRenderer;
    private SpriteRenderer SpriteRenderer2;
    public float change_alltime = 2;
    public float change_time = 0;
    // Start is called before the first frame update
    void Start()
    {
        SpriteRenderer = GetComponent<SpriteRenderer>();
        SpriteRenderer2 = transform.GetChild(0).GetComponent<SpriteRenderer>();
        SpriteRenderer.color = _light[UnityEngine.Random.Range(0, _light.Length)];
        SpriteRenderer2.color = SpriteRenderer.color;
        for (int i = 0; i < _light.Length; i++)
        {
            if (_light[i] != SpriteRenderer.color)
            {
                new_light.Add(_light[i]);
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        change_time -= Time.deltaTime;
        if (change_time <= 0)
        {
            change_time = change_alltime;
            SpriteRenderer.color = new_light[UnityEngine.Random.Range(0, new_light.Count)];
            SpriteRenderer2.color = SpriteRenderer.color;
            for (int i = 0; i < _light.Length; i++)
            {
                if (_light[i] != SpriteRenderer.color)
                {
                    new_light.Add(_light[i]);
                }
            }
        }
    }
}

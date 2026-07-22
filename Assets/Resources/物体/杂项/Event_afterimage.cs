using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Event_afterimage : MonoBehaviour
{
    private SpriteRenderer spriteRenderer;
    public float dis_speed = 2;
    // Start is called before the first frame update
    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    // Update is called once per frame
    void Update()
    {
        if (spriteRenderer.color.a > 0)
            spriteRenderer.color -= new Color(0, 0, 0, dis_speed * Time.deltaTime);
        else
            Destroy(gameObject);
    }
}

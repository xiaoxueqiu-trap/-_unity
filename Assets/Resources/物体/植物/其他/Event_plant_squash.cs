using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Event_plant_squash : MonoBehaviour
{
    public Sprite sprite;
    private SpriteRenderer spriteRenderer;
    [Header("¥Ê‘⁄ ±º‰")]
    public float alltime;
    // Start is called before the first frame update
    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        spriteRenderer.sprite = sprite;
    }

    // Update is called once per frame
    void Update()
    {
        alltime -= Time.deltaTime;
        if(alltime <= 0)
            Destroy(gameObject);
    }
}

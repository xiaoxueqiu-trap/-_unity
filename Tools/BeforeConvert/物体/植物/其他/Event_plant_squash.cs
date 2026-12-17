using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Event_plant_squash : UnitScript
{
    public Sprite sprite;
    [Header("存在时间")]
    public float alltime;
    // Start is called before the first frame update
    [Header("预制体引用")]
    [SerializeField] private SpriteRenderer spriteRenderer;

    protected override void On_Start_Init()
    {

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

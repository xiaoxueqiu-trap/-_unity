using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Event_plant_squash : MonoBehaviour
{
    public Sprite sprite;
    [Header("存在时间")]
    public float alltime;
    // Start is called before the first frame update
    [Header("预制体引用")]
    [SerializeField] private SpriteRenderer spriteRenderer;

    private bool is_inited;

    //创建者赋值完字段后立刻调用；Start 作为兜底（漏调时仍能初始化）
    public void Event_Init_Set()
    {
        if (is_inited)
            return;
        is_inited = true;

        spriteRenderer.sprite = sprite;
    
    }

    void Start()
    {
        Event_Init_Set();
    }

    // Update is called once per frame
    void Update()
    {
        alltime -= Time.deltaTime;
        if(alltime <= 0)
            Destroy(gameObject);
    }
}

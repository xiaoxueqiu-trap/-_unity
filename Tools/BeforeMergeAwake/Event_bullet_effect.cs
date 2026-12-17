using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class Event_bullet_effect : MonoBehaviour
{
    public float time = 0.25f;
    public float d_time = 0.25f;
    public Sprite[] the_d;
    // Start is called before the first frame update
    [Header("预制体引用")]
    [SerializeField] private SpriteRenderer spriteRenderer;


    private void Awake()
    {
        if (spriteRenderer == null)
            spriteRenderer = GetComponent<SpriteRenderer>();
    }



    private bool is_inited;

    //创建者赋值完字段后立刻调用；Start 作为兜底（漏调时仍能初始化）
    public void Event_Init_Set()
    {
        if (is_inited)
            return;
        is_inited = true;

        spriteRenderer.sprite = the_d[UnityEngine.Random.Range(0,the_d.Length)];
        Destroy(gameObject, time);
    
    }

    void Start()
    {
        Event_Init_Set();
    }

    // Update is called once per frame
    void Update()
    {
        d_time -= Time.deltaTime;
        if (d_time <= 0 && spriteRenderer.enabled)
        {
            spriteRenderer.enabled = false;
        }
    }
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Event_danken : obstancleparent
{
    public float alltime = 20f;
    private float time = 0;
    public Sprite[] danken_spr1;
    public Sprite[] danken_spr2;
    [Header("µ¯¿ÓÀàĞÍ,0°×Ìì£¬1Ò¹Íí£¬2Ó¾³Ø£¬3Ò¹Ó¾£¬4Îİ¶¥£¬5Ğ±Îİ¶¥")]
    public int danken_number;
    private int danken_now_number = 0;
    private SpriteRenderer spriteRenderer;

    protected Collider[] _buffer = new Collider[1000]; // Ô¤·ÖÅä»º³åÇø
    // Start is called before the first frame update
    protected override void Awake()
    {
        base.Awake();
        spriteRenderer = main.GetComponent<SpriteRenderer>();
        spriteRenderer.sprite = danken_spr1[danken_number];
        time = alltime;
    }

    // Update is called once per frame
    protected override void Update()
    {
        base.Update();
        if (time > 0)
            time -= Time.deltaTime;
        else
        {
            spriteRenderer.color -= new Color(0, 0, 0, 10) * Time.deltaTime;
            if (spriteRenderer.color.a <= 0)
            {
                Destroy(gameObject);
            }
        }

        if (time < alltime/ 2 && danken_now_number == 0)
        {
            danken_now_number = 1;
            spriteRenderer.sprite = danken_spr2[danken_number];
        }
        boss_script.plant_kill(transform.position, transform.position);
    }
}

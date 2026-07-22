using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Event_kuanggong_dirt : MonoBehaviour
{
    Animator animator;
    SpriteRenderer spriteRenderer;

    [Header("Ê±¼ä")]
    public float alltime = 1;
    // Start is called before the first frame update
    void Start()
    {
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        spriteRenderer.color = new Color(1, 1, 1, 1);
        animator.Play("ÍÁ");
    }

    // Update is called once per frame
    void Update()
    {
        if (animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1)
        {
            alltime -= Time.deltaTime;
            if(alltime <= 0)
            {
                spriteRenderer.color -= new Color(0, 0, 0, 2) * Time.deltaTime;
                if(spriteRenderer.color.a <= 0)
                    Destroy(gameObject);
            }
        }
    }
}

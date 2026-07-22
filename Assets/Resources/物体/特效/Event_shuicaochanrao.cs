using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Event_shuicaochanrao : MonoBehaviour
{
    [Header("预制体引用")]
    

    Animator animator;
    Animator animator2;

    public float time;
    public gongyuan_parent gongyuan;
    public int layer_num;
    // Start is called before the first frame update
    private void Awake()
    {
        animator = GetComponent<Animator>();
        animator2 = transform.GetChild(0).GetComponent<Animator>();
    }
    void Start()
    {
        animator.Play("缠绕1");
        animator2.Play("缠绕2");
    }
    private void Update()
    {
        time -= Time.deltaTime;
        if(time <= 0)
        {
            if (gongyuan is plantparent p)
                p.kill = true;
            else if(gongyuan is zombieparent z)
                z.kill = 3;
            var str = "layer_fight_line_bullet_" + layer_num.ToString();
            var part = global.instance_create(global.obj_partical, transform.position, Quaternion.identity, str, 0).GetComponent<Event_partical>();
            part.anim_name = "水花";
            part.transform.localScale = Vector3.one * 0.6f;
            Destroy(gameObject);
        }
    }
}

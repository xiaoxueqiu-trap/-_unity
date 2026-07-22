using Spine;
using System.Collections;
using System.Collections.Generic;
using Unity.Entities.UniversalDelegates;
using UnityEngine;

public class Event_boss10_heidong : MonoBehaviour
{
    private Animator animator;
    private Transform obstancle;
    private int rank = 0;

    protected Collider[] _buffer = new Collider[1000]; // ‘§∑÷≈‰ª∫≥Â«¯
    // Start is called before the first frame update
    void Start()
    {
        animator = GetComponent<Animator>();
        obstancle = transform.GetChild(0);
        animator.Play("∫⁄∂¥");
    }

    // Update is called once per frame
    void Update()
    {
        if (animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1)
        {
            Destroy(gameObject);
        }

        switch(rank)
        {
            case 0:
                boss_script.plant_kill(transform.position, transform.position);
                break;
            case 1:
                boss_script.plant_kill(transform.position - new Vector3(global.grass_dx, global.grass_dy), transform.position + new Vector3(global.grass_dx, global.grass_dy));
                break;
        }
    }

    public void event_set(int _event)
    {
        switch (_event)
        {
            case 0:
                obstancle.localScale = new Vector3(3.5f, 4f, 1f);
                rank = 1;
                break;
        }
    }
}

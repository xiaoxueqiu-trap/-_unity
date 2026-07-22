using Spine;
using System.Collections;
using System.Collections.Generic;
using Unity.Entities.UniversalDelegates;
using UnityEngine;

public class Event_boss10_qiang : MonoBehaviour
{
    private Animator animator;
    protected Collider[] _buffer = new Collider[1000]; // ‘§∑÷≈‰ª∫≥Â«¯
    // Start is called before the first frame update
    void Start()
    {
        animator = GetComponent<Animator>();
        animator.Play("«ππÏº£");
    }

    // Update is called once per frame
    void Update()
    {
        if (animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1)
        {
            Destroy(gameObject);
        }
    }

    public void event_set(int _event)
    {
        switch (_event)
        {
            case 0:
                boss_script.plant_kill(transform.position,transform.position);
                break;
            case 1:
                boss_script.plant_kill(transform.position - new Vector3(global.grass_dx * 2, 0),transform.position - new Vector3(global.grass_dx, 0));
                break;
            case 2:
                boss_script.plant_kill(transform.position - new Vector3(global.grass_dx * 4, 0),transform.position - new Vector3(global.grass_dx * 3, 0));
                break;
            case 3:
                boss_script.plant_kill(transform.position - new Vector3(global.grass_dx * 4, global.grass_dy), transform.position - new Vector3(global.grass_dx * 4, -global.grass_dy));
                break;
        }
    }
}

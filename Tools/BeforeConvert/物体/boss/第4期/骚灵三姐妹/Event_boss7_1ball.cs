using Spine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public class Event_boss7_1ball : MonoBehaviour
{
    public Vector3 real_pos;
    public Vector3 terrain;
    private Animator animator;
    private bool is_ok = false;
    public Event_boss7_1wave wave;
    [HideInInspector] public string layer_id;
    protected SortingGroup sorting_group;
    private void Awake()
    {
        animator = GetComponent<Animator>();
        var random_num = Random.Range(0, 2);
        var _move = new int[4] { 0, 90, 180, 270 };
        if (random_num == 0)
        {
            animator.Play("红音符球");
            wave.move = _move[Random.Range(0, 2)];
        }
        else
        {
            animator.Play("音符球2");
            wave.move = _move[Random.Range(2, 4)];
        }
        real_pos = transform.position;
        terrain = global.terrian_set(real_pos);
        transform.position += terrain;

        sorting_group = GetComponent<SortingGroup>();
        layer_id = global.scr_layer_change_update(transform.position, "bullet");
        sorting_group.sortingLayerName = layer_id;
    }

    // Update is called once per frame
    void Update()
    {
        layer_id = global.scr_layer_change_update(transform.position, "bullet");
        sorting_group.sortingLayerName = layer_id;

        if (!is_ok)
        {
            if (animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1)
            {
                gameObject.SetActive(false);
                is_ok = true;
            }
        }
    }

    public  void anim_event(int _event)
    {
        switch (_event)
        {
            case 0:
                wave.gameObject.SetActive(true); 
                break;
        }
    }
}

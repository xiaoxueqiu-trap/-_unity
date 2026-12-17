using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Event_boss3_mopao : MonoBehaviour
{
    Animator animator;
    private bool is_kill=false;
    [SerializeField] private AudioClip pao;
    // Start is called before the first frame update
    private void Awake()
    {
        animator = GetComponent<Animator>();
        
    }
    // Update is called once per frame
    void Update()
    {
        if (animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1)
            Destroy(gameObject);
        if(is_kill)
        {
            var pos = grass_script.scr_grass(0, 1);
            boss_script.plant_kill(new Vector3(transform.position.x,pos.y), new Vector3(transform.position.x,pos.y) - new Vector3(0,global.grass_dy * (global.fight_data.ÐÐÊý - 1)));
        }
    }

    public void kill_plant()
    {
        is_kill = true;
        GameWorld.Instance.sound_play(pao);
    }
}

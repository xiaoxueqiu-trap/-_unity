using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Event_boss10_xianzhezhishi : MonoBehaviour
{
    protected Collider[] _buffer = new Collider[1000]; // 预分配缓冲区
    private Animator animator;
    private string[] stone_animation;
    private string now_animation;
    [Header("存在时间")]
    public float alltime;
    private float burn_time;
    // Start is called before the first frame update
    void Start()
    {
        animator = GetComponent<Animator>();
        stone_animation = new string[] { "水", "火" };
        now_animation = stone_animation[UnityEngine.Random.Range(0,stone_animation.Length)];
        animator.Play(now_animation);
        burn_time = alltime;

        switch (now_animation)
        {
            case "水":
                global.boss_ignore_plant += 1;
                break;
            case "火":
                global.boss_speedup += 1;
                break;
        }
    }

    // Update is called once per frame

    // Update is called once per frame
    void Update()
    {
        if (burn_time > 0)
            burn_time -= Time.deltaTime;
        if (animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1)
            Destroy(gameObject);
        boss_script.plant_kill(transform.position, transform.position);
    }

    public void return_frame()
    {
        if (burn_time > 0)
        {
            int targetFrame = 12;
            // 计算回退后的标准化时间
            AnimationClip clip = animator.GetCurrentAnimatorClipInfo(0)[0].clip;
            float frameRate = clip.frameRate;
            float targetTime = targetFrame / frameRate;
            float normalizedRewindTime = targetTime / clip.length;
            animator.Play(now_animation, 0, normalizedRewindTime);
        }
        else
        {
            switch (now_animation)
            {
                case "水":
                    global.boss_ignore_plant = Mathf.Max(global.boss_ignore_plant - 1, 0);
                    break;
                case "火":
                    global.boss_speedup = Mathf.Max(global.boss_speedup - 1, 0);
                    break;
            }
        }
    }
}

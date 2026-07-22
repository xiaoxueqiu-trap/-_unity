using Spine;
using Spine.Unity;
using Spine.Unity.Examples;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public class Event_sun : MonoBehaviour, GameWorld.IHoverable,GameWorld.IClickable
{
    [Header("预制体引用")]
    [SerializeField] private AudioClip sun_sound;

    private Animator animator;
    private SpriteRenderer spriteRenderer;
    public Transform self_transform;
    private bool get;
    private bool unget;
    private float alpha;
    [Header("阳光价值")]
    public int sun_count;
    [Header("阳光是否要点击")]
    public bool sun_is_click = false;
    private float hsp;
    private float vsp;
    private bool is_down = true;
    private int zhanwei_id;

    //移动
    [Header("移动总时间")]
    public float movetime = 0.5f;
    private Vector3 targetPosition;
    private float acceleration;
    private float currentSpeed;
    private float totalDistance;
    [Header("距离终点多少消失")]
    public float traveledDistance = 0.3f;
    private bool isMoving = false;
    private Vector3 moveDirection;
    private BoxCollider boxcollider;

    [Header("消失时间")]
    public float suntime = 8;
    private bool is_sun_disappear;
    private float g;
    [Header("重力大小")]
    public float gravity = 12f;
    [Header("鼠标优先级")]
    [SerializeField] private int _priority = 1;
    private bool _is_click = true;
    public int priority => _priority;
    public bool isClickable => _is_click;
    // Start is called before the first frame update
    void Awake()
    {
        animator = transform.GetComponent<Animator>();
        spriteRenderer = transform.GetComponent<SpriteRenderer>();
        boxcollider = transform.GetComponent<BoxCollider>();
        animator.Play("sun");
        self_transform = transform;
        sun_count = 25;

        zhanwei_id = global.zhanwei_add(0);
        GetComponent<SortingGroup>().sortingOrder = zhanwei_id;
    }
    void Start()
    {
        get = false;
        unget = false;
        alpha = 1;

        targetPosition = global.main_camera_pos + new Vector3(-4 + 0.39f, 3 - 0.34f, 10);

        hsp = 0.3f - UnityEngine.Random.Range(0f, 0.6f);
        vsp = 2.4f;
    }

    // Update is called once per frame
    void Update()
    {
        if (is_down)
        {
            if (vsp > -2.4f)
            {
                transform.position += new Vector3(hsp, vsp) * Time.deltaTime;
                vsp -= gravity * Time.deltaTime;
            }
            else
            {
                is_down = false;
                is_sun_disappear = true;
            }
        }

        float alpha;
        if (is_sun_disappear)
        {
            if(!get)
                suntime -= Time.deltaTime;
            if (suntime <= 0)
            {
                alpha = spriteRenderer.color.a;
                if (alpha <= 0)
                {
                    spriteRenderer.color = new Color(0,0,0,0);
                    Destroy(gameObject);
                }
                else
                    spriteRenderer.color -= new Color(0, 0, 0, 5) * Time.deltaTime;
            }
        }

        if (isMoving)
        {
            // 计算移动方向
            moveDirection = (targetPosition - transform.position).normalized;
            totalDistance = Vector3.Distance(transform.position, targetPosition);
            // 更新速度
            currentSpeed = totalDistance / movetime;

            // 更新位置
            transform.position +=  moveDirection * currentSpeed * Time.deltaTime;

            // 检查是否到达目标
            if ((traveledDistance >= totalDistance) && suntime > 0)
            {
                is_sun_disappear = true;
                suntime = 0;
            }
        }
    }
    public void OnHoverEnter()
    {
        if (sun_is_click || get || suntime <= 0)
            return;

        GameWorld.Instance.sound_play(sun_sound);
        get = true;
        is_down = false;
        if(boxcollider != null)
            Destroy(boxcollider);;
        global.总阳光 += sun_count;
            
        isMoving = true;

    }
    public void OnHoverExit()
    {

    }
    public void OnClick()
    {
        if (!sun_is_click || get || suntime <= 0)
            return;

        GameWorld.Instance.sound_play(sun_sound);
        get = true;
        is_down = false;
        if (boxcollider != null)
            Destroy(boxcollider); ;
        global.总阳光 += sun_count;

        isMoving = true;
    }
    private void OnDestroy()
    {
        global.zhanwei_remove(0, zhanwei_id);
    }
}

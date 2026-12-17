using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Event_stuff_throw : MonoBehaviour
{
    // Start is called before the first frame update
    public int style = 3;
    //操作scr_stuff_create的必须值
    private bool _is_throw_stuff = true;
    private bool _is_throw_stuff_jump = true;
    private bool _is_throw_stuff_unjump = false;
    private float _is_throw_stuff_unjump_time;
    private bool _is_throw_stuff_unjump_timeflow = false;

    private float image_angle_speed;
    private float image_angle_max;
    public float spr_height_now;

    public bool is_color;
        
    private SpriteRenderer SpriteRenderer;
    private MaterialPropertyBlock _propBlock;

    public float hsp = 0;
    public float vsp = 0;
    [Header("重力大小")]
    public float gravity = 12f;

    private float suntime;
    private bool is_sun_disappear;
    private float new_angle;
    private float _alpha;
    private float _alpha_speed = 4f;

    public zombie_normal main;
    private void Awake()
    {
        _propBlock = new MaterialPropertyBlock();
    }

    private bool is_inited;

    //创建者赋值完字段后立刻调用；Start 作为兜底（漏调时仍能初始化）
    public void Event_Init_Set()
    {
        if (is_inited)
            return;
        is_inited = true;

        //操作scr_stuff_create的必须值
        _is_throw_stuff = true;
        _is_throw_stuff_jump = true;
        _is_throw_stuff_unjump = false;
        _is_throw_stuff_unjump_time = 0;

        image_angle_speed = 0.5f;

        SpriteRenderer = transform.GetChild(0).GetComponent<SpriteRenderer>();
        suntime = 0;
        is_sun_disappear = false;
        new_angle = transform.rotation.z;
        _alpha = 1;

        if (main != null)
        {
            // 获取当前属性块
            SpriteRenderer.GetPropertyBlock(_propBlock);
            if (is_color)
            {
                _propBlock.SetFloat("RedMult", main.tempcolor.r);
                _propBlock.SetFloat("GreenMult", main.tempcolor.g);
                _propBlock.SetFloat("BlueMult", main.tempcolor.b);
            }

            //半边绘制
            if (main.is_mask || main.is_water)
            {
                _propBlock.SetFloat("_EnableClip", 1);
                _propBlock.SetFloat("_ClipBottomY", main.view_pos.y - main.mask_depth);
            }
            else
                _propBlock.SetFloat("_EnableClip", 0);

            if (main.imitate)
            {
                _propBlock.SetFloat("_isGray", 1);
                _propBlock.SetVector("_GrayColor", new Vector4(1f, 1f, 1f, 1));
                _propBlock.SetFloat("_Grayscale", main.模仿灰色倍率.x);
                _propBlock.SetFloat("GrayIntensity", main.模仿灰色倍率.y);
                _propBlock.SetFloat("_RValue", 0.7f);
                _propBlock.SetFloat("_GValue", 0.7f);
                _propBlock.SetFloat("_BValue", 0.2f);
            }
            else
                _propBlock.SetFloat("_isGray", 0);
            // 应用修改
            SpriteRenderer.SetPropertyBlock(_propBlock);
        }
    
    }

    void Start()
    {
        Event_Init_Set();
    }
    // Update is called once per frame
    void Update()
    {
        transform.position += new Vector3(hsp, vsp) * Time.deltaTime;
        vsp -= gravity * Time.deltaTime;

        scr_stuff_create(style, 1);

        if (_alpha <= 0)
            Destroy(gameObject);
        if(is_sun_disappear)
        {
            suntime -= Time.deltaTime;
            if(suntime < 0)
            {
                _alpha -= _alpha_speed * Time.deltaTime;
                SpriteRenderer.GetPropertyBlock(_propBlock);
                _propBlock.SetVector("_Color", new Vector4(1, 1, 1, _alpha));
                SpriteRenderer.SetPropertyBlock(_propBlock);
            }
        }
    }
    private void scr_stuff_create(int style,float time)
    {
        //需要_is_throw_stuff,_is_throw_stuff_on_the_button,_is_throw_stuff_jump,_is_throw_stuff_unjump这四个值为true
        switch (style)
        {
            //掉头
            case 0:
                if (_is_throw_stuff)
                {
                    _is_throw_stuff = false;
                    hsp = UnityEngine.Random.Range(0.1f, 1.2f);
                    vsp = 3.5f;
                    image_angle_speed = UnityEngine.Random.Range(270f,320f);
                    image_angle_max = UnityEngine.Random.Range(140f, 220f);
                    var nowy = transform.position.y;
                    _is_throw_stuff_unjump = false;
                    new_angle = transform.rotation.z;
                }
                if(new_angle > -image_angle_max)
                    new_angle -= image_angle_speed * Time.deltaTime;
                SpriteRenderer.transform.rotation = Quaternion.Euler( new Vector3(0, 0, new_angle));

                if (transform.position.y <= spr_height_now + 0.1f)
                {
                    transform.position = new Vector3(transform.position.x, spr_height_now + 0.1f);
                    if (_is_throw_stuff_jump)
                    {
                        _is_throw_stuff_jump = false;
                        _is_throw_stuff_unjump = false;
                        vsp = 3f;
                        _is_throw_stuff_unjump_timeflow = true;
                        _is_throw_stuff_unjump_time = Mathf.Abs(2f * vsp / gravity);
                    }
                    else if (_is_throw_stuff_unjump)
                    {
                        _is_throw_stuff_unjump = false;
                        hsp = 0;
                        vsp = 0;
                        gravity = 0;
                        if (time > 0f)
                        {
                            suntime = time;
                            is_sun_disappear = true;
                        }
                        image_angle_speed = 0;
                    }
                }
                if (_is_throw_stuff_unjump_timeflow)
                {
                    if (_is_throw_stuff_unjump_time <= 0)
                    {
                        _is_throw_stuff_unjump_timeflow = false;
                        _is_throw_stuff_unjump = true;
                    }
                    else
                        _is_throw_stuff_unjump_time -= Time.deltaTime;
                }
                break;
            //掉手
            case 1:
                if (_is_throw_stuff)
                {
                    _is_throw_stuff = false;
                    hsp = UnityEngine.Random.Range(0.1f, 0.1f);
                    vsp = 1f;
                    image_angle_speed = UnityEngine.Random.Range(110f, 130f);
                    image_angle_max = UnityEngine.Random.Range(70f, 110f);
                    var nowy = transform.position.y;
                    _is_throw_stuff_unjump = false;
                    new_angle = transform.rotation.z;
                }
                if (new_angle > -image_angle_max)
                    new_angle -= image_angle_speed * Time.deltaTime;
                SpriteRenderer.transform.rotation = Quaternion.Euler(new Vector3(0, 0, new_angle));

                if (transform.position.y <= spr_height_now)
                {
                    transform.position = new Vector3(transform.position.x, spr_height_now);
                    if (_is_throw_stuff_jump)
                    {
                        _is_throw_stuff_jump = false;
                        _is_throw_stuff_unjump = false;
                        vsp = 2f;
                        _is_throw_stuff_unjump_timeflow = true;
                        _is_throw_stuff_unjump_time = Mathf.Abs(2f * vsp / gravity);
                    }
                    else if (_is_throw_stuff_unjump)
                    {
                        _is_throw_stuff_unjump = false;
                        hsp = 0;
                        vsp = 0;
                        gravity = 0;
                        suntime = 0;
                        is_sun_disappear = true;
                        _alpha_speed = 10;
                        image_angle_speed = 0;
                    }
                }
                if (_is_throw_stuff_unjump_timeflow)
                {
                    if (_is_throw_stuff_unjump_time <= 0)
                    {
                        _is_throw_stuff_unjump_timeflow = false;
                        _is_throw_stuff_unjump = true;
                    }
                    else
                        _is_throw_stuff_unjump_time -= Time.deltaTime;
                }
                break;
            //掉帽子
            case 2:
                if (_is_throw_stuff)
                {
                    hsp = 0.5f;
                    vsp = 3f;
                    _is_throw_stuff = false;
                    image_angle_speed = UnityEngine.Random.Range(220f, 260f);
                    image_angle_max = UnityEngine.Random.Range(70f, 110f);
                    new_angle = transform.rotation.z;
                }
                if (new_angle > -image_angle_max)
                    new_angle -= image_angle_speed * Time.deltaTime;
                if(transform.position.y < spr_height_now + 0.5f && !is_sun_disappear)
                {
                    suntime = 0;
                    is_sun_disappear = true;
                    _alpha_speed = 10;
                } 
                SpriteRenderer.transform.rotation = Quaternion.Euler(new Vector3(0, 0, new_angle));
                break;
            //掉盾
            case 3:
                if (_is_throw_stuff)
                {
                    hsp = 0.5f;
                    vsp = 1f;
                    _is_throw_stuff = false;
                    image_angle_speed = UnityEngine.Random.Range(220f, 260f);
                    image_angle_max = UnityEngine.Random.Range(70f, 110f);
                    new_angle = transform.rotation.z;
                    _is_throw_stuff_unjump_time = 0.1f;
                }
                if (new_angle > -image_angle_max)
                    new_angle -= image_angle_speed * Time.deltaTime;
                if (_is_throw_stuff_unjump_time <= 0 && !is_sun_disappear)
                {
                    suntime = 0;
                    is_sun_disappear = true;
                    _alpha_speed = 5;
                }
                else
                    _is_throw_stuff_unjump_time -= Time.deltaTime;
                SpriteRenderer.transform.rotation = Quaternion.Euler(new Vector3(0, 0, new_angle));
                break;
        }
    }
}

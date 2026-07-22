using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using Unity.Entities.UniversalDelegates;
using UnityEngine;
using UnityEngine.UIElements;

public class Event_zaboni_ice_mask : obstancleparent
{
    [Header("预制体引用")]
    [SerializeField] private Sprite[] spr_ice;

    [SerializeField] private GameObject all;
    [SerializeField] private Transform _main;
    public Transform ice;
    public Transform right_ice;
    [SerializeField] private SpriteRenderer _main_sr;
    [SerializeField] private SpriteRenderer ice_sr;
    [SerializeField] private SpriteRenderer right_ice_sr;
    public List<Event_binche> binche = new List<Event_binche>();
    private float org_dx;
    public float org_dy;
    private Event_zaboni_ice_mask is_die = null;

    [Header("消失时间")]
    public float disappear_time = 2f;
    public float temp_time = 0;
    public int layer_num;

    public static Dictionary<Collider, Event_zaboni_ice_mask> zaboni_ice_all = new();
    public LayerMask layer_mask;
    // Start is called before the first frame update
    void Start()
    {
        org_dx = right_ice.position.x - 0.1f;
        temp_time = disappear_time;
        _main.localPosition = new Vector3(0, 0.15f);
        Debug.Log(right_ice.position);
        if (global.process != 6)
        {
            _main.GetComponent<SpriteRenderer>().sprite = spr_ice[0];
        }
        else
        {
            _main.GetComponent<SpriteRenderer>().sprite = spr_ice[global.fight_data.ice_num];
        }
    }

    // Update is called once per frame
    void LateUpdate()
    {
        if (binche.Count != 0 && temp_time > 0)
        {
            temp_time = disappear_time;
            binche.RemoveAll(binche => binche == null);
            foreach (var item in binche)
            {
                var posx = item.self_transform.position.x + 0.5f;
                if (ice.position.x > posx)
                {
                    ice_pos_set(posx);
                }
            }
        }
        else
        {
            temp_time -= Time.deltaTime;
            if (temp_time <= 0)
            {
                ice_sr.color -= new Color(0, 0, 0, 10 * Time.deltaTime);
                _main_sr.color -= new Color(0, 0, 0, 10 * Time.deltaTime);
                right_ice_sr.color -= new Color(0, 0, 0, 10 * Time.deltaTime);
                if (ice_sr.color.a <= 0)
                {
                    Destroy(all);
                }
            }
        }
        var _propBlock = new MaterialPropertyBlock();
        _main_sr.GetPropertyBlock(_propBlock);
        _propBlock.SetFloat("_WorldLeft", ice.position.x + 0.1f);
        _propBlock.SetFloat("_WorldRight", org_dx);
        _main_sr.SetPropertyBlock(_propBlock);
    }
    private void OnTriggerEnter(Collider collision)
    {
        if(is_die || temp_time <= 0)
            return;

        if (zaboni_ice_all.TryGetValue(collision, out var component))
        { 
            if (collision.gameObject != gameObject && transform.position.x < component.self_transform.position.x)
            {
                if (component.temp_time > 0 && !is_die)
                {
                    is_die = component;
                    Destroy(all.gameObject);
                }
            }
        }
    }

    protected override void Awake()
    {
        this_collider = GetComponent<Collider>();
        collision_script.obstancle_all[this_collider] = this;
        self_transform = transform;
        zaboni_ice_all[this_collider] = this;
    }

    protected override void OnDestroy()
    {
        base.OnDestroy();
        zaboni_ice_all.Remove(this_collider);
        if (is_die)
        {
            foreach (var item in binche)
            {
                item.zaboni_ice = is_die;
                is_die.binche.Add(item);
            }

            is_die.temp_time = is_die.disappear_time;
            if (is_die.ice != null && ice != null)
            {
                is_die.ice_pos_set(ice.position.x);
            }
        }
    }

    protected override void Update()
    {
        
    }
    public void ice_pos_set(float posx)
    {
        var pos = new Vector3(posx, org_dy + 0.15f);
        ice.position = pos + global.terrian_set(new Vector3(posx + 0.25f,0),true);
        var dscale = org_dx - posx - 0.1f;
        self_transform.position = pos + new Vector3(dscale / 2 + 0.1f, 0);
        self_transform.localScale = new Vector3(dscale, 0.75f, 1);
    }
}

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Event_boss2_shizizhan : MonoBehaviour
{
    public Vector3 speed;
    [Header("持续时间")] 
    public float _time = 4;

    [Header("是否旋转")] 
    public bool is_xuanzhuan = true;

    public Transform main;

    private void Awake()
    {
        if (main != null)
        {
            var terrain = global.terrian_set(transform.position);
            main.localPosition = terrain;
            transform.position -= terrain;
        }
    }

    // Update is called once per frame
    void Update()
    {
        transform.position += speed * Time.deltaTime;
        if (is_xuanzhuan)
        {
            float angle = Mathf.Atan2(speed.y, speed.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.AngleAxis(angle, Vector3.forward);
        }

        _time -= Time.deltaTime;
        if(_time < 0) 
            Destroy(gameObject);
    }
}

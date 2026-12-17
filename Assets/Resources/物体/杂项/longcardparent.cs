using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Rendering;

public class longcardparent : MonoBehaviour
{
    public bool is_down = false;
    private float new_angle = 0;
    private float image_angle_speed = 90f;
    private float a = 5f;
    public SortingGroup sortingGroup;
    protected virtual void Awake()
    {
        if (!global.longcard)
            global.longcard = this;
    }

    protected virtual void Update()
    {
        if (is_down)
        {
            a += Time.deltaTime * 15f;
            transform.position -= new Vector3(0, a * Time.deltaTime, 0);
            new_angle += image_angle_speed * Time.deltaTime;
            transform.rotation = Quaternion.Euler(new Vector3(0, 0, new_angle));
            if (transform.position.y <= global.main_camera_pos.y - 10)
                Destroy(gameObject);
        }
    }
}

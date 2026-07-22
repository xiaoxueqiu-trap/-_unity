using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class obstancleparent : MonoBehaviour
{
    [HideInInspector] public Transform self_transform;
    protected Transform main;
    protected Collider this_collider;
    [Header("提示文本")]
    public string tempt_text = "";
    [Header("障碍物名")]
    public string 名称;
    protected virtual void Awake()
    {
        main = transform.GetChild(0);
        var terrain = global.terrian_set(transform.position);
        main.localPosition = terrain;

        this_collider = GetComponent<Collider>();
        collision_script.obstancle_all[this_collider] = this;
        self_transform = transform;
    }

    protected virtual void Update()
    {
        var terrain = global.terrian_set(transform.position);
        main.localPosition = terrain;
    }
    protected virtual void OnDestroy()
    {
        if (!gameObject.scene.isLoaded)
            return;

        collision_script.obstancle_all.Remove(this_collider);
    }
}

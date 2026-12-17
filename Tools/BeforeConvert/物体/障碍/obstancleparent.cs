using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class obstancleparent : MonoBehaviour
{
    [Header("预制体引用")]
    public Collider this_collider;

    [HideInInspector] public Transform self_transform;
    [Header("指定main")]
    public Transform main;
    [Header("自动为main设置地形pos")] 
    public bool is_set_main_ter = true;
    [Header("提示文本")]
    public string tempt_text = "";
    [Header("障碍物名")]
    public string 名称;
    protected virtual void Awake()
    {
        if (is_set_main_ter)
        {
            var terrain = global.terrian_set(transform.position);
            main.localPosition = terrain;
        }

        if (this_collider == null)
            this_collider = GetComponent<Collider>();
        collision_script.obstancle_all[this_collider] = this;
        self_transform = transform;
    }

    protected virtual void Update()
    {
        if (is_set_main_ter)
        {
            var terrain = global.terrian_set(transform.position);
            main.localPosition = terrain;
        }
    }
    protected virtual void OnDestroy()
    {
        if (!gameObject.scene.isLoaded)
            return;

        collision_script.obstancle_all.Remove(this_collider);
    }
}

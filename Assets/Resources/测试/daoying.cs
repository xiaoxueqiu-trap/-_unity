using Spine.Unity.Examples;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class daoying : MonoBehaviour
{
    public SkeletonRenderTexture skeletonRenderTexture;

    private bool is_inited;

    //创建者赋值完字段后立刻调用；Start 作为兜底（漏调时仍能初始化）
    public void Event_Init_Set()
    {
        if (is_inited)
            return;
        is_inited = true;

        skeletonRenderTexture = GetComponent<SkeletonRenderTexture>();
        
        global.instance_create<UnitScript>(skeletonRenderTexture.quad, transform.position, Quaternion.identity, null,
            o => { o.transform.SetParent(transform.parent, false); });
    
    }

    void Start()
    {
        Event_Init_Set();
    }
}

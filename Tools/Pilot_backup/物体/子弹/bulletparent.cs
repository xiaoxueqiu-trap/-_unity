using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public class bulletparent : MonoBehaviour
{
    protected bool is_def = false;
    protected bool is_no_sound = true;
    
    //必需品
    [HideInInspector] public string layer_id;
    [HideInInspector] public Transform self_transform;
    protected SortingGroup sorting_group;
    protected LayerMask layer_mask;
    protected Collider[] _buffer = new Collider[1000]; // 预分配缓冲区
    
    protected LayerMask plant_mask;
    protected LayerMask zombie_mask;
    
    protected virtual void layer_mask_set()
    {
        plant_mask = LayerMask.GetMask("plant", "baohusan", "huoju", "z_huoju","portal");
        zombie_mask = LayerMask.GetMask("zombie", "z_baohusan", "huoju", "z_huoju", "portal");
    }
}

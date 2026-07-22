using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class all_collider : MonoBehaviour
{
    public gongyuan_parent gongyuan_parent_script;

    public void Awake()
    {
        gongyuan_parent_script = transform.parent.GetComponent<gongyuan_parent>();
    }
}

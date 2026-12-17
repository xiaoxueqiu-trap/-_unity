using UnityEngine;
using Unity.Collections;
using System.Collections.Generic;
using UnityStandardAssets.ImageEffects;

public class UnitManager : MonoBehaviour
{
    [Header("预制体引用")]
    [SerializeField] private GameObject New_Prefab;

    void Awake()
    {
        for (var i = 0; i < 1; i++)
        {
            global.instance_create<UnitScript>(New_Prefab, new Vector3(4.11f, -3.28f), Quaternion.identity, null,
                o => { o.transform.SetParent(transform.parent, false); });
        }
    }
}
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
        for (var i = 0; i < 1000; i++)
        {
            var a = Instantiate(New_Prefab, transform.position + new Vector3(0.05f * i, 0), Quaternion.identity);
            a.transform.SetParent(transform.parent, false);
        }
    }
}
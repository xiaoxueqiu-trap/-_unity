using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using UnityEngine;

public class Event_eat_trigger : MonoBehaviour
{
    private zombie_normal main;
    void Awake()
    {
        main = transform.parent.GetComponent<zombie_normal>();
    }
    public float radius = 5f;
    public LayerMask detectionLayer; // 默认检测所有层

    private HashSet<Collider> _previousColliders = new HashSet<Collider>();
    private HashSet<Collider> _currentColliders = new HashSet<Collider>();
    private Collider[] _buffer = new Collider[1000]; // 预分配缓冲区

    void Update()
    {
        // 1. 执行扫描
        int count = Physics.OverlapSphereNonAlloc(transform.position, radius, _buffer, detectionLayer);

        _currentColliders.Clear();
        for (int i = 0; i < count; i++)
            _currentColliders.Add(_buffer[i]);

        // 2. 找出新进入的（在当前集合，但不在上一帧集合）
        foreach (var col in _currentColliders)
        {
            if (!_previousColliders.Contains(col))
                OnObjectEnter(col);
        }

        // 3. 找出已离开的（在上一帧集合，但不在当前集合）
        foreach (var col in _previousColliders)
        {
            if (!_currentColliders.Contains(col))
                OnObjectExit(col);
        }

        // 4. 交换集合，复用内存
        var temp = _previousColliders;
        _previousColliders = _currentColliders;
        _currentColliders = temp;
    }

    void OnObjectEnter(Collider col)
    {
        var ii = col.GetComponent<gongyuan_parent>();
        if (ii != null)
        {
            main.eat_plant_all.Add(ii);
        }
    }

    void OnObjectExit(Collider col)
    {
        if (col != null)
        { 
            var ii = col.GetComponent<gongyuan_parent>();
            if (ii != null)
            {
                main.eat_plant_all.Remove(ii);
            }
        }
    }
}

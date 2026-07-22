using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Event_shizizhan : MonoBehaviour
{
    private Rigidbody2D rigidbody2d;
    private float _time = 4;
    // Start is called before the first frame update
    void Start()
    {
        rigidbody2d = GetComponent<Rigidbody2D>();
        // 持续更新旋转以匹配速度方向
    }

    // Update is called once per frame
    void Update()
    {
        if (rigidbody2d.velocity != Vector2.zero)
        {
            float angle = Mathf.Atan2(rigidbody2d.velocity.y, rigidbody2d.velocity.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.AngleAxis(angle, Vector3.forward);
        }

        _time -= Time.deltaTime;
        if(_time < 0) 
            Destroy(gameObject);
    }
}

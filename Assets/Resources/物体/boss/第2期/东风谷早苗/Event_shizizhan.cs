using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Event_boss2_shizizhan : MonoBehaviour
{
    public Vector3 speed;
    private float _time = 4;
    // Update is called once per frame
    void Update()
    {
        transform.position += speed * Time.deltaTime;
        float angle = Mathf.Atan2(speed.y, speed.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.AngleAxis(angle, Vector3.forward);
        _time -= Time.deltaTime;
        if(_time < 0) 
            Destroy(gameObject);
    }
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Event_jianongpao_mubiao : MonoBehaviour
{
    private bool use = false;
    public Event_jianongpao obj;
    private void Start()
    {
        Vector3 pos = Camera.main.ScreenToWorldPoint(Input.mousePosition) + new Vector3(0, 0, 10);
        transform.position = pos;
    }
    // Update is called once per frame
    void Update()
    {
        Vector3 pos = Camera.main.ScreenToWorldPoint(Input.mousePosition) + new Vector3(0, 0, 10);
        transform.position = pos;

        if (global.is_click == 1 && global.process == 6 && use)
        {
            if (Input.GetMouseButtonDown(0))
            {
                obj.mubiao_position = pos;
                obj.fight = true;
                if(obj.mouseclick)
                    obj.mouseclick.gameObject.SetActive(false);
                Destroy(gameObject);
            }
            else
            if (Input.GetMouseButtonDown(1))
            {
                Destroy(gameObject);
            }
        }
        use = true;
    }

    private void OnDestroy()
    {
        global.is_click = 0;
    }
}

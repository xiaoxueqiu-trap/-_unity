using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class jianongpao_boom : MonoBehaviour
{
    private SpriteRenderer re;
    [Header("×ÜÊ±¼ä")]
    public float alltime = 0.75f;
    // Start is called before the first frame update
    private void Start()
    {
        re = transform.GetChild(0).GetComponent<SpriteRenderer>();
    }
    // Update is called once per frame
    void Update()
    {
        alltime -= Time.deltaTime;
        if(alltime <= 0)
        {
            if (re.color.a > 0)
            {
                re.color -= new Color(0, 0, 0, 10) * Time.deltaTime;
            }
            else
                Destroy(gameObject);
        }
    }
}

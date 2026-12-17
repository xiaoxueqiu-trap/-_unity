using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class Event_seedbank : longcardparent
{
    [Header("预制体引用")]
    [SerializeField] private GameObject obj_cardshadow;

    private float time;
    private float alltime = 0.25f;
    private TMP_Text objtext;
    private Transform exseedbank;
    // Start is called before the first frame update
    protected override void Awake()
    {
        base.Awake();
        objtext = transform.GetChild(0).GetComponent<TMP_Text>();
        exseedbank = transform.GetChild(1);
    
        time = alltime;
        for (int i = 0;i<global.fight_data.可选择卡片的最大数;i++)
        {
            var pos = transform.position + new Vector3(0.8f + global.choose_space * i, -0.075f, 0);
            global.instance_create<UnitScript>(obj_cardshadow, pos, Quaternion.identity, null, o => { o.transform.SetParent(transform);; global.sorting_set(o, "layer_card", 0); });
        }
        if(global.fight_data.可选择卡片的最大数 > 7)
        {
            exseedbank.position = transform.position + new Vector3(4.46f + (0.5f - 0.05f) * (global.fight_data.可选择卡片的最大数 - 7) , 0, 0);
        }
        else
            exseedbank.gameObject.SetActive(false);
    }
    
    // Update is called once per frame
    protected override void Update()
    {
        base.Update();
        switch (global.process)
        {
            case 0:
            case 1:
                if (time > Time.deltaTime)
                {
                    transform.position -= new Vector3(0, 0.87f / alltime) * Time.deltaTime;
                    time -= Time.deltaTime;
                }
                else
                    transform.position = new Vector3(6, 0, 0);
                break;
            case 2:
                if (global.choose_nownum > 7)
                {
                    exseedbank.position = transform.position + new Vector3(4.46f + (0.5f - 0.05f) * (global.choose_nownum - 7), 0, 0);
                }
                else
                    exseedbank.gameObject.SetActive(false);
                break;
        }
        if (global.无限阳光)
        {
            objtext.text = "无限阳光";
        }
        else
        {
            objtext.text = global.总阳光.ToString();
        }
    }
    private void LateUpdate()
    {
        if(global.process == 3)
            transform.position = global.main_camera_pos + new Vector3(-4, 3, 10);
    }
}

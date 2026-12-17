using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class Event_boss_spark : MonoBehaviour
{
    public TMP_Text tmp;
    private int rank;
    public float _time;
    
    public static List<Event_boss_spark> youshang_list = new List<Event_boss_spark>();
    public static List<Event_boss_spark> zuoshang_list = new List<Event_boss_spark>();
    public static List<Event_boss_spark> youxia_list = new List<Event_boss_spark>();
    public static List<Event_boss_spark> zuoxia_list = new List<Event_boss_spark>();

    private List<Event_boss_spark> list;
    [Header(("定义右上，左上，右下，左下的位置"))]
    public Vector3[] pos = new Vector3[4];

    private int style = 0;

    private float jiange = 0.2f;
    // Start is called before the first frame update
    void Awake()
    {
        tmp.color = new Color(1,1,1,0);
    }

    // Update is called once per frame
    void Update()
    {
        if(style < 2)
            transform.position = pos[style] - new Vector3(0,(list.Count - 1) * jiange);
        else
        {
            transform.position = pos[style] + new Vector3(0,(list.Count - 1) * jiange);
        }
        
        switch(rank)
        {
            case 0:
                if (tmp.color.a < 1)
                    tmp.color += new Color(0, 0, 0, 2 * Time.deltaTime);
                else
                {
                    tmp.color = Color.white;
                    rank = 1;
                }
                break;
            case 1:
                if(_time < 0)
                    rank = 2;
                else
                    _time -= Time.deltaTime;
                break;
            case 2:
                if (tmp.color.a > 0)
                    tmp.color -= new Color(0, 0, 0, 2 * Time.deltaTime);
                else
                {
                    list.Remove(this);
                    Destroy(gameObject);
                }
                break;
        }
    }

    public void set_pos(int shang, int you)
    {
        switch (shang)
        {
            case 1:
                switch (you)
                {
                    case 1:
                        youshang_list.Add(this);
                        list = youshang_list;
                        style = 0;
                        tmp.alignment = TextAlignmentOptions.Right;
                        break;
                    default:
                        zuoshang_list.Add(this);
                        list = zuoshang_list;
                        style = 1;
                        tmp.alignment = TextAlignmentOptions.Left;
                        break;
                }
                break;
            default:
                switch (you)
                {
                    case 1:
                        youxia_list.Add(this);
                        list = youxia_list;
                        style = 2;
                        tmp.alignment = TextAlignmentOptions.Right;
                        break;
                    default:
                        zuoxia_list.Add(this);
                        list = zuoxia_list;
                        style = 3;
                        tmp.alignment = TextAlignmentOptions.Left;
                        break;
                }
                break;
        }
        
        if(style < 2)
            transform.position = pos[style] - new Vector3(pos[style].x,list.Count * jiange);
        else
        {
            transform.position = pos[style] + new Vector3(pos[style].x,list.Count * jiange);
        }
    }
}

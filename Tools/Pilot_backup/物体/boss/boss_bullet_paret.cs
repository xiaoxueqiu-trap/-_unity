using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class boss_bullet_paret : MonoBehaviour
{
    public Vector3 goal_pos;
    public Vector3 real_pos;
    public float change_pos_speed = -1;
    public float change_pos_time_ = -1;
    [Header("发射类型，0直线，1抛线")]
    public int style = 0;

    //移动
    protected Vector3 start_pos;
    protected bool is_change_pos;
    public float change_pos_time;
    protected float change_pos_alltime;

    //抛射
    public float top = 1f;

    //是否落地
    public bool is_throw = false;
    public Vector3 velocity;
    // Start is called before the first frame update
    private bool is_inited;

    //创建者赋值完字段后立刻调用；Start 作为兜底（漏调时仍能初始化）
    public virtual void Event_Init_Set()
    {
        if (is_inited)
            return;
        is_inited = true;

        if(style == 1)
        {
            phy_calculate();
        }
    
    }

    protected virtual void Start()
    {
        Event_Init_Set();
    }

    // Update is called once per frame
    protected virtual void Update()
    {
        if(!is_throw)
        {
            switch (style)
            {
                //直线
                case 0:
                    if (!is_change_pos)
                    {
                        is_change_pos = true;
                        start_pos = transform.position;
                        change_pos_time = 0;
                        if (change_pos_time_ > 0)
                            change_pos_alltime = change_pos_time_;
                        else if (change_pos_speed > 0)
                            change_pos_alltime = Vector3.Distance(goal_pos, transform.position) / change_pos_speed;
                        else
                        {
                            transform.position = goal_pos;
                            is_throw = true;
                        }
                        velocity = (goal_pos - start_pos).normalized *  change_pos_speed;
                    }
                    else
                    {
                        if (change_pos_time < change_pos_alltime)
                        {
                            float t = Mathf.Clamp01(change_pos_time / change_pos_alltime);
                            change_pos_time += Time.deltaTime;
                            transform.position = Vector3.Lerp(start_pos, goal_pos, t);
                        }
                        else
                        {
                            transform.position = goal_pos;
                            is_change_pos = false;
                            is_throw = true;
                        }
                    } 
                    break;
                    //抛射
                case 1:
                    transform.position += velocity * Time.deltaTime;
                    velocity -= new Vector3(0,change_pos_speed) * Time.deltaTime;
                    if (change_pos_time > change_pos_alltime)
                    {
                        is_throw = true;
                        change_pos_time = 0;
                    }
                    else
                        change_pos_time += Time.deltaTime;
                    break;
            }
        }
        
    }
    public virtual void phy_calculate()
    {
        Vector2 start = transform.position;
        Vector2 end = goal_pos;
        var g = change_pos_speed;

        float dx = end.x - start.x;
        float dy = end.y - start.y;

        // 确保最大高度足够
        float requiredMaxHeight = Mathf.Max(start.y, end.y) + top;
        float actualMaxHeightFromStart = requiredMaxHeight - start.y;

        if (actualMaxHeightFromStart < 0)
        {
            Debug.LogWarning("最大高度设置过低，将自动调整");
            actualMaxHeightFromStart = Mathf.Abs(dy) + 1f;
        }

        // 计算垂直速度分量
        float vy = Mathf.Sqrt(2 * Mathf.Abs(g) * actualMaxHeightFromStart);

        // 计算飞行时间
        // 上升时间
        float timeToApex = vy / Mathf.Abs(g);
        // 从顶点下降到目标的时间
        float fallDistance = actualMaxHeightFromStart - dy;
        float timeFromApexToTarget = Mathf.Sqrt(2 * fallDistance / Mathf.Abs(g));

        float totalTime = timeToApex + timeFromApexToTarget;

        // 计算水平速度分量
        float vx = dx / totalTime;

        velocity = new Vector2(vx, vy);
        change_pos_alltime = totalTime;
    }
}

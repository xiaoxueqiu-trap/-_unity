using UnityEngine;

public class Event_winarrow : MonoBehaviour
{
    private Vector3 pointA;
    private Vector3 pointB;
    public float period = 3f; // 完成一次往返的时间（秒）

    private void Start()
    {
        pointA = new Vector3(0, 0.6f - 0.05f, 0);
        pointB = new Vector3(0, 0.6f + 0.05f, 0);
}
    void Update()
    {
        // 使用 PingPong 函数计算进度（0到1之间循环）
        float t = Mathf.PingPong(Time.time * 2 / period, 1f);
        
        // 在两点之间插值
        transform.localPosition = Vector3.Lerp(pointA, pointB, t);
    }
}

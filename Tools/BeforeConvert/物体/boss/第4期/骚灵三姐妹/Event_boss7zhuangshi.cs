using System.Collections;
using System.Collections.Generic;
using System.Net;
using UnityEngine;

public class Event_boss7zhuangshi : MonoBehaviour
{
    private Animator animator;
    public string ani_name;

    [Header("移动时间")]
    public float totalTime = 3f; // 总运动时间
    [Header("0上1下2左3右")]
    public int style = 0;
    private float elapsedTime = 0f;
    private Vector3 startPoint;
    private Vector3 endPoint;
    private SpriteRenderer re;
    private void Awake()
    {
        animator = GetComponent<Animator>();
        re = GetComponent<SpriteRenderer>();
        animator.Play(ani_name);

        endPoint = transform.position;
        switch (style)
        {
            case 0:
                startPoint = transform.position + new Vector3(0,-0.5f);
                break;
            case 1:
                startPoint = transform.position + new Vector3(0, 0.5f);
                break;
            case 2:
                startPoint = transform.position + new Vector3(-0.5f, 0);
                break;
            case 3:
                startPoint = transform.position + new Vector3(0.5f, 0);
                break;

        }
        transform.position = startPoint;
    }
    // Start is called before the first frame update

    // Update is called once per frame
    void Update()
    {
        float t = Mathf.Clamp01(elapsedTime / totalTime);
        if (transform.position != endPoint)
        {
            elapsedTime += Time.deltaTime;
            float smoothT = Mathf.SmoothStep(0f, 1f, t);
            transform.position = Vector3.Lerp(startPoint, endPoint, smoothT);
            re.color = new Color(1, 1, 1, smoothT);
        }
    }
}

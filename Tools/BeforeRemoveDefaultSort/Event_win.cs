using System.Collections;
using System.Collections.Generic;
using System.Net;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

public class Event_win : MonoBehaviour
{
    [Header("预制体引用")]
    [SerializeField] private GameObject 发光;
    [SerializeField] private GameObject 四向;

    private Vector3 endPoint;
    public float totalTime = 3f; // 总运动时间
    private float elapsedTime = 0f;
    public Vector3 startPoint;

    private float _time = 0;
    private float alltime = 1.2f;
    private int rank = 0;
    private GameObject endobj;

    private Transform win_stuff;
    private GameObject win_back;

    private float black_time = 0;

    public bool click = false;
    private bool _is_throw_stuff = true;
    public Rigidbody2D _rigidbody2D;
    public SpriteRenderer re;
    private void Awake()
    {
        win_stuff = transform.GetChild(0);
        win_back = transform.GetChild(1).gameObject;

        endPoint = global.main_camera_pos + new Vector3(0, 1, 10);

    }
    // Update is called once per frame
    void Update()
    {
        if (click)
        {
            if (re.color != Color.white)
            {
                re.color = Color.white;
            }
            if(win_back != null)
                Destroy(win_back);
            // 计算标准化时间(0到1之间)
            float t = Mathf.Clamp01(elapsedTime / totalTime);
            if (transform.position != endPoint)
            {
                elapsedTime += Time.deltaTime;
                float smoothT = Mathf.SmoothStep(0f, 1f, t);
                transform.position = Vector3.Lerp(startPoint, endPoint, smoothT);
                win_stuff.localScale = Vector3.Lerp(new Vector3(1, 1, 0), new Vector3(2, 2, 0), smoothT);
            }

            if (endobj == null)
            {
                if (_time < 0)
                {
                    if (rank < 3)
                    {
                        rank += 1;
                        global.instance_create<UnitScript>(四向, transform.position, Quaternion.identity,
                            null, o => { o.transform.SetParent(transform); global.sorting_set(o, "Default", 0); });
                        _time = alltime;
                    }
                    else
                    {
                        endobj = global.instance_create<UnitScript>(发光, transform.position, Quaternion.identity,
                        null, o => { o.transform.SetParent(transform); global.sorting_set(o, "Default", 0); }).return_obj;
                        global.instance_create<UnitScript>(四向, transform.position, Quaternion.identity,
                            null, o => { o.transform.SetParent(transform); global.sorting_set(o, "Default", 0); });
                        endobj.GetComponent<Event_endwin>().main = gameObject;
                    }
                }
                else
                    _time -= Time.deltaTime;
            }
        }
        else
        {
            black_time += Time.deltaTime * Mathf.PI * 2;
            float t = Mathf.Abs(Mathf.Sin(black_time));
            float smoothT = Mathf.Lerp(0.3f, 1f, t);
            re.color = new Color(smoothT, smoothT, smoothT, 1);

            if (_rigidbody2D)
            {
                if (_is_throw_stuff)
                {
                    _is_throw_stuff = false;
                    _rigidbody2D.velocity = new Vector2(0.3f - UnityEngine.Random.Range(0f, 0.6f), 2.4f);
                    _rigidbody2D.gravityScale = 0.98f;
                }

                if (_rigidbody2D.velocity.y <= -2.4f)
                {
                    Destroy(_rigidbody2D);
                }
            }
        }

        var zombie = FindObjectsOfType<zombieparent>();
        foreach (var i in zombie)
        {
            i.kill = 1;
        }
    }
}

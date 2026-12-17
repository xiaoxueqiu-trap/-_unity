using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Event_boss8dangkacao : MonoBehaviour
{
    private void Awake()
    {
       endpos = transform.position;
        rank = allrank;
    }

    public float alltime;
    private float time = 0;
    public float movealltime;
    private float movetime = 0;

    private float width = 0.5f;
    private Vector3 endpos;
    private Vector3 nowpos;
    private bool ischoose = false;

    [Header("ÒÆ¶¯¼¸´Î")]
    public int allrank = 9;
    private int rank;
    // Start is called before the first frame update



    // Update is called once per frame
    void Update()
    {
        if (transform.position != endpos)
        {
            if (!ischoose)
            {
                ischoose = true;
                movetime = 0;
                nowpos = transform.position;
            }

            float t = Mathf.Clamp01(movetime / movealltime);

            movetime += Time.deltaTime;
            float smoothT = Mathf.SmoothStep(0f, 1f, t);
            transform.position = Vector3.Lerp(nowpos, endpos, smoothT);
        }
        else
        {
            if(rank > 0)
                if(time <= 0)
                {
                    ischoose = false;
                    if(rank == allrank)
                        endpos -= new Vector3(width + 0.1f, 0); 
                    else
                        endpos -= new Vector3(width,0);
                    time = alltime;
                    rank -= 1;
                }
                else
                    time -= Time.deltaTime;
        }
    }
}

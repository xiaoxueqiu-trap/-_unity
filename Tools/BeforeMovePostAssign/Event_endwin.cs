using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Event_endwin : MonoBehaviour
{
    [Header("预制体引用")]
    [SerializeField] private GameObject 白屏;
    [SerializeField] private AudioClip next_room_sound;

    private Transform light1;
    private Event_whitescreen white;
    private float new_angle = 0;
    public GameObject main;
    // Start is called before the first frame update
    private void Awake()
    {
        light1 = transform.GetChild(0);
    }

    // Update is called once per frame
    void Update()
    {
        if(white == null)
        {
            if (transform.localScale.x > 20)
            {
                white = global.instance_create<Event_whitescreen>(白屏, global.main_camera_pos + new Vector3(-5.5f,3f,2), Quaternion.identity, item =>
                {
                    item.d_alpha = 1;
                }, o => { global.sorting_set(o, "layer_win", 0); }).return_t;
            }
            else
            {
                new_angle -= 30 * Time.deltaTime;
                transform.rotation = Quaternion.Euler(new Vector3(0, 0, new_angle));
                transform.localScale += new Vector3(8, 8, 0) * Time.deltaTime;
                light1.transform.localScale += new Vector3(2, 2, 0) * Time.deltaTime;
            }
        }
        else
        {
            if (white.white_is_ok)
            {
                SceneManager.LoadScene(global.fight_data.next_room);
                GameWorld.Instance.sound_play(next_room_sound);
            }
        }
    }
}

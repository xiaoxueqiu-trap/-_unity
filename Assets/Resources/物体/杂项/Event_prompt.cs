using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class Event_prompt : MonoBehaviour
{
    public string content;
    [Header("持续时间")]
    public float duration = 3f;
    // Start is called before the first frame update
    [Header("预制体引用")]
    [SerializeField] private TMP_Text text;


    private void Awake()
    {
        if (text == null)
            text = transform.GetChild(1).GetComponent<TMP_Text>();
    
        text.text = content;
    }







    // Update is called once per frame
    void Update()
    {
        duration -= Time.deltaTime;
        if (duration <= 0)
        {
            Destroy(gameObject);
        }
    }
}

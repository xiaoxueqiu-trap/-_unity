using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Event_boss1cardchange : MonoBehaviour
{
    public cardfightparent card;
    private SpriteRenderer re;
    bool is_change = false;
    private void Awake()
    {
        re = GetComponent<SpriteRenderer>();
        re.color = new Color(1,1,1,0);
    }

    // Update is called once per frame
    void Update()
    {
        if (!is_change)
        {
            if (re.color.a < 1)
            {
                re.color += new Color(0, 0, 0, 2) * Time.deltaTime;
            }
            else
            {
                re.color = Color.white;
                is_change = true;
                card.random_card_set();
            }
        }
        else
        {
            if (re.color.a > 0)
            {
                re.color -= new Color(0, 0, 0, 2) * Time.deltaTime;
            }
            else
            {
                Destroy(gameObject);
            }
        }
    }
}

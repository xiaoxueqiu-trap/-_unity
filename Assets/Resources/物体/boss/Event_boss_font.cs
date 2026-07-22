using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Event_boss_font : MonoBehaviour
{
    public Sprite sprite;
    protected SpriteRenderer spriteRenderer;
    private int rank;
    public float _time;
    // Start is called before the first frame update
    void Start()
    {
        spriteRenderer = transform.GetComponent<SpriteRenderer>();
        spriteRenderer.sprite = sprite;
        spriteRenderer.color = new Color(1,1,1,0);
    }

    // Update is called once per frame
    void Update()
    {
        switch(rank)
        {
            case 0:
                if (spriteRenderer.color.a < 1)
                    spriteRenderer.color += new Color(0, 0, 0, 2 * Time.deltaTime);
                else
                {
                    spriteRenderer.color = Color.white;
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
                if (spriteRenderer.color.a > 0)
                    spriteRenderer.color -= new Color(0, 0, 0, 2 * Time.deltaTime);
                else
                    Destroy(gameObject);
                break;
        }
    }
}

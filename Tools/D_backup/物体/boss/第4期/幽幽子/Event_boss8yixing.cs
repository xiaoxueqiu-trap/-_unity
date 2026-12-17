using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Event_boss8yixing : MonoBehaviour
{
    private Rigidbody2D rb;
    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.velocity = new Vector3(-10, 0);
    }

    // Update is called once per frame
    void Update()
    {
        if (transform.position.x <= 0)
            Destroy(gameObject);
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("zombieparent"))
        {
            var component = collision.GetComponent<zombie_normal>();
            if (component != null)
                if (component.yinxing <= 0)
                {
                    component.yinxing = 7;
                }
        }
    }
}
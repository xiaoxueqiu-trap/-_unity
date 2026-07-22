using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Event_cardshadow : MonoBehaviour
{
    // Start is called before the first frame update

    // Update is called once per frame
    void Update()
    {
        if(global.process == 2)
        {
            Destroy(gameObject);
        }
    }
}

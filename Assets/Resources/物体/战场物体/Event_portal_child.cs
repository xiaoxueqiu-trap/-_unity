using Spine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Event_portal_child : MonoBehaviour
{
    private GameObject fang_part;
    private GameObject yuan_part;
    private Animator animator;
    private void Awake()
    {
        animator = transform.GetComponent<Animator>();
        fang_part = transform.GetChild(0).gameObject;
        yuan_part = transform.GetChild(1).gameObject;
        fang_part.SetActive(false);
        yuan_part.SetActive(false);
    }
    // Start is called before the first frame update
    public void change_animation(int count)
    {
        switch (count)
        {
            case 0:
                if(yuan_part)
                    Destroy(yuan_part);
                fang_part.SetActive(true);
                animator.Play("·½idle");
                break;
            case 1:
                if (fang_part)
                    Destroy(fang_part);
                yuan_part.SetActive(true);
                animator.Play("Ô²idle");
                break;
        }
    }
}

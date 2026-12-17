using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

public class Event_main_menu_choose2 : MonoBehaviour
{
    private TMP_Text playername;

    // Start is called before the first frame update
    void Start()
    {
        playername = transform.Find("name_text").GetComponent<TextMeshPro>();
        playername.text = SaveLoad.Player_Name;
    }

    public void change_name(string _name)
    {
        SaveLoad.Player_Name = _name;
        playername.text = _name;
    }
}

using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

public class Event_win__light : MonoBehaviour
{
    private Transform[] _light;
    private Transform background;

    private float[] new_angle;
    private float[] d_angle;
    public float main_rotation;

    private Color _color;
    private Color final_color;
    private Renderer[] _renderer;
    private MaterialPropertyBlock[] _propBlock;
    // Start is called before the first frame update
    private void Awake()
    {
        _light = new Transform[] { transform.GetChild(1) , transform.GetChild(2) , transform.GetChild(3) , transform.GetChild(4) , transform.GetChild(5) };
        background = transform.GetChild(0);
        new_angle = new float[] { 0,UnityEngine.Random.Range(-10, 10), UnityEngine.Random.Range(170, 190) , UnityEngine.Random.Range(80, 100) , UnityEngine.Random.Range(-100, -80) };
        d_angle = new float[] { main_rotation, UnityEngine.Random.Range(main_rotation - 2, main_rotation + 2), UnityEngine.Random.Range(main_rotation - 2, main_rotation + 2), UnityEngine.Random.Range(main_rotation - 2, main_rotation + 2), UnityEngine.Random.Range(main_rotation - 2, main_rotation + 2) };
        _color = new Color(1, 1, 1, 1f);

        _renderer = new Renderer[] { _light[0].GetChild(0).GetComponent<Renderer>(), _light[0].GetChild(1).GetComponent<Renderer>(), _light[0].GetChild(2).GetComponent<Renderer>(), _light[0].GetChild(3).GetComponent<Renderer>(), _light[1].GetComponent<Renderer>(), _light[2].GetComponent<Renderer>(), _light[3].GetComponent<Renderer>(), _light[4].GetComponent<Renderer>() };
        _propBlock = new MaterialPropertyBlock[] { new MaterialPropertyBlock(), new MaterialPropertyBlock(), new MaterialPropertyBlock(), new MaterialPropertyBlock(), new MaterialPropertyBlock(), new MaterialPropertyBlock(), new MaterialPropertyBlock(), new MaterialPropertyBlock() };
    }

    // Update is called once per frame
    void Update()
    {
        transform.localScale += new Vector3(4, 4, 0) * Time.deltaTime;
        for (int i = 0; i < _light.Length; i++)
        {
            new_angle[i] -= d_angle[i] * Time.deltaTime;
            _light[i].transform.rotation = Quaternion.Euler(new Vector3(0, 0, new_angle[i]));
        }

        if (background != null) 
        {
            if (background.GetComponent<SpriteRenderer>().color.a > 0)
                background.GetComponent<SpriteRenderer>().color -= new Color(0, 0, 0, 1) * Time.deltaTime;
            else
                Destroy(background.gameObject);
        }
        if (_color.a > 0)
        {
            var d_co = new Color(0, 0, 0, 0.25f);
            _color -= d_co * Time.deltaTime;
            final_color = new Color(_color.r, _color.g, _color.b, Mathf.Min(_color.a,0.35f));
        }
        else
            Destroy(gameObject);

        for (int i = 0; i < _renderer.Length; i++)
        {
            // 获取当前属性块
            _renderer[i].GetPropertyBlock(_propBlock[i]);
            // 设置强度值
            _propBlock[i].SetColor("_Color", final_color);
            // 应用修改
            _renderer[i].SetPropertyBlock(_propBlock[i]);
        }
    }
}

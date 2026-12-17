using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Event_anjianchangjian : MonoBehaviour
{
    public List<Zombie_data> data = new List<Zombie_data>();
    // Start is called before the first frame update

    // Update is called once per frame
    void Update()
    {
        if (global.process == 6)
        {
            var _grass_x = UnityEngine.Random.Range(10.7f, 11.2f);
            var grass_pos = grass_script.scr_grass(_grass_x, 0, false);
            switch (Input.inputString) // 用 inputString 可以获取当前帧按下的字符
            {
                case "q":
                    p_and_z_script.scr_zombie_create(data[0], null, grass_pos.x, UnityEngine.Random.Range(1, global.fight_data.行数 + 1));
                    break;
                case "w":
                    p_and_z_script.scr_zombie_create(data[1], null, grass_pos.x, UnityEngine.Random.Range(1, global.fight_data.行数 + 1));
                    break;
                case "e":
                    p_and_z_script.scr_zombie_create(data[2], null, grass_pos.x, UnityEngine.Random.Range(1, global.fight_data.行数 + 1));
                    break;
                case "r":
                    p_and_z_script.scr_zombie_create(data[3], null, grass_pos.x, UnityEngine.Random.Range(1, global.fight_data.行数 + 1));
                    break;
                case "t":
                    p_and_z_script.scr_zombie_create(data[4], null, grass_pos.x, UnityEngine.Random.Range(1, global.fight_data.行数 + 1));
                    break;
                case "y":
                    p_and_z_script.scr_zombie_create(data[5], null, grass_pos.x, UnityEngine.Random.Range(1, global.fight_data.行数 + 1));
                    break;
                case "u":
                    p_and_z_script.scr_zombie_create(data[6], null, grass_pos.x, UnityEngine.Random.Range(1, global.fight_data.行数 + 1));
                    break;
                case "i":
                    p_and_z_script.scr_zombie_create(data[7], null, grass_pos.x, UnityEngine.Random.Range(1, global.fight_data.行数 + 1));
                    break;
                case "o":
                    p_and_z_script.scr_zombie_create(data[8], null, grass_pos.x, UnityEngine.Random.Range(1, global.fight_data.行数 + 1));
                    break;
                case "p":
                    p_and_z_script.scr_zombie_create(data[9], null, grass_pos.x, UnityEngine.Random.Range(1, global.fight_data.行数 + 1));
                    break;
                case "a":
                    p_and_z_script.scr_zombie_create(data[10], null, grass_pos.x, UnityEngine.Random.Range(1, global.fight_data.行数 + 1));
                    break;
                case "s":
                    p_and_z_script.scr_zombie_create(data[11], null, grass_pos.x, UnityEngine.Random.Range(1, global.fight_data.行数 + 1));
                    break;
                case "d":
                    p_and_z_script.scr_zombie_create(data[12], null, grass_pos.x, UnityEngine.Random.Range(1, global.fight_data.行数 + 1));
                    break;
                case "f":
                    p_and_z_script.scr_zombie_create(data[13], null, grass_pos.x, UnityEngine.Random.Range(1, global.fight_data.行数 + 1));
                    break;
                case "g":
                    p_and_z_script.scr_zombie_create(data[14], null, grass_pos.x, UnityEngine.Random.Range(1, global.fight_data.行数 + 1));
                    break;
                case "h":
                    p_and_z_script.scr_zombie_create(data[15], null, grass_pos.x, UnityEngine.Random.Range(1, global.fight_data.行数 + 1));
                    break;
                case "j":
                    p_and_z_script.scr_zombie_create(data[16], null, grass_pos.x, UnityEngine.Random.Range(1, global.fight_data.行数 + 1));
                    break;
                case "k":
                    p_and_z_script.scr_zombie_create(data[17], null, grass_pos.x, UnityEngine.Random.Range(1, global.fight_data.行数 + 1));
                    break;
                case "l":
                    global.无限阳光 = !global.无限阳光;
                    break;
                case "z":
                    global.无冷却 = !global.无冷却;
                    break;
                case "x":
                    global.no_zombie_create = !global.no_zombie_create;
                    break;
            }
        }
    }
}

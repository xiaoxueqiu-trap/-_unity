using UnityEngine;

//运行时创建物体 / 场景挂载物体的统一初始化基类。
//初始化逻辑写在 On_Start_Init()，入口统一是 Start_Init()（幂等）。
//刻意不用 Unity 的 Start：Start 要等到下一帧才执行，而这里要求"创建 -> 赋值 -> 初始化"同一帧完成。
//- 运行时：创建者在赋值完字段后调用 Start_Init()
//- 场景挂载：由 obj_terrain 在 Start 里批量处理（激活的立即初始化，未激活的等第一次启用时初始化）
public class UnitScript : MonoBehaviour
{
    private bool start_inited;
    //创建时的第一次 OnEnable 不初始化（那时字段还没赋值），之后再启用才初始化
    private bool skip_first_enable = true;

    public void Start_Init()
    {
        if (start_inited)
            return;
        start_inited = true;
        On_Start_Init();
    }

    //由 obj_terrain 调用：场景里挂着的物体
    //激活的立即初始化；未激活的不初始化，等它第一次被启用时由 OnEnable 初始化
    public void mark_scene_object()
    {
        skip_first_enable = false;
        if (gameObject.activeInHierarchy)
            Start_Init();
    }

    protected virtual void OnEnable()
    {
        if (skip_first_enable)
        {
            skip_first_enable = false;
            return;
        }

        Start_Init();
    }

    protected virtual void On_Start_Init()
    {
    }
}

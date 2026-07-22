using UnityEngine;

public class DestroyOnExit : StateMachineBehaviour
{
    private bool destroyed = false;

    public override void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        if (!destroyed && stateInfo.normalizedTime >= 1.0f)
        {
            destroyed = true;
            Destroy(animator.gameObject);
        }
    }
}

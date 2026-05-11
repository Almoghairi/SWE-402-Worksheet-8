using UnityEngine;

public class AnimatorInputDriver : MonoBehaviour
{
    public Animator targetAnimator;
    public string boolParameter = "Excited";
    public string triggerParameter = "Burst";

    private void Update()
    {
        if (targetAnimator == null)
        {
            return;
        }

        targetAnimator.SetBool(boolParameter, Input.GetKey(KeyCode.Space));
        if (Input.GetKeyDown(KeyCode.Return))
        {
            targetAnimator.SetTrigger(triggerParameter);
        }
    }
}

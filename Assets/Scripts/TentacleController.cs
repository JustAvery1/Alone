using UnityEngine;

public class TentacleController : MonoBehaviour
{
    [SerializeField] private Animator animator;

    private bool isRetreating = false;

    public void StartThrashing()
    {
        if (isRetreating) return;

        animator.SetBool("IsThrashing", true);
    }

    public void StopThrashing()
    {
        animator.SetBool("IsThrashing", false);
    }

    public void Slam()
    {
        if (isRetreating) return;

        animator.SetTrigger("Slam");
    }

    public void Retreat()
    {
        if (isRetreating) return;

        isRetreating = true;

        animator.SetBool("IsThrashing", false);
        animator.ResetTrigger("Slam");
        animator.SetTrigger("Retreat");
    }
}
using UnityEngine;

public class NejikoAnimator : MonoBehaviour
{
    private Animator nejikoAnimator;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        nejikoAnimator = this.GetComponent<Animator>();
    }

    public void RunStatAnimation()
    {
        nejikoAnimator.SetBool("run", true);
    }
    public void RunStopAnimation()
    {
        nejikoAnimator.SetBool("run", false);
    }

}

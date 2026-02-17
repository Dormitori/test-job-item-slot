using UnityEngine;

public class ChestAnimation : MonoBehaviour
{
    [SerializeField] private Animator lowerAnimator;
    [SerializeField] private Animator upperAnimator;

    public void PlayOpen()
    {
        lowerAnimator.Play("Open");
        upperAnimator.Play("Open");
    }
}
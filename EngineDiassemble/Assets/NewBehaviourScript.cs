using System.Collections;
using UnityEngine;

public class NewBehaviourScript : MonoBehaviour
{
  public Animator animator;

    public void DoorOpend()
    {
       
        animator.SetBool("DoorOpen", true);
        animator.SetBool("DoorClose", false);

        StartCoroutine(DoorClose());
    }

    private IEnumerator DoorClose()
    {
        yield return new WaitForSeconds(5f);
        animator.SetBool("DoorOpen", false);
        animator.SetBool("DoorClose", true);
    }
}

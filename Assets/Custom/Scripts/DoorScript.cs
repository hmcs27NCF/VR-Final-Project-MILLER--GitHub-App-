using UnityEngine;

public class DoorScript : MonoBehaviour
{
    private Animator doorAnimator;

    // Animation knowledge from the Unity ISP + docs.
    // For animation states specifically (used in SetTrigger() and transitions): https://docs.unity3d.com/6000.4/Documentation/Manual/class-State.html

    void Start()
    {
        doorAnimator = GetComponent<Animator>();
    }

    public void OpenDoor()
    {
        doorAnimator.SetTrigger("Open");
    }
}

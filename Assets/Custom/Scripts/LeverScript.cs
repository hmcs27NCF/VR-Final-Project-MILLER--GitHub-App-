using UnityEngine;

public class LeverScript : MonoBehaviour
{
    private Animator leverAnimator;
    [SerializeField] private DoorScript doorScript;

    // Thank you Izzy for teaching me about SerializeField!

    void Start()
    {
        leverAnimator = GetComponent<Animator>();
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Rock"))
        {
            leverAnimator.SetTrigger("RockHit");
            doorScript.OpenDoor();
        }
    }
}

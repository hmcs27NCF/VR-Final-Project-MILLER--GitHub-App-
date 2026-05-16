using UnityEngine;

public class TriggerScript : MonoBehaviour
{
    [SerializeField] private GameObject canvasObject;

    // OnTriggerEnter from my Zen Garden project, used to set up the pop-up canvases.

    private void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("Player"))
        {
            canvasObject.SetActive(true);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            canvasObject.SetActive(false);
        }
    }
}

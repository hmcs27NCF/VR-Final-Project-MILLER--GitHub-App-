using UnityEngine;
using System.Collections;

public class ReturnScript : MonoBehaviour
{

    // From Unity documentation: MovePosition
    // https://docs.unity3d.com/6000.4/Documentation/ScriptReference/Rigidbody.MovePosition.html

    IEnumerator TeleportRock()
    {
        yield return new WaitForSeconds(2f);
        GetComponent<Rigidbody>().MovePosition(new Vector3(456.08f, -3.05f, 397.32f));
    }

    public void ReturnRock()
    {
        StartCoroutine(TeleportRock());
    }
    
    // Suggested by Andrew
    public void ReturnSword()
    {
        GetComponent<Rigidbody>().isKinematic = true;
        GetComponent<Rigidbody>().MovePosition(new Vector3(2.757f, 0.802f, 1.199f));
        GetComponent<Rigidbody>().isKinematic = false;
    }
}

using UnityEngine;
using System.Collections;

public class SpawnScript : MonoBehaviour
{
    /** 
     * Source: https://www.youtube.com/watch?v=pQajI2xHe5U "How to Spawn Enemies in Unity"
     * I learned how to use Instantiate() and some geometric functions.
     * 
     * Can spawn up to 5 enemies total every 2 seconds.
     */

    [SerializeField] private GameObject Slime;
    private int maxEnemies = 5;
    private float interval = 2f;

    IEnumerator SpawnSlime()
    {
        for(int i = 0; i < maxEnemies; i++)
        {
            yield return new WaitForSeconds(interval);
            Instantiate(Slime, (Vector3)gameObject.transform.position, Quaternion.identity);
        }

    }

    void Start()
    {
        StartCoroutine(SpawnSlime());
    }
}

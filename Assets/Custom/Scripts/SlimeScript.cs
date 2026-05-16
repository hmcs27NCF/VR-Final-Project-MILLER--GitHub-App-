using UnityEngine;
using UnityEngine.Events;
using System.Collections.Generic;
using System.Collections;

// Tracking the player and Navmesh code from my Zen Garden project. I tried to find the tutorial I used for it, but couldn't find it for the life of me.

public class MovementController : MonoBehaviour
{
    /**
     * Player object to track, audio object to get the SoundController from
     */

    private GameObject player;
    private GameObject audio;
    private Transform target;

    /**
     * References to the ScoreController, SoundController and NavMeshAgent scripts
     */

    private ScoreController scc;
    private SoundController soc;
    private UnityEngine.AI.NavMeshAgent meshAgent;
        
    /**
     * healthPoints: amount of times an enemy can be hit
     * canDamage: whether or not the enemy can be damaged (invincibility)
     */

    private int healthPoints = 2;
    private bool canDamage = true;

    // Subtract health points from the enemy, then wait half a second before enabling the enemy to take damage again.
    IEnumerator DealDamage()
    {
        healthPoints -= 1;
        soc.playOofSound();
        yield return new WaitForSeconds(0.5f);
        canDamage = true;
        
    }

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
        target = player.transform;
        audio = GameObject.FindGameObjectWithTag("Audio");

        scc = player.GetComponent<ScoreController>();
        soc = audio.GetComponent<SoundController>();

        meshAgent = GetComponent<UnityEngine.AI.NavMeshAgent>();
        meshAgent.SetDestination(target.transform.position);
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Sword") && canDamage)
        {
            canDamage = false;
            StartCoroutine(DealDamage());
        }
    }

    // Destroy the slime when its health points reach 0 and increment the ScoreController's slimesSmushed variable
    void Update()
    {
        meshAgent.SetDestination(target.transform.position);

        if(healthPoints <= 0) {
            scc.setSlimesSmushed(scc.getSlimesSmushed() + 1);
            Destroy(gameObject);
        }
    }
}

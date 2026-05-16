using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;

// Scene changing scripts + Unity event knowledge from the Zen Garden. Used SerializeField as a way to get the scene I wanted.

public class SceneChange : MonoBehaviour
{
    [SerializeField] private string sceneName;

    IEnumerator WaitToChange()
    {
        yield return new WaitForSeconds(2f);
        ChangeScene();
    }

    public void ChangeScene()
    {
        if(sceneName != null)
        {
            SceneManager.LoadScene(sceneName);
        }
        else
        {
            Debug.Log("No scene selected.");
        }
    }

    public void TrophyChange()
    {
        StartCoroutine(WaitToChange());
    }
}


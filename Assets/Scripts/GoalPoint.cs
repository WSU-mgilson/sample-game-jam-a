using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GoalPoint : MonoBehaviour
{
    public List<string> scenes = new();
    void OnTriggerEnter2D(Collider2D collision)
    {
        // Get the name of the current scene and find where it is in our list
        var activeSceneName = SceneManager.GetActiveScene().name;
        var nextSceneIndex = (scenes.IndexOf(activeSceneName) + 1) % scenes.Count;

        // Get the name of the next scene in the list after the active one and load it
        var nextSceneName = scenes[nextSceneIndex];
        SceneManager.LoadScene(nextSceneName, LoadSceneMode.Single);
    }
}

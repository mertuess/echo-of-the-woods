using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelChangeTrigger : MonoBehaviour
{
    [SerializeField] private bool useID = true;
    [SerializeField] private string levelName;
    [SerializeField] private int levelID;

    private void Start()
    {
        Destroy(transform.GetChild(0).gameObject);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;
        if (useID)
            SceneManager.LoadScene(levelID);
        else
            SceneManager.LoadScene(levelName);
    }
}
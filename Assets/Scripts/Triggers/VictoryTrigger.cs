using UnityEngine;
using UnityEngine.SceneManagement;

public class VictoryTrigger : MonoBehaviour
{
    private bool hasTriggered = false;

    private void OnTriggerEnter(Collider other)
    {
        if (!hasTriggered && other.CompareTag("Player"))
        {
            hasTriggered = true;
            Invoke(nameof(LoadEndScreen), 3f); // Wait 3 seconds for the sound
        }
    }

    private void LoadEndScreen()
    {
        SceneController.instance.LoadLevel("EndScreen");
    }
}
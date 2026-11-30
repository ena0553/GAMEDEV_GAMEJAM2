using UnityEngine;

public class FallingThwompTrigger : MonoBehaviour
{
    private bool triggered = false;
    private void OnCollisionEnter(Collision collision)
    {
        if (!triggered && collision.gameObject.CompareTag("Player"))
        {
            triggered = true;
            Invoke(nameof(Restart), 5f);
            
        }
    }

    private void Restart()
    {
        EventManager.RestartMainScene();
    }
}

using UnityEngine;

public class ThwompFallingTrigger : MonoBehaviour
{

    private bool triggered = false;
    private void OnCollisionEnter(Collision collision)
    {
        if (!triggered && collision.gameObject.CompareTag("Player"))
        {
            triggered = true;
            Invoke(nameof(Restart), 3f);
            
        }
    }

    private void Restart()
    {
        EventManager.RestartMainScene();
    }
}

using UnityEngine;

public class ThwompFallingTrigger : MonoBehaviour
{
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            EventManager.RestartMainScene();
        }
    }
}

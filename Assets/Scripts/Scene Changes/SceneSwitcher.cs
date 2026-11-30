using UnityEngine;

public class SceneSwitcher : MonoBehaviour
{
    public static SceneSwitcher instance;

    private void Awake()
    {
        Transform parentTransform = transform.parent;

        if (instance == null)
        {
            instance = this;
            transform.SetParent(null); // Ensure it is a root object
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }

        if (parentTransform != null && parentTransform.childCount == 0)
        {
            Destroy(parentTransform.gameObject);
        }
    }

    private void OnEnable()
    {
        EventManager.LoadSceneEvent += SwitchToLevel;
    }

    private void OnDisable()
    {
        EventManager.LoadSceneEvent -= SwitchToLevel;
    }

    private void SwitchToLevel(string targetScene)
    {
        SceneController.instance.LoadLevel(targetScene);
    }
}

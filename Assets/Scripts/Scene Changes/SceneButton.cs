using UnityEngine;

public class SceneButton : MonoBehaviour
{
    public void GoToScene(string sceneName)
    {
        SceneSwitcher.instance.SwitchToLevel(sceneName);
    }

}

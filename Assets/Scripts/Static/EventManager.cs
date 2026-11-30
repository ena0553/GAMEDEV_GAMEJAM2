using UnityEngine.Events;

public static class EventManager
{
    public static event UnityAction VictoryEvent;
    public static event UnityAction GameOverEvent;
    public static event UnityAction<string> LoadSceneEvent;
    public static event UnityAction PersonKilledEvent;

    public static void TriggerVictoryEvent()
    {
        VictoryEvent?.Invoke();
    }

    public static void TriggerGameOverEvent()
    {
        GameOverEvent?.Invoke();
    }

    public static void TriggerLoadSceneEvent(string sceneName)
    {
        LoadSceneEvent?.Invoke(sceneName);
    }

    public static void RestartMainScene()
    {
        TriggerLoadSceneEvent("MainScene");
    }

    public static void TriggerPersonKilledEvent()
    {
        PersonKilledEvent?.Invoke();
    }
}
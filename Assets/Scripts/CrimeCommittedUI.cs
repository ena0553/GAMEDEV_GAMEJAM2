using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CrimeCommittedUI : MonoBehaviour
{
    private TextMeshProUGUI text;
    [SerializeField] private Image background;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        text = GetComponent<TextMeshProUGUI>();
    }

    void OnEnable()
    {
        EventManager.PersonKilledEvent += EnableText;
    }

    void OnDisable()
    {
        EventManager.PersonKilledEvent -= EnableText;
    }

    private void EnableText()
    {
        text.enabled = true;
        background.enabled = true;
    }
}

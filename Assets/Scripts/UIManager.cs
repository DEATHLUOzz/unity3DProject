using UnityEngine;
using TMPro;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance;
    public TextMeshProUGUI promptText;

    void Awake()
    {
        Instance = this;
        if (promptText != null)
            promptText.gameObject.SetActive(false);
    }

    public static void ShowPrompt(string message)
    {
        if (Instance != null && Instance.promptText != null)
        {
            Instance.promptText.gameObject.SetActive(true);
            Instance.promptText.text = message;
        }
    }

    public static void HidePrompt()
    {
        if (Instance != null && Instance.promptText != null)
            Instance.promptText.gameObject.SetActive(false);
    }
}

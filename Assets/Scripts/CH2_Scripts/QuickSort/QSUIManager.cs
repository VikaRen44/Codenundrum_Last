using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class QSUIManager : MonoBehaviour
{
    public DialogueManager dialogueManager;

    [Header("First Choice")]
    public GameObject choiceAButton;
    public GameObject choiceBButton;

    [Header("Proceed Panel")]
    public GameObject proceedPanel;

    public GameObject continueButton;

    private bool firstChoicesShown = false;
    private bool waitingForProceed = false;
    private bool proceedPanelShown = false;

    void Start()
    {
        // Hide UI at start
        if (choiceAButton != null) choiceAButton.SetActive(false);
        if (choiceBButton != null) choiceBButton.SetActive(false);
        if (proceedPanel != null) proceedPanel.SetActive(false);
        if (continueButton != null) continueButton.SetActive(true);

        // Intro reflection dialogue
        DialogueLine[] reflectionLines =
        {
            new DialogueLine("Mouse", "Mouse_Neutral",
                "Looks like she managed to get through organizing those props."),

            new DialogueLine("Mouse", "Mouse_Excited",
                "That should help her stay focused for the audition.")
        };

        if (dialogueManager != null)
        {
            dialogueManager.StartDialogue(reflectionLines);
        }
        else
        {
            Debug.LogError("QSUIManager: DialogueManager is not assigned.");
        }
    }

    void Update()
    {
        if (dialogueManager == null || dialogueManager.dialogueText == null)
            return;

        string currentText = dialogueManager.dialogueText.text;

        // Trigger first choices after the last intro line
        if (!firstChoicesShown && currentText.Contains("That should help her stay focused for the audition."))
        {
            firstChoicesShown = true;

            if (continueButton != null)
                continueButton.SetActive(false);

            if (choiceAButton != null)
                choiceAButton.SetActive(true);

            if (choiceBButton != null)
                choiceBButton.SetActive(true);

            Debug.Log("QSUIManager: First choice buttons shown.");
        }

        // Detect the final dialogue line from either branch
        if (!waitingForProceed)
        {
            if (currentText.Contains("She looks a little more confident now.") ||
                currentText.Contains("Let's see how things turn out for her."))
            {
                waitingForProceed = true;
                Debug.Log("QSUIManager: Final branch line detected. Waiting for E to show proceed panel.");
            }
        }

        // First E press = show proceed panel
        if (waitingForProceed && Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
        {
            ShowProceedPanel();
        }
        // Optional safety: second E press = go directly to next scene
        else if (proceedPanelShown && Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
        {
            Debug.Log("QSUIManager: E pressed again, proceeding directly to next scene.");
            GoToNextScene();
        }
    }

    void ShowProceedPanel()
    {
        if (proceedPanel != null)
        {
            proceedPanel.SetActive(true);
            Debug.Log("QSUIManager: Proceed panel shown.");
        }
        else
        {
            Debug.LogWarning("QSUIManager: Proceed panel is not assigned.");
        }

        waitingForProceed = false;
        proceedPanelShown = true;
    }

    // Proceed button → Next scene
    public void GoToNextScene()
    {
        Debug.Log("QSUIManager: Attempting to load scene 07_Ending");

        if (Application.CanStreamedLevelBeLoaded("07_Ending"))
        {
            SceneManager.LoadScene("07_Ending");
        }
        else
        {
            Debug.LogError("QSUIManager: Scene '07_Ending' is not in Build Settings or the name is incorrect.");
        }
    }

    // Replay button → reload current scene
    public void ReplayScene()
    {
        Scene currentScene = SceneManager.GetActiveScene();
        Debug.Log("QSUIManager: Reloading current scene: " + currentScene.name);
        SceneManager.LoadScene(currentScene.name);
    }
}
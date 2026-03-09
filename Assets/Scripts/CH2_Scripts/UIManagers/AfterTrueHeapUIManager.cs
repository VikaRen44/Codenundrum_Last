using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class AfterTrueHeapManager : MonoBehaviour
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

    void Start()
    {
        // Hide UI at start
        choiceAButton.SetActive(false);
        choiceBButton.SetActive(false);

        if (proceedPanel != null)
            proceedPanel.SetActive(false);

        // Intro reflection dialogue
        DialogueLine[] reflectionLines =
        {
            new DialogueLine("Mouse", "Mouse_Neutral",
                "She looks locked in right now."),

            new DialogueLine("Mouse", "Mouse_Sad",
                "She must be feeling very nervous on the sudden role that was pitched to her.")
        };

        dialogueManager.StartDialogue(reflectionLines);
    }

    void Update()
    {
        if (dialogueManager == null) return;

        string currentText = dialogueManager.dialogueText.text;

        // Trigger first choices after the last intro line
        if (!firstChoicesShown && currentText.Contains("She must be feeling very nervous on the sudden role that was pitched to her."))
        {
            firstChoicesShown = true;

            continueButton.SetActive(false);

            choiceAButton.SetActive(true);
            choiceBButton.SetActive(true);
        }

        // Detect the final dialogue line from either branch
        if (!waitingForProceed)
        {
            if (currentText.Contains("It'll lift some of the nervousness she has right now.") ||
                currentText.Contains("Let's go organize the props next!"))
            {
                waitingForProceed = true;
            }
        }

        // Player presses E to show proceed panel
        if (waitingForProceed && Keyboard.current.eKey.wasPressedThisFrame)
        {
            ShowProceedPanel();
        }
    }

    void ShowProceedPanel()
    {
        if (proceedPanel != null)
            proceedPanel.SetActive(true);

        waitingForProceed = false;
    }

    // Proceed button → QuickSort scene
    public void GoToQuickSort()
    {
        SceneManager.LoadScene("06_QuickSort");
    }

    // Replay button → reload current scene
    public void ReplayScene()
    {
        Scene currentScene = SceneManager.GetActiveScene();
        SceneManager.LoadScene(currentScene.name);
    }
}
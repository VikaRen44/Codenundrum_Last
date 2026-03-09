using UnityEngine;
using UnityEngine.SceneManagement;

public class BranchChoice_AfterQuickSort : MonoBehaviour
{
    [Header("References")]
    public DialogueManager dialogueManager;
    public QSUIManager qsuiManager;

    [Header("Branch Dialogue")]
    public DialogueLine[] choiceADialogue;
    public DialogueLine[] choiceBDialogue;

    [Header("Buttons")]
    public GameObject choiceAButton;
    public GameObject choiceBButton;

    [Header("Optional Scene Loading")]
    public bool loadSceneAfterChoice = false;
    public string sceneForChoiceA;
    public string sceneForChoiceB;

    private void Start()
    {
        if (StoryFlags.instance == null)
        {
            Debug.LogWarning("StoryFlags missing - test mode.");
        }
    }

    public void ChooseA()
    {
        if (choiceAButton != null)
            choiceAButton.SetActive(false);

        if (choiceBButton != null)
            choiceBButton.SetActive(false);

        if (loadSceneAfterChoice)
        {
            if (!string.IsNullOrWhiteSpace(sceneForChoiceA))
                SceneManager.LoadScene(sceneForChoiceA);
            else
                Debug.LogError("BranchChoice_AfterQuickSort: sceneForChoiceA is empty.");

            return;
        }

        if (StoryFlags.instance != null)
            StoryFlags.instance.currentRoute = Route.Good;

        if (dialogueManager == null)
        {
            Debug.LogError("BranchChoice_AfterQuickSort: DialogueManager is not assigned.");
            return;
        }

        dialogueManager.enabled = true;
        dialogueManager.StartDialogue(choiceADialogue, OnBranchDialogueFinished);
    }

    public void ChooseB()
    {
        if (choiceAButton != null)
            choiceAButton.SetActive(false);

        if (choiceBButton != null)
            choiceBButton.SetActive(false);

        if (loadSceneAfterChoice)
        {
            if (!string.IsNullOrWhiteSpace(sceneForChoiceB))
                SceneManager.LoadScene(sceneForChoiceB);
            else
                Debug.LogError("BranchChoice_AfterQuickSort: sceneForChoiceB is empty.");

            return;
        }

        if (StoryFlags.instance != null)
            StoryFlags.instance.currentRoute = Route.Bad;

        if (dialogueManager == null)
        {
            Debug.LogError("BranchChoice_AfterQuickSort: DialogueManager is not assigned.");
            return;
        }

        dialogueManager.enabled = true;
        dialogueManager.StartDialogue(choiceBDialogue, OnBranchDialogueFinished);
    }

    private void OnBranchDialogueFinished()
    {
        if (qsuiManager != null)
        {
            qsuiManager.NotifyBranchDialogueFinished();
        }
        else
        {
            Debug.LogWarning("BranchChoice_AfterQuickSort: QSUIManager is not assigned.");
        }
    }
}
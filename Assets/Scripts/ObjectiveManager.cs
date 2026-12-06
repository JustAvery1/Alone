using UnityEngine;
using UnityEngine.Events;
using TMPro;

public class ObjectiveManager : MonoBehaviour
{
    public static ObjectiveManager Instance;

    [Header("Objectives")]
    public Objective[] objectives;

    [Header("Audio")]
    [SerializeField] private AudioSource objectiveAudio;

    [Header("UI")]
    public TMP_Text objectiveTitle;
    public TMP_Text objectiveDescription;
    public TMP_Text objectiveProgress;

    [Header("Events")]
    public UnityEvent onAllObjectivesCompleted;

    private int currentIndex = 0;
    private bool objectivesStarted = false;

    [Header("Developer Cheats")]
    public bool enableCheats = true;
    public KeyCode skipObjectiveKey = KeyCode.F8;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    void Start()
    {
        objectiveTitle.text = "";
        objectiveDescription.text = "";
        objectiveProgress.text = "";
    }

    void Update()
    {
        if (!enableCheats || Time.timeScale == 0f)
            return;

        if (Input.GetKeyDown(skipObjectiveKey))
        {
            SkipObjective();
        }
    }

    public void SkipObjective()
    {
        if (!objectivesStarted)
        {
            StartObjectives();
            return;
        }

        if (currentIndex >= objectives.Length)
            return;

        CompleteObjective();
    }

    public void StartObjectives()
    {
        if (objectivesStarted)
            return;

        objectivesStarted = true;
        UpdateUI();
    }

    public Objective GetCurrentObjective()
    {
        if (currentIndex >= objectives.Length)
            return null;

        return objectives[currentIndex];
    }

    public bool AddProgress(string objectiveID, int amount = 1)
    {
        if (!objectivesStarted)
            return false;

        Objective objective = GetCurrentObjective();

        if (objective == null)
            return false;

        if (objective.objectiveID != objectiveID || amount <= 0)
            return false;

        objective.currentAmount += amount;

        if (objective.currentAmount >= objective.requiredAmount)
        {
            CompleteObjective();
        }
        else
        {
            UpdateUI();
        }

        return true;
    }

    private void CompleteObjective()
    {
        Objective completedObjective = GetCurrentObjective();

        if (objectiveAudio != null && objectiveAudio.clip != null)
        {
            objectiveAudio.PlayOneShot(objectiveAudio.clip);
        }

        currentIndex++;

        UpdateUI();

        completedObjective?.onObjectiveCompleted?.Invoke();

        if (currentIndex >= objectives.Length)
        {
            onAllObjectivesCompleted?.Invoke();
        }
    }

    private void UpdateUI()
    {
        Objective objective = GetCurrentObjective();

        if (objective == null)
        {
            objectiveTitle.text = "All objectives completed";
            objectiveDescription.text = "";
            objectiveProgress.text = "";
            return;
        }

        objectiveTitle.text = objective.title;
        objectiveDescription.text = objective.description;

        if (objective.requiredAmount > 1)
        {
            objectiveProgress.text = "Progress: " + objective.currentAmount + "/" + objective.requiredAmount;
        }
        else
        {
            objectiveProgress.text = "";
        }
    }
}
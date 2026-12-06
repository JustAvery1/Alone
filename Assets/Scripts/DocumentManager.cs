using UnityEngine;
using TMPro;

public class DocumentManager : MonoBehaviour
{
    public static DocumentManager Instance;

    [Header("Documents")]
    public Document[] documents;

    [Header("UI")]
    public GameObject documentPanel;
    public TMP_Text documentTitle;
    public TMP_Text documentContent;

    [Header("Player UI")]
    public GameObject crosshair;

    [Header("Player")]
    public FirstPersonController playerController;

    private float previousTimeScale;
    private Document currentDocument;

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
        documentPanel.SetActive(false);
    }

    public Document GetDocument(string documentID)
    {
        foreach (Document document in documents)
        {
            if (document.documentID == documentID)
            {
                return document;
            }
        }

        return null;
    }

    public void OpenDocument(string documentID)
    {
        if (IsDocumentOpen())
            return;

        crosshair.SetActive(false);
        Document document = GetDocument(documentID);

        if (document == null)
            return;

        currentDocument = document;

        documentTitle.text = document.title;
        documentContent.text = document.content;

        documentPanel.SetActive(true);

        playerController.enabled = false;

        previousTimeScale = Time.timeScale;
        Time.timeScale = 0f;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void CloseDocument()
    {
        if (currentDocument == null)
            return;

        crosshair.SetActive(true);
        documentPanel.SetActive(false);

        Time.timeScale = previousTimeScale;
        playerController.enabled = true;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        if (!currentDocument.hasBeenRead)
        {
            if (!string.IsNullOrEmpty(currentDocument.objectiveID) && ObjectiveManager.Instance != null)
            {
                currentDocument.hasBeenRead = ObjectiveManager.Instance.AddProgress(currentDocument.objectiveID,currentDocument.progressAmount);
            }
            else if (string.IsNullOrEmpty(currentDocument.objectiveID))
            {
                currentDocument.hasBeenRead = true;
            }
        }

        currentDocument = null;
    }

    public bool IsDocumentOpen()
    {
        return documentPanel.activeSelf;
    }
}
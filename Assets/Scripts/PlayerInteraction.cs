using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PlayerInteraction : MonoBehaviour
{
    public Camera playerCamera;
    public float interactionDistance = 3f;

    [Header("UI")]
    public TMP_Text interactionPrompt;
    public GameObject interactionPanel;

    [Header("Hold Interaction UI")]
    public GameObject interactionProgressPanel;
    public Slider interactionProgressBar;
    public TMP_Text interactionProgressText;

    private HoldInteraction currentHoldInteraction;
    private float holdElapsedTime = 0f;


    void Update()
    {       
        interactionPrompt.text = "";
        interactionPanel.SetActive(false);

        if (DocumentManager.Instance != null && DocumentManager.Instance.IsDocumentOpen())
        {
            if (Input.GetKeyDown(KeyCode.E))
            {
                DocumentManager.Instance.CloseDocument();
            }
            return;
        }

        if (Time.timeScale == 0f)
        {
            CancelHoldInteraction();
            return;
        }

        Ray ray = new Ray(playerCamera.transform.position, playerCamera.transform.forward);

        if (Physics.Raycast(ray, out RaycastHit hit, interactionDistance, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
        {
            HoldInteraction holdInteraction = hit.collider.GetComponentInParent<HoldInteraction>();

            PowerSwitch powerSwitch = hit.collider.GetComponentInParent<PowerSwitch>();

            if (powerSwitch != null && powerSwitch.IsActivated())
            {
                interactionPrompt.text = "";
                interactionPanel.SetActive(false);
                CancelHoldInteraction();
                return;
            }

            if (holdInteraction != null)
            {
                if (!holdInteraction.IsCompleted())
                {
                    interactionPanel.SetActive(true);

                    interactionPrompt.text = holdInteraction.interactionPrompt;

                    HoldInteraction(holdInteraction);
                }
                else
                {
                    interactionPanel.SetActive(false);
                    CancelHoldInteraction();
                }

                return;
            }

            CancelHoldInteraction();

            InteractInterface interactable = hit.collider.GetComponentInParent<InteractInterface>();

            if (interactable != null)
            {
                MonoBehaviour component = interactable as MonoBehaviour;

                switch (component.gameObject.tag)
                {
                    case "Document":
                        interactionPrompt.text = "[ E ] Read document";
                        interactionPanel.SetActive(true);
                        break;
                    
                    case "Item":
                        interactionPrompt.text = "[ E ] Pick up item";
                        interactionPanel.SetActive(true);
                        break;

                    case "Generator":
                        interactionPrompt.text = "[ E ] Activate";
                        interactionPanel.SetActive(true);
                        break;

                    case "Ammo":
                        interactionPrompt.text = "[ E ] Pick up ammo";
                        interactionPanel.SetActive(true);
                        break;

                    default:
                        interactionPrompt.text = "[ E ] Interact";
                        interactionPanel.SetActive(true);
                        break;
                }
            }

            if (interactable != null && Input.GetKeyDown(KeyCode.E))
            {
                interactable.Interact();
                interactionPrompt.text = "";
                interactionPanel.SetActive(false);
            }
        }
        else
        {
            CancelHoldInteraction();
        }
    }

    private void HoldInteraction(HoldInteraction target)
    {
        if (target == null || target.IsCompleted())
        {
            CancelHoldInteraction();
            return;
        }

        if (currentHoldInteraction != target)
        {
            CancelHoldInteraction();
            currentHoldInteraction = target;
        }

        if (Input.GetKey(KeyCode.E))
        {
            interactionProgressPanel.SetActive(true);

            target.StartInteractionSound();

            holdElapsedTime += Time.deltaTime;

            float progress = Mathf.Clamp01(
                holdElapsedTime / target.interactionDuration
            );

            interactionProgressBar.value = progress;

            float remainingTime = Mathf.Max(
                target.interactionDuration - holdElapsedTime, 0f
            );

            interactionProgressText.text = target.progressMessage + "\n\n" + remainingTime.ToString("F1") + "s";

            if (progress >= 1f)
            {
                target.CompleteInteraction();
                CancelHoldInteraction();
            }
        }
        else
        {
            CancelHoldInteraction();
        }
    }

    private void CancelHoldInteraction()
    {
        if (currentHoldInteraction != null)
        {
            currentHoldInteraction.StopInteractionSound();
        }

        holdElapsedTime = 0f;
        currentHoldInteraction = null;

        if (interactionProgressBar != null)
            interactionProgressBar.value = 0f;

        if (interactionProgressPanel != null)
            interactionProgressPanel.SetActive(false);
    }

    private void OnDisable()
    {
        CancelHoldInteraction();
    }
}
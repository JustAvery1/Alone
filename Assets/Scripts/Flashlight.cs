using UnityEngine;

public class Flashlight : MonoBehaviour
{
    [SerializeField] private AudioSource objectiveAudio;
    public Light flashlightBeam;

    private bool isOn = false;

    void Awake()
    {
        flashlightBeam.enabled = false;
    }

    void Update()
    {
        if (Time.timeScale == 0f)
            return;

        if (Input.GetKeyDown(KeyCode.F))
        {
            if (HotbarManager.Instance.HasItem(0))
            {
                ToggleFlashlight();
            }
        }
    }

    public void ToggleFlashlight()
    {
        isOn = !isOn;
        flashlightBeam.enabled = isOn;

        if (objectiveAudio != null && objectiveAudio.clip != null)
        {
            objectiveAudio.PlayOneShot(objectiveAudio.clip);
        }
    }

    public void TurnOff()
    {
        isOn = false;
        flashlightBeam.enabled = false;

        if (objectiveAudio != null && objectiveAudio.clip != null)
        {
            objectiveAudio.PlayOneShot(objectiveAudio.clip);
        }
    }
}
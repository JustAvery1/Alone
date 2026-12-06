using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HotbarManager : MonoBehaviour
{
    public static HotbarManager Instance;

    public FirstPersonController playerController;
    public Flashlight flashlight;

    [Header("Items")]
    public GameObject[] items = new GameObject[3];

    [Header("UI")]
    public GameObject[] itemIcons = new GameObject[3];
    public Image[] hotbarSlots = new Image[3];

    public Color normalColor = Color.gray;
    public Color selectedColor = Color.white;

    [Header("Owned Items")]
    public bool[] ownedItems = new bool[3];

    [Header("Medkits")]
    public int medkitCount = 0;
    public int maxMedkits = 5;
    public TMP_Text medkitQuantity;

    [Header("Dropping Items")]
    public GameObject gunPickupPrefab;
    public GameObject flashlightPickupPrefab;
    public GameObject medkitPickupPrefab;
    public Transform player;
    public float dropDistance = 1.5f;

    private int currentIndex = -1;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        UnequipItem();

        for (int i = 0; i < itemIcons.Length; i++)
        {
            if (itemIcons[i] != null)
                itemIcons[i].SetActive(ownedItems[i]);
        }
    }

    void Update()
    {
        if (Time.timeScale == 0f)
            return;

        if (Input.GetKeyDown(KeyCode.Alpha1))
            EquipItem(0);

        if (Input.GetKeyDown(KeyCode.Alpha2))
            EquipItem(1);

        if (Input.GetKeyDown(KeyCode.Alpha3))
            EquipItem(2);

        if (Input.GetKeyDown(KeyCode.Q))
            UnequipItem();

        if (Input.GetKeyDown(KeyCode.X))
        {   
            if (currentIndex == 0)
            {
                DropFlashlight();
            }

            if (currentIndex == 1)
            {
                DropGun();
            }

            if (currentIndex == 2)
            {
                DropMedkit();
            }
        }
    }

    public void EquipItem(int index)
    {
        if (index < 0 || index >= items.Length)
            return;

        if (!ownedItems[index])
            return;

        UnequipItem();

        items[index].SetActive(true);
        currentIndex = index;

        UpdateSlotColors();
    }

    public void UnequipItem()
    {
        Debug.LogWarning(
        "UnequipItem called!\n" +
        System.Environment.StackTrace);

        foreach (GameObject item in items)
        {
            if (item != null)
                item.SetActive(false);
        }

        currentIndex = -1;
        UpdateSlotColors();
    }

    public bool AddItem(int index)
    {
        if (index < 0 || index >= items.Length)
            return false;

        if (index == 2)
        {
            if (medkitCount >= maxMedkits)
            {
                return false;
            }
            medkitCount++;
            UpdateMedkitUI();
        }
        else
        {
            if (ownedItems[index])
            return false;
        }

        ownedItems[index] = true;

        if (itemIcons[index] != null)
            itemIcons[index].SetActive(true);

        return true;
    }

    public void RemoveItem(int index)
    {
        if (index < 0 || index >= items.Length)
            return;

        if (!ownedItems[index])
        {
            return;
        }

        if (index == 2)
        {
            medkitCount--;
            UpdateMedkitUI();

            if (medkitCount > 0)
            {
                return;
            }
        }

        ownedItems[index] = false;

        if (index == 0)
        {
            flashlight.TurnOff();
        }

        if (itemIcons[index] != null)
            itemIcons[index].SetActive(false);

        if (currentIndex == index)
            UnequipItem();
    }

    public int GetCurrentIndex()
    {
        return currentIndex;
    }

    public bool HasItem(int index)
    {
        if (index < 0 || index >= ownedItems.Length)
            return false;

        return ownedItems[index];
    }

    private void UpdateMedkitUI()
    {
        if (medkitCount > 0)
        {
            medkitQuantity.text = "x" + medkitCount;
        }
        else
        {
            medkitQuantity.text = "";
        }
    }

    private void UpdateSlotColors()
    {
        for (int i = 0; i < hotbarSlots.Length; i++)
        {
            if (i == currentIndex)
            {
                hotbarSlots[i].color = selectedColor;
            }
            else
            {
                hotbarSlots[i].color = normalColor;
            }
        }
    }

    private void UpdateItemVisibility()
    {
        if (currentIndex == -1)
            return;

        bool visible = !playerController.IsSprinting();

        Renderer[] renderers = items[currentIndex].GetComponentsInChildren<Renderer>();

        foreach (Renderer renderer in renderers)
        {
            renderer.enabled = visible;
        }
    }

    public void DropFlashlight()
    {
        if (!ownedItems[0])
            return;

        Vector3 dropPosition = player.position + player.forward * dropDistance;

        if (Physics.Raycast(dropPosition, Vector3.down, out RaycastHit hit, 5f))
        {
            dropPosition = hit.point + Vector3.up * 0.03f;
        }

        Instantiate(flashlightPickupPrefab, dropPosition, Quaternion.Euler(0f, 0f, 90f));
        RemoveItem(0);
    }

    public void DropGun()
    {
        if (!ownedItems[1])
            return;

        Vector3 dropPosition = player.position + player.forward * dropDistance;

        if (Physics.Raycast(dropPosition, Vector3.down, out RaycastHit hit, 5f))
        {
            dropPosition = hit.point + Vector3.up * 0.03f;
        }

        Instantiate(gunPickupPrefab, dropPosition, Quaternion.Euler(0f, 0f, 90f));
        RemoveItem(1);
    }

    public void DropMedkit()
    {
        if (!ownedItems[2])
            return;

        Vector3 dropPosition = player.position + player.forward * dropDistance;

        if (Physics.Raycast(dropPosition, Vector3.down, out RaycastHit hit, 5f))
        {
            dropPosition = hit.point + Vector3.up * 0.03f;
        }

        Instantiate(medkitPickupPrefab, dropPosition, Quaternion.Euler(270f, 0f, 0f));
        RemoveItem(2);
    }

    
}
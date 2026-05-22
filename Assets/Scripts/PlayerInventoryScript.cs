using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PlayerInventoryScript : RyanBehaviour
{
    GameObject inventoryPanel;
    RectTransform inventoryPanelRectTransform;

    #region COMMON INVENTORY ITEMS
    [Header("COMMON INVENTORY ITEMS")]
    GameObject inventoryHUDItemPanel;
    [HideInInspector] public GameObject key;
    #endregion

    #region INVENTORY DICTIONARY
    [Header("INVENTORY DICTIONARY")]
    public Dictionary<GameObject, int> inventoryDictionary;
    #endregion

    #region INVENTORY ARRAY
    [Header("INVENTORY ARRAY")]
    [SerializeField] GameObject[] dictionaryGameObjects;
    [SerializeField] int[] dictionaryQuantitiesObjects;
    [SerializeField] string[] inventoryString;
    #endregion

    #region HUD
    [Header("HUD")]
    [Range(0, 25)] public float HUDItemSpacingHorizontal = 10;
    [Range(0, 25)] public float HUDItemSpacingVertical = 10;
    #endregion

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void Start()
    {
        base.FindAllTheThings();
        inventoryDictionary = new Dictionary<GameObject, int>();
        // FIND COMMON INVENTORY ITEMS
        inventoryPanel = GameObject.Find("INVENTORY");
        inventoryHUDItemPanel = Resources.Load("Prefabs/InventoryHUDItemPanel") as GameObject;
        key = Resources.Load("Prefabs/Key") as GameObject;
        Destroy(inventoryPanel.transform.Find("InventoryHUDItemPanel").gameObject);
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void Update()
    {
        if (dictionaryGameObjects == null) return;
        if (dictionaryGameObjects.Count() > 0) foreach(GameObject item in dictionaryGameObjects)
        {
            UpdateHUDItemPanel(item);
        }
    }

    void UpdateHUDItemPanel(GameObject item)
    {
        Transform inventoryItemPanelTransform = inventoryPanel.transform.Find(HUDItemPanelName(item));
        Vector3 HUDItemFirstPosition = new Vector3(HUDItemSpacingHorizontal, HUDItemSpacingVertical, 0);
        if (inventoryItemPanelTransform == null) return;
        inventoryItemPanelTransform.Find("InventoryItemQuantity").GetComponent<TextMeshProUGUI>().text = $"x{inventoryDictionary[item]}";
        // IF THE ITEM QUANTITY IS ZERO, DESTORY THE PANEL
        if (inventoryDictionary[item] == 0) Destroy(inventoryPanel.transform.Find(HUDItemPanelName(item)).gameObject);
        inventoryItemPanelTransform.position = HUDItemFirstPosition + Vector3.right * (HUDItemSpacingHorizontal + inventoryItemPanelTransform.transform.GetComponent<RectTransform>().rect.width) * (inventoryItemPanelTransform.transform.GetSiblingIndex());
    }

    string HUDItemPanelName(GameObject item)
    {
        return $"{item.name}HUDItemPanel";
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    public void AddItemToInventory(GameObject itemToAdd, int amountToAdd)
    {
        // IF THE PLAYER ALREADY HAS ONE OF THESE ITEMS IN THEIR INVENTORY, SIMPLY INCREASE THE QUANTITY OF THE ITEM IN THE INVENTORY BY THE AMOUNT PICKED UP...
        if (inventoryDictionary.ContainsKey(itemToAdd)) inventoryDictionary[itemToAdd] += amountToAdd;
        // IF THE PLAYER DOES NOT HAVE ONE OR MORE OF THIS ITEM IN THEIR INVENTORY...
        else
        {
            // INCREASE SIZE OF STRING ARRAY
            inventoryString = new string[inventoryString.Length + 1];
            // ADD THE ITEM TO THE DICTIONARY
            inventoryDictionary.Add(itemToAdd, amountToAdd);
        }
        // UPDATE ARRAYS WHICH REPRESENT THE DICTIONARY
        UpdateInventoryArrays();
        // UPDATE STRING FOR REFERENCE IN INSPECTOR
        DisplayInventoryAsStringArray();
    }

    void UpdateInventoryArrays()
    {
        dictionaryGameObjects = inventoryDictionary.Keys.ToArray();
        dictionaryQuantitiesObjects = inventoryDictionary.Values.ToArray();
    }

    void DisplayInventoryAsStringArray()
    {
        for (int i = 0; i < dictionaryGameObjects.Length; i++)
        {
            inventoryString[i] = $"{dictionaryGameObjects[i].name}s: " + $"{dictionaryQuantitiesObjects[i]}";
        }
    }

    public void AddInventoryItemToHUD(GameObject itemToAdd, Sprite itemThumbnail)
    {
        // SET ITEM NAME
        string itemName = HUDItemPanelName(itemToAdd);
        // IF THE ITEM IS NOT ALREADY DISPLAYED ON THE HUD
        if (inventoryPanel.transform.Find(itemName) == null)
        {
            // INSTANTIATE HUD PANEL
            GameObject inventoryItemPanelNew = Instantiate(inventoryHUDItemPanel, inventoryPanel.transform);
            // ASSIGN IT ITS NAME
            inventoryItemPanelNew.name = itemName;
            // ASSIGN ITS SPRITE
            inventoryItemPanelNew.transform.Find("InventoryItemThumbnail").GetComponent<Image>().sprite = itemThumbnail;
        }
        // UPDATE HUD PANEL
        UpdateHUDItemPanel(itemToAdd);
    }
}
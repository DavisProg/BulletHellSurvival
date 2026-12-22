using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class SpellCraftingScreen : MonoBehaviour
{
[SerializeField] private GameObject spellCraftingScreen;
SpellCraftingManager craftingManager;
[SerializeField] GameObject spellBlockPrefab;
[SerializeField] GameObject spellBlockParent;
[SerializeField] CustomCursor customCursor;
[SerializeField] private Sprite defaultSlot;
List<GameObject> spellBlockList = new List<GameObject>();
[SerializeField] Player player;

    void Awake()
    {
        craftingManager = spellCraftingScreen.GetComponent<SpellCraftingManager>();
        
    }
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Q))
        {
            Debug.Log("Pressed");
            initSpellCraftingScreen();
        }
    }
    public void initSpellCraftingScreen()
    {
        if(spellCraftingScreen.activeSelf == false)
        {
            if (Time.timeScale != 0)
            {
                spellCraftingScreen.SetActive(true);
                Time.timeScale = 0;
                foreach(BaseSpell spell in player.learntSpells)
                {
                    CreateSpellBlock(spell);
                }
            }
        }
        else if(spellCraftingScreen.activeSelf == true)
        {
            spellCraftingScreen.SetActive(false);
            craftingManager.Clear();
            foreach(GameObject spell in spellBlockList)
            {
                if (spell)
                {
                    Destroy(spell);
                }
            }
            customCursor.SpellInfoHide();
            Time.timeScale = 1;
        }
    }
    public void CreateSpellBlock(BaseSpell spell, bool addToList = true, Vector3 position = default)
    {
        GameObject spellObj;
        if (addToList)
        {
            spellObj = Instantiate(spellBlockPrefab, spellBlockParent.transform);
        }
        else
        {
            spellObj = Instantiate(spellBlockPrefab, position, Quaternion.identity, spellBlockParent.transform.parent);
        }
        SpellBlock spellBlock = spellObj.GetComponent<SpellBlock>();
        spellBlockList.Add(spellObj);

        spellObj.transform.GetChild(0).GetComponent<Image>().sprite = spell.spellIcon;
        spellBlock.spell = spell;
        spellBlock.gameObject.transform.GetChild(2).GetComponent<TMP_Text>().text = "Lvl." + spell.getLevel();

        EventTrigger trigger = spellObj.GetComponent<EventTrigger>();
        EventTrigger.Entry entry = new EventTrigger.Entry();
        EventTrigger.Entry entry2 = new EventTrigger.Entry();
        EventTrigger.Entry entry3 = new EventTrigger.Entry();
        entry.eventID = EventTriggerType.PointerDown;
        entry2.eventID = EventTriggerType.PointerEnter;
        entry3.eventID = EventTriggerType.PointerExit;

        entry.callback.AddListener(
            (eventData) => craftingManager.OnMouseDownSpell(spellBlock)
        );
        entry2.callback.AddListener(
            (eventData) => customCursor.SpellInfoShow(spellBlock)
        );
        entry3.callback.AddListener(
            (eventData) => customCursor.SpellInfoHide()
        );

        trigger.triggers.Add(entry);
        trigger.triggers.Add(entry2);
        trigger.triggers.Add(entry3);
    }
}

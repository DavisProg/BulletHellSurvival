using UnityEngine;
using TMPro;
public class CustomCursor : MonoBehaviour
{
    public GameObject currentObject;
    [SerializeField] private GameObject spellInfoBubble;

    public void SpellInfoShow(SpellBlock spellBlock)
    {
        spellInfoBubble.SetActive(true);
        spellInfoBubble.transform.GetChild(0).GetChild(0).GetComponent<TMP_Text>().text = spellBlock.spell.spellName;
        spellInfoBubble.transform.GetChild(0).GetChild(1).GetComponent<TMP_Text>().text = spellBlock.spell.spellStatDescription;
        Debug.Log("Spell Name: " + spellInfoBubble.transform.GetChild(0).GetChild(0).GetComponent<TMP_Text>().text + "Spell Description: " + spellInfoBubble.transform.GetChild(0).GetChild(1).GetComponent<TMP_Text>().text);
    }
    public void SpellInfoHide()
    {
        spellInfoBubble.SetActive(false);
    }
    private void Update()
    {
        if (currentObject)
        {
            currentObject.transform.position = Input.mousePosition;
        }
        spellInfoBubble.transform.position = Input.mousePosition;
    }
}

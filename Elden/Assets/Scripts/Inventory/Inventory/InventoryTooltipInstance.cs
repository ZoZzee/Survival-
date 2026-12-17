using UnityEngine;
using TMPro;

public class InventoryTooltipInstance : MonoBehaviour
{
    public static InventoryTooltipInstance instance;
    [Header("Components")]
    [SerializeField] TMP_Text title;
    [SerializeField] TMP_Text amount;

    [Header("Components - Stats")]
    [SerializeField] GameObject attackGo;
    [SerializeField] TMP_Text attackValue;
    [SerializeField] GameObject defenceGo;
    [SerializeField] TMP_Text defenceValue;
    [SerializeField] GameObject hpGo;
    [SerializeField] TMP_Text hpValue;
    [SerializeField] GameObject intellectGo;
    [SerializeField] TMP_Text intellectValue;
    [SerializeField] GameObject criticalStrikeGo;
    [SerializeField] TMP_Text criticalStrikeValue;
    [SerializeField] GameObject hasteGo;
    [SerializeField] TMP_Text hasteValue;
    CanvasGroup canvasGroup;
    private void Awake()
    {
        instance = this;
        canvasGroup = GetComponent<CanvasGroup>();
        canvasGroup.alpha = 0;
    }
    private void Update()
    {
        transform.position = Input.mousePosition;
    }

    public void Show(InventorySlot inventorySlot)
    {
        canvasGroup.alpha = 1;

        title.text = inventorySlot.item.name;
        amount.text = "Amount: " + inventorySlot.count.ToString();

        //Stats
        attackGo.SetActive(inventorySlot.item.weapon.attack > 0);
        attackValue.text = inventorySlot.item.weapon.attack.ToString();

        defenceGo.SetActive(inventorySlot.item.weapon.defence > 0);
        defenceValue.text = inventorySlot.item.weapon.defence.ToString();

        hpGo.SetActive(inventorySlot.item.weapon.hp > 0);
        hpValue.text = inventorySlot.item.weapon.hp.ToString();

        intellectGo.SetActive(inventorySlot.item.weapon.intellect > 0);
        intellectValue.text = inventorySlot.item.weapon.intellect.ToString();

        criticalStrikeGo.SetActive(inventorySlot.item.weapon.criticalStrike > 0);
        criticalStrikeValue.text = inventorySlot.item.weapon.criticalStrike.ToString();

        hasteGo.SetActive(inventorySlot.item.weapon.haste > 0);
        hasteValue.text = inventorySlot.item.weapon.haste.ToString();
        
    }
    public void Hide()
    {
        canvasGroup.alpha = 0;
    }
}

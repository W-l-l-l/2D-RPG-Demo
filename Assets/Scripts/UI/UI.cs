using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UI : MonoBehaviour
{
    public UI_SkillToolTip skillToolTip {  get; private set; }
    public UI_ItemToolTip itemToolTip {  get; private set; }
    public UI_StatToolTip statToolTip {  get; private set; }

    public UI_SkillTree skillTreeUI {  get; private set; }
    public UI_Inventory inventoryUI { get; private set; }
    public UI_Storage storageUI { get; private set; }
    public UI_Craft craftUI { get; private set; }

    private bool skillTreeEnable;
    private bool inventoryEnable;

    private void Awake()
    {
        itemToolTip  = GetComponentInChildren<UI_ItemToolTip>();
        skillToolTip = GetComponentInChildren<UI_SkillToolTip>();
        statToolTip  = GetComponentInChildren<UI_StatToolTip>();

        skillTreeUI = GetComponentInChildren<UI_SkillTree>(true); 
        inventoryUI = GetComponentInChildren<UI_Inventory>(true);
        storageUI   = GetComponentInChildren<UI_Storage>(true);
        craftUI     = GetComponentInChildren<UI_Craft>(true);

        skillTreeEnable = skillTreeUI.gameObject.activeSelf;
        inventoryEnable = inventoryUI.gameObject.activeSelf;
    }
    public void SwitchOffAllTooltips()
    {
        // 注意：不能用 ?. —— Unity 对象销毁后是"假 null"，?. 不会短路，仍会走进方法并抛 MissingReferenceException
        if (itemToolTip != null) itemToolTip.ShowToolTip(false, null);
        if (skillToolTip != null) skillToolTip.ShowToolTip(false, null);
        if (statToolTip != null) statToolTip.ShowToolTip(false, null);
    }
    public void ToggleSkillTreeUI()
    {
        skillTreeEnable = !skillTreeEnable;
        skillTreeUI.gameObject.SetActive(skillTreeEnable);
        skillToolTip.ShowToolTip(false, null);
    }

    public void ToggleInventoryUI()
    {
        inventoryEnable = !inventoryEnable;
        inventoryUI.gameObject.SetActive(inventoryEnable);
        statToolTip.ShowToolTip(false, null);
        itemToolTip.ShowToolTip(false, null);
    }
}

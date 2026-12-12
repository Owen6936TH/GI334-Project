using UnityEngine;
using UnityEngine.EventSystems;

public class OutsideSlot : MonoBehaviour, IDropHandler
{
    [SerializeField]
    private Town town;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void OnDrop(PointerEventData eventData)
    {
        if (UIManager.instance.InEurope || eventData.pointerDrag == null
            || !eventData.pointerDrag.TryGetComponent(out UnitDrag unitDrag))
            return;

        unitDrag.SetIconHome(transform);

        unitDrag.LeaveTownJob();
        unitDrag.LandUnit.UnitStatus = UnitStatus.None;
        unitDrag.CheckStatusIcon();
        UIManager.instance.ShowManagementFeedback($"{unitDrag.LandUnit.UnitName} is available for work.");
        UIManager.instance.RefreshWorkshop();
    }
}

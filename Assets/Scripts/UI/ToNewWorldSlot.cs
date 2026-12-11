using UnityEngine;
using UnityEngine.EventSystems;

public class ToNewWorldSlot : MonoBehaviour, IDropHandler
{
    [SerializeField]
    private EuropeManager EUMgr;

    [SerializeField]
    private UIManager UIMgr;

    void Awake()
    {
        EUMgr = EuropeManager.instance;
        UIMgr = UIManager.instance;
    }

    public void OnDrop(PointerEventData eventData)
    {
        //Debug.Log("On Drop - Out Town");

        if (eventData.pointerDrag == null || !eventData.pointerDrag.TryGetComponent(out ShipDrag shipDrag)
            || !EUMgr.ShipsInEurope.Contains(shipDrag.Ship))
            return;

        EUMgr.CheckIfPassengerInEuropeReadyToBoardShip(shipDrag.Ship);
        EUMgr.AllowToGoToNewWorld(shipDrag.Ship); //go to New World

        UIMgr.DestroyOldUnitDrag();
        UIMgr.SetupUnitDragInEuropePort();
        UIMgr.ShowManagementFeedback($"{shipDrag.Ship.UnitName} departed with {shipDrag.Ship.Passengers.Count} passengers.");
    }
}

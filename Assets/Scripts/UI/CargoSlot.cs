using UnityEngine;
using UnityEngine.EventSystems;

public class CargoSlot : MonoBehaviour, IDropHandler
{
    [SerializeField] private NavalUnit ship;
    [SerializeField] private int holdId;
    [SerializeField] private CargoDrag cargoDrag;
    public CargoDrag CargoDrag { get => cargoDrag; set => cargoDrag = value; }

    public void SlotInit(NavalUnit selectedShip, int index)
    {
        ship = selectedShip;
        holdId = index;
    }

    public void OnDrop(PointerEventData eventData)
    {
        if (ship == null || eventData.pointerDrag == null
            || !eventData.pointerDrag.TryGetComponent(out StockDrag stockDrag))
            return;

        UIManager ui = UIManager.instance;
        Cargo cargo = stockDrag.Cargo;
        if (cargo == null || cargo.Quantity <= 0)
        {
            ui.ShowManagementFeedback("There is no stock to load.");
            return;
        }

        GameManager game = GameManager.instance;
        int requested = cargo.Quantity;
        int price = ui.InEurope ? EuropeManager.instance.EuropeStocks[cargo.ProductID].AskPrice : 0;
        int affordable = price > 0 ? Mathf.Clamp(game.PlayerFaction.Money / price, 0, requested) : requested;
        if (affordable == 0)
        {
            ui.ShowManagementFeedback($"You need {price:N0} gold to buy one unit.");
            return;
        }

        int loaded = ship.AddCargo(holdId, cargo.ProductID, affordable);
        if (loaded == 0)
        {
            ui.ShowManagementFeedback("Use a free slot or a matching stack with room.");
            return;
        }

        stockDrag.TakeFromStock(loaded);
        string item = game.ProductData[cargo.ProductID].productName;
        if (ui.InEurope)
        {
            int gold = loaded * price;
            game.PlayerFaction.Money -= gold;
            ui.UpdateMoneyEuropeText();
            EuropeManager.instance.UpdateEuropePrice(cargo.ProductID);
            ui.RefreshMarketPrices();
            ui.ShowManagementFeedback($"Bought {loaded} {item} for {gold:N0} gold.");
        }
        else
            ui.ShowManagementFeedback($"Loaded {loaded} {item} onto {ship.UnitName}.");

        ui.UpdateCargoSlots(ship, ui.InEurope ? ui.CargoSlotsEurope : ui.CargoSlots);
    }
}

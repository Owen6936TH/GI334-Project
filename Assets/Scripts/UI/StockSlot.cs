using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class StockSlot : MonoBehaviour, IDropHandler
{
    [SerializeField] private Town town;
    [SerializeField] private int productId;
    [SerializeField] private int quantity;
    [SerializeField] private TMP_Text stockText;
    [SerializeField] private Image image;
    [SerializeField] private StockDrag stockDrag;

    private TMP_Text productLabel;
    public int ProductId => productId;
    public int Quantity => quantity;
    public Image Image => image;

    public void OnDrop(PointerEventData eventData)
    {
        if (eventData.pointerDrag == null || !eventData.pointerDrag.TryGetComponent(out CargoDrag cargoDrag))
            return;

        UIManager ui = UIManager.instance;
        if (cargoDrag.Cargo.ProductID != productId)
        {
            ui.ShowManagementFeedback("Drop the cargo on the matching product.");
            return;
        }

        if (!cargoDrag.TryRemoveCargo())
            return;

        int amount = cargoDrag.Cargo.Quantity;
        GameManager game = GameManager.instance;
        string item = game.ProductData[productId].productName;
        if (ui.InEurope)
        {
            EuropeManager europe = EuropeManager.instance;
            int gold = amount * europe.EuropeStocks[productId].BidPrice;
            UpdateQuantityStock(amount);
            game.PlayerFaction.Money += gold;
            ui.UpdateMoneyEuropeText();
            europe.UpdateEuropePrice(productId);
            ui.RefreshMarketPrices();
            ui.ShowManagementFeedback($"Sold {amount} {item} for {gold:N0} gold.");
        }
        else
        {
            UpdateQuantityStock(amount);
            ui.ShowManagementFeedback($"Unloaded {amount} {item} into the warehouse.");
        }

        ui.UpdateCargoSlots(cargoDrag.Ship, ui.InEurope ? ui.CargoSlotsEurope : ui.CargoSlots);
        ui.ToggleStockDragRaycast(true);
    }

    public void StockInit(int id, Town settlement)
    {
        town = settlement;
        InitIcon(id);
    }

    public void StockInitEurope(int id)
    {
        town = null;
        image.rectTransform.anchoredPosition = new Vector2(0, -59);
        stockText.rectTransform.anchoredPosition = new Vector2(0, 24);
        InitIcon(id);
    }

    private void InitIcon(int id)
    {
        productId = id;
        ProductData product = GameManager.instance.ProductData[id];
        image.sprite = product.icons[0];
        image.raycastTarget = false;

        if (productLabel == null)
        {
            productLabel = Instantiate(stockText, transform);
            productLabel.name = "Product name";
            RectTransform title = productLabel.rectTransform;
            title.anchorMin = title.anchorMax = new Vector2(.5f, 1);
            title.anchoredPosition = new Vector2(0, -16);
            title.sizeDelta = new Vector2(144, 24);
            productLabel.fontSizeMax = 19;
            productLabel.fontSizeMin = 15;
            productLabel.enableAutoSizing = true;
        }

        productLabel.text = product.productName;
        if (stockDrag == null)
        {
            stockDrag = Instantiate(UIManager.instance.StockDragPrefab, image.transform.position,
                Quaternion.identity, transform).GetComponent<StockDrag>();
        }
        stockDrag.StockDragInit(this);
        RefreshReadout();
    }

    public void RefreshReadout()
    {
        if (town != null)
        {
            quantity = town.Warehouse[productId];
            stockText.text = $"{quantity:N0} in stock";
        }
        else
        {
            EUStock stock = EuropeManager.instance.EuropeStocks[productId];
            quantity = stock.Quantity;
            stockText.text = $"<color=#9BE8D5>Sell {stock.BidPrice}</color>   <color=#EFCC92>Buy {stock.AskPrice}</color>\n{quantity:N0} in stock";
        }
    }

    public void UpdateQuantityStock(int amount)
    {
        if (town != null)
            town.Warehouse[productId] += amount;
        else
            EuropeManager.instance.EuropeStocks[productId].Quantity += amount;

        RefreshReadout();
    }

    public void ToggleRayCastStockDrag(bool enabled)
    {
        if (stockDrag != null)
            stockDrag.Image.raycastTarget = enabled;
    }
}

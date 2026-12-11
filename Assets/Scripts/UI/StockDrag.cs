using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class StockDrag : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    [SerializeField]
    private StockSlot stockSlot;

    [SerializeField]
    private Image image;
    public Image Image { get { return image; } set { image = value; } }

    [SerializeField]
    private Cargo cargo;
    public Cargo Cargo { get { return cargo; } set { cargo = value; } }

    [SerializeField]
    private Transform iconParent;
    public Transform IconParent { get { return iconParent; } set { iconParent = value; } }

    public void StockDragInit(StockSlot slot)
    {
        stockSlot = slot;
        image.sprite = stockSlot.Image.sprite;
        RectTransform icon = image.rectTransform;
        RectTransform slotImage = slot.Image.rectTransform;
        icon.anchorMin = slotImage.anchorMin;
        icon.anchorMax = slotImage.anchorMax;
        icon.anchoredPosition = slotImage.anchoredPosition;
        icon.sizeDelta = slotImage.sizeDelta;
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        iconParent = transform.parent;
        transform.SetParent(transform.root);
        transform.SetAsLastSibling();
        image.raycastTarget = false;

        int quantity = Mathf.Clamp(stockSlot.Quantity, 0, 100);
        cargo = new Cargo(stockSlot.ProductId, quantity);
    }

    public void OnDrag(PointerEventData eventData)
    {
        transform.position = eventData.position;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        transform.SetParent(iconParent, false);
        image.rectTransform.anchoredPosition = stockSlot.Image.rectTransform.anchoredPosition;
        image.raycastTarget = true;
    }

    public void TakeFromStock(int quantity)
    {
        stockSlot.UpdateQuantityStock(-quantity);
    }
}

using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using TMPro;

public class CargoDrag : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    [SerializeField]
    private Image image;
    public Image Image { get { return image; } set { image = value; } }

    [SerializeField]
    private Cargo cargo;
    public Cargo Cargo { get { return cargo; } set { cargo = value; } }

    [SerializeField]
    private Transform iconParent;
    public Transform IconParent { get { return iconParent; } set { iconParent = value; } }

    [SerializeField]
    private TMP_Text cargoText;

    [SerializeField]
    private NavalUnit ship;
    public NavalUnit Ship { get { return ship; } set { ship = value; } }

    [SerializeField]
    private int cargoListId;

    [SerializeField]
    private UIManager uiMgr;

    void Awake()
    {
        uiMgr = UIManager.instance;
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        iconParent = transform.parent;
        transform.SetParent(transform.root);
        transform.SetAsLastSibling();
        image.raycastTarget = false;
        uiMgr.ToggleStockDragRaycast(false);
    }

    public void OnDrag(PointerEventData eventData)
    {
        transform.position = eventData.position;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        transform.SetParent(iconParent, false);
        (transform as RectTransform).anchoredPosition = Vector2.zero;
        image.raycastTarget = true;
        uiMgr.ToggleStockDragRaycast(true);
    }

    public void CargoDragInit(NavalUnit ship, Sprite sprite, int id)
    {
        this.ship = ship;
        image.sprite = sprite;

        Cargo c = ship.CargoList[id];
        cargo = new Cargo(c.ProductID, c.Quantity);
        cargoListId = id;

        cargoText.text = cargo.Quantity.ToString();
    }

    public bool TryRemoveCargo()
    {
        if (cargoListId >= ship.CargoList.Count)
            return false;

        Cargo current = ship.CargoList[cargoListId];
        if (current.ProductID != cargo.ProductID || current.Quantity != cargo.Quantity)
            return false;

        ship.CargoList.RemoveAt(cargoListId);
        return true;
    }
}

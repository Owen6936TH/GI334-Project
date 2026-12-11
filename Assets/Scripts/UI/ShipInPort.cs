using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using TMPro;

public class ShipInPort : MonoBehaviour, IPointerClickHandler
{
    [SerializeField]
    private Image unitImage;

    [SerializeField]
    private NavalUnit navalUnit;
    public NavalUnit NavalUnit { get { return navalUnit; } set { navalUnit = value; } }

    [SerializeField]
    private TMP_Text turnText;
    public TMP_Text TurnText { get { return turnText; } set { turnText = value; } }

    [SerializeField]
    private ShipDrag shipDrag;

    [SerializeField]
    private UIManager uiMgr;
    private bool inTransit;

    void Awake()
    {
        uiMgr = UIManager.instance;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (inTransit || eventData.button != PointerEventData.InputButton.Left)
            return;

        if (uiMgr.InEurope)
            uiMgr.SetupSelectedShipsCargoSlotEurope(navalUnit);
        else
            uiMgr.SetupSelectedShipsCargoSlot(navalUnit);
    }

    public void UnitInit(NavalUnit navalUnit, bool genShipDrag)
    {
        unitImage.sprite = navalUnit.UnitSprite.sprite;
        this.navalUnit = navalUnit;
        turnText.gameObject.SetActive(true);
        turnText.text = navalUnit.UnitName;
        turnText.raycastTarget = false;
        SetSelected(false);

        if (genShipDrag)
        {
            shipDrag = GenerateShipDrag(navalUnit);
        }
    }

    public void UpdateTurnText(int turn)
    {
        inTransit = true;
        turnText.text = $"{navalUnit.UnitName}\n{turn} {(turn == 1 ? "turn" : "turns")}";
    }

    public void SetSelected(bool selected)
    {
        turnText.color = selected ? new Color32(239, 204, 146, 255) : new Color32(213, 223, 225, 255);
        turnText.fontStyle = selected ? FontStyles.Bold : FontStyles.Normal;
    }

    public ShipDrag GenerateShipDrag(NavalUnit ship)
    {
        GameObject shipDragObj =
            Instantiate(uiMgr.ShipDragPrefab, transform.position, Quaternion.identity, transform);

        ShipDrag shipDrag = shipDragObj.GetComponent<ShipDrag>();
        shipDrag.Init(ship);

        return shipDrag;
    }
}

using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UnitDrag : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler, IPointerClickHandler
{
    [SerializeField]
    private Image unitImage;

    [SerializeField]
    private LandUnit landUnit;
    public LandUnit LandUnit { get { return landUnit; } set { landUnit = value; } }

    [SerializeField]
    private Transform iconParent;
    private float iconScale = 1;

    [SerializeField]
    private TerrainSlot terrainSlot;

    [SerializeField]
    private Image statusIcon;

    [SerializeField]
    private UIManager uiMgr;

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
        if (landUnit.UnitStatus == UnitStatus.None || landUnit.UnitStatus == UnitStatus.ToBoard
    || landUnit.UnitStatus == UnitStatus.Hidden)
        {
            if (eventData.button == PointerEventData.InputButton.Right)
            {
                uiMgr.CurLandUnit = landUnit;
                uiMgr.CurUnitIcon = this;
                uiMgr.ToggleOrderPanel(true);
            }
        }
    }

    public void UnitInit(LandUnit landUnit)
    {
        unitImage.sprite = landUnit.UnitSprite.sprite;
        this.landUnit = landUnit;
        if (statusIcon != null)
            statusIcon.raycastTarget = false;
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (uiMgr.InEurope)
            return;

        iconParent = transform.parent;
        transform.SetParent(transform.root);
        transform.SetAsLastSibling();
        unitImage.raycastTarget = false;
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (uiMgr.InEurope)
            return;

        transform.position = eventData.position;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (uiMgr.InEurope)
            return;

        transform.SetParent(iconParent, false);
        transform.localScale = Vector3.one * iconScale;
        unitImage.rectTransform.anchoredPosition = Vector2.zero;
        unitImage.raycastTarget = true;
    }

    public void SetIconHome(Transform parent, float scale = 1)
    {
        iconParent = parent;
        iconScale = scale;
    }

    public void LeaveTownJob()
    {
        LeaveTerrainSlot();
        GameManager.instance.CurTown.RemoveWorkshopWorker(landUnit);
    }

    public void LeaveTerrainSlot()
    {
        if (terrainSlot != null)
        {
            terrainSlot.Hex.Labor = null;
            terrainSlot.ReduceTownYield();
            terrainSlot.RemoveYieldIcons();
            terrainSlot.Hex.YieldID = -1;//no yield
            terrainSlot = null;
        }
    }

    public void WorkAtNewTerrainSlot(TerrainSlot terrainSlot)
    {
        this.terrainSlot = terrainSlot;
    }

    public void CheckStatusIcon()
    {
        if (statusIcon == null)
            return;

        switch (landUnit.UnitStatus)
        {
            case UnitStatus.ToBoard:
                statusIcon.gameObject.SetActive(true);
                statusIcon.sprite = landUnit.StatusSpritesList[2];
                break;
            default:
                statusIcon.gameObject.SetActive(false);
                break;
        }
    }
}

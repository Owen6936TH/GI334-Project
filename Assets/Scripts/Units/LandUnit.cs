using UnityEngine;
using UnityEngine.InputSystem;

public enum LandUnitType
{
    FreeColonists,
    VeteranSoldiers,
    HardyPioneers,
    PlainIndians,
    TropicalIndians,
    SeasonedScouts,
    Farmers,
    Fishermen,
    Lumberjacks,
    Carpenters,
    OreMiners,
    Blacksmiths,
    SugarPlanters,
    TobaccoPlanters,
    CottonPlanters,
    FurTrappers,
    SilverMiners,
    Ranchers,
    RumDistillers,
    Tobacconists,
    CottonWeavers,
    FurTraders,
    Missionaries,
    FirebrandPreachers,
    Statesmen,
    Gunsmiths,
    PettyCriminals
}

public class LandUnit : Unit
{
    private const int PioneerToolsCost = 20;
    [SerializeField]
    private LandUnitType landUnitType;
    public LandUnitType LandUnitType { get { return landUnitType; } set { landUnitType = value; } }

    [SerializeField]
    private int toolsNum; //max 100
    public int ToolsNum { get { return toolsNum; } set { toolsNum = value; } }

    [SerializeField]
    private int musketsNum; //max 50
    public int MusketsNum { get { return musketsNum; } set { musketsNum = value; } }

    [SerializeField]
    private int horseNum; //max 50
    public int HorseNum { get { return horseNum; } set { horseNum = value; } }

    [SerializeField]
    private bool armed = false;
    public bool Armed { get { return armed; } set { armed = value; } }

    [SerializeField]
    private bool hasMusket = false;
    public bool HasMusket { get { return hasMusket; } set { hasMusket = value; } }

    [SerializeField]
    private bool hasHorse = false;
    public bool HasHorse { get { return hasHorse; } set { hasHorse = value; } }

    [SerializeField]
    private NavalUnit transportShip;
    public NavalUnit TransportShip { get { return transportShip; } set { transportShip = value; } }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    protected override void Update()
    {
        base.Update();

        if (Keyboard.current.bKey.wasPressedThisFrame)
        {
            if (this == gameMgr.CurUnit)
                BuildSettlement();
        }

        if (Keyboard.current.pKey.wasPressedThisFrame)
        {
            if (this == gameMgr.CurUnit)
                ClearingLand();
        }
    }

    public void UnitInit(GameManager gameMgr, UIManager uiMgr, Faction fact, LandUnitData data)
    {
        base.gameMgr = gameMgr;
        base.uiMgr = uiMgr;
        faction = fact;
        flagSprite.sprite = fact.ShieldIcon;

        unitName = data.unitName;
        movePointMax = data.movePointMax;
        movePoint = data.movePointMax;
        strength = data.strength;
        visualRange = data.visualRange;
        unitSprite.sprite = data.unitIcon;
        unitStatus = UnitStatus.None;

        landUnitType = data.landUnitType;
        if (landUnitType == LandUnitType.HardyPioneers)
            toolsNum = 100;

        armed = data.armed;

        hasMusket = data.hasMusket;
        if (hasMusket)
            musketsNum = 50;

        hasHorse = data.hasHorse;
        if (hasHorse)
            horseNum = 50;
    }

    private void MakeLandFall()
    {
        unitStatus = UnitStatus.None;
        transportShip.Passengers.Remove(this);
        LeaveTransportShip();
    }

    public void LeaveTransportShip()
    {
        transform.SetParent(faction.UnitParent);
        transportShip = null;
    }

    private bool CanStartPioneerAction => landUnitType == LandUnitType.HardyPioneers
        && unitStatus == UnitStatus.None && !isMoving && curHex != null;

    private bool IsClearableForest => curHex.HasForest
        && curHex.HexType != HexType.Ocean && curHex.HexType != HexType.Mountains
        && curHex.HexType != HexType.Hills;

    private bool IsSettlementTerrain => !curHex.HasForest
        && curHex.HexType != HexType.Ocean && curHex.HexType != HexType.Mountains;

    public bool CanClearLand => CanStartPioneerAction && IsClearableForest
        && toolsNum >= PioneerToolsCost;

    public bool CanBuildSettlement => CanStartPioneerAction && !curHex.HasTown
        && IsSettlementTerrain && toolsNum >= PioneerToolsCost
        && !gameMgr.CheckIfAroundHexHasTown(curHex);

    public void ClearingLand()
    {
        if (!CanStartPioneerAction)
            return;

        if (!IsClearableForest)
        {
            Debug.Log("Must be on Forest");
        }
        else if (!CanClearLand)
        {
            Debug.Log("Not enough tools");
            uiMgr.ShowColonyNotEnoughToolsText(toolsNum);
        }
        else
        {
            Debug.Log("Clearing");
            unitStatus = UnitStatus.Clearing;
            toolsNum -= PioneerToolsCost;
            ChangeStatusIcon();
        }
    }

    public void BuildSettlement()
    {
        if (!CanStartPioneerAction || curHex.HasTown)
            return;

        if (!IsSettlementTerrain)
        {
            Debug.Log("Must be on Cleared Land");
            uiMgr.ShowColonyClearLandText();
        }
        else if (toolsNum < PioneerToolsCost)
        {
            Debug.Log("Not enough tools");
            uiMgr.ShowColonyNotEnoughToolsText(toolsNum);
        }
        else if (!CanBuildSettlement)
        {
            Debug.Log("Must not be next to another town or village");
            uiMgr.ShowColonyHasOtherTownAroundText();
        }
        else
        {
            Debug.Log("Building");
            unitStatus = UnitStatus.Building;
            toolsNum -= PioneerToolsCost;
            ChangeStatusIcon();
        }
    }

    public override void PrepareMoveToHex(Hex targetHex) //Begin to move by RC or AI auto movement
    {
        //Debug.Log($"{unitName}:walks");

        if (targetHex.HexType != HexType.Ocean)
        {
            base.PrepareMoveToHex(targetHex);

            if (unitStatus == UnitStatus.OnBoard)
                MakeLandFall();
        }
        else if (gameMgr.CheckIfHexHasOurShipToBoard(targetHex))
        {
            base.PrepareMoveToHex(targetHex);
        }
        else
        {
            StayOnHex(curHex);
        }
    }

    public void BoardingShip(NavalUnit ship)
    {
        ship.Passengers.Add(this);
        transportShip = ship;
        gameObject.transform.parent = ship.PassengerParent.transform;
        unitStatus = UnitStatus.OnBoard;
    }

    public override void StayOnHex(Hex hex)
    {
        base.StayOnHex(hex);

        if (destinationHex != null)
            CheckMoveToDestination();

        gameMgr.CheckUnmetFaction(this);

        if (faction == gameMgr.PlayerFaction)
            gameMgr.CheckIfFirstTimeMakeLandfall(curHex);

        if (hex.HexType != HexType.Ocean)
            return; //after this will be boarding ship process

        //Check again if this ship can be boarded
        NavalUnit ship = gameMgr.CheckIfHexHasOurShipToBoard(hex);

        if (ship != null)
            BoardingShip(ship);
    }
}

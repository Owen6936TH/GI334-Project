using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public enum MapAction
{
    None,
    Move,
    Board,
    Land,
    Attack,
    Trade
}

public class GameManager : MonoBehaviour
{
    public const int ShipTradeGoodsCost = 20;
    public const int ShipTradeToolsReceived = 10;
    public const int ShipTradeToolsId = 14;
    public const int FirstShipTradeProductId = 1; // Sugar, tobacco, cotton
    public const int ShipTradeOfferCount = 3;

    public static readonly Color SelectionColor = new Color32(244, 199, 119, 255);
    [SerializeField]
    private Grid grid;

    [SerializeField]
    private Transform hexParent;

    [SerializeField]
    private GameObject hexPrefab;

    public const int WIDTH = 50; //no. of Column in this map
    public const int HEIGHT = 60; //no. of Row in this map

    [SerializeField]
    private Hex[,] allHexes = new Hex[WIDTH, HEIGHT];
    public Hex[,] AllHexes { get { return allHexes; } }

    [SerializeField]
    private HexData[] hexData;
    public HexData[] HexData { get { return hexData; } }

    [SerializeField]
    private bool showingText;

    [SerializeField]
    private int oceanEdgeIndex;

    [SerializeField]
    private Faction playerFaction;
    public Faction PlayerFaction { get { return playerFaction; } }

    [SerializeField]
    private Faction[] factions; //England, France, Spain, Netherland, Portugal
    public Faction[] Factions { get { return factions; } }

    [SerializeField]
    private FactionData[] factionData;
    public FactionData[] FactionData { get { return factionData; } }

    [SerializeField]
    private GameObject landUnitPrefab;

    [SerializeField]
    private GameObject navalUnitPrefab;

    [SerializeField]
    private GameObject townPrefab;

    [SerializeField]
    private Unit curUnit;
    public Unit CurUnit { get { return curUnit; } set { curUnit = value; } }

    [SerializeField]
    private Unit curTarget;
    public Unit CurTarget { get { return curTarget; } set { curTarget = value; } }

    [SerializeField]
    private Unit curAiUnit;
    public Unit CurAiUnit { get { return curAiUnit; } set { curAiUnit = value; } }

    [SerializeField]
    private LandUnitData[] landUnitData;
    public LandUnitData[] LandUnitData { get { return landUnitData; } }

    [SerializeField]
    private NavalUnitData[] navalUnitData;
    public NavalUnitData[] NavalUnitData { get { return navalUnitData; } }

    [SerializeField]
    private bool playerTurn = true;
    public bool PlayerTurn { get { return playerTurn; } set { playerTurn = value; } }

    [SerializeField]
    private int gameTurn = 1;
    public int GameTurn { get { return gameTurn; } set { gameTurn = value; } }

    [SerializeField]
    private int nativeTownNum;

    [SerializeField]
    private Town curTown;
    public Town CurTown { get { return curTown; } set { curTown = value; } }

    public const int ARCTICNORTH = HEIGHT - 2; //58
    public const int ARCTICSOUTH = 2;

    public const int TUNDRANORTH = HEIGHT - 6; //54
    public const int TUNDRASOUTH = 6;

    public const int GRASSNORTH = HEIGHT - 12; //48
    public const int GRASSSOUTH = 12;

    public const int PRAIRIENORTH = HEIGHT - 20; //40
    public const int PRAIRIESOUTH = 20;

    public const int SAVANNANORTH = HEIGHT - 24; //36
    public const int SAVANNASOUTH = 24;

    public const int TROPICALNORTH = HEIGHT - 30; //30
    public const int TROPICALSOUTH = 30;

    [SerializeField]
    private ProductData[] productData;
    public ProductData[] ProductData { get { return productData; } }

    [SerializeField]
    private int year = 1600;
    public int Year { get { return year; } set { year = value; } }

    [SerializeField]
    private Unit winner;

    [SerializeField]
    private Unit loser;

    [SerializeField]
    private Faction curForeignFaction; //cur Faction that player's meeting
    public Faction CurForeignFaction { get { return curForeignFaction; } set { curForeignFaction = value; } }

    private bool foundNewLand = false; //has player found a new world?
    public bool FoundNewLand { get { return foundNewLand; } set { foundNewLand = value; } }

    private bool firstTimeMakeLandfall = false;
    public bool FirstTimeMakeLandfall { get { return firstTimeMakeLandfall; } set { firstTimeMakeLandfall = value; } }

    private int pendingPlayerCombats;
    public NavalUnit ShipTradePartner { get; private set; }

    public bool IsMapOpen => UIManager.instance != null && !UIManager.instance.InEurope
        && !UIManager.instance.TownPanel.activeInHierarchy;
    public bool HasOpenDialog => ShipTradePartner != null
        || (DialogManager.instance != null && DialogManager.instance.HasOpenDialog);
    public bool IsResolvingPlayerAction => pendingPlayerCombats > 0
        || (playerFaction != null && playerFaction.Units.Exists(static unit => unit != null && unit.IsMoving));
    public bool CanUseTurnControls => playerTurn && playerFaction != null && !HasOpenDialog
        && !IsResolvingPlayerAction && (UIManager.instance == null || !UIManager.instance.HasOpenManagementDialog);
    public bool CanUseMapControls => IsMapOpen && CanUseTurnControls;
    public Unit SelectedMapUnit => IsSelectableMapUnit(curUnit) ? curUnit : null;
    public bool CanSelectNextUnit
    {
        get
        {
            if (playerFaction == null)
                return false;

            foreach (Unit unit in playerFaction.Units)
            {
                if (unit != curUnit && IsSelectableMapUnit(unit))
                    return true;
            }

            return false;
        }
    }

    public static GameManager instance;

    void Awake()
    {
        instance = this;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        SetUpFaction();
        SelectPlayerFaction();
        DetermineOcean();
        GenerateAllHexes();

        GenerateAllEuropeanShips();
        GenerateAllEuropeanExplorerUnits();
        GenerateAllNativeTowns();
        GenerateAllNativeUnits();

        ShowFirstKingDialogText();
    }

    // Update is called once per frame
    void Update()
    {
        Keyboard keyboard = Keyboard.current;
        if (keyboard == null)
            return;

        if (ShipTradePartner != null)
        {
            if (keyboard.escapeKey.wasPressedThisFrame)
                CloseShipTrade();
            return;
        }

        if (keyboard.iKey.wasPressedThisFrame)
            ToggleHexText();

        if (keyboard.tabKey.wasPressedThisFrame)
            SelectNextPlayerUnit();

        if (keyboard.backspaceKey.wasPressedThisFrame)
            Endturn();

        if (keyboard.eKey.wasPressedThisFrame)
            EuropePanel();

        if (keyboard.enterKey.wasPressedThisFrame)
            OpenSelectedTown();

        if (keyboard.pKey.wasPressedThisFrame)
            OrderPioneer(false);

        if (keyboard.bKey.wasPressedThisFrame)
            OrderPioneer(true);
    }

    private void GenerateAllHexes()
    {
        for (int x = 0; x < WIDTH; x++)
        {
            for (int y = 0; y < HEIGHT; y++)
            {
                Vector3 hexPos = grid.GetCellCenterWorld(new Vector3Int(x, y));
                //Debug.Log(hexPos);

                GameObject hexObj = Instantiate(hexPrefab, hexPos, Quaternion.identity, hexParent);
                Hex hex = hexObj.GetComponent<Hex>();

                int n = Random.Range(oceanEdgeIndex - 3, oceanEdgeIndex + 4);

                if (x >= n)
                    hex.HexInit(x, y, hexPos, this, 0);//Ocean
                else
                {
                    /*int i = Random.Range(1, hexData.Length);
                    hex.HexInit(x, y, hexPos, this, i);//Land*/
                    GenerateAllBiomes(x, y, hex, hexPos);//Land
                }

                //Debug.Log($"{x}:{y}");
                allHexes[x, y] = hex;
            }
        }
    }

    private void ToggleHexText()
    {
        foreach (Hex hex in allHexes)
            hex.ToggleAllBasicText(!showingText);

        showingText = !showingText;
    }

    private void DetermineOcean()
    {
        oceanEdgeIndex = WIDTH - Random.Range(7, 10);
        //Debug.Log($"min:{oceanEdgeIndex}");
    }

    private void SetUpFaction()
    {
        for (int i = 0; i < factions.Length; i++)
        {
            factions[i].FactionInit(factionData[i]);
        }
    }

    public void SelectPlayerFaction()
    {
        int i = Settings.playerNationId;
        playerFaction = factions[i];
    }

    private void GenerateEuropeanShip(Faction faction, int yPos)
    {
        int x = WIDTH - 2; //near right edge of a map
        int y = yPos;
        Hex hex = allHexes[x, y];

        GameObject obj = Instantiate(navalUnitPrefab, hex.Pos, Quaternion.identity, faction.UnitParent);
        NavalUnit ship = obj.GetComponent<NavalUnit>();

        int shipType = faction == playerFaction ? (int)NavalUnitType.Caravel : (int)NavalUnitType.Merchantman;
        ship.UnitInit(this, faction, navalUnitData[shipType]);
        ship.SetupPosition(hex);
        faction.Units.Add(ship); //First Unit of European nations is a ship
        hex.UnitsInHex.Add(ship);

        if (faction == playerFaction)
        {
            ClearDarkFogAroundUnit(ship);
            SelectPlayerUnit(ship);
            CameraController.instance.MoveCamera(ship.CurPos);
            ship.Visible = true;
        }
        else
        {
            ship.AddCargo(0, ShipTradeToolsId, 2 * ShipTradeToolsReceived);
            Hex destinationHex = FindNearestLandHexToLand(yPos);
            if (destinationHex != null)
                ship.SetUnitDestination(destinationHex);
        }
    }

    private void GenerateAllEuropeanShips()
    {
        int interval = HEIGHT / 5;
        int n = HEIGHT;

        List<int> spots = new List<int>();

        for (int i = 0; i < 5; i++)
        {
            n -= Random.Range(5, interval);
            spots.Add(n);
        }

        for (int i = 0; i < 5; i++)
        {
            int index = Random.Range(0, spots.Count);
            int yPosition = spots[index];
            spots.RemoveAt(index);
            GenerateEuropeanShip(factions[i], yPosition);
        }
    }

    public void ShowToggleBorder(Unit unit)
    {
        if (unit.Faction == playerFaction)
            unit.ToggleBorder(true, SelectionColor);
        else
            unit.ToggleBorder(true, Color.red);
    }

    public void ClearToggleBorder(Unit unit)
    {
        unit.ToggleBorder(false, Color.green);
    }

    public void FocusPlayerUnit(Unit unit)
    {
        ShowToggleBorder(unit);
    }

    public void ClearDarkFogAroundUnit(Unit unit)
    {
        if (unit == null || unit.CurHex == null)
            return;

        foreach (Hex hex in GetUnitSight(unit))
            hex.DiscoverHex();
    }

    public void SelectPlayerUnit(Unit unit)
    {
        if (unit == null)
            return;

        if (curUnit != null)
        {
            ClearToggleBorder(curUnit);
            curUnit.SetUnitToNormalLayerOrder();

            if (curUnit.UnitStatus == UnitStatus.OnBoard)
                curUnit.gameObject.SetActive(false);
        }

        if (IsSelectableMapUnit(unit) && unit.UnitType == UnitType.Land)
        {
            unit.gameObject.SetActive(true);
            unit.SetUnitToFrontLayerOrder();
        }

        curUnit = unit;

        if (unit.CurHex != null && unit.UnitStatus != UnitStatus.Hidden)
            CameraController.instance.MoveCamera(curUnit.transform.position);

        HideOtherLandUnits(curUnit);
        FocusPlayerUnit(curUnit);
        //Debug.Log(curUnit);
    }

    public void TrySelectMapUnit(Unit unit)
    {
        if (CanUseMapControls && IsSelectableMapUnit(unit) && unit.Faction == playerFaction)
            SelectPlayerUnit(unit);
    }

    private static bool IsSelectableMapUnit(Unit unit) => unit != null && unit.CurHex != null
        && unit.UnitStatus != UnitStatus.Hidden && unit.UnitStatus != UnitStatus.WorkInField
        && unit.UnitStatus != UnitStatus.WorkInTown
        && (unit.UnitStatus != UnitStatus.OnBoard
            || (unit is LandUnit passenger && passenger.TransportShip != null && passenger.TransportShip.CurHex != null));

    public MapAction GetMapAction(Unit unit, Hex hex, out Unit defender)
    {
        defender = null;
        if (unit == null || unit.IsMoving || hex == null
            || (unit.UnitStatus != UnitStatus.None && unit.UnitStatus != UnitStatus.OnBoard
                && unit.UnitStatus != UnitStatus.Fortified))
            return MapAction.None;

        defender = HexCalculator.CheckIfThisHexHasOtherFactionUnit(hex, unit.Faction);
        if (defender != null)
        {
            if (unit is NavalUnit ship)
            {
                foreach (Unit occupant in hex.UnitsInHex)
                {
                    if (occupant is NavalUnit partner && CanParleyWithShip(ship, partner))
                    {
                        defender = partner;
                        return MapAction.Trade;
                    }
                }
            }
            return MapAction.Attack;
        }

        if (hex.Town != null && hex.Town.Faction != unit.Faction)
            return MapAction.None;

        if (unit.UnitType == UnitType.Naval)
            return hex.HexType == HexType.Ocean || (hex.Town != null && hex.Town.Faction == unit.Faction)
                ? MapAction.Move : MapAction.None;

        if (hex.HexType != HexType.Ocean)
            return unit.UnitStatus == UnitStatus.OnBoard ? MapAction.Land : MapAction.Move;

        return unit.UnitStatus != UnitStatus.OnBoard && CheckIfHexHasOurShipToBoard(hex) != null
            ? MapAction.Board : MapAction.None;
    }

    public void IssueMapOrder(Hex hex, Unit clickedUnit = null)
    {
        if (!CanUseMapControls || !IsSelectableMapUnit(curUnit) || !CheckIfHexIsAdjacent(curUnit.CurHex, hex))
            return;

        MapAction action = GetMapAction(curUnit, hex, out Unit defender);
        if (action == MapAction.None)
            return;

        if (clickedUnit != null && clickedUnit.CurHex == hex && clickedUnit.Faction != curUnit.Faction)
        {
            defender = clickedUnit;
            action = curUnit is NavalUnit ship && clickedUnit is NavalUnit partner && CanParleyWithShip(ship, partner)
                ? MapAction.Trade : MapAction.Attack;
        }

        if (action == MapAction.Trade)
        {
            if (defender.Faction.MetByPlayer)
                ShipTradePartner = (NavalUnit)defender;
            else
            {
                curForeignFaction = defender.Faction;
                DialogManager.instance.ToggleForeignDialog(true);
            }
            return;
        }

        if (!curUnit.HasMovePointsFor(hex))
            return;

        if (action != MapAction.Attack)
        {
            curUnit.PrepareMoveToHex(hex);
            return;
        }

        if (defender.Faction.AtPeaceWithPlayer)
            ToAttackNationAtPeace(defender);
        else
            curUnit.AttackUnit(hex, defender);
    }

    private bool CanParleyWithShip(NavalUnit ship, NavalUnit partner)
        => ship != null && partner != null && ship.Faction == playerFaction && ship.Faction.IsEuropean
        && partner.Faction != ship.Faction && partner.Faction.IsEuropean && partner.Faction.AtPeaceWithPlayer
        && ship.UnitStatus == UnitStatus.None && partner.UnitStatus == UnitStatus.None
        && !ship.IsMoving && !partner.IsMoving && partner.CurHex != null && partner.CurHex.Visible
        && partner.isActiveAndEnabled && ship.isActiveAndEnabled;

    private bool CanContinueShipTrade(out NavalUnit ship, out NavalUnit partner)
    {
        ship = curUnit as NavalUnit;
        partner = ShipTradePartner;
        return playerTurn && IsMapOpen && !IsResolvingPlayerAction && !DialogManager.instance.HasOpenDialog
            && CanParleyWithShip(ship, partner) && partner.Faction.MetByPlayer
            && CheckIfHexIsAdjacent(ship.CurHex, partner.CurHex)
            && ship.CurHex.UnitsInHex.Contains(ship) && partner.CurHex.UnitsInHex.Contains(partner);
    }

    public void CloseShipTrade() => ShipTradePartner = null;

    public bool CanAttackShipTradePartner => CanContinueShipTrade(out NavalUnit ship, out NavalUnit partner)
        && ship.HasMovePointsFor(partner.CurHex);

    public void AttackShipTradePartner()
    {
        if (!CanAttackShipTradePartner)
            return;

        NavalUnit partner = ShipTradePartner;
        CloseShipTrade();
        ToAttackNationAtPeace(partner);
    }

    public string PreviewShipTrade(int productId, out bool canExchange)
    {
        string summary = PlanShipTrade(productId, out List<Cargo> shipHold, out _, out _, out _);
        canExchange = shipHold != null;
        return summary;
    }

    public string ExchangeShipCargo(int productId)
    {
        string summary = PlanShipTrade(productId, out List<Cargo> shipHold, out List<Cargo> partnerHold,
            out NavalUnit ship, out NavalUnit partner);
        if (shipHold == null)
            return summary;

        ship.CargoList = shipHold;
        partner.CargoList = partnerHold;
        return $"Exchanged {ShipTradeGoodsCost} {productData[productId].productName} for {ShipTradeToolsReceived} tools.";
    }

    private string PlanShipTrade(int productId, out List<Cargo> shipHold, out List<Cargo> partnerHold,
        out NavalUnit ship, out NavalUnit partner)
    {
        shipHold = null;
        partnerHold = null;
        if (!CanContinueShipTrade(out ship, out partner))
            return "The ships can no longer trade.";

        if (productId < FirstShipTradeProductId || productId >= FirstShipTradeProductId + ShipTradeOfferCount)
            return "This product is not part of the offer.";

        if (partner.CargoQuantity(ShipTradeToolsId) < ShipTradeToolsReceived)
            return "The other ship has run out of tools.";

        int available = ship.CargoQuantity(productId);
        if (available < ShipTradeGoodsCost)
            return $"You carry {available} of {ShipTradeGoodsCost} required.";

        List<Cargo> newShipHold = ship.PlanCargoExchange(productId, ShipTradeGoodsCost,
            ShipTradeToolsId, ShipTradeToolsReceived);
        if (newShipHold == null)
            return "Your hold has no room for the tools.";

        partnerHold = partner.PlanCargoExchange(ShipTradeToolsId, ShipTradeToolsReceived,
            productId, ShipTradeGoodsCost);
        if (partnerHold == null)
            return "The other ship has no room for this cargo.";

        shipHold = newShipHold;
        return $"Hold slots after trade: {newShipHold.Count + ship.Passengers.Count}/{ship.CargoHoldNum} yours"
            + $" · {partnerHold.Count + partner.Passengers.Count}/{partner.CargoHoldNum} theirs";
    }

    public void OrderPioneer(bool build)
    {
        if (!CanUseMapControls || curUnit is not LandUnit pioneer)
            return;

        if (build)
            pioneer.BuildSettlement();
        else
            pioneer.ClearingLand();
    }

    public void OpenSelectedTown()
    {
        if (curUnit != null && curUnit.CanEnterTown)
            SetupCurrentTown(curUnit.CurHex.Town);
    }

    public bool CheckIfHexIsAdjacent(Hex centerHex, Hex targetHex)
    {
        if (centerHex == null || targetHex == null)
            return false;

        List<Hex> adjHexes = HexCalculator.GetHexAround(allHexes, centerHex);

        return (adjHexes.Contains(targetHex)) ? true : false;
    }

    public void LeaveSeenFogAroundUnit(Unit unit)
    {
        foreach (Hex hex in GetUnitSight(unit))
            hex.SeenHex();
    }

    private IEnumerable<Hex> GetUnitSight(Unit unit)
    {
        Hex center = unit.CurHex;
        yield return center;
        int range = unit.UnitStatus == UnitStatus.OnBoard ? 1 : unit.VisualRange;
        List<Hex> ring = HexCalculator.GetHexAround(allHexes, center);
        if (range <= 1)
        {
            foreach (Hex hex in ring)
                yield return hex;
            yield break;
        }

        var visited = new HashSet<Hex>(ring) { center };
        for (int distance = 1; distance <= range && ring.Count > 0; distance++)
        {
            foreach (Hex hex in ring)
                yield return hex;

            if (distance == range)
                yield break;

            var nextRing = new List<Hex>();
            foreach (Hex hex in ring)
            {
                foreach (Hex neighbor in HexCalculator.GetHexAround(allHexes, hex))
                {
                    if (visited.Add(neighbor))
                        nextRing.Add(neighbor);
                }
            }
            ring = nextRing;
        }
    }

    public void ClearDarkFogAroundEveryUnit(Faction faction)
    {
        foreach (Unit unit in faction.Units)
        {
            //Debug.Log($"{unit.UnitName} discovers:");
            ClearDarkFogAroundUnit(unit);
        }
    }

    private void GenerateBiome(int x, int y, Hex hex, Vector3 hexPos, int defaultTerrain, List<int> otherTerrain)
    {
        int n = Random.Range(1, 101);

        if (n <= 50)
            hex.HexInit(x, y, hexPos, this, defaultTerrain);//Main Biome Land
        else
        {
            int i = Random.Range(0, otherTerrain.Count);
            hex.HexInit(x, y, hexPos, this, otherTerrain[i]);//Other Biome Land
        }
    }

    private void GenerateAllBiomes(int x, int y, Hex hex, Vector3 hexPos)
    {
        int n = Random.Range(1, 101);

        //Arctic
        if ((y >= 0 && y < ARCTICSOUTH) || (y >= ARCTICNORTH && y < HEIGHT))
        {
            GenerateBiome(x, y, hex, hexPos, 8, new List<int> { 5 });//Tundra
        }

        //Tundra
        else if ((y >= ARCTICSOUTH && y < TUNDRASOUTH) || (y >= TUNDRANORTH && y < ARCTICNORTH))
        {
            GenerateBiome(x, y, hex, hexPos, 5, new List<int> { 1 });//Grassland
        }

        //Grassland
        else if ((y >= TUNDRASOUTH && y < GRASSSOUTH) || (y >= GRASSNORTH && y < TUNDRANORTH))
        {
            GenerateBiome(x, y, hex, hexPos, 1, new List<int> { 2, 5 });//Prairie, Tundra
        }

        //Prairie
        else if ((y >= GRASSSOUTH && y < PRAIRIESOUTH) || (y >= PRAIRIENORTH && y < GRASSNORTH))
        {
            GenerateBiome(x, y, hex, hexPos, 2, new List<int> { 1, 3, 4 });//Grassland, Savanna, Plain
        }

        //Savanna
        else if ((y >= PRAIRIESOUTH && y < SAVANNASOUTH) || (y >= SAVANNANORTH && y < PRAIRIENORTH))
        {
            GenerateBiome(x, y, hex, hexPos, 3, new List<int> { 1, 2, 4, 6 });//Grassland, Prairie, Plain, Desert
        }

        //Tropical
        else if ((y >= SAVANNASOUTH && y < TROPICALSOUTH) || (y >= 30 && y < SAVANNANORTH))
        {
            GenerateBiome(x, y, hex, hexPos, 4, new List<int> { 1, 7 });//Plain, Swamp
        }

        //**Special Conditions**
        //Hills
        if (n > 80)
        {
            hex.ClearForest();
            GenerateBiome(x, y, hex, hexPos, 9, new List<int> { 10 });//Mountains
        }
    }

    private void GeneratePassengerUnit(Faction faction, Hex hex, int unitId, bool show, NavalUnit ship)//ship passengers
    {
        GameObject obj = Instantiate(landUnitPrefab, hex.Pos, Quaternion.identity, ship.PassengerParent.transform);
        LandUnit unit = obj.GetComponent<LandUnit>();

        unit.UnitInit(this, UIManager.instance, faction, landUnitData[unitId]);
        unit.SetupPosition(hex);

        unit.UnitStatus = UnitStatus.OnBoard;
        unit.TransportShip = ship;
        obj.SetActive(false);

        faction.Units.Add(unit);
        ship.Passengers.Add(unit);
    }

    private void GenerateAllEuropeanExplorerUnits()
    {
        for (int i = 0; i < 5; i++)
        {
            NavalUnit firstShip = factions[i].Units[0].gameObject.GetComponent<NavalUnit>();

            GeneratePassengerUnit(factions[i], firstShip.CurHex, 1, false, firstShip); //Veteran Soldiers
            GeneratePassengerUnit(factions[i], firstShip.CurHex, 2, false, firstShip); //Hardy Pioneers
        }
    }

    public void SelectNextPlayerUnit()
    {
        if (!CanUseMapControls)
            return;

        List<Unit> units = playerFaction.Units;
        int currentIndex = units.IndexOf(curUnit);
        for (int offset = 1; offset <= units.Count; offset++)
        {
            Unit unit = units[(currentIndex + offset) % units.Count];
            if (unit == curUnit || !IsSelectableMapUnit(unit))
                continue;

            SelectPlayerUnit(unit);
            return;
        }
    }

    public void GenerateTown(Faction faction, Hex curHex)
    {
        GameObject obj = Instantiate(townPrefab, curHex.Pos, Quaternion.identity, faction.TownParent);
        Town town = obj.GetComponent<Town>();

        town.TownInit(this, faction);
        town.CurHex = curHex;
        town.CurPos = town.CurHex.Pos;
        faction.Towns.Add(town);

        curHex.HasTown = true;
        curHex.Town = town;

        curTown = town;
    }

    private void GenerateAllNativeTowns()
    {
        for (int i = 5; i < factions.Length; i++)
        {
            nativeTownNum = Random.Range(5, 10);

            for (int j = 0; j < nativeTownNum; j++)
            {
                int landEdge = oceanEdgeIndex - 1;

                int x = Random.Range(0, landEdge);
                int y = Random.Range(0, HEIGHT);
                Hex hex = allHexes[x, y];

                if (HexCalculator.CheckIfHexAroundHasTown(allHexes, hex))
                    continue;

                if (hex.HexType == HexType.Mountains || hex.HexType == HexType.Ocean)
                    continue;

                if (hex.HexType != HexType.Ocean)
                    GenerateTown(factions[i], hex);
            }
        }
    }

    private void GenerateLandUnit(Faction faction, Hex hex, int unitId, bool show)//normal land units
    {
        GameObject obj = Instantiate(landUnitPrefab, hex.Pos, Quaternion.identity, faction.UnitParent);
        LandUnit unit = obj.GetComponent<LandUnit>();

        unit.UnitInit(this, UIManager.instance, faction, landUnitData[unitId]);
        unit.SetupPosition(hex);
        unit.ShowHideSprite(show);

        faction.Units.Add(unit);
    }

    private void GenerateAllNativeUnits()
    {
        for (int i = 5; i < factions.Length; i++)
        {
            foreach (Town town in factions[i].Towns)
            {
                int id = factions[i].IsTropicalNatives ? 4 : 3;  //Tropical or Plain Indians

                for (int j = 0; j < 2; j++)
                {
                    GenerateLandUnit(factions[i], town.CurHex, id, false);
                }
            }
        }
    }

    public void CheckUnitClearingLand(Faction faction, Unit unit)
    {
        if (unit.UnitStatus == UnitStatus.Clearing)
        {
            unit.CurHex.ClearForest();
            unit.UnitStatus = UnitStatus.None;
            unit.ChangeStatusIcon();
        }
    }

    public void CheckUnitBuildingSettlement(Faction faction, Unit unit)
    {
        if (unit.UnitStatus == UnitStatus.Building)
        {
            GenerateTown(faction, unit.CurHex);
            unit.UnitStatus = UnitStatus.None;
            unit.ChangeStatusIcon();
        }
    }

    public void ResetAllUnits(Faction faction)
    {
        foreach (Unit unit in faction.Units)
        {
            CheckUnitClearingLand(faction, unit);
            CheckUnitBuildingSettlement(faction, unit);
            unit.MovePoint = unit.MovePointMax;
        }
    }

    public void SelectAiUnit(Unit unit)
    {
        //Debug.Log($"{unit.Faction}:{unit.UnitName}");

        if (curUnit != null)
            ClearToggleBorder(curUnit);

        curAiUnit = unit;
        //UpdateCanGoHex();

        FocusPlayerUnit(curAiUnit);
        //Debug.Log($"{curAiUnit.Faction}:{curAiUnit.UnitName}");
    }

    public void SelectPlayerFirstUnit()
    {
        Unit firstUnit = playerFaction.Units.Find(IsSelectableMapUnit);
        if (firstUnit != null)
        {
            SelectPlayerUnit(firstUnit);
            if (firstUnit.CurHex != null && firstUnit.UnitStatus != UnitStatus.Hidden)
                CameraController.instance.MoveCamera(firstUnit.CurPos);
        }
    }

    public void Endturn()
    {
        if (!CanUseTurnControls)
            return;

        if (curUnit != null)
            curUnit.ToggleBorder(false, Color.green);

        year++;
        DialogManager.instance.ToggleAiMoveDialog(true);

        UIManager.instance.CheckActiveUIPanel();
        EuropeManager.instance.UpdateShipInTransitTurn();

        Debug.Log("End Turn");
        playerTurn = false;
        AIManager.instance.StartAITurn();
    }

    public NavalUnit CheckIfHexHasOurShipToBoard(Hex hex)
    {
        foreach (Unit unit in hex.UnitsInHex)
        {
            if (unit is NavalUnit ship && ship != null && ship.Faction == playerFaction
                && ship.HasRoomForPassenger)
                return ship;
        }
        return null;
    }

    public void SetupCurrentTown(Town town)//setup town panel
    {
        if (!CanUseMapControls || town == null || town.Faction != playerFaction)
            return;

        curTown = town;
        Hex[] aroundHexes = HexCalculator.GetHexAroundToArray(allHexes, curTown.CurHex);

        UIManager.instance.ToggleTownPanel(true);
        UIManager.instance.SetupCurrentTown(curTown.CurHex, aroundHexes);
    }

    public void AccumulateStockAllTowns()
    {
        for (int i = 0; i < factions.Length; i++)
        {
            for (int j = 0; j < factions[i].Towns.Count; j++)
            {
                factions[i].Towns[j].AccumulateToWarehouse();
            }
        }
    }

    public void StartNewTurn()
    {
        playerTurn = true;
        SelectPlayerFirstUnit();
        AccumulateStockAllTowns();

        EuropeManager.instance.RandomImmigrantsToNewWorld();

        EuropeManager.instance.ConsumeEUStock();

        DialogManager.instance.ToggleAiMoveDialog(false);
    }

    public void HideOtherLandUnits(Unit thisUnit)
    {
        if (thisUnit == null || thisUnit.CurHex == null)
            return;

        foreach (Unit other in thisUnit.CurHex.UnitsInHex)
        {
            if (other != null && other != thisUnit && other.UnitType == UnitType.Land && other.Faction == playerFaction)
                other.gameObject.SetActive(false);
        }
    }

    public void ShowOtherLandUnits(Unit thisUnit)
    {
        if (thisUnit == null || thisUnit.CurHex == null)
            return;

        foreach (Unit other in thisUnit.CurHex.UnitsInHex)
        {
            if (other != null && other.UnitType == UnitType.Land && other.Faction == playerFaction)
            {
                if (other != thisUnit && other.UnitStatus != UnitStatus.WorkInField
                    && other.UnitStatus != UnitStatus.WorkInTown && other.UnitStatus != UnitStatus.OnBoard)
                {
                    other.gameObject.SetActive(true);
                    return;
                }
            }
        }
    }

    public void EuropePanel()
    {
        if (CanUseTurnControls)
            UIManager.instance.CheckEuropePanel();
    }

    public void CheckShipToEurope()
    {
        //Debug.Log("Checking Ship");
        foreach (Unit unit in playerFaction.Units)
        {
            if (unit.UnitType == UnitType.Naval && unit.CurHex != null)
            {
                if (unit.CurHex.X == WIDTH - 1)
                {
                    NavalUnit ship = (NavalUnit)unit;
                    CameraController.instance.MoveCamera(unit.CurPos);

                    //Debug.Log("Go to Europe?");
                    EuropeManager.instance.QuestionGoToEurope(ship);
                }
            }
        }
    }

    public void ArriveFromEurope(NavalUnit ship)
    {
        if (ship == null)
            return;

        int x = WIDTH - 2; //near right edge of a map
        int y = Random.Range(0, HEIGHT);
        Hex hex = allHexes[x, y];

        if (ship.CurHex != null)
            ship.CurHex.UnitsInHex.RemoveAll(unit => unit == ship);
        if (!playerFaction.Units.Contains(ship))
            playerFaction.Units.Add(ship);

        ship.SetupPosition(hex);
        ship.transform.position = ship.CurPos;
        ship.UnitStatus = UnitStatus.None;
        hex.UnitsInHex.Add(ship);
        ship.UpdatePassengerPositions(hex);
        ship.gameObject.SetActive(true);

        ClearDarkFogAroundUnit(ship);
        SelectPlayerUnit(ship);
        ship.Visible = true;
    }

    private IEnumerator ShowCasualtyReportWait(float seconds)
    {
        //attacking animation
        yield return new WaitForSeconds(seconds);
        Debug.Log("Show Combat Dialog");
        DialogManager.instance.ToggleCombatPanel(true);
    }

    private void CalculateCombatLogic(Unit ourUnit, Unit enemyUnit)
    {
        if (ourUnit.Strength > enemyUnit.Strength)
        {
            winner = ourUnit;
            loser = enemyUnit;
        }
        else if (ourUnit.Strength < enemyUnit.Strength)
        {
            winner = enemyUnit;
            loser = ourUnit;
        }
        else//draw
        {
            int n = Random.Range(0, 2);

            if (n == 0)
            {
                winner = ourUnit;
                loser = enemyUnit;
            }
            else
            {
                winner = enemyUnit;
                loser = ourUnit;
            }
        }
    }

    public void SetupDeadUnit(Unit deadUnit)
    {
        if (deadUnit == null)
            return;

        if (deadUnit is NavalUnit ship)
        {
            foreach (LandUnit passenger in ship.Passengers)
            {
                if (passenger != null)
                    RemoveDeadUnit(passenger);
            }
            ship.Passengers.Clear();
        }
        else if (deadUnit is LandUnit landUnit && landUnit.TransportShip != null)
            landUnit.TransportShip.Passengers.Remove(landUnit);

        RemoveDeadUnit(deadUnit);
    }

    private void RemoveDeadUnit(Unit unit)
    {
        if (unit.CurHex != null)
        {
            unit.CurHex.UnitsInHex.RemoveAll(other => other == unit);
            if (unit is LandUnit worker && worker.UnitStatus == UnitStatus.WorkInTown && unit.CurHex.Town != null)
                unit.CurHex.Town.RemoveWorkshopWorker(worker);
        }

        unit.Faction.Units.Remove(unit);
        if (curUnit == unit)
            curUnit = null;
        if (curTarget == unit)
            curTarget = null;
        if (curAiUnit == unit)
            curAiUnit = null;

        Destroy(unit.gameObject);
    }

    private void ShowMilitaryResultDialog(Unit winner, Unit loser)
    {
        Unit playerUnit = null;

        if (winner.Faction == playerFaction)
            playerUnit = winner;
        else if (loser.Faction == playerFaction)
            playerUnit = loser;

        if (playerUnit != null)
        {
            if (playerUnit.UnitType == UnitType.Naval)
                DialogManager.instance.ShowNavalCombatResult(winner, loser);
            else
                DialogManager.instance.ShowArmyCombatResult(winner, loser);
        }
        else if (winner.Faction.MetByPlayer || loser.Faction.MetByPlayer)
            DialogManager.instance.ShowScoutCombatResult(winner, loser);
    }

    private IEnumerator ShowUnitDies(float seconds, Unit winner, Unit loser, bool involvesPlayer)
    {
        yield return new WaitForSeconds(seconds);
        if (involvesPlayer)
            pendingPlayerCombats--;

        Debug.Log("Hide Combat Dialog");
        DialogManager.instance.ToggleCombatPanel(false);

        if (loser == null)
            yield break;

        //loser dies animation
        Debug.Log("Animation");

        SetupDeadUnit(loser);
        ShowMilitaryResultDialog(winner, loser);
    }

    public void StartCombat(Unit attacker, Unit defender)
    {
        DialogManager.instance.CombatAnalysisInit(attacker, defender);

        bool involvesPlayer = attacker.Faction == playerFaction || defender.Faction == playerFaction;
        if (involvesPlayer)
        {
            pendingPlayerCombats++;
            StartCoroutine(ShowCasualtyReportWait(0.5f));
        }

        CalculateCombatLogic(attacker, defender);

        StartCoroutine(ShowUnitDies(4f, winner, loser, involvesPlayer));
    }

    public void ShowFirstKingDialogText()
    {
        DialogManager.instance.ShowFirstKingQuestDialogText();
    }

    public bool CheckIfAroundHexHasTown(Hex hex)
    {
        return HexCalculator.CheckIfHexAroundHasTown(allHexes, hex);
    }

    public void CheckUnmetFaction(Unit unit)
    {
        Faction faction = null;

        if (unit.Faction == playerFaction)
            faction = HexCalculator.CheckNeverMetFaction(allHexes, unit);
        else if (unit.Faction.MetByPlayer == false)
            faction = HexCalculator.UnMetFactionCheckForPlayer(allHexes, unit);

        if (faction != null)
        {
            curForeignFaction = faction;
            DialogManager.instance.ToggleForeignDialog(true);
        }
    }

    public NavalUnit GenerateHiddenShip(int id)
    {
        GameObject obj = Instantiate(navalUnitPrefab, playerFaction.UnitParent);
        NavalUnit ship = obj.GetComponent<NavalUnit>();

        ship.UnitInit(this, playerFaction, navalUnitData[id]);
        playerFaction.Units.Add(ship);
        ship.UnitStatus = UnitStatus.Hidden;

        return ship;
    }

    public bool CheckShipPriceAndMoney(int i)
    {
        if (playerFaction.Money < navalUnitData[i].price)
            return false;
        else
            return true;
    }

    public void PayShipPrice(int i)
    {
        playerFaction.Money -= navalUnitData[i].price;
    }

    public bool CheckLandUnitPriceAndMoney(int i)
    {
        if (playerFaction.Money < landUnitData[i].price)
            return false;
        else
            return true;
    }

    public LandUnit GenerateLandUnitInEurope(int id)
    {
        GameObject obj = Instantiate(landUnitPrefab, playerFaction.UnitParent);
        obj.SetActive(false);
        LandUnit unit = obj.GetComponent<LandUnit>();

        unit.UnitInit(this, UIManager.instance, playerFaction, landUnitData[id]);
        unit.CurHex = null;
        playerFaction.Units.Add(unit);

        return unit;
    }

    public void PayUnitPrice(int i)
    {
        playerFaction.Money -= landUnitData[i].price;
    }

    public void CheckIfPassengerReadyToBoardShip(NavalUnit ship, Hex hex, Faction faction)
    {
        List<Unit> unitsToRemove = new List<Unit>();

        foreach (Unit unit in hex.UnitsInHex)
        {
            if (unit is LandUnit landUnit && landUnit.Faction == faction
                && landUnit.UnitStatus == UnitStatus.ToBoard && landUnit.TryBoardShip(ship))
            {
                landUnit.gameObject.SetActive(false);
                unitsToRemove.Add(landUnit);
            }
        }

        foreach (Unit unit in unitsToRemove)
            hex.UnitsInHex.Remove(unit);
    }

    public void CheckPassengerArriving(NavalUnit ship)
    {
        foreach (LandUnit unit in ship.Passengers)
        {
            //ArriveAtPort
            unit.UnitStatus = UnitStatus.None;
            unit.ChangeStatusIcon();
            unit.LeaveTransportShip();
        }
        ship.Passengers.Clear();
    }

    private Hex FindNearestLandHexToLand(int y)
    {
        int min = oceanEdgeIndex - 3;
        int max = oceanEdgeIndex + 4;

        Hex destHex = null;

        for (int x = min; x <= max; x++)
        {
            //Debug.Log($"checking:{x},{y}");
            if (allHexes[x, y].HexType != HexType.Ocean)
            {
                //Debug.Log($"found:{x},{y}");
                destHex = allHexes[x, y];
            }
        }
        return destHex;
    }

    public int GetIfProductIDDoubledFromExpert(Hex hex)
    {
        LandUnit landUnit = (LandUnit)hex.Labor;
        if (landUnit == null)
            return -1;

        int productID = -1;

        switch (landUnit.LandUnitType)
        {
            case LandUnitType.Farmers:
                if (hex.HexType != HexType.Ocean)
                    productID = 0;//Corn
                break;
            case LandUnitType.Fishermen:
                if (hex.HexType == HexType.Ocean)
                    productID = 0;//Fish
                break;
            case LandUnitType.SugarPlanters:
                productID = 1;
                break;
            case LandUnitType.TobaccoPlanters:
                productID = 2;
                break;
            case LandUnitType.CottonPlanters:
                productID = 3;
                break;
            case LandUnitType.FurTrappers:
                productID = 4;
                break;
            case LandUnitType.Lumberjacks:
                productID = 5;
                break;
            case LandUnitType.OreMiners:
                productID = 6;
                break;
            case LandUnitType.SilverMiners:
                productID = 7;
                break;
            case LandUnitType.Carpenters:
                productID = 16;//Hammers
                break;
            case LandUnitType.FirebrandPreachers:
                productID = 17;//Crosses
                break;
            case LandUnitType.Statesmen:
                productID = 18;//Bells
                break;
        }
        return productID;
    }

    public void ToAttackNationAtPeace(Unit defender)
    {
        if (defender.Faction != null)
        {
            curForeignFaction = defender.Faction;
            curTarget = defender;
            DialogManager.instance.ToggleArmyDialog(true);
            DialogManager.instance.WhetherToDeclareWarOnNation();
        }
    }

    public bool CheckIfHexAroundHasLand(Hex hex)
    {
        return HexCalculator.CheckIfHexAroundHasLand(allHexes, hex);
    }

    public void CheckIfFoundNewLand(Hex hex)
    {
        if (foundNewLand == false)
        {
            if (CheckIfHexAroundHasLand(hex))
            {
                DialogManager.instance.ToggleNewLandEvent(true);
                foundNewLand = true;
            }
        }
    }

    public void CheckIfFirstTimeMakeLandfall(Hex hex)
    {
        if (firstTimeMakeLandfall == false && hex.HexType != HexType.Ocean)
        {
            DialogManager.instance.ToggleMakeLandfallEvent(true);
            firstTimeMakeLandfall = true;
        }
    }
}

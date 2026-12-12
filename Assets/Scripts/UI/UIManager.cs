using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;

public class UIManager : MonoBehaviour
{
    [SerializeField]
    private GameObject townPanel;
    public GameObject TownPanel { get { return townPanel; } set { townPanel = value; } }

    [SerializeField] private RectTransform colonyHeader;
    [SerializeField] private RectTransform warehousePanel;
    private WorkshopPanel workshop;

    [SerializeField]
    private TerrainSlot centerSlot;

    [SerializeField]
    private TerrainSlot[] areaSlots;

    [SerializeField]
    private GameObject unitDragPrefab;

    [SerializeField]
    private GameObject outsideTownParent;

    [SerializeField]
    private GameObject yieldIconPrefab;
    public GameObject YieldIconPrefab { get { return yieldIconPrefab; } }

    [SerializeField]
    private List<GameObject> allUnitDrags;
    public List<GameObject> AllUnitDrags { get { return allUnitDrags; } set { allUnitDrags = value; } }

    [SerializeField]
    private TerrainSlot currentSlot;

    [SerializeField]
    private GameObject blockImage;

    [SerializeField]
    private GameObject professionPanel;

    [SerializeField]
    private TMP_Text labelQuestionText;

    [SerializeField]
    private TMP_Text[] btnYieldTexts;

    [SerializeField]
    private Transform foodParent;

    [SerializeField]
    private TMP_Text foodText;

    [SerializeField]
    private List<GameObject> foodIconList = new List<GameObject>();

    [SerializeField]
    private StockSlot[] stockSlots;

    [SerializeField]
    private CargoSlot[] cargoSlots;
    public CargoSlot[] CargoSlots { get { return cargoSlots; } }

    [SerializeField]
    private List<GameObject> allShipIcons;
    public List<GameObject> AllShipIcons { get { return allShipIcons; } set { allShipIcons = value; } }

    [SerializeField]
    private ShipInPort currentShipIcon; //current ship icon a player has selected

    [SerializeField]
    private GameObject shipInPortPrefab;

    [SerializeField]
    private GameObject portShipsParent;

    [SerializeField]
    private GameObject stockDragPrefab;
    public GameObject StockDragPrefab { get { return stockDragPrefab; } }

    [SerializeField]
    private GameObject cargoDragPrefab; //icon dragged from ship's cargo
    public GameObject CargoDragPrefab { get { return cargoDragPrefab; } }

    [SerializeField]
    private TMP_Text moneyText;

    [SerializeField]
    private TMP_Text moneyEuropeText;

    [Header("Europe")]
    [SerializeField]
    private GameObject europePanel;

    [SerializeField]
    private GameObject toEuropeShipsParent;

    [SerializeField]
    private GameObject fromEuropeShipsParent;

    [SerializeField]
    private List<GameObject> allShipToEuropeIcons;

    [SerializeField]
    private List<GameObject> allShipFromEuropeIcons;

    [SerializeField]
    private List<GameObject> allShipInEuropeIcons;
    public List<GameObject> AllShipInEuropeIcons { get { return allShipInEuropeIcons; } }

    [SerializeField]
    private GameObject europePortShipsParent;

    [SerializeField]
    private CargoSlot[] cargoSlotsEurope; //ship's cargo hold (Europe)
    public CargoSlot[] CargoSlotsEurope { get { return cargoSlotsEurope; } }

    [SerializeField]
    private StockSlot[] stockSlotsEurope; //Europe's port slot

    [SerializeField]
    private bool inEurope;
    public bool InEurope { get { return inEurope; } }

    [SerializeField]
    private GameObject shipDragPrefab; //ship icon drag
    public GameObject ShipDragPrefab { get { return shipDragPrefab; } }

    [SerializeField]
    private GameObject purchaseShipPanel;
    public GameObject PurchaseShipPanel { get { return purchaseShipPanel; } }
    [SerializeField]
    private Button shipCatalogRow;

    [SerializeField]
    private LandUnit curLandUnit;
    public LandUnit CurLandUnit { get { return curLandUnit; } set { curLandUnit = value; } }

    [SerializeField]
    private GameObject orderPanel;
    public GameObject OrderPanel { get { return orderPanel; } set { orderPanel = value; } }

    [SerializeField]
    private GameObject trainUnitPanel;
    public GameObject TrainUnitPanel { get { return trainUnitPanel; } }
    [SerializeField]
    private Button trainCatalogRow;

    private bool shipCatalogReady;
    private bool trainCatalogReady;

    [SerializeField]
    private GameObject europePortUnitParent;

    [SerializeField]
    private List<GameObject> waitingLandUnitsInEuropeIcons; //icons of people waiting at the port
    public List<GameObject> WaitingLandUnitsInEuropeIcons { get { return waitingLandUnitsInEuropeIcons; } }

    [SerializeField]
    private UnitDrag curUnitIcon; //current land Unit icon a player has selected
    public UnitDrag CurUnitIcon { get { return curUnitIcon; } set { curUnitIcon = value; } }

    [Header("Management screen readouts")]
    [SerializeField] private TMP_Text townCargoText;
    [SerializeField] private TMP_Text europeCargoText;
    [SerializeField] private TMP_Text townFeedback;
    [SerializeField] private TMP_Text europeFeedback;
    [SerializeField] private TMP_Text orderTitle;
    [SerializeField] private GameObject europeBlockImage;

    public bool HasOpenManagementDialog => orderPanel.activeSelf
        || (townPanel.activeInHierarchy && professionPanel.activeSelf)
        || (europePanel.activeInHierarchy && (purchaseShipPanel.activeSelf || trainUnitPanel.activeSelf));

    public static UIManager instance;

    void Awake()
    {
        instance = this;
        MakeRosterScrollable(outsideTownParent);
        MakeRosterScrollable(portShipsParent);
        MakeRosterScrollable(europePortShipsParent);
        MakeRosterScrollable(europePortUnitParent);
        MakeRosterScrollable(toEuropeShipsParent);
        MakeRosterScrollable(fromEuropeShipsParent);
    }

    private static void MakeRosterScrollable(GameObject roster)
    {
        RectTransform content = (RectTransform)roster.transform;
        var scroller = new GameObject(roster.name + " viewport", typeof(RectTransform),
            typeof(RectMask2D), typeof(ScrollRect));
        scroller.layer = roster.layer;
        RectTransform viewport = (RectTransform)scroller.transform;
        viewport.SetParent(content.parent, false);
        viewport.SetSiblingIndex(content.GetSiblingIndex());
        viewport.anchorMin = content.anchorMin;
        viewport.anchorMax = content.anchorMax;
        viewport.pivot = content.pivot;
        viewport.sizeDelta = content.sizeDelta;
        viewport.anchoredPosition = content.anchoredPosition;
        float height = content.sizeDelta.y;

        content.SetParent(viewport, false);
        content.anchorMin = Vector2.up;
        content.anchorMax = Vector2.one;
        content.pivot = new Vector2(.5f, 1);
        content.sizeDelta = new Vector2(0, height);
        content.anchoredPosition = Vector2.zero;
        content.gameObject.AddComponent<LayoutElement>().minHeight = height;
        content.gameObject.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;

        ScrollRect scroll = scroller.GetComponent<ScrollRect>();
        scroll.viewport = viewport;
        scroll.content = content;
        scroll.horizontal = false;
        scroll.movementType = ScrollRect.MovementType.Clamped;
        scroll.scrollSensitivity = 30;
    }

    private void Update()
    {
        if (Keyboard.current == null || !Keyboard.current.escapeKey.wasPressedThisFrame
            || DialogManager.instance.HasOpenDialog)
            return;

        if (orderPanel.activeSelf)
            ToggleOrderPanel(false);
        else if (europePanel.activeInHierarchy)
        {
            if (purchaseShipPanel.activeSelf)
                TogglePurchasePanel(false);
            else if (trainUnitPanel.activeSelf)
                ToggleTrainPanel(false);
            else
                ToggleEuropePanel(false);
        }
        else if (townPanel.activeInHierarchy && !professionPanel.activeSelf)
            ToggleTownPanel(false);
    }

    public void ShowManagementFeedback(string message)
    {
        (inEurope ? europeFeedback : townFeedback).text = message;
    }

    public void RefreshMarketPrices()
    {
        foreach (StockSlot slot in stockSlotsEurope)
            slot.RefreshReadout();
    }

    private void UpdateCargoReadout(NavalUnit ship)
    {
        TMP_Text label = inEurope ? europeCargoText : townCargoText;
        if (ship != null)
        {
            int slots = ship.CargoHoldNum - ship.Passengers.Count;
            label.text = $"{ship.UnitName} hold  ·  {ship.CargoList.Count}/{slots} cargo slots";
        }
        else
        {
            label.text = inEurope ? "No ship in port. A docked ship is needed to trade."
                : "No ship docked. Sail a ship to this colony to load goods.";
        }
    }

    public void SetupHexSlots(Hex centerHex, Hex[] aroundHexes)
    {
        centerSlot.HexSlotInit(centerHex);

        //Setup auto Food production on CenterSlot
        if (centerSlot.Hex.YieldID == -1)
            centerSlot.SelectYield(0); //Change to Food
        else
            centerSlot.AdjustActualYield(); //Already Food

        for (int i = 0; i < areaSlots.Length; i++)
        {
            areaSlots[i].HexSlotInit(aroundHexes[i]);
        }
    }

    public void DestroyOldUnitDrag()
    {
        if (inEurope)
        {
            foreach (GameObject obj in waitingLandUnitsInEuropeIcons)
            {
                Destroy(obj);
            }
            waitingLandUnitsInEuropeIcons.Clear();
        }
        else
        {
            foreach (GameObject obj in allUnitDrags)
            {
                Destroy(obj);
            }
            allUnitDrags.Clear();
        }
    }

    private void HideUnitWorkInTown(Hex hex)
    {
        foreach (Unit unit in hex.UnitsInHex)
        {
            if (unit != null && (unit.UnitStatus == UnitStatus.WorkInField || unit.UnitStatus == UnitStatus.WorkInTown))
                unit.gameObject.SetActive(false);
        }
    }

    public void SetupUnitDragOutsideTown(Hex hex)
    {
        foreach (Unit unit in hex.UnitsInHex)
        {
            if (unit != null && unit.Faction == hex.Town.Faction && unit.UnitType == UnitType.Land
                && (unit.UnitStatus == UnitStatus.None || unit.UnitStatus == UnitStatus.ToBoard))
            {
                GameObject unitObj = Instantiate(unitDragPrefab, outsideTownParent.transform);
                allUnitDrags.Add(unitObj);

                UnitDrag unitDrag = unitObj.GetComponent<UnitDrag>();
                unitDrag.UnitInit((LandUnit)unit);
                unitDrag.CheckStatusIcon();
            }
        }
    }

    public void SetupUnitDragWorkingInTerrain()
    {
        foreach (TerrainSlot terrainSlot in areaSlots)
        {
            if (terrainSlot.Hex == null)
                continue;

            if (terrainSlot.Hex.Labor != null)
            {
                GameObject unitObj = Instantiate(unitDragPrefab, terrainSlot.LaborParent);
                allUnitDrags.Add(unitObj);

                UnitDrag unitDrag = unitObj.GetComponent<UnitDrag>();
                unitDrag.UnitInit((LandUnit)terrainSlot.Hex.Labor);

                unitDrag.SetIconHome(terrainSlot.LaborParent);
                unitDrag.WorkAtNewTerrainSlot(terrainSlot);
            }
        }
    }

    public void ToggleTownPanel(bool show)
    {
        townPanel.SetActive(show);
        if (show == false)
        {
            GameManager game = GameManager.instance;
            Town town = game.CurTown;
            DestroyOldUnitDrag();
            RemoveAllYieldIcons();
            HideUnitWorkInTown(town.CurHex);
            DestroyAllShipIcons();
            DisableAllCargoSlots(cargoSlots);
            DeleteAllCargoDragsInSlots(cargoSlots);
            workshop?.Show(false);

            Unit selected = game.SelectedMapUnit;
            if (selected == null || !selected.gameObject.activeInHierarchy)
            {
                Unit worker = town.CurHex.UnitsInHex.Find(unit => unit is LandUnit && unit != null
                    && unit.Faction == game.PlayerFaction && unit.UnitStatus == UnitStatus.None);
                if (worker != null)
                    game.TrySelectMapUnit(worker);
            }
        }
    }

    public void SetupCurrentTown(Hex curHex, Hex[] aroundHexes)
    {
        if (workshop == null && colonyHeader != null && warehousePanel != null)
            workshop = WorkshopPanel.Create(colonyHeader, warehousePanel, townFeedback.font);

        //Terrain
        SetupHexSlots(curHex, aroundHexes);

        //Check passenger units arrived
        CheckShipArriveWithPassenger(curHex);

        //Available Workers
        SetupUnitDragOutsideTown(curHex);

        //Working Workers
        SetupUnitDragWorkingInTerrain();
        SetupWorkshopWorkers(curHex.Town);
        SetupYieldInTerrain();

        //Town Info
        UpdateTotalFoodIcons();
        SetupStockSlots(curHex);

        //Ship
        SetupShipsInPort(curHex);
        SetupShipsCargoSlot(curHex);

        //Text
        UpdateMoneyText();
    }

    private void SetupWorkshopWorkers(Town town)
    {
        if (workshop == null)
            return;

        for (int i = 0; i < Town.WorkshopRecipes.Count; i++)
        {
            LandUnit worker = town.GetWorkshopWorker(i);
            if (worker == null)
                continue;

            GameObject icon = Instantiate(unitDragPrefab, workshop.GetWorkerSlot(i));
            allUnitDrags.Add(icon);
            icon.GetComponent<UnitDrag>().UnitInit(worker);
            icon.transform.localScale = Vector3.one * WorkshopPanel.WorkerIconScale;
        }
    }

    public void RefreshWorkshop()
    {
        if (workshop != null && workshop.isActiveAndEnabled)
            workshop.Refresh(GameManager.instance.CurTown);
    }

    private void SetupYieldInTerrain()
    {
        foreach (TerrainSlot terrainSlot in areaSlots)
        {
            if (terrainSlot.Hex == null)
                continue;

            if (terrainSlot.Hex.Labor != null && terrainSlot.Hex.YieldID != -1)
            {
                terrainSlot.AdjustActualYield();
            }
        }
    }

    public void RemoveAllYieldIcons()
    {
        centerSlot.RemoveYieldIcons();

        foreach (TerrainSlot terrainSlot in areaSlots)
        {
            if (terrainSlot == null)
                continue;

            terrainSlot.RemoveYieldIcons();
        }
    }

    public void UpdateLabelQuestionText()
    {
        if (currentSlot == null)
            return;

        string s = $"Choose what {currentSlot.Hex.Labor.UnitName} will produce";
        labelQuestionText.text = s;
    }

    public void UpdateButtonTextsYield()
    {
        if (currentSlot == null)
            return;

        for (int i = 0; i < btnYieldTexts.Length; i++)
        {
            int id = GameManager.instance.GetIfProductIDDoubledFromExpert(currentSlot.Hex);
            int n = 0;

            if (i == id)
                n = currentSlot.NormalYield[i] * 2;
            else
                n = currentSlot.NormalYield[i];

            btnYieldTexts[i].text = $"+{n} {GameManager.instance.ProductData[i].productName} per turn";
            btnYieldTexts[i].GetComponentInParent<Button>(includeInactive: true).interactable = n > 0;
        }
    }

    public void SelectProfession(TerrainSlot slot)
    {
        currentSlot = slot;

        UpdateLabelQuestionText();
        UpdateButtonTextsYield();

        blockImage.SetActive(true);
        professionPanel.SetActive(true);
    }

    public void SelectYield(int i)//Link to Select Profession Button on UI
    {
        if (currentSlot == null || currentSlot.NormalYield[i] <= 0)
            return;

        currentSlot.SelectYield(i);
        int yield = currentSlot.ActualYield[i];
        string product = GameManager.instance.ProductData[i].productName;
        ShowManagementFeedback($"Assigned {currentSlot.Hex.Labor.UnitName} to produce {yield} {product} per turn.");
        currentSlot = null;
        blockImage.SetActive(false);
        professionPanel.SetActive(false);
        UpdateTotalFoodIcons();
        RefreshWorkshop();
    }

    public void SetupParentSpacing(int n, Transform parent, int iconWidth, int parentWidth)
    {
        if (n <= 1)
            return;

        HorizontalLayoutGroup layout = parent.GetComponent<HorizontalLayoutGroup>();

        int totalWidth = iconWidth * n;
        int excessWidth = totalWidth - parentWidth;

        if (excessWidth <= 0)
            return;

        int result = excessWidth / (n - 1);
        layout.spacing = -result;
    }

    public GameObject GenerateFoodIcon()
    {
        GameObject foodObj = Instantiate(yieldIconPrefab, foodParent);
        Image iconImg = foodObj.GetComponent<Image>();

        iconImg.sprite = GameManager.instance.ProductData[0].icons[0];

        return foodObj;
    }

    public void UpdateTotalFoodIcons()
    {
        foreach (GameObject obj in foodIconList)
            Destroy(obj);

        foodIconList.Clear();

        foodText.text = $"Food per turn   {GameManager.instance.CurTown.TotalYieldThisTurn[0]}";
        foodText.gameObject.SetActive(true);

        for (int i = 0; i < GameManager.instance.CurTown.TotalYieldThisTurn[0]; i++)
        {
            GameObject iconobj = GenerateFoodIcon();
            foodIconList.Add(iconobj);
        }
        SetupParentSpacing(GameManager.instance.CurTown.TotalYieldThisTurn[0], foodParent, 64, 300);
    }

    public void CheckActiveUIPanel()
    {
        if (townPanel.activeInHierarchy)
            ToggleTownPanel(false);

        if (europePanel.activeInHierarchy)
            ToggleEuropePanel(false);
    }

    public void SetupStockSlots(Hex hex)
    {
        for (int i = 0; i < stockSlots.Length; i++)
        {
            stockSlots[i].StockInit(i, hex.Town);
        }
    }

    private void SetupShipsInPort(Hex hex)
    {
        foreach (Unit unit in hex.UnitsInHex)
        {
            if (unit is NavalUnit ship && ship != null && ship.Faction == hex.Town.Faction)
            {
                GameObject unitObj = Instantiate(shipInPortPrefab, portShipsParent.transform);
                allShipIcons.Add(unitObj);

                ShipInPort shipIcon = unitObj.GetComponent<ShipInPort>();
                shipIcon.UnitInit(ship, false);
            }
        }
    }

    public void SetupCargoSlot(NavalUnit ship, CargoSlot[] cargoSlots)
    {
        int visibleSlots = ship == null ? 0 : Mathf.Max(ship.CargoList.Count, ship.CargoHoldNum - ship.Passengers.Count);
        for (int i = 0; i < cargoSlots.Length; i++)
        {
            if (i < visibleSlots)
            {
                cargoSlots[i].gameObject.SetActive(true);
                cargoSlots[i].SlotInit(ship, i);
            }
            else
                cargoSlots[i].gameObject.SetActive(false);
        }
    }

    private void SetupShipsCargoSlot(Hex hex)
    {
        NavalUnit firstShip = hex.UnitsInHex.Find(unit => unit is NavalUnit ship && ship != null
            && ship.Faction == hex.Town.Faction) as NavalUnit;
        SetupSelectedShipsCargoSlot(firstShip);
    }

    private void SetupShipsCargoSlotEurope(List<NavalUnit> ships)
    {
        SetupSelectedShipsCargoSlotEurope(ships.Find(ship => ship != null));
    }

    public void SetupStockSlotsEurope()
    {
        for (int i = 0; i < stockSlotsEurope.Length; i++)
        {
            stockSlotsEurope[i].StockInitEurope(i);
        }
    }

    private void DestroyAllShipIcons()
    {
        foreach (GameObject obj in allShipIcons)
        {
            Destroy(obj);
        }
        allShipIcons.Clear();
    }

    private void DisableAllCargoSlots(CargoSlot[] cargoSlots)
    {
        foreach (CargoSlot slot in cargoSlots)
        {
            slot.gameObject.SetActive(false);
        }
    }

    public void ToggleStockDragRaycast(bool flag)
    {
        foreach (StockSlot slot in inEurope ? stockSlotsEurope : stockSlots)
            slot.ToggleRayCastStockDrag(flag);
    }

    private void DeleteAllCargoDragsInSlots(CargoSlot[] cargoSlots)
    {
        foreach (CargoSlot slot in cargoSlots)
        {
            if (slot.CargoDrag != null)
            {
                Destroy(slot.CargoDrag.gameObject);
                slot.CargoDrag = null;
            }
        }
    }

    public void UpdateCargoSlots(NavalUnit ship, CargoSlot[] cargoSlots) //Update icon in ship's hold
    {
        DeleteAllCargoDragsInSlots(cargoSlots);
        UpdateCargoReadout(ship);
        if (ship == null)
            return;

        for (int i = 0; i < Mathf.Min(ship.CargoList.Count, cargoSlots.Length); i++)
        {
            GameObject cargoDragObj =
                Instantiate(cargoDragPrefab, cargoSlots[i].transform.position, Quaternion.identity, cargoSlots[i].transform);

            CargoDrag cargoDrag = cargoDragObj.GetComponent<CargoDrag>();
            cargoSlots[i].CargoDrag = cargoDrag;

            int productId = ship.CargoList[i].ProductID;
            Sprite icon = GameManager.instance.ProductData[productId].icons[0];

            cargoDrag.CargoDragInit(ship, icon, i);
        }
    }

    public void ToggleEuropePanel(bool flag)
    {
        if (flag == false)
        {
            DestroyAllShipsEuropeIcons();
            DisableAllCargoSlots(cargoSlotsEurope);
            europePanel.SetActive(false);
            inEurope = false;
        }
        else
        {
            if (townPanel.activeInHierarchy)
                ToggleTownPanel(false);
            europePanel.SetActive(true);
            inEurope = true;

            SetupShipsToEurope(EuropeManager.instance.ShipsToEurope);
            SetupShipsFromEurope(EuropeManager.instance.ShipsFromEurope);
            SetupShipsInEurope(EuropeManager.instance.ShipsInEurope);
            SetupShipsCargoSlotEurope(EuropeManager.instance.ShipsInEurope);
            DestroyOldUnitDrag();
            SetupUnitDragInEuropePort();
            SetupStockSlotsEurope();
            UpdateMoneyEuropeText();
        }
    }

    public void CheckEuropePanel()
    {
        if (europePanel.activeInHierarchy)
            ToggleEuropePanel(false);
        else
            ToggleEuropePanel(true);
    }

    private void SetupShipsToEurope(List<ShipInTransit> shipsToEU)
    {
        foreach (ShipInTransit shipInTransit in shipsToEU)
        {
            GameObject unitObj = Instantiate(shipInPortPrefab, toEuropeShipsParent.transform);
            allShipToEuropeIcons.Add(unitObj);

            ShipInPort shipIcon = unitObj.GetComponent<ShipInPort>();
            shipIcon.UnitInit(shipInTransit.Ship, false);
            shipIcon.UpdateTurnText(shipInTransit.TurnLeft);
        }
    }

    public void DestroyShipIcons(List<GameObject> shipList)
    {
        foreach (GameObject obj in shipList)
        {
            Destroy(obj);
        }
        shipList.Clear();
    }

    private void DestroyAllShipsEuropeIcons()
    {
        DestroyShipIcons(allShipToEuropeIcons);
        DestroyShipIcons(allShipFromEuropeIcons);
        DestroyShipIcons(allShipInEuropeIcons);
    }

    public void SetupShipsInEurope(List<NavalUnit> ships)
    {
        foreach (Unit unit in ships)
        {
            if (unit.UnitType == UnitType.Naval)
            {
                GameObject unitObj = Instantiate(shipInPortPrefab, europePortShipsParent.transform);
                allShipInEuropeIcons.Add(unitObj);

                ShipInPort shipIcon = unitObj.GetComponent<ShipInPort>();
                shipIcon.UnitInit((NavalUnit)unit, true);
            }
        }
    }

    public void UpdateMoneyText()
    {
        moneyText.text = $"{GameManager.instance.PlayerFaction.Money:N0} gold";
    }

    public void UpdateMoneyEuropeText()
    {
        moneyEuropeText.text = $"{GameManager.instance.PlayerFaction.Money:N0} gold";
    }

    private void SetupShipsFromEurope(List<ShipInTransit> shipsToEU)
    {
        foreach (ShipInTransit shipInTransit in shipsToEU)
        {
            GameObject unitObj = Instantiate(shipInPortPrefab, fromEuropeShipsParent.transform);
            allShipFromEuropeIcons.Add(unitObj);

            ShipInPort shipIcon = unitObj.GetComponent<ShipInPort>();
            shipIcon.UnitInit(shipInTransit.Ship, false);
            shipIcon.UpdateTurnText(shipInTransit.TurnLeft);
        }
    }

    public void UpdateIconsFromEuropeToNewWorld()
    {
        DestroyShipIcons(allShipFromEuropeIcons);
        SetupShipsFromEurope(EuropeManager.instance.ShipsFromEurope);

        DestroyShipIcons(AllShipInEuropeIcons);
        SetupShipsInEurope(EuropeManager.instance.ShipsInEurope);

        DeleteAllCargoDragsInSlots(cargoSlotsEurope);
        DisableAllCargoSlots(cargoSlotsEurope);
        SetupShipsCargoSlotEurope(EuropeManager.instance.ShipsInEurope);
    }

    public void ShowColonyClearLandText()
    {
        DialogManager.instance.ShowColonyClearLandText();
    }

    public void ShowColonyNotEnoughToolsText(int n)
    {
        DialogManager.instance.ShowColonyNotEnoughToolsText(n);
    }

    public void ShowColonyHasOtherTownAroundText()
    {
        DialogManager.instance.ShowColonyHasOtherTownAround();
    }

    //Setup selected ship's cargo slot in New World
    public void SetupSelectedShipsCargoSlot(NavalUnit ship)
    {
        SelectCargoShip(ship, cargoSlots, allShipIcons);
    }

    //Setup selected ship's cargo slot in Europe
    public void SetupSelectedShipsCargoSlotEurope(NavalUnit ship)
    {
        SelectCargoShip(ship, cargoSlotsEurope, allShipInEuropeIcons);
    }

    private void SelectCargoShip(NavalUnit ship, CargoSlot[] slots, List<GameObject> shipIcons)
    {
        SetupCargoSlot(ship, slots);
        UpdateCargoSlots(ship, slots);
        foreach (GameObject icon in shipIcons)
        {
            ShipInPort berth = icon.GetComponent<ShipInPort>();
            berth.SetSelected(ship != null && berth.NavalUnit == ship);
        }
    }

    public void TogglePurchasePanel(bool flag)
    {
        if (flag && !shipCatalogReady)
        {
            NavalUnitData[] ships = GameManager.instance.NavalUnitData;
            for (int i = 0; i < ships.Length; i++)
            {
                int index = i;
                NavalUnitData ship = ships[i];
                string stats = $"{ship.cargoHoldNum} cargo/passenger slots | {ship.movePointMax} movement | {ship.strength} strength";
                string description = string.IsNullOrWhiteSpace(ship.purchaseDescription)
                    ? stats
                    : $"{ship.purchaseDescription}\n{stats}";
                BindCatalogRow(shipCatalogRow, i, ship.unitName, ship.shipIcon, ship.price,
                    () => AddNewShipInEurope(index), description);
            }
            HideUnusedCatalogRows(shipCatalogRow.transform.parent, ships.Length);
            shipCatalogReady = true;
        }
        purchaseShipPanel.SetActive(flag);
        UpdateEuropeBlock();
    }

    public void AddNewShipInEurope(int i)
    {
        if (!GameManager.instance.CheckShipPriceAndMoney(i))
        {
            TogglePurchasePanel(false);
            ShowManagementFeedback($"You need {GameManager.instance.NavalUnitData[i].price:N0} gold for this ship.");
            return;
        }

        NavalUnit ship = GameManager.instance.GenerateHiddenShip(i);
        EuropeManager.instance.ShipsInEurope.Add(ship);

        //Hide ship game object in map01
        ship.gameObject.SetActive(false);

        GameObject unitObj = Instantiate(shipInPortPrefab, europePortShipsParent.transform);
        allShipInEuropeIcons.Add(unitObj);

        ShipInPort shipIcon = unitObj.GetComponent<ShipInPort>();
        shipIcon.UnitInit(ship, true);

        GameManager.instance.PayShipPrice(i);
        UpdateMoneyEuropeText();
        TogglePurchasePanel(false);

        SetupSelectedShipsCargoSlotEurope(ship);
        ShowManagementFeedback($"{ship.UnitName} is ready at the European port.");
    }

    public void ToggleOrderPanel(bool flag)
    {
        if (flag && curLandUnit != null)
            orderTitle.text = curLandUnit.UnitName;
        orderPanel.SetActive(flag);
        if (townPanel.activeInHierarchy)
            blockImage.SetActive(flag || professionPanel.activeSelf);
        UpdateEuropeBlock();
    }

    public void CheckShipArriveWithPassenger(Hex hex)
    {
        foreach (Unit unit in hex.UnitsInHex)
        {
            if (unit is NavalUnit ship && ship != null && ship.Faction == hex.Town.Faction)
            {
                GameManager.instance.CheckPassengerArriving(ship);
            }
        }
    }

    private void SwapUnitMemberInTownToTheFront(List<Unit> unitList)
    {
        if (curLandUnit == null)
            return;

        int i = unitList.IndexOf(curLandUnit);

        if (i == -1)
            return;

        Unit unit = unitList[i];

        unitList.RemoveAt(i);
        unitList.Insert(0, unit);
    }

    private void SwapUnitMemberInEuropeToTheFront(List<LandUnit> landUnitList)
    {
        if (curLandUnit == null)
            return;

        int i = landUnitList.IndexOf(curLandUnit);

        if (i == -1)
            return;

        LandUnit landUnit = landUnitList[i];

        landUnitList.RemoveAt(i);
        landUnitList.Insert(0, landUnit);
    }

    private void MoveToTheFront()
    {
        if (inEurope)
            SwapUnitMemberInEuropeToTheFront(EuropeManager.instance.LandUnitsInEurope);
        else
            SwapUnitMemberInTownToTheFront(GameManager.instance.CurTown.CurHex.UnitsInHex);
    }

    public void SetOrderForLandUnit(int i) //Map with Order Button
    {
        if (curLandUnit == null)
            return;

        switch (i)
        {
            case 0:
                curLandUnit.UnitStatus = UnitStatus.None;
                curUnitIcon.CheckStatusIcon();
                ShowManagementFeedback($"{curLandUnit.UnitName} will board the next ship with room.");
                break;
            case 1:
                curLandUnit.UnitStatus = UnitStatus.ToBoard;
                curUnitIcon.CheckStatusIcon();
                break;
            case 2:
                MoveToTheFront();
                DestroyOldUnitDrag();

                if (inEurope)
                    SetupUnitDragInEuropePort();
                else
                {
                    SetupUnitDragOutsideTown(GameManager.instance.CurTown.CurHex);
                    SetupUnitDragWorkingInTerrain();
                    SetupWorkshopWorkers(GameManager.instance.CurTown);
                }
                break;
        }
        ToggleOrderPanel(false);
    }

    public void ToggleTrainPanel(bool flag)
    {
        if (flag && !trainCatalogReady)
        {
            LandUnitData[] units = GameManager.instance.LandUnitData;
            int rowIndex = 0;
            for (int i = 0; i < units.Length; i++)
            {
                LandUnitData unit = units[i];
                if (!unit.CanRecruitInEurope)
                    continue;

                int index = i;
                BindCatalogRow(trainCatalogRow, rowIndex++, unit.unitName, unit.unitIcon, unit.price,
                    () => CreateUnitDragInEuropePort(index), unit.trainingDescription);
            }
            HideUnusedCatalogRows(trainCatalogRow.transform.parent, rowIndex);
            trainCatalogReady = true;
        }
        trainUnitPanel.SetActive(flag);
        UpdateEuropeBlock();
    }

    private void BindCatalogRow(Button template, int rowIndex, string name, Sprite icon, int price,
        UnityEngine.Events.UnityAction select, string description = null)
    {
        Transform rows = template.transform.parent;
        Button row = rowIndex < rows.childCount
            ? rows.GetChild(rowIndex).GetComponent<Button>()
            : Instantiate(template, rows);
        row.name = name;
        row.transform.Find("UnitImage").GetComponent<Image>().sprite = icon;
        TMP_Text professionText = row.transform.Find("ProfessionText (TMP)").GetComponent<TMP_Text>();
        professionText.text = name;
        if (!string.IsNullOrWhiteSpace(description))
        {
            RectTransform rowRect = (RectTransform)row.transform;
            professionText.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical,
                Mathf.Min(100f, rowRect.rect.height - 8f));
            professionText.text = $"{name}\n<size=80%>{description}</size>";
        }
        row.transform.Find("PriceText (TMP)").GetComponent<TMP_Text>().text = $"{price:N0} gold";
        row.onClick = new Button.ButtonClickedEvent();
        row.onClick.AddListener(select);
    }

    private static void HideUnusedCatalogRows(Transform rows, int usedCount)
    {
        for (int i = usedCount; i < rows.childCount; i++)
            rows.GetChild(i).gameObject.SetActive(false);
    }

    private void UpdateEuropeBlock()
    {
        europeBlockImage.SetActive(europePanel.activeInHierarchy
            && (orderPanel.activeSelf || purchaseShipPanel.activeSelf || trainUnitPanel.activeSelf));
    }

    public void CreateUnitDragInEuropePort(int i) //Map with Train Each Unit Button
    {
        GameManager game = GameManager.instance;
        LandUnitData[] units = game.LandUnitData;
        if (i < 0 || i >= units.Length || !units[i].CanRecruitInEurope)
            return;

        if (!game.CheckLandUnitPriceAndMoney(i))
        {
            ToggleTrainPanel(false);
            ShowManagementFeedback($"You need {units[i].price:N0} gold for this worker.");
            return;
        }

        LandUnit landUnit = game.GenerateLandUnitInEurope(i);
        EuropeManager.instance.LandUnitsInEurope.Add(landUnit);

        GameObject unitObj = Instantiate(unitDragPrefab, europePortUnitParent.transform);
        waitingLandUnitsInEuropeIcons.Add(unitObj);

        UnitDrag unitDrag = unitObj.GetComponent<UnitDrag>();
        unitDrag.UnitInit(landUnit);

        game.PayUnitPrice(i);
        UpdateMoneyEuropeText();
        ToggleTrainPanel(false);
        ShowManagementFeedback($"{landUnit.UnitName} is waiting at the European port.");
    }

    public void SetupUnitDragInEuropePort()
    {
        foreach (LandUnit unit in EuropeManager.instance.LandUnitsInEurope)
        {
            if (unit.UnitType == UnitType.Land)
            {
                if (unit.UnitStatus == UnitStatus.None || unit.UnitStatus == UnitStatus.ToBoard
                    || unit.UnitStatus == UnitStatus.Hidden)
                {
                    GameObject unitObj = Instantiate(unitDragPrefab, europePortUnitParent.transform);
                    waitingLandUnitsInEuropeIcons.Add(unitObj);

                    UnitDrag unitDrag = unitObj.GetComponent<UnitDrag>();
                    unitDrag.UnitInit(unit);
                    unitDrag.CheckStatusIcon();
                }
            }
        }
    }

    public void CreateRandomImmigrantsUnitDragInEuropePort(int i) //Create random immigrants to new world
    {
        LandUnit landUnit = GameManager.instance.GenerateLandUnitInEurope(i);
        EuropeManager.instance.LandUnitsInEurope.Add(landUnit);

        GameObject unitObj = Instantiate(unitDragPrefab, europePortUnitParent.transform);
        waitingLandUnitsInEuropeIcons.Add(unitObj);

        UnitDrag unitDrag = unitObj.GetComponent<UnitDrag>();
        unitDrag.UnitInit(landUnit);
    }
}

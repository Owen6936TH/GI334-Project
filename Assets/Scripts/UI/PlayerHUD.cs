using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class PlayerHUD : MonoBehaviour
{
    // Keep map prompts above unit sprites and faction flags (orders 2–6).
    private const int MapMarkerSortingOrder = 7;
    private const string Tab = "<sprite name=\"KeyboardPromptTmpIcon_70\">";
    private const string Enter = "<sprite name=\"KeyboardPromptTmpIcon_68\">";
    private const string LeftClick = "<sprite name=\"Keyboard_Left Button\">";
    private const string RightClick = "<sprite name=\"Keyboard_Right Button\">";
    private const string MouseWheel = "<sprite name=\"Keyboard_MouseWheel\">";
    private const string ClearForestKey = "<sprite name=\"Keyboard_P\">";
    private const string FoundColonyKey = "<sprite name=\"Keyboard_B\">";
    private const string EndTurnKey = "<sprite name=\"Keyboard_BlackSpace\">";

    private static readonly Color32 Cream = new(246, 232, 208, 255);
    private static readonly Color32 Gold = new(239, 204, 146, 255);
    private static readonly Color32 Muted = new(197, 209, 215, 255);
    private static readonly Color32 UnaffordableMarker = new(200, 204, 210, 166);

    [SerializeField] private TMP_FontAsset font;
    [SerializeField] private Sprite panelSprite;
    [SerializeField] private Sprite primaryButtonSprite;
    [SerializeField] private Sprite secondaryButtonSprite;
    [SerializeField] private Material markerMaterial;
    [SerializeField] private Sprite moveMarker;
    [SerializeField] private Sprite boardMarker;
    [SerializeField] private Sprite landMarker;
    [SerializeField] private Sprite attackMarker;

    private enum UnitCommand { None, OpenColony, ClearForest, FoundColony }

    private readonly (SpriteRenderer Icon, TextMeshProUGUI Cost, int ShownCost)[] markers =
        new (SpriteRenderer, TextMeshProUGUI, int)[6];
    private RectTransform layout;
    private CanvasGroup group;
    private Image factionIcon;
    private Image unitIcon;
    private TextMeshProUGUI expedition;
    private TextMeshProUGUI unitName;
    private TextMeshProUGUI unitState;
    private TextMeshProUGUI advice;
    private TextMeshProUGUI voyage;
    private TextMeshProUGUI contextLabel;
    private Button nextButton;
    private Button europeButton;
    private Button endTurnButton;
    private Button contextButton;
    private GameObject helpPanel;
    private RectTransform tradeOverlay;
    private RectTransform tradePanel;
    private TextMeshProUGUI tradeTitle;
    private TextMeshProUGUI tradeStock;
    private TextMeshProUGUI tradeFeedback;
    private Button tradeAttackButton;
    private NavalUnit displayedTradePartner;
    private readonly (Button Button, TextMeshProUGUI Label, TextMeshProUGUI Details)[] tradeOffers =
        new (Button, TextMeshProUGUI, TextMeshProUGUI)[GameManager.ShipTradeOfferCount];
    private UnitCommand context;
    private (Faction Faction, Unit Unit, int Turn, int Year, int Gold, int Colonies, int Moves, int Tools,
        UnitStatus Status, Hex Hex, bool Forest, bool Busy, bool Coast, bool Landed, int Cargo,
        int Passengers, int ShipsInPort, int ToEurope, int Returning, int Arrival, int Actions,
        bool HasUnaffordableMove, UnitCommand Context)? previous;

    private void Awake()
    {
        layout = CreateRect("Map HUD", (RectTransform)transform, new Vector2(.5f, .5f), Vector2.zero, Vector2.zero);
        group = layout.gameObject.AddComponent<CanvasGroup>();
        BuildExpeditionPanel();
        BuildUnitPanel();
        BuildCommandPanel();
        BuildHelpPanel();
        BuildShipTrade();
        FitLayout();
        SetVisible(false);
    }

    private void Start()
    {
        for (int i = 0; i < markers.Length; i++)
        {
            var marker = new GameObject("Available hex", typeof(SpriteRenderer));
            marker.transform.SetParent(GameManager.instance.transform, false);
            SpriteRenderer icon = marker.GetComponent<SpriteRenderer>();
            icon.sharedMaterial = markerMaterial;
            icon.sortingOrder = MapMarkerSortingOrder;

            var costLayer = new GameObject("Movement cost", typeof(RectTransform), typeof(Canvas));
            var costRect = (RectTransform)costLayer.transform;
            costRect.SetParent(marker.transform, false);
            costRect.sizeDelta = new Vector2(96, 52);
            costRect.localPosition = new Vector3(.25f, -.026f, 0);
            costRect.localScale = Vector3.one * .01f;
            Canvas canvas = costLayer.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.WorldSpace;
            canvas.overrideSorting = true;
            canvas.sortingOrder = icon.sortingOrder + 1;
            TextMeshProUGUI cost = CreateText(costRect, "Map marker label", 48, -26, 96, 52, 44, Cream,
                centered: true, bold: true);

            markers[i] = (icon, cost, -1);
            marker.SetActive(false);
        }
    }

    private void OnDisable()
    {
        foreach (var marker in markers)
        {
            if (marker.Icon != null)
                marker.Icon.gameObject.SetActive(false);
        }
    }

    private void OnRectTransformDimensionsChange()
    {
        if (layout != null)
            FitLayout();
    }

    private void LateUpdate()
    {
        GameManager game = GameManager.instance;
        Faction faction = game != null ? game.PlayerFaction : null;
        bool visible = faction != null && game.PlayerTurn && game.IsMapOpen && !game.HasOpenDialog;
        SetVisible(visible);
        NavalUnit partner = game != null ? game.ShipTradePartner : null;
        if (partner != displayedTradePartner || tradeOverlay.gameObject.activeSelf != (partner != null))
        {
            displayedTradePartner = partner;
            tradeOverlay.gameObject.SetActive(partner != null);
            if (partner != null)
            {
                tradeTitle.text = $"Trade with {partner.Faction.Nation} · {partner.UnitName}";
                tradeFeedback.text = "";
                RefreshShipTrade(game);
            }
        }

        Unit unit = visible ? game.SelectedMapUnit : null;
        bool canAct = visible && !game.IsResolvingPlayerAction;
        var (actions, hasUnaffordableMove) = UpdateMarkers(game, canAct ? unit : null);
        if (!visible)
            return;

        nextButton.interactable = canAct && game.CanSelectNextUnit;
        europeButton.interactable = canAct;
        endTurnButton.interactable = canAct;
        context = GetUnitCommand(unit);
        contextButton.gameObject.SetActive(context != UnitCommand.None);
        contextButton.interactable = canAct;

        EuropeManager europe = EuropeManager.instance;
        GetNextArrival(europe, out int outbound, out int returning, out int arrival);
        NavalUnit ship = unit as NavalUnit;
        LandUnit pioneer = unit is LandUnit land && land.LandUnitType == LandUnitType.HardyPioneers ? land : null;
        var view = (Faction: faction, Unit: unit, Turn: game.GameTurn, Year: game.Year, Gold: faction.Money,
            Colonies: faction.Towns.Count, Moves: unit != null ? unit.MovePoint : 0,
            Tools: pioneer != null ? pioneer.ToolsNum : -1,
            Status: unit != null ? unit.UnitStatus : UnitStatus.None, Hex: unit != null ? unit.CurHex : null,
            Forest: unit != null && unit.CurHex.HasForest, Busy: !canAct, Coast: game.FoundNewLand,
            Landed: game.FirstTimeMakeLandfall, Cargo: ship != null ? ship.CargoList.Count : 0,
            Passengers: ship != null ? ship.Passengers.Count : 0, ShipsInPort: europe.ShipsInEurope.Count,
            ToEurope: outbound, Returning: returning, Arrival: arrival, Actions: actions,
            HasUnaffordableMove: hasUnaffordableMove, Context: context);

        if (previous.HasValue && previous.Value == view)
            return;

        previous = view;
        SetIcon(factionIcon, faction.ShieldIcon);
        expedition.text = $"<color=#EFCC92><b>{faction.Nation}</b></color>    Turn {view.Turn}  /  {view.Year}\n"
            + $"{view.Gold:N0} gold    •    {view.Colonies} {(view.Colonies == 1 ? "colony" : "colonies")}";
        unitName.text = unit != null ? unit.UnitName : "No unit selected";
        SetIcon(unitIcon, unit != null ? unit.UnitSprite.sprite : null);
        unitState.text = DescribeUnit(unit, view.Tools, view.Cargo, view.Passengers);
        voyage.text = DescribeVoyage(view.ShipsInPort, outbound, returning, arrival);
        contextLabel.text = context switch
        {
            UnitCommand.OpenColony => $"Open colony  {Enter}",
            UnitCommand.ClearForest => $"Clear forest  {ClearForestKey}",
            UnitCommand.FoundColony => $"Found colony  {FoundColonyKey}",
            _ => ""
        };
        advice.text = GetAdvice(game, unit, pioneer, actions, hasUnaffordableMove, view.Colonies, view.Cargo, view.Passengers,
            view.ShipsInPort, outbound + returning, canAct);
    }

    private void SetVisible(bool visible)
    {
        group.alpha = visible ? 1 : 0;
        group.interactable = visible;
        group.blocksRaycasts = visible;
        if (!visible)
            helpPanel.SetActive(false);
    }

    private void FitLayout()
    {
        Vector2 area = ((RectTransform)transform).rect.size;
        float scale = Mathf.Clamp(area.x / 1060f, .4f, 1f);
        layout.localScale = Vector3.one * scale;
        layout.sizeDelta = area / scale;
        if (tradePanel != null)
            tradePanel.localScale = Vector3.one * Mathf.Min(scale, area.x / 820f, area.y / 470f);
    }

    private (int AvailableActions, bool HasUnaffordableMove) UpdateMarkers(GameManager game, Unit unit)
    {
        int actions = 0;
        bool hasUnaffordableMove = false;
        for (int i = 0; i < markers.Length; i++)
        {
            Hex hex = unit != null ? HexCalculator.FindHexByDir(unit.CurHex, (HexDirection)i, game.AllHexes) : null;
            MapAction action = hex != null && hex.Visible ? game.GetMapAction(unit, hex, out _) : MapAction.None;
            bool showCost = action is MapAction.Move or MapAction.Land or MapAction.Board;
            bool trade = action == MapAction.Trade;
            bool canAfford = trade || (action != MapAction.None && unit.HasMovePointsFor(hex));
            bool showMarker = canAfford || showCost;
            ref var marker = ref markers[i];
            marker.Icon.gameObject.SetActive(showMarker);
            if (!showMarker)
                continue;

            marker.Icon.transform.position = hex.transform.position;
            marker.Icon.color = trade ? (Color)Gold : canAfford ? Color.white : (Color)UnaffordableMarker;
            marker.Icon.sprite = action switch
            {
                MapAction.Move or MapAction.Trade => moveMarker,
                MapAction.Board => boardMarker,
                MapAction.Land => landMarker,
                _ => attackMarker
            };
            marker.Cost.gameObject.SetActive(showCost || trade);
            if (trade && marker.Cost.text != "Trade")
            {
                marker.Cost.color = Gold;
                marker.Cost.text = "Trade";
                marker.ShownCost = -1;
            }
            if (showCost)
            {
                marker.Cost.color = canAfford ? Cream : Muted;
                if (marker.ShownCost != hex.MoveCost)
                {
                    marker.Cost.SetText("{0}", hex.MoveCost);
                    marker.ShownCost = hex.MoveCost;
                }
            }
            if (canAfford)
                actions |= 1 << (int)action;
            else
                hasUnaffordableMove = true;
        }

        return (actions, hasUnaffordableMove);
    }

    private static UnitCommand GetUnitCommand(Unit unit)
    {
        if (unit == null)
            return UnitCommand.None;
        if (unit.CanEnterTown)
            return UnitCommand.OpenColony;
        if (unit is LandUnit pioneer)
        {
            if (pioneer.CanClearLand)
                return UnitCommand.ClearForest;
            if (pioneer.CanBuildSettlement)
                return UnitCommand.FoundColony;
        }

        return UnitCommand.None;
    }

    private void ExecuteUnitCommand()
    {
        GameManager game = GameManager.instance;
        switch (context)
        {
            case UnitCommand.OpenColony:
                game.OpenSelectedTown();
                break;
            case UnitCommand.ClearForest:
                game.OrderPioneer(false);
                break;
            case UnitCommand.FoundColony:
                game.OrderPioneer(true);
                break;
        }
    }

    private static string DescribeUnit(Unit unit, int tools, int cargo, int passengers)
    {
        if (unit == null)
            return "";
        if (unit.IsMoving)
            return "Moving…";

        string state = unit.UnitStatus switch
        {
            UnitStatus.OnBoard => $"Aboard {((LandUnit)unit).TransportShip.UnitName}",
            UnitStatus.Clearing => "Clearing forest",
            UnitStatus.Building => "Founding a colony",
            UnitStatus.Fortified => "Fortified",
            _ => unit.CurHex.TerrainName
        };
        string moves = $"<color=#EFCC92>{unit.MovePoint} / {unit.MovePointMax}</color> moves";
        if (unit is NavalUnit ship)
            return $"{moves}    •    {state}\n{passengers} aboard    •    {cargo} / {ship.CargoHoldNum} cargo slots";
        if (tools >= 0)
            return $"{moves}    •    {state}\n{tools} tools";

        return $"{moves}    •    {state}";
    }

    private static void GetNextArrival(EuropeManager europe, out int outbound, out int returning, out int arrival)
    {
        outbound = europe.ShipsToEurope.Count;
        returning = europe.ShipsFromEurope.Count;
        arrival = 0;
        foreach (ShipInTransit trip in europe.ShipsToEurope)
            arrival = arrival == 0 ? trip.TurnLeft : Mathf.Min(arrival, trip.TurnLeft);
        foreach (ShipInTransit trip in europe.ShipsFromEurope)
            arrival = arrival == 0 ? trip.TurnLeft : Mathf.Min(arrival, trip.TurnLeft);
    }

    private static string DescribeVoyage(int inPort, int outbound, int returning, int arrival)
    {
        int sailing = outbound + returning;
        if (sailing == 0)
            return inPort == 0 ? "Europe · no ships in port" : $"Europe · {inPort} in port";
        if (inPort > 0)
            return $"{inPort} in port   •   {sailing} at sea";

        string destination = returning == 0 ? "Europe" : outbound == 0 ? "New World" : "Next arrival";
        return $"{destination} · {arrival} {(arrival == 1 ? "turn" : "turns")}";
    }

    private static string GetAdvice(GameManager game, Unit unit, LandUnit pioneer, int actions, bool hasUnaffordableMove,
        int colonies, int cargo, int passengers, int shipsInPort, int atSea, bool canAct)
    {
        if (!canAct)
            return unit != null && unit.IsMoving ? "Wait for the move to finish." : "Resolving combat…";
        if (unit == null)
        {
            if (colonies > 0 && !game.CanSelectNextUnit)
                return "Click an owned colony to manage workers and goods.";
            if (shipsInPort > 0)
                return "Open Europe to trade or send a ship back to the New World.";
            if (atSea > 0)
                return "Your expedition is at sea. End the turn to advance the voyage.";
            return game.CanSelectNextUnit ? "Click a friendly unit or choose Next unit." : "No units on the map.";
        }

        if (unit.UnitStatus == UnitStatus.Clearing || unit.UnitStatus == UnitStatus.Building)
            return "End the turn to finish this order.";
        if (pioneer != null && pioneer.CanClearLand)
            return $"Clear the forest for {LandUnit.PioneerToolsCost} tools before founding a colony here.";
        if (pioneer != null && pioneer.CanBuildSettlement)
            return $"Found a colony here for {LandUnit.PioneerToolsCost} tools.";
        if (unit.CanEnterTown)
            return "Open the colony to assign workers or load goods onto a docked ship.";
        if (unit.MovePoint <= 0)
            return "Out of moves. Select another unit or end the turn.";

        if ((actions & (1 << (int)MapAction.Land)) != 0)
            return $"{RightClick}  Right-click a tile with a down arrow to go ashore.";
        if (unit.UnitStatus == UnitStatus.OnBoard)
            return hasUnaffordableMove
                ? "The shore needs more moves. Check the cost next to the down arrow."
                : "Still offshore. Select the ship and sail next to land.";
        if (actions == 0 && hasUnaffordableMove)
            return "The marked tiles cost more moves than this unit has left.";
        if ((actions & (1 << (int)MapAction.Trade)) != 0)
            return $"{RightClick}  Right-click a ship marked Trade to see its offer.";

        if (unit is NavalUnit)
        {
            if (cargo > 0)
                return "Sail to the eastern edge to take your cargo to Europe.";
            if (!game.FoundNewLand)
                return $"{RightClick}  Right-click a diamond to sail west. Its number is the move cost.";
            if (!game.FirstTimeMakeLandfall && passengers > 0 && game.CheckIfHexAroundHasLand(unit.CurHex))
                return "Select the Hardy Pioneers with Next unit, then right-click adjacent land.";
            if (colonies > 0)
                return "Dock at a coastal colony to load goods. Sail east to reach Europe.";
        }

        if (pioneer != null && colonies == 0)
        {
            if (pioneer.ToolsNum < LandUnit.PioneerToolsCost)
                return $"Pioneers need {LandUnit.PioneerToolsCost} tools to clear land or found a colony.";
            return "Find clear land away from other towns to found your first colony.";
        }

        if ((actions & (1 << (int)MapAction.Board)) != 0)
            return $"{RightClick}  Right-click the up arrow to board, or a diamond to move.";
        if ((actions & (1 << (int)MapAction.Attack)) != 0)
            return $"{RightClick}  Right-click a crossed mark to attack.";
        if (actions != 0)
            return $"{RightClick}  Right-click a diamond to move. Its number is the move cost.";
        return "No adjacent orders available. Select another unit or end the turn.";
    }

    private void BuildExpeditionPanel()
    {
        RectTransform panel = CreatePanel("Expedition", new Vector2(0, 1), new Vector2(24, -24),
            new Vector2(530, 96), new Vector2(0, 1));
        factionIcon = CreateIcon(panel, "Faction shield", 54, -48, 60, 65);
        expedition = CreateText(panel, "Nation, turn and treasury", 298, -48, 414, 72, 27, Cream);
    }

    private void BuildUnitPanel()
    {
        RectTransform panel = CreatePanel("Selected unit", Vector2.zero, new Vector2(24, 24),
            new Vector2(600, 250), Vector2.zero);
        unitIcon = CreateIcon(panel, "Unit portrait", 78, -85, 122, 132);
        unitName = CreateText(panel, "Unit name", 366, -45, 420, 46, 36, Gold, bold: true);
        unitState = CreateText(panel, "Movement, cargo and orders", 364, -91, 424, 54, 24, Cream);
        contextButton = CreateButton(panel, "Unit order", 258, -140, 214, 39, secondaryButtonSprite,
            "", ExecuteUnitCommand, out contextLabel);
        advice = CreateText(panel, "Next step", 300, -199, 544, 75, 24, Muted);
    }

    private void BuildCommandPanel()
    {
        RectTransform panel = CreatePanel("Turn and Europe", Vector2.right, new Vector2(-24, 24),
            new Vector2(397, 206), Vector2.right);
        voyage = CreateText(panel, "Europe status", 198, -38, 348, 38, 23, Muted, centered: true);
        nextButton = CreateButton(panel, "Next unit", 110, -92, 166, 49, secondaryButtonSprite,
            $"Next unit  {Tab}", () => GameManager.instance.SelectNextPlayerUnit(), out _);
        europeButton = CreateButton(panel, "Europe", 287, -92, 166, 49, secondaryButtonSprite,
            "Europe  <sprite name=\"Keyboard_E\">", () => GameManager.instance.EuropePanel(), out _);
        endTurnButton = CreateButton(panel, "End turn", 198, -154, 343, 58, primaryButtonSprite,
            $"End turn  {EndTurnKey}", () => GameManager.instance.Endturn(), out _);
    }

    private void BuildHelpPanel()
    {
        RectTransform help = CreatePanel("Map controls", Vector2.one, new Vector2(-24, -88),
            new Vector2(552, 428), Vector2.one);
        helpPanel = help.gameObject;
        CreateText(help, "Help heading", 276, -41, 494, 44, 31, Gold, bold: true).text = "Map controls";
        CreateControlRow(help, -83, LeftClick, "Select a unit or open a colony");
        CreateControlRow(help, -117, RightClick, "Move, board, attack or trade");
        CreateControlRow(help, -151,
            "<sprite name=\"Keyboard_W\"><sprite name=\"Keyboard_A\"><sprite name=\"Keyboard_S\"><sprite name=\"Keyboard_D\">  /  "
            + "<sprite name=\"Keyboard_Up Arrow\"><sprite name=\"Keyboard_Left Arrow\">"
            + "<sprite name=\"Keyboard_Down Arrow\"><sprite name=\"Keyboard_Right Arrow\">", "Pan the map");
        CreateControlRow(help, -185, $"{MouseWheel}  /  <sprite name=\"Keyboard_Z\"><sprite name=\"Keyboard_X\">", "Zoom");
        CreateControlRow(help, -219, Tab, "Next unit");
        CreateControlRow(help, -253, $"{ClearForestKey}  /  {FoundColonyKey}", "Clear forest / found a colony");
        CreateText(help, "Map marks", 276, -333, 494, 108, 23, Muted).text =
            "<color=#F4C777>Gold outline</color>  Selected    <color=#FF9C90>Cross</color>  Attack\n"
            + "<color=#9BE8D5>Diamond</color>  Move    Up / down arrow  Board / land\n"
            + "Numbers show the movement points needed\n"
            + "Dim markers need more movement points";

        RectTransform toggle = CreateRect("Controls button", layout, Vector2.one, new Vector2(-106, -48), Vector2.zero);
        CreateButton(toggle, "Controls", 0, 0, 164, 46, secondaryButtonSprite,
            "Controls", () => helpPanel.SetActive(!helpPanel.activeSelf), out _);
    }

    private void BuildShipTrade()
    {
        tradeOverlay = CreateRect("Ship trade overlay", (RectTransform)transform, new Vector2(.5f, .5f),
            Vector2.zero, Vector2.zero);
        tradeOverlay.anchorMin = Vector2.zero;
        tradeOverlay.anchorMax = Vector2.one;
        tradeOverlay.gameObject.AddComponent<Image>().color = new Color32(10, 21, 26, 184);

        tradePanel = CreateRect("Ship trade", tradeOverlay, new Vector2(.5f, .5f), Vector2.zero,
            new Vector2(780, 428));
        Image background = tradePanel.gameObject.AddComponent<Image>();
        background.sprite = panelSprite;
        background.type = Image.Type.Sliced;
        tradeTitle = CreateText(tradePanel, "Trading partner", 390, -41, 700, 44, 32, Gold, bold: true);
        tradeStock = CreateText(tradePanel, "Offered cargo", 390, -89, 700, 35, 24, Cream);

        for (int i = 0; i < tradeOffers.Length; i++)
        {
            int productId = GameManager.FirstShipTradeProductId + i;
            int y = -148 - 64 * i;
            TextMeshProUGUI details = CreateText(tradePanel, "Exchange requirements and hold space",
                282, y, 484, 52, 22, Muted);
            Button button = CreateButton(tradePanel, "Exchange cargo", 636, y, 208, 48, primaryButtonSprite,
                "", () =>
                {
                    GameManager game = GameManager.instance;
                    tradeFeedback.text = game.ExchangeShipCargo(productId);
                    RefreshShipTrade(game);
                }, out TextMeshProUGUI label);
            tradeOffers[i] = (button, label, details);
        }

        tradeFeedback = CreateText(tradePanel, "Exchange result", 390, -330, 700, 37, 23, Gold);
        tradeAttackButton = CreateButton(tradePanel, "Attack trading partner", 130, -380, 180, 48,
            secondaryButtonSprite, "Attack...", () => GameManager.instance.AttackShipTradePartner(), out _);
        CreateButton(tradePanel, "Close ship trade", 650, -380, 180, 48, secondaryButtonSprite,
            "Close", () => GameManager.instance.CloseShipTrade(), out _);
        tradeOverlay.gameObject.SetActive(false);
    }

    private void RefreshShipTrade(GameManager game)
    {
        int tools = game.ShipTradePartner.CargoQuantity(GameManager.ShipTradeToolsId);
        tradeStock.text = $"Receive {GameManager.ShipTradeToolsReceived} tools per exchange · {tools} tools aboard";
        tradeAttackButton.interactable = game.CanAttackShipTradePartner;
        for (int i = 0; i < tradeOffers.Length; i++)
        {
            int productId = GameManager.FirstShipTradeProductId + i;
            var (button, label, details) = tradeOffers[i];
            label.text = $"Give {GameManager.ShipTradeGoodsCost} {game.ProductData[productId].productName}";
            details.text = game.PreviewShipTrade(productId, out bool canExchange);
            button.interactable = canExchange;
        }
    }

    private void CreateControlRow(RectTransform parent, int y, string prompts, string action)
    {
        CreateText(parent, $"{action} prompts", 144, y, 230, 34, 24, Cream).text = prompts;
        CreateText(parent, action, 394, y, 270, 34, 22, Cream).text = action;
    }

    private RectTransform CreatePanel(string name, Vector2 anchor, Vector2 position, Vector2 size, Vector2 pivot)
    {
        RectTransform rect = CreateRect(name, layout, anchor, position, size);
        rect.pivot = pivot;
        rect.anchoredPosition = position;
        Image image = rect.gameObject.AddComponent<Image>();
        image.sprite = panelSprite;
        image.type = Image.Type.Sliced;
        return rect;
    }

    private TextMeshProUGUI CreateText(RectTransform parent, string name, int x, int y, int width, int height,
        int size, Color32 color, bool centered = false, bool bold = false)
    {
        RectTransform rect = CreateRect(name, parent, Vector2.up, new Vector2(x, y), new Vector2(width, height));
        TextMeshProUGUI text = rect.gameObject.AddComponent<TextMeshProUGUI>();
        text.font = font;
        text.fontSize = size;
        text.fontSizeMax = size;
        text.fontSizeMin = size - 4;
        text.enableAutoSizing = true;
        text.alignment = centered ? TextAlignmentOptions.Center : TextAlignmentOptions.MidlineLeft;
        text.color = color;
        text.fontStyle = bold ? FontStyles.Bold : FontStyles.Normal;
        text.raycastTarget = false;
        return text;
    }

    private Button CreateButton(RectTransform parent, string name, int x, int y, int width, int height,
        Sprite sprite, string caption, UnityAction click, out TextMeshProUGUI label)
    {
        RectTransform rect = CreateRect(name, parent, Vector2.up, new Vector2(x, y), new Vector2(width, height));
        Image image = rect.gameObject.AddComponent<Image>();
        image.sprite = sprite;
        image.type = Image.Type.Sliced;
        Button button = rect.gameObject.AddComponent<Button>();
        button.targetGraphic = image;
        button.navigation = new Navigation { mode = Navigation.Mode.None };
        ColorBlock colors = button.colors;
        colors.highlightedColor = new Color32(255, 224, 183, 255);
        colors.selectedColor = colors.highlightedColor;
        colors.disabledColor = new Color32(153, 153, 153, 191);
        button.colors = colors;
        button.onClick.AddListener(click);
        label = CreateText(rect, "Label", width / 2, -height / 2, width - 18, height - 8,
            24, Cream, centered: true, bold: true);
        label.text = caption;
        return button;
    }

    private static Image CreateIcon(RectTransform parent, string name, int x, int y, int width, int height)
    {
        RectTransform rect = CreateRect(name, parent, Vector2.up, new Vector2(x, y), new Vector2(width, height));
        Image icon = rect.gameObject.AddComponent<Image>();
        icon.preserveAspect = true;
        icon.raycastTarget = false;
        return icon;
    }

    private static void SetIcon(Image icon, Sprite sprite)
    {
        icon.sprite = sprite;
        icon.enabled = sprite != null;
    }

    private static RectTransform CreateRect(string name, RectTransform parent, Vector2 anchor,
        Vector2 position, Vector2 size)
    {
        var child = new GameObject(name, typeof(RectTransform));
        child.layer = parent.gameObject.layer;
        var rect = (RectTransform)child.transform;
        rect.SetParent(parent, false);
        rect.anchorMin = anchor;
        rect.anchorMax = anchor;
        rect.sizeDelta = size;
        rect.anchoredPosition = position;
        return rect;
    }
}

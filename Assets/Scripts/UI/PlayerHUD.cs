using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PlayerHUD : MonoBehaviour
{
    private const string Tab = "<sprite name=\"KeyboardPromptTmpIcon_70\">";
    private const string Enter = "<sprite name=\"KeyboardPromptTmpIcon_68\">";
    private const string LeftClick = "<sprite name=\"Keyboard_Left Button\">";
    private const string RightClick = "<sprite name=\"Keyboard_Right Button\">";
    private const float VerticalPadding = 28f;

    [SerializeField] private TextMeshProUGUI readout;
    [SerializeField] private Image background;

    private readonly StringBuilder content = new StringBuilder(512);
    private (int Turn, int Year, int Gold, int UnitId, int Moves, UnitStatus Status, int Tools,
        bool CanCycle, bool CanMove, bool CanEnterTown, bool CanClear, bool CanBuild)? lastDisplay;

    private void LateUpdate()
    {
        GameManager game = GameManager.instance;
        UIManager ui = UIManager.instance;
        Faction faction = game != null ? game.PlayerFaction : null;
        bool show = faction != null && game.PlayerTurn
            && (ui == null || (!ui.InEurope && !ui.TownPanel.activeInHierarchy))
            && (DialogManager.instance == null || !DialogManager.instance.HasOpenDialog);

        background.enabled = show;
        readout.enabled = show;
        if (!show)
            return;

        Unit unit = game.CurUnit;
        if (unit == null || !unit.isActiveAndEnabled || unit.Faction != faction || unit.CurHex == null)
            unit = null;

        LandUnit pioneer = unit as LandUnit;
        if (pioneer != null && pioneer.LandUnitType != LandUnitType.HardyPioneers)
            pioneer = null;

        var display = (
            Turn: game.GameTurn,
            Year: game.Year,
            Gold: faction.Money,
            UnitId: unit != null ? unit.GetInstanceID() : 0,
            Moves: unit != null ? unit.MovePoint : 0,
            Status: unit != null ? unit.UnitStatus : UnitStatus.None,
            Tools: pioneer != null ? pioneer.ToolsNum : -1,
            CanCycle: faction.Units.Count > 1 || (unit == null && faction.Units.Count == 1),
            CanMove: CanMove(game, unit),
            CanEnterTown: unit != null && unit.CanEnterTown,
            CanClear: pioneer != null && pioneer.CanClearLand,
            CanBuild: pioneer != null && pioneer.CanBuildSettlement);

        if (lastDisplay.HasValue && lastDisplay.Value == display)
            return;

        lastDisplay = display;
        content.Clear();
        content.Append("<color=#EFD49D><b>Turn ").Append(display.Turn).Append("  /  ").Append(display.Year);
        content.Append("</b></color>    ").Append(display.Gold).AppendLine(" gold");
        if (unit != null)
        {
            content.Append("<b>").Append(unit.UnitName).Append("</b>    ");
            content.Append(display.Moves).Append('/').Append(unit.MovePointMax).Append(" moves");
            string task = display.Status switch
            {
                UnitStatus.OnBoard => "Aboard",
                UnitStatus.Clearing => "Clearing",
                UnitStatus.Building => "Building",
                _ => null
            };
            if (display.Tools >= 0)
                content.AppendLine().Append(display.Tools).Append(" tools");
            if (task != null)
                content.Append(display.Tools >= 0 ? "  ·  " : "\n").Append(task);
            content.AppendLine();
        }

        if (display.CanMove)
            content.Append(RightClick).AppendLine(display.Status == UnitStatus.OnBoard
                ? "  Land on an adjacent tile"
                : "  Move to an adjacent tile");
        if (display.CanCycle)
            content.Append(LeftClick).Append(" ").Append(Tab).AppendLine("  Select / switch unit");
        if (display.CanEnterTown)
            content.Append(Enter).AppendLine("  Open town");
        if (display.CanClear)
            content.AppendLine("<sprite name=\"Keyboard_P\">  Clear forest");
        if (display.CanBuild)
            content.AppendLine("<sprite name=\"Keyboard_B\">  Build settlement");

        content.AppendLine("<sprite name=\"Keyboard_W\"><sprite name=\"Keyboard_A\"><sprite name=\"Keyboard_S\"><sprite name=\"Keyboard_D\">  Pan camera");
        content.AppendLine("<sprite name=\"Keyboard_Z\"><sprite name=\"Keyboard_X\"> <sprite name=\"KeyboardPromptTmpIcon_1\">  Zoom");
        content.AppendLine("<sprite name=\"Keyboard_E\">  Europe market");
        content.Append("<sprite name=\"Keyboard_BlackSpace\">  End turn");

        readout.SetText(content);
        float width = readout.rectTransform.rect.width;
        float height = readout.GetPreferredValues(width, float.PositiveInfinity).y + VerticalPadding;
        background.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, height);
    }

    private static bool CanMove(GameManager game, Unit unit)
    {
        if (unit == null || unit.IsMoving || unit.MovePoint <= 0)
            return false;

        for (int direction = 0; direction < 6; direction++)
        {
            Hex hex = HexCalculator.FindHexByDir(unit.CurHex, (HexDirection)direction, game.AllHexes);
            if (hex == null || hex.MoveCost > unit.MovePoint)
                continue;

            if (unit.UnitType == UnitType.Naval)
            {
                if (hex.HexType == HexType.Ocean || (hex.Town != null && hex.Town.Faction == unit.Faction))
                    return true;
            }
            else if (hex.HexType != HexType.Ocean
                || (unit.UnitStatus != UnitStatus.OnBoard && game.CheckIfHexHasOurShipToBoard(hex) != null))
                return true;
        }

        return false;
    }
}

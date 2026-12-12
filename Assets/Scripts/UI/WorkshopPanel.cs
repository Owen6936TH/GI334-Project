using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class WorkshopPanel : MonoBehaviour
{
    public const float WorkerIconScale = .55f;

    private static readonly Color PanelColor = new Color32(27, 33, 40, 255);
    private static readonly Color CardColor = new Color32(42, 51, 60, 255);
    private static readonly Color SlotColor = new Color32(20, 26, 33, 255);
    private static readonly Color TextColor = new Color32(240, 229, 207, 255);
    private static readonly Color DetailColor = new Color32(190, 203, 209, 255);
    private static readonly Color AccentColor = new Color32(232, 192, 125, 255);
    private static readonly Color ActiveTabColor = new Color32(86, 64, 42, 255);

    private RectTransform warehousePanel;
    private TMP_FontAsset font;
    private Button warehouseTab;
    private Button workshopTab;
    private RecipeCard[] cards;

    private class RecipeCard
    {
        public RectTransform WorkerSlot;
        public TMP_Text EmptySlot;
        public TMP_Text Worker;
        public TMP_Text Forecast;
        public TMP_Text InputStock;
    }

    public static WorkshopPanel Create(RectTransform header, RectTransform warehouse, TMP_FontAsset font)
    {
        RectTransform root = CreateRect(warehouse.parent, "Workshop panel", warehouse.anchoredPosition,
            warehouse.sizeDelta);
        root.anchorMin = warehouse.anchorMin;
        root.anchorMax = warehouse.anchorMax;
        root.pivot = warehouse.pivot;
        root.SetSiblingIndex(warehouse.GetSiblingIndex() + 1);
        AddImage(root, PanelColor);

        WorkshopPanel panel = root.gameObject.AddComponent<WorkshopPanel>();
        panel.warehousePanel = warehouse;
        panel.font = font;
        panel.warehouseTab = panel.CreateTab(header, "Warehouse", -82, false);
        panel.workshopTab = panel.CreateTab(header, "Workshop", 92, true);
        panel.BuildCards(root);
        panel.Show(false);
        return panel;
    }

    private Button CreateTab(Transform header, string label, float x, bool showWorkshop)
    {
        RectTransform rect = CreateRect(header, label + " tab", new Vector2(x, 0), new Vector2(164, 44));
        Image background = AddImage(rect, CardColor);
        Button button = rect.gameObject.AddComponent<Button>();
        button.targetGraphic = background;
        ColorBlock colors = button.colors;
        colors.disabledColor = Color.white;
        button.colors = colors;
        button.onClick.AddListener(() => Show(showWorkshop));
        CreateText(rect, label, Vector2.zero, rect.sizeDelta, 24, TextColor, TextAlignmentOptions.Center);
        return button;
    }

    public void Show(bool showWorkshop)
    {
        warehousePanel.gameObject.SetActive(!showWorkshop);
        gameObject.SetActive(showWorkshop);
        warehouseTab.interactable = showWorkshop;
        workshopTab.interactable = !showWorkshop;
        warehouseTab.targetGraphic.color = showWorkshop ? CardColor : ActiveTabColor;
        workshopTab.targetGraphic.color = showWorkshop ? ActiveTabColor : CardColor;

        if (showWorkshop)
            Refresh(GameManager.instance.CurTown);
    }

    private void BuildCards(RectTransform root)
    {
        CreateText(root, "Drag a worker onto a recipe. Workshop output can be used as input next turn.",
            new Vector2(0, 121), new Vector2(1310, 38), 22, DetailColor);

        cards = new RecipeCard[Town.WorkshopRecipes.Count];
        ProductData[] products = GameManager.instance.ProductData;
        const int columns = 4;
        const float columnSpacing = 338;
        for (int i = 0; i < cards.Length; i++)
        {
            Town.WorkshopRecipe recipe = Town.WorkshopRecipes[i];
            ProductData input = products[recipe.InputId];
            ProductData output = products[recipe.OutputId];
            int row = i / columns;
            int rowCount = Mathf.Min(columns, cards.Length - row * columns);
            Vector2 position = new Vector2((i % columns - (rowCount - 1) * .5f) * columnSpacing, 44 - row * 118);
            string title = recipe.IsBreeding ? "Horse Breeding" : $"{output.productName} from {input.productName}";
            RectTransform card = CreateRect(root, title, position, new Vector2(326, 108));
            AddImage(card, CardColor);
            card.gameObject.AddComponent<WorkshopDropTarget>().Bind(this, i);

            AddProductIcon(card, output, -134);
            CreateText(card, title, new Vector2(22, 33), new Vector2(259, 27), 23, TextColor);

            RecipeCard view = new RecipeCard();
            view.InputStock = CreateText(card, "", new Vector2(-43, 7), new Vector2(216, 24), 19, DetailColor);
            view.Worker = CreateText(card, "", new Vector2(-43, -17), new Vector2(216, 24), 19, DetailColor);
            view.Forecast = CreateText(card, "", new Vector2(-43, -40), new Vector2(216, 24), 19, AccentColor);
            view.Forecast.enableAutoSizing = true;
            view.Forecast.fontSizeMin = 15;
            view.Forecast.fontSizeMax = 19;
            view.WorkerSlot = CreateRect(card, "Worker slot", new Vector2(116, -14), new Vector2(76, 74));
            AddImage(view.WorkerSlot, SlotColor);
            view.EmptySlot = CreateText(view.WorkerSlot, "Drop\nworker", Vector2.zero, view.WorkerSlot.sizeDelta,
                16, DetailColor, TextAlignmentOptions.Center);
            cards[i] = view;
        }
    }

    public Transform GetWorkerSlot(int index) => cards[index].WorkerSlot;

    public void Refresh(Town town)
    {
        ProductData[] products = GameManager.instance.ProductData;
        for (int i = 0; i < cards.Length; i++)
        {
            RecipeCard card = cards[i];
            Town.WorkshopRecipe recipe = Town.WorkshopRecipes[i];
            LandUnit worker = town.GetWorkshopWorker(i);
            int capacity = town.GetWorkshopCapacity(i);
            int stock = town.Warehouse[recipe.InputId];
            int available = town.GetWorkshopInputForNextTurn(i);
            int amount = town.GetWorkshopOutput(i, available);
            string input = products[recipe.InputId].productName;
            string output = products[recipe.OutputId].productName;

            card.EmptySlot.gameObject.SetActive(worker == null);
            card.Worker.text = worker == null ? "No worker assigned" : $"{worker.UnitName} · {capacity}/turn";
            if (recipe.IsBreeding)
            {
                card.InputStock.text = $"{stock} in stock · {recipe.RequiredParentStock} required";
                int missing = recipe.RequiredParentStock - available;
                card.Forecast.text = worker == null ? "Keeps both parent horses"
                    : missing == 1 ? "Need 1 more horse"
                    : missing > 1 ? $"Need {missing} more horses"
                    : amount == 1 ? "+1 horse next turn"
                    : $"+{amount} horses next turn";
            }
            else
            {
                card.InputStock.text = $"{stock} in stock · +{available - stock} harvest";
                card.Forecast.text = worker == null ? "1 input per item"
                    : amount < capacity ? $"+{amount} {output} · Short {capacity - amount} {input}"
                    : $"+{amount} {output} next turn";
            }
        }
    }

    public void AssignWorker(int index, UnitDrag drag)
    {
        UIManager ui = UIManager.instance;
        if (!isActiveAndEnabled || ui.HasOpenManagementDialog)
            return;

        GameManager game = GameManager.instance;
        Town.WorkshopRecipe recipe = Town.WorkshopRecipes[index];
        string output = game.ProductData[recipe.OutputId].productName;
        Town town = game.CurTown;
        if (town.GetWorkshopWorker(index) == drag.LandUnit)
            return;

        if (!town.TryAssignWorkshopWorker(index, drag.LandUnit))
        {
            ui.ShowManagementFeedback(recipe.IsBreeding ? "The horse breeding slot must be empty."
                : $"Choose an empty workshop slot for {output}.");
            return;
        }

        drag.LeaveTerrainSlot();
        drag.SetIconHome(cards[index].WorkerSlot, WorkerIconScale);
        drag.CheckStatusIcon();
        ui.ShowManagementFeedback(recipe.IsBreeding ? $"Assigned {drag.LandUnit.UnitName} to breed horses."
            : $"Assigned {drag.LandUnit.UnitName} to make {output}.");
        Refresh(town);
    }

    private void AddProductIcon(Transform parent, ProductData product, float x)
    {
        RectTransform rect = CreateRect(parent, product.productName + " icon", new Vector2(x, 29),
            new Vector2(37, 37));
        Image image = AddImage(rect, Color.white);
        image.sprite = product.icons[0];
        image.preserveAspect = true;
        image.raycastTarget = false;
    }

    private TMP_Text CreateText(Transform parent, string content, Vector2 position, Vector2 size,
        float pointSize, Color color, TextAlignmentOptions alignment = TextAlignmentOptions.MidlineLeft)
    {
        RectTransform rect = CreateRect(parent, content, position, size);
        var text = rect.gameObject.AddComponent<TextMeshProUGUI>();
        text.font = font;
        text.fontSize = pointSize;
        text.color = color;
        text.alignment = alignment;
        text.textWrappingMode = TextWrappingModes.NoWrap;
        text.overflowMode = TextOverflowModes.Ellipsis;
        text.raycastTarget = false;
        text.text = content;
        return text;
    }

    private static Image AddImage(RectTransform rect, Color color)
    {
        Image image = rect.gameObject.AddComponent<Image>();
        image.color = color;
        return image;
    }

    private static RectTransform CreateRect(Transform parent, string name, Vector2 position, Vector2 size)
    {
        var rect = (RectTransform)new GameObject(name, typeof(RectTransform)).transform;
        rect.gameObject.layer = parent.gameObject.layer;
        rect.SetParent(parent, false);
        rect.anchorMin = rect.anchorMax = new Vector2(.5f, .5f);
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
        return rect;
    }
}

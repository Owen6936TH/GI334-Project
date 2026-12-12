using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class Town : MonoBehaviour, IPointerClickHandler
{
    // Product IDs match the existing warehouse and Europe market arrays.
    public static IReadOnlyList<WorkshopRecipe> WorkshopRecipes { get; } = Array.AsReadOnly(new WorkshopRecipe[]
    {
        new(1, 9, LandUnitType.RumDistillers),
        new(2, 10, LandUnitType.Tobacconists),
        new(3, 11, LandUnitType.CottonWeavers),
        new(4, 12, LandUnitType.FurTraders),
        new(6, 14, LandUnitType.Blacksmiths),
        new(14, 15, LandUnitType.Gunsmiths),
        new(8, 8, LandUnitType.Ranchers, requiredParentStock: 2)
    });

    private readonly LandUnit[] workshopWorkers = new LandUnit[WorkshopRecipes.Count];

    public readonly struct WorkshopRecipe
    {
        public int InputId { get; }
        public int OutputId { get; }
        public LandUnitType Specialist { get; }
        public int RequiredParentStock { get; }
        public bool IsBreeding => RequiredParentStock > 0;

        public WorkshopRecipe(int inputId, int outputId, LandUnitType specialist, int requiredParentStock = 0)
        {
            InputId = inputId;
            OutputId = outputId;
            Specialist = specialist;
            RequiredParentStock = requiredParentStock;
        }
    }

    [SerializeField]
    protected Faction faction;
    public Faction Faction { get { return faction; } }

    [SerializeField]
    protected int visualRange;
    public int VisualRange { get { return visualRange; } }

    [SerializeField]
    private Vector2 curPos;
    public Vector2 CurPos { get { return curPos; } set { curPos = value; } }

    [SerializeField]
    protected Hex curHex;
    public Hex CurHex { get { return curHex; } set { curHex = value; } }

    [Header("Town")]
    [SerializeField]
    protected SpriteRenderer townSprite;
    public SpriteRenderer TownSprite { get { return townSprite; } }

    [Header("Border")]
    [SerializeField]
    protected SpriteRenderer borderSprite;

    [Header("Flag")]
    [SerializeField]
    protected SpriteRenderer flagSprite;

    [SerializeField]
    private int[] warehouse = new int[16];
    public int[] Warehouse { get { return warehouse; } set { warehouse = value; } }

    [SerializeField]
    private int[] totalYieldThisTurn = new int[16]; //no. of all resource production this turn
    public int[] TotalYieldThisTurn { get { return totalYieldThisTurn; } set { totalYieldThisTurn = value; } }

    [SerializeField]
    private int crossNum; //no. of crosses produced in this turn
    public int CrossNum { get { return crossNum; } set { crossNum = value; } }

    [SerializeField]
    private int bellNum; //no. of bells produced in this turn
    public int BellNum { get { return bellNum; } set { bellNum = value; } }

    [SerializeField]
    protected GameManager gameManager;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void TownInit(GameManager gameMgr, Faction fact)
    {
        gameManager = gameMgr;
        faction = fact;
        flagSprite.sprite = fact.FlagIcon;
        townSprite.sprite = fact.TownIcon;
    }

    public void AccumulateToWarehouse()
    {
        for (int i = 0; i < 16; i++)
        {
            warehouse[i] += totalYieldThisTurn[i];
        }

        // Consume inputs before depositing any workshop outputs.
        Span<int> produced = stackalloc int[WorkshopRecipes.Count];
        for (int i = 0; i < WorkshopRecipes.Count; i++)
        {
            WorkshopRecipe recipe = WorkshopRecipes[i];
            produced[i] = GetWorkshopOutput(i, warehouse[recipe.InputId]);
            if (!recipe.IsBreeding)
                warehouse[recipe.InputId] -= produced[i];
        }

        for (int i = 0; i < WorkshopRecipes.Count; i++)
            warehouse[WorkshopRecipes[i].OutputId] += produced[i];
    }

    public LandUnit GetWorkshopWorker(int index)
    {
        LandUnit worker = workshopWorkers[index];
        return worker != null && worker.UnitStatus == UnitStatus.WorkInTown && worker.CurHex == curHex
            ? worker : null;
    }

    public bool TryAssignWorkshopWorker(int index, LandUnit worker)
    {
        if (worker == null || worker.CurHex != curHex || worker.Faction != faction
            || worker.UnitStatus is not (UnitStatus.None or UnitStatus.ToBoard or UnitStatus.WorkInField or UnitStatus.WorkInTown)
            || GetWorkshopWorker(index) != null)
            return false;

        RemoveWorkshopWorker(worker);
        workshopWorkers[index] = worker;
        worker.UnitStatus = UnitStatus.WorkInTown;
        return true;
    }

    public void RemoveWorkshopWorker(LandUnit worker)
    {
        int index = Array.IndexOf(workshopWorkers, worker);
        if (index >= 0)
            workshopWorkers[index] = null;
    }

    public int GetWorkshopCapacity(int index)
    {
        LandUnit worker = GetWorkshopWorker(index);
        if (worker == null)
            return 0;

        return worker.LandUnitType == WorkshopRecipes[index].Specialist ? 2 : 1;
    }

    public int GetWorkshopInputForNextTurn(int index)
    {
        int inputId = WorkshopRecipes[index].InputId;
        return warehouse[inputId] + totalYieldThisTurn[inputId];
    }

    public int GetWorkshopOutput(int index, int available)
    {
        WorkshopRecipe recipe = WorkshopRecipes[index];
        int capacity = GetWorkshopCapacity(index);
        if (recipe.IsBreeding)
            return available >= recipe.RequiredParentStock ? capacity : 0;

        return Mathf.Min(available, capacity);
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.button == PointerEventData.InputButton.Left)
            gameManager.SetupCurrentTown(this);
        else if (eventData.button == PointerEventData.InputButton.Right)
            gameManager.IssueMapOrder(curHex);
    }
}

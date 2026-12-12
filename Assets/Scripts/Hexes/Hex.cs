using UnityEngine;
using TMPro;
using UnityEngine.EventSystems;
using System.Collections.Generic;

public enum HexType
{
    Ocean,
    Grassland,
    Prairie,
    Savanna,
    Plain,
    Tundra,
    Desert,
    Swamp,
    Arctic,
    Hills,
    Mountains
}

public class Hex : MonoBehaviour, IPointerClickHandler
{
    [SerializeField]
    private int x;
    public int X { get { return x; } set { x = value; } }

    [SerializeField]
    private int y;
    public int Y { get { return y; } set { y = value; } }

    [SerializeField]
    private Vector2 pos;
    public Vector2 Pos { get { return pos; } set { pos = value; } }

    [SerializeField]
    private HexType hexType = HexType.Plain;
    public HexType HexType { get { return hexType; } }

    [Header("Basic")]
    [SerializeField]
    private SpriteRenderer terrainSprite;
    public SpriteRenderer TerrainSprite { get { return terrainSprite; } }

    [SerializeField]
    private SpriteRenderer forestSprite;
    public SpriteRenderer ForestSprite { get { return forestSprite; } }

    [Header("Fog of War")]
    [SerializeField]
    private SpriteRenderer fogSprite;

    [SerializeField]
    private SpriteRenderer darkSprite;

    [Header("Town")]
    [SerializeField]
    private bool hasTown;
    public bool HasTown { get { return hasTown; } set { hasTown = value; } }

    [Header("River")]
    private bool hasRiver;
    public bool HasRiver { get { return hasRiver; } set { hasRiver = value; } }

    [Header("Forest")]
    private bool hasForest;
    public bool HasForest { get { return hasForest; } set { hasForest = value; } }

    [SerializeField]
    private int moveCost = 1;
    public int MoveCost => moveCost + (hasForest ? 1 : 0);

    [Header("Terrain")]
    [SerializeField]
    private Sprite[] terrainSprites;

    [Header("Forest")]
    [SerializeField]
    private Sprite[] forestSprites;

    [SerializeField]
    private string hexName;
    public string HexName { get { return hexName; } set { hexName = value; } }
    public string TerrainName => hasForest && !string.IsNullOrEmpty(data?.forestName)
        ? data.forestName : hexName.Trim();
    public string TerrainDescription => hasForest ? data?.forestDescription : data?.terrainDescription;

    [SerializeField]
    private int[] resourceYield;
    public int[] ResourceYield { get { return resourceYield; } set { resourceYield = value; } }

    [Header("Special")]
    [SerializeField]
    private bool specialHex;
    public bool SpecialHex { get { return specialHex; } set { specialHex = value; } }

    [SerializeField]
    private TMP_Text hexText;

    [SerializeField]
    protected bool visible = false;
    public bool Visible { get { return visible; } set { visible = value; } }

    [SerializeField]
    private Town town;
    public Town Town
    {
        get { return town; }
        set
        {
            town = value;
            UpdateTownVisibility(darkSprite.gameObject.activeSelf);
        }
    }

    [SerializeField]
    private List<Unit> unitsInHex = new List<Unit>();
    public List<Unit> UnitsInHex { get { return unitsInHex; } set { unitsInHex = value; } }

    [SerializeField]
    private Unit labor;
    public Unit Labor { get { return labor; } set { labor = value; } }

    [SerializeField]
    private int yieldId = -1; //current ID of resource yield that labor is working
    public int YieldID { get { return yieldId; } set { yieldId = value; } }

    private GameManager gameMgr;
    private HexData data;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void RandomTerrainSprite(Sprite[] sprites)
    {
        int i = Random.Range(0, sprites.Length);
        terrainSprite.sprite = sprites[i];
    }

    private void RandomForestSprite(Sprite[] sprites)
    {
        int i = Random.Range(0, sprites.Length);
        forestSprite.gameObject.SetActive(true);
        forestSprite.sprite = sprites[i];
    }

    public void HexInit(int x, int y, Vector2 pos, GameManager gameMgr, int i)
    {
        this.x = x;
        this.y = y;
        this.pos = pos;
        this.gameMgr = gameMgr;

        hexText.text = $"{x},{y}";

        data = gameMgr.HexData[i];
        hexName = data.hexName;
        hexType = data.type;
        terrainSprites = data.terrainSprites;
        forestSprites = data.forestSprites;
        resourceYield = data.resourceYield;
        moveCost = data.moveCost;

        SetSortingOrder();

        RandomTerrainSprite(terrainSprites);

        //85% forest
        int n = Random.Range(1, 101);

        if (n <= 85)
        {
            if (forestSprites.Length > 0)
            {
                RandomForestSprite(forestSprites);
                hasForest = true;
            }
        }

        ToggleDark(true);
    }

    public void ToggleAllBasicText(bool flag)
    {
        hexText.gameObject.SetActive(flag);
    }

    private void SetSortingOrder()
    {
        // Sorting Order
        int baseOrder = y * -10;

        terrainSprite.sortingOrder = baseOrder;
        forestSprite.sortingOrder = baseOrder + 1;
        fogSprite.sortingOrder = baseOrder + 5;
        darkSprite.sortingOrder = baseOrder + 6;

        // Arctic, Hills, Mountains Sorting Order
        // Just in case want to know which ono is higher than flat
        switch (hexType)
        {
            case HexType.Arctic:
            case HexType.Hills:
            case HexType.Mountains:
                terrainSprite.sortingOrder = baseOrder + 1; //Higher terrain
                break;
        }
    }

    private void ToggleFog(bool flag)
    {
        fogSprite.gameObject.SetActive(flag);
    }

    private void ToggleDark(bool flag)
    {
        darkSprite.gameObject.SetActive(flag);
        terrainSprite.enabled = !flag;
        forestSprite.enabled = !flag;
        UpdateTownVisibility(flag);
    }

    private void UpdateTownVisibility(bool unexplored)
    {
        if (town != null)
            town.gameObject.SetActive(!unexplored);
    }

    public void DiscoverHex()
    {
        ToggleFog(false);
        ToggleDark(false);
        visible = true;
    }

    public void SeenHex()
    {
        if (darkSprite.gameObject.activeSelf)
            return;

        ToggleFog(true);
        visible = false;
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.button == PointerEventData.InputButton.Left && town != null)
            gameMgr?.SetupCurrentTown(town);
        else if (eventData.button == PointerEventData.InputButton.Right)
            gameMgr?.IssueMapOrder(this);
    }

    public void ClearForest()
    {
        hasForest = false;
        forestSprite.gameObject.SetActive(false);
    }
}

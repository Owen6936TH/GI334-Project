using UnityEngine;

[CreateAssetMenu(fileName = "HexData", menuName = "Scriptable Objects/HexData")]
public class HexData : ScriptableObject
{
    public string hexName;
    [TextArea(2, 3)]
    public string terrainDescription;
    public string forestName;
    [TextArea(2, 3)]
    public string forestDescription;
    public HexType type;
    public Sprite[] terrainSprites;
    public Sprite[] forestSprites;

    public int[] resourceYield = new int[8];
    public int moveCost;
}

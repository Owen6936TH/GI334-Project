using UnityEngine;

[CreateAssetMenu(fileName = "NavalUnitData", menuName = "Scriptable Objects/NavalUnitData")]
public class NavalUnitData : ScriptableObject
{
    public string unitName;
    public string purchaseDescription;
    public NavalUnitType navalUnitType;
    public int strength;
    public int movePointMax;
    public int visualRange;
    public Sprite shipIcon;
    public bool armed;
    public int cargoHoldNum;
    public int price;
}

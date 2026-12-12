using UnityEngine;

[CreateAssetMenu(fileName = "LandUnitData", menuName = "Scriptable Objects/LandUnitData")]
public class LandUnitData : ScriptableObject
{
    public string unitName;
    [TextArea(2, 3)]
    public string trainingDescription;
    public LandUnitType landUnitType;
    public int strength;
    public int movePointMax;
    public int visualRange;
    public Sprite unitIcon;
    public bool armed;
    public bool hasMusket;
    public bool hasHorse;
    public int price;
    [SerializeField] private bool excludeFromEurope;

    public bool CanArriveInEurope => !excludeFromEurope
        && landUnitType is not (LandUnitType.PlainIndians or LandUnitType.TropicalIndians);
    public bool CanRecruitInEurope => CanArriveInEurope && price > 0;
}

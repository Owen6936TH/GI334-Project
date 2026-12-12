using System.Collections.Generic;
using UnityEngine;

public enum NavalUnitType
{
    Caravel,
    Merchantman,
    Galleon,
    Privateer,
    Frigate,
    ManOWar
}

public class NavalUnit : Unit
{
    public const int CargoStackLimit = 100;

    [SerializeField]
    private NavalUnitType navalUnitType;
    public NavalUnitType NavalUnitType { get { return navalUnitType; } set { navalUnitType = value; } }

    [SerializeField]
    private bool armed = false;

    [SerializeField]
    private int cargoHoldNum;
    public int CargoHoldNum { get { return cargoHoldNum; } }

    [SerializeField]
    private List<LandUnit> passengers = new List<LandUnit>();
    public List<LandUnit> Passengers { get { return passengers; } set { passengers = value; } }

    [SerializeField]
    private GameObject passengerParent;
    public GameObject PassengerParent { get { return passengerParent; } }

    [SerializeField]
    private List<Cargo> cargoList = new List<Cargo>();
    public List<Cargo> CargoList { get { return cargoList; } set { cargoList = value; } }
    public bool HasRoomForPassenger => passengers.Count + cargoList.Count < cargoHoldNum;

    public void UnitInit(GameManager gameMgr, Faction fact, NavalUnitData data)
    {
        base.gameMgr = gameMgr;
        faction = fact;
        flagSprite.sprite = fact.ShieldIcon;

        unitName = data.unitName;
        movePointMax = data.movePointMax;
        movePoint = data.movePointMax;
        strength = data.strength;
        visualRange = data.visualRange;
        unitSprite.sprite = data.shipIcon;

        navalUnitType = data.navalUnitType;
        armed = data.armed;
        cargoHoldNum = data.cargoHoldNum;
    }

    public override void PrepareMoveToHex(Hex targetHex) //Begin to move by RC or AI auto movement
    {
        base.PrepareMoveToHex(targetHex);

        if (targetHex.HexType != HexType.Ocean)
        {
            if (targetHex.HasTown)
            {
                if (targetHex.Town.Faction != gameMgr.PlayerFaction)
                    StayOnHex(curHex);
            }
            else //No Town
                StayOnHex(curHex);
        }
    }

    public override void StayOnHex(Hex hex)
    {
        base.StayOnHex(hex);
        UpdatePassengerPositions(hex);

        gameMgr.CheckUnmetFaction(this);

        gameMgr.CheckShipToEurope();

        if (faction == gameMgr.PlayerFaction)
            gameMgr.CheckIfFoundNewLand(hex);

        if (destinationHex != null)
            CheckMoveToDestination();
    }

    public void UpdatePassengerPositions(Hex hex)
    {
        foreach (LandUnit passenger in passengers)
        {
            if (passenger.CurHex != null)
                passenger.CurHex.UnitsInHex.RemoveAll(unit => unit == passenger);

            passenger.SetupPosition(hex);
            hex.UnitsInHex.Add(passenger);
        }
    }

    public int AddCargo(int slot, int productId, int quantity)
        => AddCargo(cargoList, CargoHoldNum - passengers.Count, slot, productId, quantity);

    private static int AddCargo(List<Cargo> hold, int capacity, int slot, int productId, int quantity)
    {
        if (quantity <= 0 || slot < 0 || slot >= capacity)
            return 0;

        if (slot < hold.Count)
        {
            Cargo stack = hold[slot];
            if (stack.ProductID != productId)
                return 0;

            int loaded = Mathf.Clamp(CargoStackLimit - stack.Quantity, 0, quantity);
            stack.Quantity += loaded;
            return loaded;
        }

        int added = Mathf.Min(quantity, CargoStackLimit);
        hold.Add(new Cargo(productId, added));
        return added;
    }

    public int CargoQuantity(int productId)
    {
        int quantity = 0;
        foreach (Cargo stack in cargoList)
        {
            if (stack.ProductID == productId)
                quantity += stack.Quantity;
        }

        return quantity;
    }

    // Plan against a separate hold so a failed exchange leaves both ships untouched.
    public List<Cargo> PlanCargoExchange(int giveId, int giveQuantity, int receiveId, int receiveQuantity)
    {
        var hold = new List<Cargo>(cargoList.Count);
        foreach (Cargo stack in cargoList)
        {
            int removed = stack.ProductID == giveId ? Mathf.Min(stack.Quantity, giveQuantity) : 0;
            int remaining = stack.Quantity - removed;
            if (remaining > 0)
                hold.Add(new Cargo(stack.ProductID, remaining));
            giveQuantity -= removed;
        }

        int capacity = CargoHoldNum - passengers.Count;
        if (giveQuantity > 0 || hold.Count > capacity)
            return null;

        for (int slot = 0; slot < hold.Count && receiveQuantity > 0; slot++)
            receiveQuantity -= AddCargo(hold, capacity, slot, receiveId, receiveQuantity);

        while (hold.Count < capacity && receiveQuantity > 0)
            receiveQuantity -= AddCargo(hold, capacity, hold.Count, receiveId, receiveQuantity);

        return receiveQuantity == 0 ? hold : null;
    }
}

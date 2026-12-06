using UnityEngine;

public enum HoldingType { Castle, City, Temple }

[System.Serializable]
public class Province
{
    public const int MaxHoldingLevel = 5;

    public int id;
    public string provinceName;
    public Country owner;
    public Duchy duchy;
    public Color mapColor;

    [Header("Holding")]
    public bool hasHolding = false;
    public HoldingType holdingType = HoldingType.Castle;
    [Range(1, MaxHoldingLevel)] public int holdingLevel = 1;

    public bool CanBuildHolding => !hasHolding;
    public bool CanUpgradeHolding => hasHolding && holdingLevel < MaxHoldingLevel;

    public int BuildCost => 100;
    public int UpgradeCost => 50 * holdingLevel;

    public void BuildHolding(HoldingType type)
    {
        if (!CanBuildHolding) return;
        hasHolding = true;
        holdingType = type;
        holdingLevel = 1;
    }

    public void UpgradeHolding()
    {
        if (CanUpgradeHolding) holdingLevel++;
    }

    // monthly income, for when you add gold
    public int GetIncome()
    {
        if (!hasHolding) return 0;
        int baseIncome = holdingType == HoldingType.City ? 3 : 2;
        return baseIncome * holdingLevel;
    }

    public string HoldingText => hasHolding
        ? holdingType + " (level " + holdingLevel + ")"
        : "No holding";

    public Country GetKingdom()
    {
        return duchy != null ? duchy.kingdom : null;
    }
}
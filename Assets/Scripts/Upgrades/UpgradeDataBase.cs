using System;
using UnityEngine;

public enum Rarity
{
    Common,
    Rare,
    Epic
}

public enum UpgradeType
{
    Damage,
    FireRate
}

[CreateAssetMenu(fileName = "UpgradeDataBase", menuName = "Game/Upgrade Database")]
public class UpgradeDataBase : ScriptableObject
{
    public UpgradeTypeData[] upgradeTypes;
}

[Serializable]
public class UpgradeTypeData
{
    public UpgradeType type;
    public UpgradeRarityConfig[] rarities;
    public Sprite icon;
}

[Serializable]
public class UpgradeRarityConfig
{
    public Rarity rarity;
    public float valueMultiplier;
    public float dropWeight; // ¬ес дл€ рандома(возможно изменить нужно)
}

[Serializable]
public class UpgradeData
{
    public UpgradeType type;
    public Rarity rarity;
    public float value;
    public Sprite icon;
}
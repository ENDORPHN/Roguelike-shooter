using UnityEngine;

public class UpgradeManager : SingletonBase<UpgradeManager>
{
    [SerializeField] private UpgradeDataBase m_DataBase;
    [SerializeField] private Character m_Character;

    private void Start()
    {
        Init();

        if(m_Character == null) m_Character = FindObjectOfType<Character>();

        if (m_Character != null) m_Character.OnLevelUp += ShowUpgradeChoice;
    }

    private void OnDestroy()
    {
        if (m_Character != null) m_Character.OnLevelUp -= ShowUpgradeChoice;
    }

    private void ShowUpgradeChoice()
    {
        UpgradeData upgrade1 = GetRandomUpgrade();
        UpgradeData upgrade2 = GetRandomUpgrade();
        UpgradeData upgrade3 = GetRandomUpgrade();

        UpgradeUIManager.Instance.ShowUpgrades(upgrade1, upgrade2, upgrade3);
    }

    public void ApplyUpgrade(UpgradeData upgrade)
    {
        switch (upgrade.type)
        {
            case UpgradeType.Damage:
                m_Character.CharacterStatsData.damageMultiplier *= upgrade.value;
                break;

            case UpgradeType.FireRate:
                m_Character.CharacterStatsData.fireRateMultiplier *= upgrade.value;
                break;

            //case "HP":
            //    m_Character.CharacterStatsData.fireRateMultiplier *= upgrade.value;
            //    break;
        }
    }

    private UpgradeData GetRandomUpgrade()
    {
        UpgradeTypeData type = m_DataBase.upgradeTypes[Random.Range(0, m_DataBase.upgradeTypes.Length)];

        Rarity selectedRarity = GetRandomRarityByWeight(type.rarities);

        UpgradeRarityConfig config = System.Array.Find(type.rarities, r => r.rarity == selectedRarity);

        return new UpgradeData
        {
            type = type.type,
            rarity = selectedRarity,
            value = config.valueMultiplier,
            icon = type.icon
        };
    }

    private Rarity GetRandomRarityByWeight(UpgradeRarityConfig[] rarities)
    {
        float totalWeight = 0;
        foreach (var r in rarities) totalWeight += r.dropWeight;

        float random = Random.Range(0, totalWeight);
        float cumulative = 0;

        foreach (var r in rarities)
        {
            cumulative += r.dropWeight;
            if (random < cumulative) return r.rarity;
        }

        return rarities[0].rarity;
    }
}

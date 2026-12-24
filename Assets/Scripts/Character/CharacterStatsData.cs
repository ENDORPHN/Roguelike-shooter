using System;
using UnityEngine;

[Serializable]
public class CharacterStatsData
{
    public float damageMultiplier = 1f;
    public float fireRateMultiplier = 1f; // Чем меньше, тем больше скорострельность

    public int GetDamage(int baseDamage) => Mathf.RoundToInt(baseDamage * damageMultiplier);
    public float GetFireRate(float baseFireRate) => baseFireRate * fireRateMultiplier;
}

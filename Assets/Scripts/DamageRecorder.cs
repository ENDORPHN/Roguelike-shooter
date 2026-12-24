using System;
using UnityEngine;

public class DamageRecorder : SingletonBase<DamageRecorder>
{
    private int totalDamageDealt;
    public int TotalDamageDealt => totalDamageDealt;

    public event Action OnTotalDamageUpdated;

    private void Awake()
    {
        Init();
    }

    public void AddDamage(int amount)
    {
        totalDamageDealt += amount;

        OnTotalDamageUpdated?.Invoke();
    }
}

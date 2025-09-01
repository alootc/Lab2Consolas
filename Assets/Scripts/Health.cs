// Health.cs
using UnityEngine;
using System;

public class Health : MonoBehaviour
{
    public int maxHP = 100;
    public int currentHP;

    public event Action<Health> OnDeath;

    private void Awake()
    {
        currentHP = maxHP;
    }

    public void ApplyDamage(int dmg)
    {
        currentHP -= dmg;
        if (currentHP <= 0)
        {
            currentHP = 0;
            if (OnDeath != null) OnDeath(this);
            Destroy(gameObject);
        }
    }
}

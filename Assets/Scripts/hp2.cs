using UnityEngine;

public class hp2 : HealthBarUI
{
    private Player2Movement player;

    protected override float CurrentHealth => player != null ? player.Health : 0f;
    protected override float MaxHealth => player != null ? player.MaxHealth : 100f;

    protected override void Start()
    {
        base.Start();
        player = FindAnyObjectByType<Player2Movement>();
    }
}

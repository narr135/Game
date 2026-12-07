using UnityEngine;

public class Player2Movement : PlayerMovementBase
{
    public CharacterController2 controller;

    [SerializeField] private float stunDuration2 = 0.5f;

    private Player1Movement enemyMovement;

    protected override CharacterMotorBase Controller => controller;
    protected override float StunDuration => stunDuration2;
    protected override string SpeedParameter => "Speed2";
    protected override string AttackTrigger => "isAttacking2";
    protected override string AttackStateName => "Attack";
    protected override string DamageTrigger => "isAttacked2";
    protected override string DeathTrigger => "isDead2";
    protected override string DeathBoolParameter => "isDeadBool2";
    protected override string DeadLogMessage => "player2 dead";
    protected override Sfx AttackSfx => Sfx.Swing2;

    protected override void Awake()
    {
        base.Awake();

        var enemyPlayer = GameObject.Find("Player1");
        enemyMovement = enemyPlayer.GetComponent<Player1Movement>();
        gameManager = GameObject.Find("Game Manager");
    }

    private void Attack2() => PerformAttack();
    private void stoppedAttacking2() => EndAttack();

    private void Update()
    {
        var input = GameInput.Instance;
        if (input == null) return;

        RunUpdate(input.Move2, input.Jump2Pressed, input.Fire2Pressed);
    }

    private void FixedUpdate() => RunFixedUpdate();

    protected override void ApplyDamageToOpponent()
    {
        enemyMovement.TakeHit(AttackDamage);
    }
}

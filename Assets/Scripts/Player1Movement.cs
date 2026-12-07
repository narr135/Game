using UnityEngine;

public class Player1Movement : PlayerMovementBase
{
    public CharacterController1 controller;

    [SerializeField] private float stunDuration = 0.5f;

    private Player2Movement enemyMovement;

    protected override CharacterMotorBase Controller => controller;
    protected override float StunDuration => stunDuration;
    protected override string SpeedParameter => "Speed";
    protected override string AttackTrigger => "isAttacking";
    protected override string AttackStateName => "Attack";
    protected override string DamageTrigger => "isAttacked";
    protected override string DeathTrigger => "isDead";
    protected override string DeathBoolParameter => "isDeadBool";
    protected override string DeadLogMessage => "player dead";

    protected override void Awake()
    {
        base.Awake();

        var enemyPlayer2 = GameObject.Find("Player2");
        enemyMovement = enemyPlayer2.GetComponent<Player2Movement>();
        gameManager = GameObject.Find("Game Manager");
    }

    private void Attack() => PerformAttack();
    private void stoppedAttacking() => EndAttack();

    private void Update()
    {
        var input = GameInput.Instance;
        if (input == null) return;

        RunUpdate(input.Move1, input.Jump1Pressed, input.Fire1Pressed);
    }

    private void FixedUpdate() => RunFixedUpdate();

    protected override void ApplyDamageToOpponent()
    {
        enemyMovement.TakeHit(AttackDamage);
    }
}

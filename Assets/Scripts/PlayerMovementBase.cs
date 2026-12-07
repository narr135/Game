using UnityEngine;

public abstract class PlayerMovementBase : MonoBehaviour
{
    [Header("References")]
    public Animator animator;
    public GameObject gameManager;

    [Header("Combat Stats")]
    [SerializeField] private float maxHealth = 100f;
    [SerializeField] private float attackDamage = 30f;

    [Header("Player Properties")]
    [SerializeField] private Transform _attackPoint;
    [SerializeField] private float _attackRange = 1f;
    [SerializeField] private LayerMask _attackMask;
    [SerializeField] private float runSpeed = 20f;

    protected float horizontalMove;
    protected bool jump;

    public float Health { get; private set; }
    public float MaxHealth => maxHealth;
    public float AttackDamage => attackDamage;
    public bool IsAttacking { get; private set; }
    public bool IsStunned { get; private set; }
    public bool IsDead { get; private set; }

    private float stunTimer;

    protected abstract CharacterMotorBase Controller { get; }
    protected abstract float StunDuration { get; }
    protected abstract string SpeedParameter { get; }
    protected abstract string AttackTrigger { get; }
    protected abstract string AttackStateName { get; }
    protected abstract string DamageTrigger { get; }
    protected abstract string DeathTrigger { get; }
    protected abstract string DeathBoolParameter { get; }
    protected abstract string DeadLogMessage { get; }

    protected virtual Sfx AttackSfx => Sfx.Swing;

    protected virtual void Awake()
    {
        if (maxHealth <= 0f)
            maxHealth = 100f;

        if (attackDamage < 0f)
            attackDamage = 0f;

        Health = maxHealth;
        IsAttacking = false;
        IsStunned = false;
        IsDead = false;
        stunTimer = 0f;
    }

    /// <summary>Runs the per-frame input/animation logic shared by both fighters.</summary>
    protected void RunUpdate(float moveInput, bool jumpPressed, bool firePressed)
    {
        if (IsDead || Time.timeScale == 0f)
            return;

        if (IsStunned)
        {
            stunTimer -= Time.deltaTime;
            if (stunTimer <= 0f)
                IsStunned = false;
        }

        if (Health <= 0f)
        {
            Die();
            return;
        }

        if (IsAttacking || IsStunned)
        {
            horizontalMove = 0f;
            animator.SetFloat(SpeedParameter, 0f);
            return;
        }

        horizontalMove = moveInput * runSpeed;
        animator.SetFloat(SpeedParameter, Mathf.Abs(horizontalMove));

        if (!Mathf.Approximately(moveInput, 0f))
            Controller.Face(moveInput);

        if (jumpPressed)
            jump = true;

        if (firePressed)
            StartAttack();
    }

    /// <summary>Runs the physics movement step shared by both fighters.</summary>
    protected void RunFixedUpdate()
    {
        if (IsDead || IsAttacking || IsStunned)
        {
            Controller.StopHorizontal();
            jump = false;
            return;
        }

        Controller.Move(horizontalMove * Time.fixedDeltaTime, jump);
        jump = false;
    }

    /// <summary>Checks the attack circle and damages the opponent once per attack.</summary>
    protected void PerformAttack()
    {
        if (IsDead || _attackPoint == null)
            return;

        var gameTimer = GetGameTimer();
        if (gameTimer != null && gameTimer.gameEnded)
            return;

        Collider2D[] enemies = Physics2D.OverlapCircleAll(
            _attackPoint.position, _attackRange, _attackMask);

        foreach (var enemy in enemies)
        {
            if (enemy.gameObject == gameObject)
                continue;

            ApplyDamageToOpponent();
            break;
        }
    }

    public void TakeHit(float amount)
    {
        if (IsDead)
            return;

        var gameTimer = GetGameTimer();
        if (gameTimer != null && gameTimer.gameEnded)
            return;

        Health = Mathf.Max(0f, Health - amount);

        IsAttacking = false;
        IsStunned = true;
        stunTimer = Mathf.Max(0f, StunDuration);

        horizontalMove = 0f;
        jump = false;
        Controller.StopHorizontal();

        animator.SetFloat(SpeedParameter, 0f);
        animator.SetTrigger(DamageTrigger);
        GameAudio.Instance?.Play(Sfx.Hit);
    }

    protected void EndAttack()
    {
        IsAttacking = false;
    }

    private void StartAttack()
    {
        if (IsAttacking || IsStunned || IsDead)
            return;

        var gameTimer = GetGameTimer();
        if (gameTimer != null && gameTimer.gameEnded)
            return;

        if (animator != null && animator.GetCurrentAnimatorStateInfo(0).IsName(AttackStateName))
            return;

        IsAttacking = true;
        horizontalMove = 0f;
        Controller.StopHorizontal();
        animator.SetTrigger(AttackTrigger);
        GameAudio.Instance?.Play(AttackSfx, 0.8f);
    }

    private void Die()
    {
        if (IsDead)
            return;

        IsDead = true;
        IsAttacking = false;
        IsStunned = false;
        horizontalMove = 0f;
        jump = false;
        Controller.StopHorizontal();

        Debug.Log(DeadLogMessage);
        animator.SetFloat(SpeedParameter, 0f);
        animator.SetTrigger(DeathTrigger);
        animator.SetBool(DeathBoolParameter, true);
        GameAudio.Instance?.Play(Sfx.Ko);

        var gameTimer = GetGameTimer();
        if (gameTimer != null)
            gameTimer.GameOver();
    }

    private timer GetGameTimer()
    {
        return gameManager != null ? gameManager.GetComponent<timer>() : null;
    }

    /// <summary>Applies this fighter's damage to the other fighter.</summary>
    protected abstract void ApplyDamageToOpponent();
}

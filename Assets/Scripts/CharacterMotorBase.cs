using UnityEngine;
using UnityEngine.Events;

public abstract class CharacterMotorBase : MonoBehaviour
{
    [SerializeField] private float m_JumpForce = 700f;
    [Range(0, .3f)] [SerializeField] private float m_MovementSmoothing = .05f;
    [SerializeField] private bool m_AirControl = true;
    [SerializeField] private LayerMask m_WhatIsGround;
    [SerializeField] private Transform m_GroundCheck;
    [SerializeField] private float m_FootstepInterval = .32f;

    private const float k_GroundedRadius = .2f;

    private bool m_Grounded;
    private float m_FootstepTimer;
    private bool m_FacingRight;
    private Vector3 m_Velocity = Vector3.zero;
    private Rigidbody2D m_Rigidbody2D;

    [Header("Events")]
    public UnityEvent OnLandEvent;

    protected abstract bool StartFacingRight { get; }

    protected virtual void Awake()
    {
        m_FacingRight = StartFacingRight;

        m_Rigidbody2D = GetComponent<Rigidbody2D>();
        if (m_Rigidbody2D == null)
        {
            Debug.LogError($"{nameof(CharacterMotorBase)} requires a Rigidbody2D.", this);
            enabled = false;
            return;
        }

        OnLandEvent ??= new UnityEvent();
    }

    protected virtual void FixedUpdate()
    {
        bool wasGrounded = m_Grounded;
        m_Grounded = false;
        bool landedThisFrame = false;

        Collider2D[] colliders = Physics2D.OverlapCircleAll(
            m_GroundCheck.position, k_GroundedRadius, m_WhatIsGround);

        for (int i = 0; i < colliders.Length; i++)
        {
            if (colliders[i].gameObject == gameObject)
                continue;

            // Vertical walls also live on the ground layer. Only count a
            // collider as ground when its top is at or below the player's feet.
            if (colliders[i].bounds.max.y > transform.position.y + 0.1f)
                continue;

            m_Grounded = true;

            if (!wasGrounded && !landedThisFrame)
            {
                OnLandEvent.Invoke();

                var player = GetComponent<PlayerMovementBase>();
                if (player == null || player.enabled)
                    GameAudio.Instance?.Play(Sfx.Land, 0.5f);

                landedThisFrame = true;
            }
        }

        UpdateFootsteps();
    }

    private void UpdateFootsteps()
    {
        if (m_Rigidbody2D == null)
            return;

        var player = GetComponent<PlayerMovementBase>();
        bool walking = m_Grounded &&
                       player != null &&
                       player.enabled &&
                       Mathf.Abs(m_Rigidbody2D.linearVelocity.x) > 0.5f;

        if (!walking)
        {
            m_FootstepTimer = 0f;
            return;
        }

        m_FootstepTimer -= Time.fixedDeltaTime;
        if (m_FootstepTimer > 0f)
            return;

        GameAudio.Instance?.Play(Sfx.Footstep, 0.45f);
        m_FootstepTimer = m_FootstepInterval;
    }

    public void Move(float move, bool jump)
    {
        if (m_Rigidbody2D == null)
            return;

        if (m_Grounded || m_AirControl)
        {
            Vector3 targetVelocity = new Vector2(move * 10f, m_Rigidbody2D.linearVelocity.y);
            m_Rigidbody2D.linearVelocity = Vector3.SmoothDamp(
                m_Rigidbody2D.linearVelocity, targetVelocity, ref m_Velocity, m_MovementSmoothing);

            Face(move);
        }

        if (m_Grounded && jump)
        {
            m_Grounded = false;
            m_Rigidbody2D.AddForce(new Vector2(0f, m_JumpForce));
            GameAudio.Instance?.Play(Sfx.Jump);
        }
    }

    public void Face(float move)
    {
        if (move > 0f && !m_FacingRight)
            Flip();
        else if (move < 0f && m_FacingRight)
            Flip();
    }

    public void StopHorizontal()
    {
        if (m_Rigidbody2D == null)
            return;

        Vector2 velocity = m_Rigidbody2D.linearVelocity;
        velocity.x = 0f;
        m_Rigidbody2D.linearVelocity = velocity;
        m_Velocity = Vector3.zero;
    }

    private void Flip()
    {
        m_FacingRight = !m_FacingRight;

        Vector3 theScale = transform.localScale;
        theScale.x *= -1;
        transform.localScale = theScale;
    }
}

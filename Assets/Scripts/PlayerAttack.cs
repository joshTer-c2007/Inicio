using UnityEngine;

public class PlayerAttack : MonoBehaviour
{
    [Header("Hitbox y Detección")]
    public Transform attackPoint;
    public float attackRange = 0.8f;
    public LayerMask enemyLayer;

    [Header("Daño y Cooldown")]
    public int punchDamage = 1;
    public int kickDamage = 1;
    public float attackCooldown = 0.25f;

    [Header("Triggers del Animator")]
    public string punchTrigger = "Attack";
    public string kickTrigger = "Patada";

    private Animator animator;
    private SpriteRenderer spriteRenderer;
    private float nextAttackTime = 0f;
    private Vector3 defaultAttackLocalPos;

    void Start()
    {
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        if (attackPoint != null)
        {
            defaultAttackLocalPos = attackPoint.localPosition;
        }
    }

    void Update()
    {
        UpdateAttackPointSide();

        if (Time.time < nextAttackTime) return;

        if (Input.GetKeyDown(KeyCode.Z) || Input.GetMouseButtonDown(0))
        {
            ExecuteAttack(punchTrigger, punchDamage);
        }
        else if (Input.GetKeyDown(KeyCode.X) || Input.GetMouseButtonDown(1))
        {
            ExecuteAttack(kickTrigger, kickDamage);
        }
    }

    private void UpdateAttackPointSide()
    {
        if (attackPoint == null || spriteRenderer == null) return;

        float dir = spriteRenderer.flipX ? 1f : -1f;
        attackPoint.localPosition = new Vector3(
            Mathf.Abs(defaultAttackLocalPos.x) * dir,
            defaultAttackLocalPos.y,
            defaultAttackLocalPos.z
        );
    }

    private void ExecuteAttack(string triggerName, int damage)
    {
        nextAttackTime = Time.time + attackCooldown;

        if (animator != null && !string.IsNullOrEmpty(triggerName))
        {
            animator.SetTrigger(triggerName);
        }

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.ReproducirSfx(AudioManager.Instance.sfxAtaque);
        }

        if (attackPoint == null) return;

        Collider2D[] hitEnemies = Physics2D.OverlapCircleAll(attackPoint.position, attackRange, enemyLayer);

        foreach (Collider2D enemy in hitEnemies)
        {
            EnemyHealth enemyHealth = enemy.GetComponent<EnemyHealth>();
            if (enemyHealth != null)
            {
                enemyHealth.TakeDamage(damage);
            }

            BossController bossController = enemy.GetComponent<BossController>();
            if (bossController != null)
            {
                bossController.TakeDamage(damage);
            }
        }
    }

    private void OnDrawGizmosSelected()
    {
        if (attackPoint == null) return;
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(attackPoint.position, attackRange);
    }
}
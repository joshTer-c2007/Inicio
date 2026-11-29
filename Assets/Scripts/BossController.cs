using UnityEngine;
using UnityEngine.UI;

public class BossController : MonoBehaviour
{
    [Header("Persecución y Movimiento")]
    public Transform player;
    public float moveSpeed = 3.5f;
    public float rageSpeedMultiplier = 1.8f;
    public string speedParameter = "Speed";

    [Header("Vida y Fase de Furia")]
    public int maxHealth = 20;
    public int currentHealth;
    public Slider barraVidaBoss;
    public Color normalColor = Color.white;
    public Color rageColor = Color.red;

    [Header("Victoria")]
    public GameObject panelVictoriaUI;

    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;
    private Animator animator;
    private bool isRaging = false;
    private bool isDefeated = false;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();

        currentHealth = maxHealth;

        if (player == null)
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null)
            {
                player = playerObj.transform;
            }
        }

        if (barraVidaBoss != null)
        {
            barraVidaBoss.maxValue = maxHealth;
            barraVidaBoss.value = currentHealth;
        }

        if (panelVictoriaUI != null)
        {
            panelVictoriaUI.SetActive(false);
        }

        if (spriteRenderer != null)
        {
            spriteRenderer.color = normalColor;
        }
    }

    void FixedUpdate()
    {
        if (isDefeated || player == null)
        {
            if (rb != null)
            {
                rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
            }
            if (animator != null && !string.IsNullOrEmpty(speedParameter))
            {
                animator.SetFloat(speedParameter, 0f);
            }
            return;
        }

        float directionX = Mathf.Sign(player.position.x - transform.position.x);
        float distanceX = Mathf.Abs(player.position.x - transform.position.x);

        if (distanceX > 0.1f)
        {
            float currentSpeed = isRaging ? moveSpeed * rageSpeedMultiplier : moveSpeed;
            rb.linearVelocity = new Vector2(directionX * currentSpeed, rb.linearVelocity.y);

            if (spriteRenderer != null)
            {
                spriteRenderer.flipX = directionX < 0f;
            }

            if (animator != null && !string.IsNullOrEmpty(speedParameter))
            {
                animator.SetFloat(speedParameter, Mathf.Abs(currentSpeed));
            }
        }
        else
        {
            rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);

            if (animator != null && !string.IsNullOrEmpty(speedParameter))
            {
                animator.SetFloat(speedParameter, 0f);
            }
        }
    }

    public void TakeDamage(int damage)
    {
        if (isDefeated) return;

        currentHealth -= damage;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);

        if (barraVidaBoss != null)
        {
            barraVidaBoss.value = currentHealth;
        }

        if (!isRaging && currentHealth > 0 && currentHealth <= maxHealth * 0.5f)
        {
            ActivateRagePhase();
        }

        if (currentHealth <= 0)
        {
            DefeatBoss();
        }
    }

    private void ActivateRagePhase()
    {
        isRaging = true;
        if (spriteRenderer != null)
        {
            spriteRenderer.color = rageColor;
        }
    }

    private void DefeatBoss()
    {
        isDefeated = true;

        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
        }

        if (animator != null && !string.IsNullOrEmpty(speedParameter))
        {
            animator.SetFloat(speedParameter, 0f);
        }

        AudioSource[] sources = FindObjectsByType<AudioSource>(FindObjectsSortMode.None);
        foreach (AudioSource source in sources)
        {
            if (source.loop)
            {
                source.Pause();
            }
        }

        if (panelVictoriaUI != null)
        {
            panelVictoriaUI.SetActive(true);
        }

        Time.timeScale = 0f;
    }
}
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerHealth : MonoBehaviour
{
    [Header("Vida")]
    public int maxLives = 3;
    public int currentLives;

    [Header("Invulnerabilidad y Empujón")]
    public float invulnerabilityDuration = 1f;
    public float knockbackForceX = 8f;
    public float knockbackForceY = 5f;
    public float knockbackControlLockTime = 0.25f;

    private bool isInvulnerable = false;
    private Rigidbody2D rb;
    private Animator animator;
    private PlayerController playerController;

    void Start()
    {
        currentLives = maxLives;
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        playerController = GetComponent<PlayerController>();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Enemy") && !isInvulnerable)
        {
            TakeDamage(collision.transform);
        }
    }

    public void TakeDamage(Transform attacker)
    {
        currentLives--;

        if (animator != null)
        {
            animator.SetTrigger("Hurt");
        }

        if (CameraShake.Instance != null)
        {
            CameraShake.Instance.Sacudir(0.2f, 0.2f);
        }

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.ReproducirSfx(AudioManager.Instance.sfxDao);
        }

        ApplyKnockback(attacker);

        if (currentLives <= 0)
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
            return;
        }

        StartCoroutine(InvulnerabilityRoutine());
    }

    private void ApplyKnockback(Transform attacker)
    {
        if (rb == null) return;

        float directionX = transform.position.x >= attacker.position.x ? 1f : -1f;

        if (playerController != null)
        {
            playerController.ApplyKnockbackLock(knockbackControlLockTime);
        }

        rb.linearVelocity = Vector2.zero;
        rb.AddForce(new Vector2(directionX * knockbackForceX, knockbackForceY), ForceMode2D.Impulse);
    }

    private IEnumerator InvulnerabilityRoutine()
    {
        isInvulnerable = true;
        yield return new WaitForSeconds(invulnerabilityDuration);
        isInvulnerable = false;
    }
}
using UnityEngine;

public class TrapDamage : MonoBehaviour
{
    public bool canDealDamage = false;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        TryHitPlayer(collision.gameObject);
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        TryHitPlayer(collision.gameObject);
    }

    private void TryHitPlayer(GameObject target)
    {
        if (!canDealDamage) return;
        if (!target.CompareTag("Player")) return;

        PlayerHealth playerHealth = target.GetComponent<PlayerHealth>();
        if (playerHealth != null)
        {
            playerHealth.TakeDamage(transform);
        }
    }

    public void EnableDamage()
    {
        canDealDamage = true;
    }

    public void DisableDamage()
    {
        canDealDamage = false;
    }
}
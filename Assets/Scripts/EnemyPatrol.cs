using UnityEngine;

public class EnemyPatrol : MonoBehaviour
{
    [Header("Patrol Points")]
    public float speed = 2f;
    private bool movingRight = true;

    [Header("Patrol Limits")]
    public Transform groundDetection;
    public float distanceToGround = 1.5f;
    public float distanceToWall = 1.5f;
    public LayerMask groundLayer;

    private Rigidbody2D rb;



    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        rb.linearVelocity = new Vector2(movingRight ? speed : -speed, rb.linearVelocity.y);
        Vector2 direction = movingRight ? Vector2.right : Vector2.left;

        RaycastHit2D isGroundAhead = Physics2D.Raycast(groundDetection.position, Vector2.down, distanceToGround, groundLayer);

        RaycastHit2D isWallAhead = Physics2D.Raycast(transform.position, direction, distanceToWall, groundLayer);

        if (isGroundAhead.collider == null || isWallAhead.collider != null){
            flip();
        }
    }

    void flip()
    {
        movingRight = !movingRight;
        Vector3 scale = transform.localScale;
        scale.x *= -1;
        transform.localScale = scale;
    }

    private void OnDrawGizmos(){
        if (groundDetection != null){
            Gizmos.DrawRay(groundDetection.position, Vector2.down * distanceToGround);
        }
        Vector2 direction = movingRight ? Vector2.right : Vector2.left;

        Gizmos.DrawRay(transform.position, direction * distanceToWall);
    }
}

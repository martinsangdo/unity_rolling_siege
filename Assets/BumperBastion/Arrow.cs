using UnityEngine;

public sealed class Arrow : MonoBehaviour
{
    public Rigidbody2D body;
    float life;
    public void Fire(Vector2 point, float direction)
    {
        transform.position = point;
        transform.rotation = Quaternion.Euler(0, 0, direction > 0 ? 0 : 180);
        gameObject.SetActive(true);
        body.linearVelocity = Vector2.right * (direction * 14);
        life = .8f;
    }
    void FixedUpdate()
    {
        life -= Time.fixedDeltaTime;
        if (life <= 0) gameObject.SetActive(false);
    }
    void OnTriggerEnter2D(Collider2D other)
    {
        if (!gameObject.activeSelf || !other.TryGetComponent(out Obstacle target)) return;
        target.Hit(1);
        gameObject.SetActive(false);
    }
}

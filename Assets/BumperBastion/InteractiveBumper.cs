using UnityEngine;

public sealed class InteractiveBumper : MonoBehaviour
{
    public enum Kind { Sheep, Barrel, Barracks, GoldRock }
    public Kind kind;
    public Transform visual;
    public Collider2D solid;
    public LayerMask fences;
    readonly Collider2D[] nearby = new Collider2D[32];
    Vector3 rest;
    float elapsed;
    bool spent;

    void Awake()
    {
        rest = visual.localScale;
        enabled = false;
    }

    public bool Strike()
    {
        if (spent) return false;
        elapsed = 0;
        enabled = true;
        if (kind == Kind.Barrel)
        {
            spent = true;
            solid.enabled = false;
            var filter = new ContactFilter2D();
            filter.SetLayerMask(fences);
            int count = Physics2D.OverlapCircle(transform.position, 2, filter, nearby);
            for (int i = 0; i < count; i++)
                if (nearby[i].TryGetComponent(out Obstacle obstacle)) obstacle.Hit(3);
        }
        return true;
    }

    // Reusable tween avoids coroutine allocations on repeated contacts.
    void Update()
    {
        elapsed += Time.deltaTime;
        float t = Mathf.Clamp01(elapsed / .22f);
        float offset = .32f * Mathf.Sin(t * 2 * Mathf.PI) * (1 - t);
        visual.localScale = Vector3.Scale(rest, new Vector3(1 + offset, 1 - offset, 1));
        if (t < 1) return;
        enabled = false;
        if (spent) gameObject.SetActive(false);
    }
}

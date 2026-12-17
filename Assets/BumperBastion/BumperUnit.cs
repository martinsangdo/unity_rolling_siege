using UnityEngine;

public sealed class BumperUnit : MonoBehaviour
{
    public Rigidbody2D body;
    public SpriteRenderer art;
    public Sprite[] sprites;
    GameManager game;
    Troop type;
    int sheep;
    bool small;
    float age, bestY, stalled;
    public float Multiplier => 1 + sheep * .5f;

    public void Spawn(GameManager owner, Troop troop, Vector2 origin, Vector2 speed,
        bool fragment, int combo)
    {
        game = owner;
        type = troop;
        sheep = combo;
        small = fragment;
        transform.position = origin;
        transform.localScale = Vector3.one * (small ? .65f : 1);
        art.sprite = sprites[(int)type];
        gameObject.layer = LayerMask.NameToLayer(type == Troop.Knight ? "Knight" : "Unit");
        age = stalled = 0;
        bestY = origin.y;
        gameObject.SetActive(true);
        body.mass = (type == Troop.Knight ? 3 : 1) * (small ? .5f : 1);
        body.linearVelocity = speed;
    }

    void FixedUpdate()
    {
        Vector2 p = body.position;
        float line = game.gateLine.position.y;
        if (p.y <= line)
        {
            game.Slam(type, sheep, new Vector2(p.x, line));
            gameObject.SetActive(false);
            return;
        }
        age += Time.fixedDeltaTime;
        stalled += Time.fixedDeltaTime;
        if (p.y < bestY - .3f) { bestY = p.y; stalled = 0; }
        // Fail-safe for closed pockets. No gate credit for a lost unit.
        if (age > 20) { gameObject.SetActive(false); return; }
        Vector2 v = Vector2.ClampMagnitude(body.linearVelocity, 16);
        if (stalled > 2)
        {
            stalled = 0;
            v = new Vector2(p.x > 0 ? -5 : 5, 4);
        }
        else if (Mathf.Abs(v.y) < .35f && v.y <= 0) v.y = -1;
        body.linearVelocity = v;
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.TryGetComponent(out InteractiveBumper bumper))
        {
            if (!bumper.Strike()) return;
            game.Impact(body.position);
            if (type == Troop.Archer) game.Burst(body.position, body.linearVelocity.x >= 0 ? 1 : -1);
            switch (bumper.kind)
            {
                case InteractiveBumper.Kind.Sheep:
                    sheep++;
                    game.Run.Collect(type, 2);
                    break;
                case InteractiveBumper.Kind.GoldRock:
                    game.Run.Collect(type, 5);
                    break;
                case InteractiveBumper.Kind.Barrel:
                    body.linearVelocity = new Vector2(body.linearVelocity.x, 10);
                    break;
                case InteractiveBumper.Kind.Barracks:
                    if (small) break;
                    small = true;
                    transform.localScale = Vector3.one * .65f;
                    body.mass *= .5f;
                    body.linearVelocity = new Vector2(4, 3);
                    game.Split(type, body.position, sheep);
                    break;
            }
        }
        else if (collision.collider.TryGetComponent(out Obstacle obstacle))
        {
            game.Impact(body.position);
            obstacle.Hit(1);
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (type == Troop.Knight && other.GetComponentInParent<Obstacle>() is Obstacle obstacle && obstacle.fence)
        {
            game.Impact(body.position);
            obstacle.gameObject.SetActive(false);
        }
    }
}

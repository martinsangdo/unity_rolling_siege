using UnityEngine;

// Each sheet is sliced once per scene, shared by every member of the formation.
public sealed class RushFighter : MonoBehaviour
{
    public enum Motion { Idle, March, Strike }
    public SpriteRenderer art;
    Sprite[][] frames;
    Motion motion;
    float clock;
    public int Health { get; private set; }
    public Troop Role { get; private set; }
    public bool Alive => gameObject.activeSelf && Health > 0;

    public static Sprite[][] Slice(Texture2D sheet, int strikeRow, int strikeCount, int idleCount)
    {
        int[] rows = { 0, 1, strikeRow };
        int[] counts = { idleCount, 6, strikeCount };
        var clips = new Sprite[3][];
        for (int r = 0; r < clips.Length; r++)
        {
            clips[r] = new Sprite[counts[r]];
            for (int i = 0; i < counts[r]; i++)
            {
                var rect = new Rect(192*i, sheet.height-192*(rows[r]+1), 192, 192);
                clips[r][i] = Sprite.Create(sheet, rect, Vector2.one*.5f, 100, 0, SpriteMeshType.FullRect);
            }
        }
        return clips;
    }

    public void Place(Sprite[][] clips, Troop role, int hp, Vector2 point, bool flipped)
    {
        frames = clips;
        Role = role;
        Health = hp;
        transform.position = point;
        art.flipX = flipped;
        art.color = Color.white;
        gameObject.SetActive(true);
        Play(Motion.Idle);
        clock = Random.value*.45f;
    }

    public void Play(Motion next)
    {
        motion = next;
        clock = 0;
        art.sprite = frames[(int)motion][0];
    }

    public void Hurt(int damage)
    {
        Health = Mathf.Max(0, Health-damage);
        if (Health == 0) gameObject.SetActive(false);
        else art.color = new Color(1,.38f,.35f);
    }

    void Update()
    {
        art.sortingOrder = 35 - Mathf.RoundToInt(transform.position.y*3);
        art.color = Color.Lerp(art.color, Color.white, Time.deltaTime*10);
        clock += Time.deltaTime;
        var clip = frames[(int)motion];
        int frame = (int)(clock * (motion == Motion.Idle ? 8 : 12));
        if (motion == Motion.Strike && frame >= clip.Length) Play(Motion.Idle);
        else art.sprite = clip[frame % clip.Length];
    }
}

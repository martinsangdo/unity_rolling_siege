using UnityEngine;
using UnityEngine.EventSystems;

public sealed class LauncherController : MonoBehaviour
{
    public GameManager game;
    public Camera view;
    public LineRenderer dots;
    public Transform cannon;
    public SpriteRenderer preview;
    const float Speed = 9;
    const int Samples = 31;
    int pointer = -2;
    Vector2 start, velocity;

    void Awake()
    {
        dots.useWorldSpace = true;
        dots.positionCount = Samples;
        dots.textureMode = LineTextureMode.Tile;
        dots.enabled = false;
    }

    void LateUpdate()
    {
        view.orthographicSize = Mathf.Max(8, 4.5f / view.aspect);
        preview.enabled = game.Ready;
        preview.sprite = game.unit.sprites[(int)game.Selected];
        if (!game.Ready) { ResetAim(); return; }
        if (Input.touchCount > 0 || pointer >= 0)
        {
            for (int i = 0; i < Input.touchCount; i++)
            {
                Touch touch = Input.GetTouch(i);
                if (pointer == -2 && touch.phase == TouchPhase.Began)
                    Begin(touch.fingerId, touch.position);
                if (pointer != touch.fingerId) continue;
                if (touch.phase == TouchPhase.Canceled) ResetAim();
                else Aim(touch.position, touch.phase == TouchPhase.Ended);
                return;
            }
            ResetAim();
            return;
        }
        if (Input.GetMouseButtonDown(0)) Begin(-1, Input.mousePosition);
        if (pointer == -1) Aim(Input.mousePosition, Input.GetMouseButtonUp(0));
    }

    void Begin(int id, Vector2 position)
    {
        if (EventSystem.current.IsPointerOverGameObject(id)) return;
        pointer = id;
        start = position;
        dots.enabled = true;
    }

    void Aim(Vector2 position, bool release)
    {
        Vector2 drag = position - start;
        float angle = Mathf.Clamp(Mathf.Atan2(drag.x, Mathf.Max(1, Mathf.Abs(drag.y)))
            * Mathf.Rad2Deg, -55, 55);
        cannon.rotation = Quaternion.Euler(0, 0, angle);
        velocity = cannon.rotation * Vector3.down * Speed;
        Vector2 origin = transform.position;
        Vector2 p = origin, v = velocity;
        for (int i = 0; i < Samples; i++)
        {
            dots.SetPosition(i, p);
            v += Physics2D.gravity * (game.unit.body.gravityScale * Time.fixedDeltaTime);
            p += v * Time.fixedDeltaTime;
        }
        if (!release) return;
        ResetAim();
        game.Launch(origin, velocity);
    }

    void OnDisable() => ResetAim();
    void OnApplicationFocus(bool focused) { if (!focused) ResetAim(); }
    void ResetAim() { pointer = -2; dots.enabled = false; cannon.localRotation = Quaternion.identity; }
}

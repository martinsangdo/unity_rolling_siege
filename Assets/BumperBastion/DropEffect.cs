using UnityEngine;

public sealed class DropEffect : MonoBehaviour
{
    public ParticleSystem sparks;
    public TextMesh number;
    public SpriteRenderer slash;
    public Sprite[] frames;
    float age;

    public void Play(Vector2 point, string label = null)
    {
        age = 0;
        transform.position = point;
        if (number) number.text = label;
        if (slash) slash.sprite = frames[0];
        gameObject.SetActive(true);
        if (sparks) sparks.Play();
    }

    void Update()
    {
        age += Time.deltaTime;
        if (number) transform.position += Vector3.up * (2 * Time.deltaTime);
        if (slash) slash.sprite = frames[Mathf.Min(frames.Length - 1, (int)(age * 24))];
        if (age >= (slash ? frames.Length / 24f : .55f)) gameObject.SetActive(false);
    }
}

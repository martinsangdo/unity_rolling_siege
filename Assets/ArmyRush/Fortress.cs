using UnityEngine;

public sealed class Fortress : MonoBehaviour
{
    public Texture2D explosion, ruins;
    public SpriteRenderer[] towers, blasts;
    Sprite[] frames;
    Sprite rubble;
    float age;
    bool breached;

    void Awake()
    {
        rubble=Sprite.Create(ruins,new Rect(0,0,256,192),Vector2.one*.5f,100);
        frames=new Sprite[9];
        for(int i=0;i<frames.Length;i++)
            frames[i]=Sprite.Create(explosion,new Rect(i*192,0,192,192),Vector2.one*.5f,100);
    }

    public void Breach()
    {
        breached=true;
        age=0;
    }

    void Update()
    {
        if(!breached) return;
        age+=Time.deltaTime;
        for(int i=0;i<towers.Length;i++)
        {
            int frame=Mathf.FloorToInt((age-i*.12f)*14);
            if(frame<0) continue;
            if(frame>=3) towers[i].sprite=rubble;
            blasts[i].enabled=frame<frames.Length;
            if(blasts[i].enabled) blasts[i].sprite=frames[frame];
        }
        if(age>1) breached=false;
    }

    void OnDestroy()
    {
        if(frames!=null) foreach(var frame in frames) Destroy(frame);
        if(rubble) Destroy(rubble);
    }
}

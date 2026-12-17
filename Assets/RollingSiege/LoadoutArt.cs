using UnityEngine;

namespace RollingSiege
{
    public sealed partial class RoadArt
    {
        readonly Transform[] machines=new Transform[4];
        readonly Color[] liveries={Color.white,new Color(.65f,.79f,.96f),new Color(.6f,1,.46f),new Color(1,.45f,.31f)};
        readonly Color[] boltColors={Color.white,new Color(1,.43f,.12f),new Color(.23f,.95f,1),new Color(1,.36f,.24f)};
        Sprite crystal;
        Sprite[] monk, goblin, archerIdle;
        SpriteRenderer hull, staffLight, fuse, loadedHead;
        Transform staff;

        void BuildLoadouts()
        {
            crystal=Cut(frameArt,143,33,25,25);
            monk=Row(Sheet("Pawn_Yellow"),192,192,6);
            goblin=Row(tnt,192,192,6);
            archerIdle=Row(archer,192,192,6);
            for(int i=0;i<4;i++)
            {
                var t=machines[i]=new GameObject(((Machine)i).ToString()).transform;
                t.SetParent(cart,false);
            }
            var royal=machines[0];
            var iron=machines[1];
            var forest=machines[2];
            var gob=machines[3];
            var leaf=Cut(Sheet("Fern"),22,23,22,23);
            var plate=Cut(frameArt,0,41,109,15);
            var nose=Cut(frameArt,178,70,29,58);
            var steel=new Color(.56f,.71f,.8f);
            for(int side=-1;side<=1;side+=2)
            {
                // Twin blue and gold swallowtail standards.
                for(int j=0;j<6;j++)
                {
                    float len=.62f+.06f*Mathf.Abs(j-2.5f);
                    Draw("Standard",blank,-1.08f-len/2,side*(.38f+j*.053f),len,.056f,43,royal).color=
                        j==0||j==5?(Color)Honey:new Color(.12f,.37f,.78f);
                }
                Draw("Crest",wheel,-1.42f,side*.51f,.24f,.24f,44,royal);
                Draw("Iron flank",nose,.99f,side*.56f,.89f,.64f,43,iron);
                Draw("Armoured sill",plate,-.12f,side*.59f,2.62f,.48f,44,iron).color=steel;
                for(int j=0;j<3;j++)
                    Draw("Pike",missile,1.36f,side*(.32f+j*.23f),.88f,.33f,45,iron);
                Draw("Longbow",beam,-.22f,side*.55f,.14f,2.45f,43,forest).transform.localRotation=Quaternion.Euler(0,0,side*83);
                for(int j=0;j<6;j++)
                {
                    var sprig=Draw("Foliage",leaf,-1.3f+j*.4f,side*(.58f+.07f*(j%2)),.58f,.52f,44+j%2,forest);
                    sprig.transform.localRotation=Quaternion.Euler(0,0,side*24*j);
                    sprig.color=j%2==0?new Color(.73f,1,.55f):Color.white;
                }
                Draw("Powder barrel",rolling[0],-1.2f,side*.53f,1.52f,1.52f,46,gob);
                for(int j=0;j<4;j++)
                {
                    var spike=Draw("Scrap spike",missile,-.57f+j*.5f,side*.72f,.82f,.35f,44,gob);
                    spike.transform.localRotation=Quaternion.Euler(0,0,side*58);
                    spike.color=new Color(1,.62f,.42f);
                }
            }
            Draw("Iron deck",nose,-.4f,0,1.97f,1.19f,41,iron);
            fuse=Draw("Burning fuse",flame[0],-1.25f,.89f,.91f,.91f,47,gob);
            staff=new GameObject("Healing staff").transform;
            staff.SetParent(cart,false);
            Draw("Staff",beam,-.58f,.29f,.09f,.95f,52,staff);
            Draw("Cross",blank,-.58f,.69f,.35f,.1f,53,staff).color=Honey;
            Draw("Cross",blank,-.58f,.69f,.1f,.38f,54,staff).color=Honey;
            staffLight=Draw("Healing spark",coin,-.58f,.69f,.16f,.16f,55,staff);
            loadedHead=Draw("Payload",bomb,0,0,.46f,.46f,52,cart);
        }

        // Reuse the cart's assembled layers once at garage setup. No extra
        // cameras or running copies of the four vehicles are needed.
        internal void MachineLayers(int index,System.Action<Sprite,Vector2,Vector2,Color,float> draw)
        {
            var layers=cart.GetComponentsInChildren<SpriteRenderer>(true);
            System.Array.Sort(layers,(a,b)=>a.sortingOrder.CompareTo(b.sortingOrder));
            foreach(var r in layers)
            {
                if(r.transform.parent!=cart && r.transform.parent!=machines[index]) continue;
                if(r==captain || r==loadedHead) continue;
                var color=r==weapon || r==hull?liveries[index]:r.color;
                draw(r.sprite,r.transform.localPosition,Vector3.Scale(r.sprite.bounds.size,r.transform.localScale),
                    color,r.transform.localEulerAngles.z);
            }
        }

        Sprite[] CommanderFrames(Commander commander)=>commander==Commander.Archer?archerIdle:
            commander==Commander.Monk?monk:commander==Commander.Goblin?goblin:crew;

        internal Sprite Portrait(Commander commander)=>CommanderFrames(commander)[0];

        void ShowLoadout(SiegeRun run,float time)
        {
            var g=run.Garage;
            int index=(int)g.machine;
            for(int i=0;i<4;i++)
                if(machines[i].gameObject.activeSelf!=(i==index)) machines[i].gameObject.SetActive(i==index);
            hull.color=weapon.color=liveries[index];
            fuse.sprite=flame[(int)(time*10)%flame.Length];
            if(staff.gameObject.activeSelf!=(g.commander==Commander.Monk)) staff.gameObject.SetActive(g.commander==Commander.Monk);
            staffLight.transform.localScale=Vector3.one*(.32f+.1f*Mathf.Sin(time*6));
            var frames=CommanderFrames(g.commander);
            captain.sprite=frames[(int)(time*9)%frames.Length];
            loadedBolt.color=boltColors[(int)g.ammo];
            loadedHead.enabled=loadedBolt.enabled && g.ammo!=Ammo.Standard;
            loadedHead.transform.localPosition=loadedBolt.transform.localPosition+Vector3.right*.78f;
            Payload(loadedHead,g.ammo,time);
        }

        internal Sprite PayloadSprite(Ammo ammo,float time)=>ammo==Ammo.Explosive?bomb:ammo==Ammo.Ice?crystal:flame[(int)(time*15)%flame.Length];
        public void Payload(SpriteRenderer r,Ammo ammo,float time)
        {
            r.sprite=PayloadSprite(ammo,time);
            r.color=Color.white;
        }
        public Color BoltTint(Ammo ammo)=>boltColors[(int)ammo];
    }
}

using UnityEngine;
using System.Collections.Generic;

namespace RollingSiege
{
    public sealed partial class RoadArt : MonoBehaviour
    {
        public Texture2D terrain, trees, planks, warrior, archer, pawn, torch, tnt, barrel,
            explosion, gold, arrow, dynamite, fire, redTower, hut, castle, water, timber, ruins;
        public Sprite blank, deck, wheel, beam, coin, missile, bomb, keep, house, rubble, fortress;
        public Sprite[] flame, blast, crew, bow, worker, light, bomber, rolling, tower, gear;
        readonly List<Sprite> cache=new();
        readonly List<SpriteRenderer> strips=new();
        SpriteRenderer captain, soldier, smith;
        GameObject[] parts=new GameObject[8];
        public Transform cart;
        public Rigidbody2D motor;
        Transform fork, extension, magnet;
        readonly Transform[] saws=new Transform[2];
        readonly Color[] routeTint={ Color.white,new Color(.76f,1,.77f),new Color(1,.92f,.64f),new Color(1,.75f,.7f) };
        readonly List<Transform> landmarks=new();
        readonly SpriteRenderer[] wrecks=new SpriteRenderer[3];
        readonly Transform[] bridges=new Transform[2];
        float riverHalfWidth;
        readonly Color[] tones={
            new Color(.95f,.83f,.72f),new Color(.82f,.89f,.69f),new Color(1,.73f,.55f),
            new Color(.83f,.82f,.88f),new Color(.92f,.66f,.56f),new Color(.82f,.62f,.56f)};

        Sprite Cut(Texture2D t,int x,int y,int w,int h)
        {
            var s=Sprite.Create(t,new Rect(x,t.height-y-h,w,h),Vector2.one*.5f,100,0,SpriteMeshType.FullRect);
            cache.Add(s);
            return s;
        }

        Sprite[] Row(Texture2D t,int w,int h,int count,int row=0)
        {
            var frames=new Sprite[count];
            for(int i=0;i<count;i++) frames[i]=Cut(t,i*w,row*h,w,h);
            return frames;
        }

        public static void Fit(SpriteRenderer r,Sprite s,float w,float h)
        {
            r.sprite=s;
            r.transform.localScale=new Vector3(w/s.bounds.size.x,h/s.bounds.size.y,1);
        }

        public SpriteRenderer Draw(string label,Sprite sprite,float x,float y,float w,float h,int order,Transform parent=null)
        {
            var r=new GameObject(label).AddComponent<SpriteRenderer>();
            r.transform.SetParent(parent?parent:transform,false);
            r.transform.localPosition=new Vector3(x,y);
            r.sortingOrder=order;
            Fit(r,sprite,w,h);
            return r;
        }

        readonly Sprite[,] localFrames=new Sprite[WorldEnemies.Count,6];
        internal Sprite LocalFrame(Enemy type,int frame)=>localFrames[WorldEnemies.Row(type),frame];

        public void Setup()
        {
            var atlas=Resources.Load<Texture2D>("WorldEnemies");
            for(int row=0;row<WorldEnemies.Count;row++)
            for(int frame=0;frame<6;frame++)
                localFrames[row,frame]=Cut(atlas,frame*32,row*32,32,32);
            blank=Cut(Texture2D.whiteTexture,0,0,2,2);
            deck=Cut(planks,18,0,156,56);
            beam=Cut(timber,90,83,12,82);
            coin=Cut(gold,37,45,54,58);
            missile=Cut(arrow,0,22,64,24);
            bomb=Cut(dynamite,0,0,64,64);
            keep=Cut(castle,0,0,320,256);
            house=Cut(hut,0,0,128,192);
            rubble=Cut(ruins,0,0,256,192);
            fortress=Cut(redTower,0,0,256,192);
            crew=Row(warrior,192,192,6);
            bow=Row(archer,192,192,8,4);
            worker=Row(pawn,192,192,6,2);
            light=Row(torch,192,192,6,1);
            bomber=Row(tnt,192,192,6);
            rolling=Row(barrel,128,128,6,1);
            tower=Row(redTower,256,192,4);
            flame=Row(fire,128,128,7);
            blast=Row(explosion,192,192,9);
            gear=new[]{missile,bow[0],crew[0],bomb,wheel,worker[0],coin,missile};
            BuildWayside();
            BuildWater();
            Landscape();
            BuildRoutes();
            Vehicle();
        }

        void Strip(Sprite sprite,float y,float height,int layer,Color color)
        {
            var r=Draw("Trail",sprite,0,y,1,1,layer);
            r.drawMode=SpriteDrawMode.Tiled;
            r.transform.localScale=Vector3.one*height/sprite.bounds.size.y;
            r.size=sprite.bounds.size;
            r.color=color;
            strips.Add(r);
        }

        void Landscape()
        {
            var turf=Cut(terrain,64,64,64,64);
            var sand=Cut(terrain,384,64,64,64);
            var north=Cut(terrain,384,0,64,64);
            var south=Cut(terrain,384,128,64,64);
            var sandTone=new Color(.95f,.83f,.72f);
            for(int i=-5;i<=5;i++) Strip(turf,i*1.12f,1.13f,-90,Color.white);
            for(int i=-3;i<=3;i++) Strip(i==3?north:i==-3?south:sand,i*1.08f,1.09f,-85,sandTone);
            fork=new GameObject("Fork").transform;
            fork.SetParent(transform,false);
            for(int i=0;i<17;i++)
            {
                float size=Mathf.Min(1.4f,.16f+i*.15f);
                Draw("Median",turf,i*.95f,0,1,size,-26,fork);
                if(i<5)
                    for(int sign=-1;sign<=1;sign+=2)
                    {
                        var arrowSign=Draw("Route arrow",missile,i*1.3f,sign*(.6f+i*.36f),1.1f,.5f,-25,fork);
                        arrowSign.transform.localRotation=Quaternion.Euler(0,0,sign*18);
                    }
            }
            var pine=Cut(trees,0,0,192,192);
            for(int i=0;i<40;i++)
            {
                int side=i%2==0?-1:1;
                float size=2.35f+.53f*Mathf.Sin(i*57);
                Sprite detail=(i*7%13) switch
                {
                    0 or 4=>flowers, 2=>rabbit, 6=>fox, 7 or 9=>oak, _=>pine
                };
                bool small=detail!=pine && detail!=oak;
                float w=small?.92f:detail==oak?1.85f:size;
                var r=Draw("Wayside",detail,0,side*(4.66f+.22f*Mathf.Cos(i*9)),w,
                    small?.62f:w,-60+i%5);
                r.flipX=i%4<2;
                waysideProps.Add((r,detail,r.transform.localPosition.y,w/2));
            }
            home=Draw("Home",keep,-8.6f,.1f,4,3.2f,-40).transform;
            for(int i=0;i<6;i++)
            {
                float side=i%2==0?-1:1;
                var r=Draw("Outpost",i%3==0?house:rubble,0,side*3.96f,2.1f,i%3==0?2.85f:1.6f,-48);
                landmarks.Add(r.transform);
                // The six outposts repeat every 78 units on the opening road.
                for(float x=28+i*13-12-78;x<=SiegeRun.ForkEnd+22;x+=78)
                    approachCover.Add(x,r.transform.localPosition.y,2.1f,i%3==0?2.85f:1.6f);
            }
            riverHalfWidth=3.5f/.64f/2; // Preserve the original crossing footprint.
            for(int i=0;i<2;i++)
            {
                var crossing=bridges[i]=new GameObject("Crossing").transform;
                crossing.SetParent(transform,false);
                var river=crossings[i]=Draw("River",current[0],0,0,18.75f,2*riverHalfWidth,-70,crossing);
                river.transform.localRotation=Quaternion.Euler(0,0,90);
                for(int j=-3;j<=3;j++)
                    Draw("Planks",deck,0,j*1.02f,4.25f,1.22f,-65,crossing);
            }
            for(int i=0;i<3;i++)
            {
                wrecks[i]=Draw("Rubble",rubble,5.6f,(i-1)*2.5f,4.7f,3.52f,-32);
                wrecks[i].enabled=false;
            }
        }

        readonly List<(SpriteRenderer renderer,Sprite species,float y,float halfWidth)> waysideProps=new();
        Transform home;
        void Vehicle()
        {
            cart=new GameObject("Rolling bastion").transform;
            cart.position=new Vector2(-5.65f,0);
            motor=cart.gameObject.AddComponent<Rigidbody2D>();
            motor.gravityScale=0;
            motor.freezeRotation=true;
            motor.interpolation=RigidbodyInterpolation2D.Interpolate;
            captain=Draw("Commander",crew[0],-.89f,.24f,2.25f,2.25f,48,cart);
            for(int i=0;i<8;i++)
            {
                var g=new GameObject(((Gear)i).ToString());
                g.transform.SetParent(cart,false);
                parts[i]=g;
            }
            extension=new GameObject("Rear carriage").transform;
            extension.SetParent(cart,false);
            BuildFrame();
            BuildWheels();
            BuildBallista();
            BuildLoadouts();
            BuildCombatArt();
            var guard=parts[(int)Gear.Guard].transform;
            Draw("Battering beam",deck,1.44f,0,1.36f,.44f,43,guard);
            Draw("Steel tip",missile,1.64f,0,1.95f,1.06f,44,guard);
            Draw("Guard face",deck,1.96f,0,.85f,.25f,45,guard).transform.localRotation=Quaternion.Euler(0,0,90);
            var perch=parts[(int)Gear.Archer].transform;
            Draw("Archery platform",deck,-.68f,.5f,1.09f,.36f,44,perch);
            Draw("Bow axle",wheel,-.7f,.49f,.3f,.3f,45,perch);
            soldier=Draw("Gunner",bow[0],-1.18f,1.02f,2.37f,2.37f,48,parts[1].transform);
            Draw("Powder rack",deck,-1.38f,.25f,.94f,.72f,46,parts[3].transform);
            Draw("Powder",rolling[0],-1.46f,.48f,1.98f,1.98f,47,parts[3].transform);
            Draw("Fuse",bomb,-1.66f,.8f,.86f,.86f,48,parts[3].transform);
            for(int i=-1;i<=1;i+=2)
            {
                var hub=saws[i<0?0:1]=new GameObject("Rotary saw").transform;
                hub.SetParent(parts[(int)Gear.Blades].transform,false);
                hub.localPosition=new Vector2(1.38f,i*.69f);
                for(int j=0;j<4;j++)
                {
                    var tooth=Draw("Steel teeth",missile,0,0,1.25f,.38f,44,hub);
                    tooth.transform.localRotation=Quaternion.Euler(0,0,90*j);
                }
                Draw("Hub",wheel,0,0,.68f,.68f,45,hub).color=new Color(.55f,.79f,1);
                var rack=parts[(int)Gear.Volley].transform;
                Draw("Volley magazine",deck,.19f,i*.45f,1.19f,.34f,46,rack);
                for(int j=-1;j<=1;j++)
                    Draw("Bolt",missile,.24f,i*.45f+j*.115f,1.26f,.29f,47,rack);
            }
            Draw("Forge",deck,-.66f,-.42f,.95f,.36f,47,parts[5].transform);
            smith=Draw("Smith",worker[0],-1.04f,-.27f,2.18f,2.18f,48,parts[5].transform);
            magnet=parts[(int)Gear.Magnet].transform;
            Draw("Collector",deck,-1.72f,-.45f,1,.45f,47,magnet);
            Draw("Charm",coin,-1.78f,-.38f,.81f,.81f,49,magnet);
            foreach(var g in parts) g.SetActive(false);
        }

        internal void ClearGateRubble()
        {
            foreach(var r in wrecks) r.enabled=false;
        }

        public void Breach(float y) => wrecks[Mathf.Clamp(Mathf.RoundToInt(y/2.5f)+1,0,2)].enabled=true;

        float trailWidth;
        public void Tick(SiegeRun run,float time,float road,float viewWidth)
        {
            ScrollRoute(run,time);
            AnimateWater(time);
            // The leftward tile offset can expose a full tile on the right on wide phones.
            if(!Mathf.Approximately(trailWidth,viewWidth))
            {
                trailWidth=viewWidth;
                foreach(var strip in strips)
                {
                    var tile=strip.sprite.bounds.size;
                    float width=viewWidth/strip.transform.localScale.x;
                    strip.size=new Vector2((Mathf.Ceil(width/tile.x)+2)*tile.x,tile.y);
                }
            }
            foreach(var r in strips) r.transform.localPosition=new Vector3(-Mathf.Repeat(road,r.transform.localScale.x*r.sprite.bounds.size.x),r.transform.localPosition.y,0);
            for(int i=0;i<2;i++) bridges[i].position=new Vector2(Mathf.Repeat(46+i*74-road,160)-12,0);
            for(int i=0;i<waysideProps.Count;i++)
            {
                var (r,species,y,halfWidth)=waysideProps[i];
                var origin=new Vector3(Mathf.Repeat(i/2*1.25f-road,25)-12.5f,y,0);
                AnimateAnimal(r,species,origin,time+i*.73f);
                float x=r.transform.position.x;
                float clearance=riverHalfWidth+halfWidth;
                r.enabled=Mathf.Abs(x-bridges[0].position.x)>clearance &&
                    Mathf.Abs(x-bridges[1].position.x)>clearance;
            }
            fork.gameObject.SetActive(run.AtFork);
            fork.localPosition=new Vector2(-5.65f+run.NextFork-run.LegDistance,0);
            for(int i=11;i<strips.Count;i++)
                strips[i].color=Color.Lerp(strips[i].color,tones[run.Upgrades]*routeTint[(int)run.Path],Time.deltaTime*3);
            for(int i=0;i<landmarks.Count;i++)
            {
                var t=landmarks[i];
                t.localPosition=new Vector2(Mathf.Repeat(28+i*13-run.LegDistance,78)-12,t.localPosition.y);
            }
            extension.gameObject.SetActive(run.Upgrades>=2);
            cart.localScale=Vector3.one*(run.State==Phase.Camp?1.68f:1+.035f*run.Upgrades);
            magnet.localPosition=Vector3.up*(.10f*Mathf.Sin(time*5));
            foreach(var saw in saws) saw.localRotation=Quaternion.Euler(0,0,-time*320);
            home.position=new Vector2(run.State==Phase.Camp?-14:-8.6f-road,.1f);
            for(int i=0;i<8;i++) parts[i].SetActive(run.gear[i]);
            AnimateBallista(run.Reload*SiegeRun.ShotInterval/run.Garage.Interval);
            RollWheels(road,run.State==Phase.Camp);
            ShowLoadout(run,time);
            soldier.sprite=bow[(int)(time*12)%8];
            smith.sprite=worker[(int)(time*10)%6];
            captain.color=Color.Lerp(Color.white,new Color(1,.52f,.44f),Mathf.Clamp01(run.Grace/.72f));
        }

        void OnDestroy(){ ClearMap(); foreach(var s in cache) if(s) Destroy(s); Destroy(waterAtlas); Destroy(wayside); Destroy(wheelTexture); Destroy(frameArt); Destroy(bowAtlas); Destroy(combatAtlas); }
    }
}

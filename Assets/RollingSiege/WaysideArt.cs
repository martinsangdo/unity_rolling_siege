using UnityEngine;

namespace RollingSiege
{
    public sealed partial class RoadArt
    {
        Texture2D wayside;
        Sprite rabbit, fox, duck, flowers, oak, mineral, cactus, reeds, pennant, grave;

        Sprite leap, stride, passing, ripple;
        const float Patrol=.14f, HopHeight=.12f;

        // Always offset from the scrolling origin so motion never accumulates.
        void AnimateAnimal(SpriteRenderer r,Sprite species,Vector3 origin,float time)
        {
            float t=time;
            if(species==rabbit)
            {
                // A short hop, then a rest before hopping back.
                float u=Mathf.Repeat(t,3.2f);
                r.flipX=u>=1.6f;
                float f=Mathf.Clamp01(Mathf.Repeat(u,1.6f)/.36f);
                origin.x+=(r.flipX?-1:1)*Patrol*(2*f-1);
                origin.y+=HopHeight*4*f*(1-f);
                r.sprite=f>.1f && f<.9f?leap:rabbit;
            }
            else if(species==fox)
            {
                float u=Mathf.Repeat(t,2.4f);
                r.flipX=u>=1.2f;
                float f=Mathf.Clamp01(Mathf.Repeat(u,1.2f)/.8f);
                origin.x+=(r.flipX?-1:1)*Patrol*(2*f-1);
                origin.y+=.025f*Mathf.Abs(Mathf.Sin(f*2*Mathf.PI));
                r.sprite=((int)(f*4)) switch { 1=>stride, 3=>passing, _=>fox };
            }
            else if(species==duck)
            {
                float angle=t*1.15f;
                origin.x+=.44f*Mathf.Sin(angle);
                origin.y+=.045f*Mathf.Sin(4*angle);
                r.flipX=Mathf.Cos(angle)<0;
                r.sprite=Mathf.Sin(6*angle)>0?duck:ripple;
            }
            r.transform.localPosition=origin;
        }

        void BuildWayside()
        {
            // Original sprites, one point-filtered atlas shared by the approach and all routes.
            wayside=new Texture2D(448,32,TextureFormat.RGBA32,false){filterMode=FilterMode.Point};
            wayside.SetPixels32(new Color32[448*32]);
            int slot=0;
            Sprite Stamp(params string[] rows)
            {
                int left=32*slot++,width=0;
                for(int y=0;y<rows.Length;y++)
                {
                    width=Mathf.Max(width,rows[y].Length);
                    for(int x=0;x<rows[y].Length;x++)
                    {
                        Color32 ink=rows[y][x] switch
                        {
                            '#' => C(53,40,55), 'b'=>C(127,70,50), 't'=>C(201,123,62),
                            'w'=>C(255,248,207), 's'=>C(192,170,156), 'p'=>C(255,152,147),
                            'r'=>C(192,55,56), 'o'=>C(245,106,40), 'y'=>C(255,204,62),
                            'g'=>C(34,86,66), 'l'=>C(78,148,65), 'v'=>C(164,211,67),
                            'a'=>C(72,193,210), 'd'=>C(72,86,142), 'i'=>C(172,244,241),
                            _=>default
                        };
                        wayside.SetPixel(left+x,31-y,ink);
                    }
                }
                return Cut(wayside,left,0,width,rows.Length);
            }
            rabbit=Stamp(
                "......##.##",".....#ww#ww#",".....#wp#pw#","......#wsws#",
                "......#wwwws#","...###wwwwws#","..#wwwwww#ww#","##wwwwswwwwp#",
                "#swwwsswwss#","#swwwwwssw#",".#sswwssww#","..#########");
            fox=Stamp(
                ".........#...#","........#o#.#o#","........#toooot#","##......#owooow#",
                "#ww#...#oo#ooo##","#wwro##roowwoww#",".#oroooorrww#w#","..#rooooorrww#",
                "...#roooorrw#","....#rb#..#b#","....###...###");
            duck=Stamp(
                ".......gggg","......glvggg","......glg#gg","......gggggyyy",
                ".......wwwgyy","wwsssssbbrg",".swwwwssbbw","..ssssswww",
                "aa.iiiiiii.aa","...aaaaaa");
            flowers=Stamp(
                ".......pp........","..ww..pyyp.......",".wyyw.rppr...yy.",
                "..ww...rr...ywwy.","...l.v.gl....yy..","vv.l.lvgl..v.l.vv",
                ".vlglglgl.vl.glv.",".glvgllglglvlllg.","..ggggggggggggg..");
            oak=Stamp(
                ".........ggggggg",".......ggvvvvvllgg","......gvvvvvvvlllg",
                "....ggvvvllvvlllllggg","...gvvvvlllllllllvvllg","..gvvlllllggglllvvvllg",
                "..glllllggvvvggllllllgg","...glllgvvvvvllgllgglllg","..ggggvvvvvlllllggvvlllg",
                ".gvvvlllvlllllllgvvvlllg","gvvvlllllllllllgllllllgg","gvvllllllgggllgllllllgg",
                "glllllggglllggggglllgg",".ggllgllllllggggggggg","...gggggggggggbb#",
                "......#tb##tb#tb#",".......#ttbtbtb#","........##ttbb#","..........#tb#",
                "..........#tb#",".........#ttbb#",".......##ttbbbbb#","......gggggggggggg");
            mineral=Stamp(".....i","....iia","...iwia...i","...iiad..iaa","i..iaad.iiaa",
                "wi.aiadiwaa.","iiaidddiaad",".aadddaadd.","..ddddddd");
            cactus=Stamp("....pp","...ryyr","...gvlg","...gvlg..gg","gg.gvlg.gvl","vl.gvlg.gvl",
                "vl.gvlg.llg","glvlvllglg.",".gglvllgg","...gvlg","...gvlg","..ggllgg");
            reeds=Stamp(".......t","..t....b","..b....b...t","..b....b...b","..b..v.l...b",
                "v.l..l.l.v.l.v",".vlv.lgl.l.lv.","..llvlglvlgl..","..ggllgllggg..","...gggggggg");
            pennant=Stamp(".y",".t",".byyyyyyyyyy",".byoorrrry.",".byoryyry",".byroyyry.",
                ".byrrrrrry",".byyyyyyyyyy",".b",".b",".b",".b","bbb");
            grave=Stamp("...ssss","..swwwsd",".swwssssd",".swwddssd",".swddddsd",
                ".swsddssd",".swsddssd",".sssssssd","gsgssssdg.","ggggddgggg");
            // Match the idle frame bounds so changing pose preserves the foot line.
            leap=Stamp(
                "....###","....#ww###",".....#wpww#","......#swws#",
                ".....##wwwws#","..###wwwwwws#",".#wwwwwww#ww#","#swwwsswwwwp#",
                "#swwsssssss#",".#ws##..#ww#","#ss#.....###","###");
            stride=Stamp(
                ".........#...#","........#o#.#o#","........#toooot#","........#owooow#",
                "##.....#oo#ooo##","#ww###oroowwoww#",".#wroooorrww#w#","..#rooooorrww#",
                "...#roooorrw#","...#b#....#rb#","..###......###");
            passing=Stamp(
                ".........#...#","##......#o#.#o#","#w#.....#toooot#","#ww#....#owooow#",
                ".#wo#..#oo#ooo##","..#ro##roowwoww#","..#roooorrww#w#","..#rooooorrww#",
                "...#roooorrw#",".....#rb##b#","......#####");
            ripple=Stamp(
                ".......gggg","......glvggg","......glg#gg","......gggggyyy",
                ".......wwwgyy","wwsssssbbrg",".swwwwssbbw","..ssssswww",
                ".iaaaaaaaai..i","aa..iiiii..aa");
            wayside.Apply(false,true);
        }
    }
}

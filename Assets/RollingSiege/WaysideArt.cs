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

        Sprite[] hazardSigns;
        SpriteRenderer hazardPatch,hazardIcon;
        readonly SpriteRenderer[] hazardEdges=new SpriteRenderer[2];

        internal void HideHazard()
        {
            hazardPatch.enabled=hazardIcon.enabled=false;
            foreach(var edge in hazardEdges) edge.enabled=false;
        }

        internal void ShowHazard(RoadHazards hazard,float distance,float time)
        {
            float x=hazard.Site-distance,y=hazard.Lane;
            float pulse=.5f+.5f*Mathf.Sin(time*8);
            hazardPatch.enabled=hazardIcon.enabled=true;
            hazardPatch.transform.localPosition=new Vector3(x,y,0);
            hazardPatch.color=new Color(.58f,.06f,.05f,.35f+pulse*.17f);
            hazardIcon.sprite=hazardSigns[(int)hazard.Kind];
            hazardIcon.transform.localPosition=new Vector3(x,y+.06f*pulse,0);
            for(int i=0;i<2;i++)
            {
                var edge=hazardEdges[i];
                edge.enabled=true;
                edge.color=new Color(1,.5f+.35f*pulse,.13f);
                edge.transform.localPosition=new Vector3(x,y+(i==0?-1:1)*RoadHazards.HalfHeight,0);
            }
        }

        void BuildWayside()
        {
            // Original sprites, one point-filtered atlas shared by the approach and all routes.
            wayside=new Texture2D(768,32,TextureFormat.RGBA32,false){filterMode=FilterMode.Point};
            wayside.SetPixels32(new Color32[768*32]);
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
            // Original warning art in TerrainHazard order. Each cell is 16 by 12.
            hazardSigns=new[]{
                Stamp("...v......v.....","..lv..v..vl..v..","..gl.vl..lg.vl..",".vgglg..tgglg...",".glbgt.tbblg..v.","..gbtbttbbg.vlg.","...bbttbtbbglg..","..ttbbbtbbbbb...",".tb..btb..btbb..","bb..tb.b...b.bbb","...bb..bb..bb...","..b.....b....b.."),
                Stamp("..s......s......","..d...s..d...s..","......d......d..","...####...##....","..#sssd#.#ws#...",".#sssddd##sd#...",".#ssdddd#dd#....",".#sdddd##..###..","..#ddd##..#ssd#.","...###...#sddd#.","..##...#..####..","................"),
                Stamp(".......w........","....i..i..w.....",".i..wi.i.iw..i..","..iw.iwiwi.wi...","...iw.iii.wi....","wwiiiiwwwiiiiiww","...ai.iii.ia....","..iw.iwiwi.wi...",".a..wi.i.iw..a..","....i..i..a.....",".......i........",".......a........"),
                Stamp("................","....yyyyyyyy....","..yyttttttttyy..",".yttbbbbbbtttty.","ytbbtyyyyyyttbby","ytbyttbbbbtyytby",".tbytb##bbttytb.","..tbbttttttybt..","...tbbbyyybbt...",".....tbbbbt.....",".......tt.......","................"),
                Stamp("....v.....lv....","...vlv....gl....","....g..v........",".....gggggg.....","...ggvvvvvvgg...","..glv##vv##vlg..",".glvv##vv##vvlg.",".glvvvl##lvvvlg.","..ggvllvvllvgg..","..g.gvgvvgvg.g..",".g..glgllglg..g.","................"),
                Stamp("........y.......",".......oy.......",".....o.yy.o.....","....oooyy.oo....","...rooyyyoyor...","..rooyywyyoor...","..royywwwyyor...","..rooyywwyorrr..","..#rroyyyorr##..",".##d#rooorr#dd#.","#dd##rryrr##ddd#","####..roor..####"),
                Stamp(".......p........","....p.pwp.p.....","...p.ppwpp.p....","..p.ppdddp..p...",".p.ppdpppdp.pp..","ppwwdpwwwpdwwpp.","..pppdpppdppp...","...dppdddppl....","....dppwppd.....",".....dpwpd......","......dpd.......",".......d........"),
                Stamp("......iiii......","....iiwwwwii....","...iwwwwwwwwi...","...iwwwwwwwwi...","..iiw##ww##wii..",".iiww##ww##wwii.","..iiwwwddwwwii..","...iawwwwwwai...","...iaaiiiiaai...","...iai.ii.iai...","..ii...ai..ai...",".......a....i..."),
                Stamp("................","........iii.....",".......iwwwi....","..........wi....","..wwwwwwwwi.....",".............ii.","wwwwwwwwwwwwwwwi",".............ii.","...iiiiiiii.....","..........wi....",".......iwwi.....","........ii......"),
                Stamp(".......w........","..w....w....w...","..w...iws...w...","..ws..iws..iws..",".iws..iwst.iws..",".iws..iwst.iws..",".iwsd.issd.issd.","isssd.issdisssd.","#dddd#dddd#dddd#","#tttttttttttttt#","#b#bbbbb#bbbb#b#","################")
            };
            wayside.Apply(false,true);
            float width=RoadHazards.HalfWidth*2;
            hazardPatch=Draw("Hazard lane",blank,0,0,width,2*RoadHazards.HalfHeight,-22);
            hazardIcon=Draw("Hazard sign",hazardSigns[0],0,0,2.24f,1.68f,-20);
            for(int i=0;i<2;i++) hazardEdges[i]=Draw("Hazard edge",blank,0,0,width,.07f,-21);
            HideHazard();
        }
    }
}

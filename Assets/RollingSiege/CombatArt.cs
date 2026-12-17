using UnityEngine;

namespace RollingSiege
{
    public sealed partial class RoadArt
    {
        internal Sprite cannon,crown,brace;
        Texture2D combatAtlas;
        readonly SpriteRenderer[,] fittings=new SpriteRenderer[5,2];
        SpriteRenderer energy;

        internal void BuildCombatArt()
        {
            // Pixel art for a left-facing brass cannon and the elite insignia.
            combatAtlas=new Texture2D(64,24,TextureFormat.RGBA32,false){filterMode=FilterMode.Point};
            var pixels=new Color32[64*24];
            void Box(int x,int y,int w,int h,Color32 color)
            {
                for(int j=y;j<y+h;j++) for(int i=x;i<x+w;i++) pixels[j*64+i]=color;
            }
            Color32 bright=new(255,242,158,255),brass=new(249,164,39,255),ruby=new(255,55,70,255);
            // Riveted angled barrel and a bevelled, red-hot hub.
            Box(18,4,12,16,Ink); Box(15,6,17,12,Ink);
            Box(17,7,14,10,Steel); Box(18,15,12,2,Silver);
            Box(4,6,18,12,Ink); Box(4,8,17,8,Steel);
            Box(4,13,16,2,Silver); Box(4,8,16,1,Oak);
            for(int k=0;k<3;k++)
            {
                int x=2+k*6;
                Box(x,5,5,14,Ink); Box(x+1,6,3,12,brass);
                Box(x+1,14,3,3,bright); Box(x+1,7,3,2,Oak);
            }
            Box(0,8,4,8,Ink); Box(1,9,2,6,ruby); Box(1,11,1,2,bright);
            for(int j=-9;j<=9;j++)
            {
                int h=9-System.Math.Max(0,System.Math.Abs(j)-3);
                Box(22-h,12+j,2*h+1,1,Ink);
                if(System.Math.Abs(j)<8) Box(24-h,12+j,2*h-3,1,j>3?Silver:Steel);
                if(System.Math.Abs(j)<6) Box(26-h,12+j,2*h-7,1,Ink);
                if(System.Math.Abs(j)<5) Box(18+System.Math.Abs(j),12+j,9-2*System.Math.Abs(j),1,ruby);
            }
            Box(21,11,3,3,bright);
            Box(32,16,30,7,Ink); Box(32,18,30,4,Steel); Box(32,21,30,1,Silver);
            for(int x=34;x<60;x+=6) Box(x,18,2,3,brass);
            Box(34,2,12,6,Ink); Box(35,3,10,4,brass);
            for(int k=0;k<3;k++)
            {
                int x=33+5*k;
                int h=k==1?7:5;
                Box(x,5,4,h,Ink); Box(x+1,5,2,h-1,brass); Box(x+1,h+3,2,1,bright);
            }
            Box(35,5,10,2,bright); Box(39,4,2,3,ruby);
            combatAtlas.SetPixels32(pixels);
            combatAtlas.Apply(false,true);
            cannon=Cut(combatAtlas,0,0,32,24);
            crown=Cut(combatAtlas,32,12,16,12);
            brace=Cut(combatAtlas,32,1,30,7);

            var mount=new GameObject("Ballista upgrades").transform;
            mount.SetParent(cart,false);
            for(int i=0;i<2;i++)
            {
                int side=i==0?-1:1;
                fittings[0,i]=Draw("Steel rail",beam,.59f,side*.24f,1.63f,.12f,51,mount);
                fittings[1,i]=Draw("Forward blade",missile,.91f,side*.65f,1.3f,.36f,52,mount);
                fittings[2,i]=Draw("Auxiliary bow",weapon.sprite,.24f,side*.64f,1.26f,1.88f,49,mount);
                fittings[3,i]=Draw("Crystal",crystal,.66f,side*.88f,.42f,.42f,53,mount);
                fittings[4,i]=Draw("Wing bolt",missile,.71f,side*1.18f,1.56f,.4f,54,mount);
                fittings[0,i].color=Silver;
                fittings[1,i].color=Honey;
                fittings[2,i].color=new Color(.55f,.9f,1);
                fittings[4,i].color=Color.cyan;
                for(int k=0;k<5;k++) fittings[k,i].enabled=false;
            }
            energy=Draw("Charge spark",crystal,1.34f,0,.6f,.6f,58,mount);
            energy.enabled=false;
        }

        internal void Evolve(SiegeRun run,float charge)
        {
            int stage=run.State==Phase.Camp?0:run.Upgrades;
            for(int i=0;i<2;i++)
            {
                for(int k=0;k<5;k++) fittings[k,i].enabled=k<stage;
                fittings[2,i].sprite=weapon.sprite;
            }
            energy.enabled=charge>.15f;
            if(!energy.enabled) return;
            energy.color=charge>=1?Color.cyan:Color.white;
            Fit(energy,crystal,.2f+.6f*charge,.2f+.6f*charge);
            energy.transform.localRotation=Quaternion.Euler(0,0,charge*180);
        }
    }
}

using System;

namespace RollingSiege
{
    // Shared by a champion and the combined health of the three fortress towers.
    // Healing never rewinds a phase. A single volley cannot skip a transition.
    internal sealed class BossPhases
    {
        internal const int Final=3;
        internal int Index {get;private set;}
        internal bool Guarded {get;private set;}
        internal bool Enraged=>Index==Final;
        internal float Pace=>Index switch {1=>1.12f,2=>1.22f,3=>1.33f,_=>1};
        internal string Label=>Index switch {1=>"II",2=>"III",3=>"ENRAGED",_=>"I"};
        internal static int Threshold(int maximum,int stage)=>
            maximum*(stage switch {1=>70,2=>40,3=>15,_=>0})/100;

        internal void Reset(){ Index=0; Guarded=false; }
        internal void Release()=>Guarded=false;

        internal int Hit(int hp,int maximum,int incoming)
        {
            if(Guarded || incoming<=0) return 0;
            int floor=Threshold(maximum,Index+1);
            int damage=Math.Min(incoming,hp-floor);
            if(!Enraged && damage==hp-floor)
            {
                Index++;
                Guarded=true;
            }
            return damage;
        }
    }
}

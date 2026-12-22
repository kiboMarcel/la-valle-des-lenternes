using Valley.Domain;

namespace Valley.Application
{
    public sealed partial class GameSession
    {
        double fraction;
        int unsaved;
        public void Tick(double seconds,bool active=true)
        {
            if(!active || Pending || Locked || seconds<=0 || Round!=null || Board!=null) return;
            fraction+=seconds*1000;
            int ms=(int)fraction;
            fraction-=ms;
            int old=State.life.offer;
            State.life.Advance(ms,State.Lanterns);
            unsaved+=ms;
            if(unsaved>=15000 || old!=State.life.offer) FlushTime();
        }
        public void FlushTime()
        {
            if(unsaved>0 && !Pending && !Locked) Commit(State.Copy());
        }
        public bool SetPhase(int phase)=>phase>=0 && phase<=3 && Record(p=>p.life.time=VillageLife.Starts[phase]);
        public bool Discover(string id)=>State.life.CanDiscover(id,State.Lanterns) && Record(p=>p.life.Mark(id));
        public bool ResolveEvent(int id,bool complete)=>id>0 && id==State.life.offer && Record(p=>p.life.Resolve(complete));
        public bool Garden()=>State.life.Contains(4) && Record(p=>p.life.fern=!p.life.fern);
        public bool Music(int index)=>State.life.Contains(6) && index>=0 && index<=2 &&
            (index!=2 || State.life.Has(5)) && Record(p=>p.life.music=index);

        public bool Exchange(int source,int target,long expected)
        {
            if(Pending || Locked || expected!=State.revision || source<0 || source>2 ||
                target<0 || target>2 || source==target || State.life.plots[source]==0) return false;
            var next=State.Copy();
            var slots=next.life.plots;
            (slots[source],slots[target])=(slots[target],slots[source]);
            if(!Shore.Accessible(next)) return false;
            Commit(next);
            return !Pending;
        }
    }
}

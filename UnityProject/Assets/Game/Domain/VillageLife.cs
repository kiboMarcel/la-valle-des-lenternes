using System;
using System.Collections.Generic;

namespace Valley.Domain
{
    [Serializable]
    public sealed class VillageLife
    {
        public int[] plots=new int[3];
        public int levels,time=480000,elapsed,seed=27613,offer,light,last,previous,cards,facts,music;
        public bool fern;
        public int Phase=>time<360000||time>=1200000?3:time<660000?0:time<1020000?1:2;
        public static readonly int[] Starts={360000,660000,1020000,1200000};
        static readonly string[] Steps={"R1","R2","R3","beam","Mina","clairiere","statue2","statue3","fox1","fox3","invite"};
        static readonly int[] Gates={1,1,2,1,1,2,2,2,3,3,3};
        public bool Has(int bit)=>(facts&(1<<bit))!=0;
        public bool Upgraded(int n)=>(levels&(1<<(n-1)))!=0;
        public bool Contains(int building)=>Array.IndexOf(plots,building)>=0;
        public int Rewards=>
            ((facts&7)==7?1:0) | ((facts&24)==24?2:0) | (Has(5)?4:0) |
            ((facts&192)==192?8:0) | ((facts&768)==768?16:0) | (Has(10)?32:0);
        public VillageLife Copy()
        {
            var copy=(VillageLife)MemberwiseClone();
            copy.plots=(int[])plots.Clone();
            return copy;
        }

        public bool Valid(int count)
        {
            if(plots==null || plots.Length!=3 || time<0 || time>=1440000 || elapsed<0 || elapsed>=240000 ||
                seed<=0 || offer<0 || offer>8 || light<0 || light>3 || previous<0 || previous>8 ||
                last<0 || last>8 || cards<0 || cards>255 || levels<0 || levels>=(1<<count) ||
                music<0 || music>2 || facts<0 || facts>=2048) return false;
            for(int i=0;i<3;i++)
            {
                int id=plots[i];
                if(id!=0 && (id<4 || id>6 || Array.IndexOf(plots,id)!=i || count<(id==6?2:1))) return false;
            }
            for(int i=0;i<Steps.Length;i++) if(Has(i) && Gates[i]>count) return false;
            return true;
        }

        public bool CanDiscover(string id,int count)
        {
            int i=Array.IndexOf(Steps,id);
            return i>=0 && !Has(i) && count>=Gates[i] && (i!=4||Has(3)) && (i!=5||Phase==3);
        }
        public void Mark(string id)=>facts|=1<<Array.IndexOf(Steps,id);

        public void Advance(int ms,int count)
        {
            while(ms>0)
            {
                int step=Math.Min(ms,240000-elapsed);
                time=(time+step)%1440000;
                ms-=step;
                if(count==0) continue;
                elapsed+=step;
                if(elapsed!=240000) continue;
                elapsed=0;
                if(offer!=0) continue;
                var pool=new List<int>{Phase+1};
                if(count>=2) { pool.Add(5); pool.Add(6); }
                if(count>=3) { pool.Add(7); pool.Add(8); }
                pool.Remove(last); pool.Remove(previous);
                if(pool.Count==0) continue;
                var random=new Random(seed);
                offer=pool[random.Next(pool.Count)];
                seed=random.Next(1,int.MaxValue);
                light=Phase;
                previous=last;
                last=offer;
            }
        }
        public void Resolve(bool completed)
        {
            if(completed && offer!=0) cards|=1<<(offer-1);
            offer=0;
        }
    }
}

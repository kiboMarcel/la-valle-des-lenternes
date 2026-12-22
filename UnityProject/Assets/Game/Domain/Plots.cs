using System.Collections.Generic;
using Point=System.ValueTuple<int,int>;

namespace Valley.Domain
{
    public sealed partial class Shore
    {
        public static (int x,int y) Plot(int i)=>(i==0?2:i==1?7:11,2);
        public static int Slot((int x,int y) p)
        {
            if(p.y<2 || p.y>3) return -1;
            for(int i=0;i<3;i++) if(p.x==Plot(i).x || p.x==Plot(i).x+1) return i;
            return -1;
        }

        public void Sync(Profile p)
        {
            Zones=p.Zones;
            for(int i=0;i<3;i++)
            for(int x=0;x<2;x++)
            for(int y=0;y<2;y++)
            {
                var cell=(Plot(i).x+x,2+y);
                if(p.life.plots[i]==0) Blocked.Remove(cell);
                else Blocked.Add(cell);
            }
            if(p.ending!=0)
            {
                Sites[(13,10)]="Haku";
                Sites[(22,26)]="Haku";
            }
        }
        public static bool Walkable(Profile p,Point pos)=>Inside(pos,p.Zones) && Building(pos)==0 &&
            (Slot(pos)<0 || p.life.plots[Slot(pos)]==0);

        public static bool Accessible(Profile p)
        {
            var map=new Shore();
            map.Sync(p);
            var visited=new HashSet<Point>{(6,6)};
            var queue=new Queue<Point>();
            queue.Enqueue((6,6));
            while(queue.Count!=0)
            {
                var cell=queue.Dequeue();
                var (x,y)=cell;
                foreach(var next in new[]{(x-1,y),(x+1,y),(x,y-1),(x,y+1)})
                    if(Inside(next,map.Zones) && !map.Blocked.Contains(next) && Connected(cell,next) && visited.Add(next))
                        queue.Enqueue(next);
            }
            if(!visited.Contains((p.x,p.y))) return false;
            foreach(var pair in map.Sites)
            {
                if(!Inside(pair.Key,map.Zones)) continue;
                var (x,y)=pair.Key;
                var access=map.Blocked.Contains(pair.Key)?(x,y+2):pair.Key;
                if(!visited.Contains(access)) return false;
            }
            return visited.Count==256*map.Zones-map.BlockedInZone();
        }
        int BlockedInZone()
        {
            int count=0;
            foreach(var cell in Blocked) if(Inside(cell,Zones)) count++;
            return count;
        }
    }
}

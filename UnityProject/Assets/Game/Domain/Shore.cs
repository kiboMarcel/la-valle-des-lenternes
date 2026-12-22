using System;
using System.Collections.Generic;
using Point = System.ValueTuple<int,int>;

namespace Valley.Domain
{
    public sealed class Shore
    {
        public (int x,int y) Position { get; private set; } = (6,8);
        public void Restore(int x,int y)
        {
            Path.Clear();
            Position=Inside((x,y))&&!Blocked.Contains((x,y))?(x,y):(6,6);
        }
        public readonly Queue<Point> Path = new Queue<Point>();
        public readonly HashSet<Point> Blocked = new HashSet<Point> { (12,8),(12,9),(13,8),(13,9) };
        public readonly Dictionary<Point,string> Sites = new Dictionary<Point,string> {
            [(7,8)]="Tom", [(8,8)]="Lanterne", [(9,8)]="Mina", [(12,8)]="Ponton",
            [(4,9)]="Bois flotté", [(5,11)]="Pierres", [(10,11)]="Roseaux",
            [(2,2)]="Parcelle",[(7,2)]="Parcelle",[(11,2)]="Parcelle",[(3,5)]="Ruban"
        };
        public static Point Cell(float u,float v) =>
            ((int)Math.Round(u/128-v/64),(int)Math.Round(-u/128-v/64));
        public static bool Inside((int x,int y) p) => p.x>=0 && p.y>=0 && p.x<16 && p.y<16;
        public static bool Dock((int x,int y) p) => p.x>=12 && p.x<=13 && p.y>=8 && p.y<=9;
        public void Step() => Position=Path.Dequeue();
        static int Distance((int x,int y) a,(int x,int y) b) => Math.Abs(a.x-b.x)+Math.Abs(a.y-b.y);

        public string Plan(Point target,bool approach=false)
        {
            Path.Clear();
            if(target==(16,8)) return "Allumez la lanterne pour ouvrir les bambous.";
            if(!Inside(target)) return "Restez sur la rive.";
            var open=new List<Point>{Position};
            var cost=new Dictionary<Point,int>{{Position,0}};
            var parent=new Dictionary<Point,Point>();
            int Score(Point p) => cost[p]+Distance(p,target);
            while(open.Count>0)
            {
                int best=0;
                for(int i=1;i<open.Count;i++)
                    if(Score(open[i])<Score(open[best])) best=i;
                var current=open[best];
                open.RemoveAt(best);
                if(Distance(current,target)<=(approach?1:0))
                {
                    var route=new Stack<Point>();
                    for(var p=current;p!=Position;p=parent[p]) route.Push(p);
                    foreach(var point in route) Path.Enqueue(point);
                    return "";
                }
                var (x,y)=current;
                foreach(var next in new[]{(x+1,y),(x-1,y),(x,y+1),(x,y-1)})
                {
                    if(!Inside(next)||Blocked.Contains(next)) continue;
                    int length=cost[current]+1;
                    if(cost.TryGetValue(next,out int old) && old<=length) continue;
                    cost[next]=length;
                    parent[next]=current;
                    if(!open.Contains(next)) open.Add(next);
                }
            }
            return "Chemin bloqué. Utilisez Recentrer.";
        }
    }
}

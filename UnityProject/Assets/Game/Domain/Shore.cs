using System;
using System.Collections.Generic;
using Point = System.ValueTuple<int,int>;

namespace Valley.Domain
{
    public sealed partial class Shore
    {
        public int Zones=1;
        public (int x,int y) Position { get; private set; } = (6,8);
        public void Restore(int x,int y)
        {
            Path.Clear();
            Position=Inside((x,y),Zones)&&!Blocked.Contains((x,y))?(x,y):(6,6);
            X=Position.x;
            Y=Position.y;
        }
        public readonly Queue<Point> Path = new Queue<Point>();
        public readonly HashSet<Point> Blocked = new HashSet<Point> {
            (12,8),(12,9),(13,8),(13,9),(22,7),(23,7),(22,8),(23,8),(26,24),(27,24),(26,25),(27,25) };
        public readonly Dictionary<Point,string> Sites = new Dictionary<Point,string> {
            [(7,8)]="Tom", [(8,8)]="Lanterne", [(9,8)]="Mina", [(12,8)]="Ponton",
            [(4,9)]="Bois flotté", [(5,11)]="Pierres", [(10,11)]="Roseaux",
            [(2,2)]="Parcelle",[(7,2)]="Parcelle",[(11,2)]="Parcelle",[(3,5)]="Ruban",
            [(18,8)]="Sora",[(22,7)]="Atelier",[(26,8)]="Carillon",[(24,4)]="Clairière",
            [(20,5)]="Ruban",[(29,6)]="Statue",[(24,19)]="Yui",[(24,21)]="Stèle",
            [(26,24)]="Pavillon",[(24,27)]="Sanctuaire",[(20,22)]="Ruban",[(28,25)]="Statue",
            [(6,6)]="Place"
        };
        public static Point Cell(float u,float v) =>
            ((int)Math.Round(u/128-v/64),(int)Math.Round(-u/128-v/64));
        public static int Zone((int x,int y) p) =>
            p.x<0||p.y<0||p.x>=32||p.y>=32||p.x<16&&p.y>=16?0:p.x<16?1:p.y<16?2:3;
        public static bool Inside(Point p,int zones=1) => Zone(p)>0 && Zone(p)<=zones;
        public static int Building((int x,int y) p)=>Dock(p)?1:
            p.x>=22&&p.x<=23&&p.y>=7&&p.y<=8?2:p.x>=26&&p.x<=27&&p.y>=24&&p.y<=25?3:0;
        public static (int x,int y) Anchor(int n)=>n==1?(12,8):n==2?(22,7):(26,24);
        static bool Connected((int x,int y) a,(int x,int y) b)=> Zone(a)==Zone(b)
            || (a.y==8 && b.y==8) || (a.x==24 && b.x==24);
        public static bool Dock((int x,int y) p) => p.x>=12 && p.x<=13 && p.y>=8 && p.y<=9;
        public void Step()
        {
            Position=Path.Dequeue();
            X=Position.x;
            Y=Position.y;
        }
        static int Distance((int x,int y) a,(int x,int y) b) => Math.Abs(a.x-b.x)+Math.Abs(a.y-b.y);

        public string Plan(Point target,bool approach=false)
        {
            Path.Clear();
            if(Zone(target)>Zones) return Zones==1?"Allumez la lanterne pour ouvrir les bambous.":"Suspendez le carillon pour ouvrir le col.";
            if(!Inside(target,Zones)) return "Restez sur le chemin.";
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
                if(Distance(current,target)<=(approach?1:0) && Connected(current,target))
                {
                    var route=new Stack<Point>();
                    for(var p=current;p!=Position;p=parent[p]) route.Push(p);
                    foreach(var point in route) Path.Enqueue(point);
                    return "";
                }
                var (x,y)=current;
                foreach(var next in new[]{(x+1,y),(x-1,y),(x,y+1),(x,y-1)})
                {
                    if(!Inside(next,Zones)||Blocked.Contains(next)||!Connected(current,next)) continue;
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

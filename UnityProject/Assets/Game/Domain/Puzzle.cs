using System;
using System.Collections.Generic;

namespace Valley.Domain
{
    public sealed class Puzzle
    {
        public readonly int Chapter;
        public readonly int Seed;
        public readonly int[] Sequence={0,1,2,1,0};
        public readonly bool[] Slash={false,false,true};
        public readonly List<(int x,int y)> Ray=new List<(int,int)>();
        public int Progress { get; private set; }
        public int Moves { get; private set; }
        public bool Done { get; private set; }
        public int Hint=>Done?-1:Chapter==2?Sequence[Progress]:!Slash[0]?0:!Slash[1]?1:2;

        public Puzzle(int chapter,int seed)
        {
            Chapter=chapter;
            Seed=seed;
            if(chapter==3) Trace();
            else if(seed!=0)
            {
                var random=new Random(seed);
                for(int i=0;i<5;i++) Sequence[i]=random.Next(3);
            }
        }

        public bool Play(int index)
        {
            if(Done || index<0 || index>=3) return false;
            Moves++;
            if(Chapter==2)
            {
                if(index!=Hint) return false;
                Done=++Progress==5;
            }
            else
            {
                Slash[index]=!Slash[index];
                Trace();
            }
            return true;
        }

        void Trace()
        {
            var visited=new HashSet<(int,int,int,int)>();
            Ray.Clear();
            Ray.Add((-1,2));
            int x=0,y=2,dx=1,dy=0;
            while(x>=0 && x<3 && y>=0 && y<3 && visited.Add((x,y,dx,dy)))
            {
                Ray.Add((x,y));
                int i=(x,y)==(0,2)?0:(x,y)==(0,0)?1:(x,y)==(2,0)?2:-1;
                if(i>=0) (dx,dy)=Slash[i]?(-dy,-dx):(dy,dx);
                x+=dx;
                y+=dy;
            }
            Ray.Add((x,y));
            Done=(x,y)==(2,3);
        }
    }
}

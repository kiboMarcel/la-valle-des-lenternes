using System;

namespace Valley.Domain
{
    public sealed partial class Shore
    {
        public const double Dead=10, Run=45, Limit=65, Radius=.18;
        public double X {get;private set;}=6;
        public double Y {get;private set;}=8;
        public static float PixelsPerDp(float dpi)=>dpi>=80 && dpi<=960?dpi/160f:3;
        public static (double u,double v) Velocity(double x,double y)
        {
            double r=Math.Sqrt(x*x+y*y);
            if(r<=Dead) return (0,0);
            double speed=r<Run?128*(r-Dead)/(Run-Dead):128+128*(Math.Min(r,Limit)-Run)/(Limit-Run);
            return (x*speed/r,y*speed/r);
        }

        public bool InReach((int x,int y) p)
        {
            int building=Building(p),plot=Slot(p);
            if(building!=0)
            {
                var a=Anchor(building);
                return Position==(a.x,a.y+2);
            }
            if(plot>=0) return Position==(Plot(plot).x,4);
            return Distance(Position,p)<=1 && Connected(Position,p);
        }

        static int Index(double n)=>(int)Math.Floor(n+.5);
        // Empreinte conservatrice. Chaque arête touchée doit rester franchissable.
        bool Clear(double x,double y)
        {
            int left=Index(x-Radius),right=Index(x+Radius);
            int top=Index(y-Radius),bottom=Index(y+Radius);
            for(int i=left;i<=right;i++)
            for(int j=top;j<=bottom;j++)
            {
                var p=(i,j);
                if(!Inside(p,Zones)||Blocked.Contains(p)) return false;
                if(i>left&&!Connected((i-1,j),p) || j>top&&!Connected((i,j-1),p)) return false;
            }
            return true;
        }

        // Consommer un sous-pas latéralement si seul le rayon accroche le coin.
        bool EaseCorner(double dx,double dy)
        {
            bool horizontal=Math.Abs(dx)>Math.Abs(dy);
            double step=horizontal?dx:dy, drift=horizontal?dy:dx;
            if(Math.Abs(drift)>Math.Abs(step)*.1) return false;
            double side=horizontal?Y:X;
            int front=Index((horizontal?X:Y)+step+Math.Sign(step)*Radius);
            for(int sign=-1;sign<=1;sign+=2)
            {
                int edge=Index(side+sign*Radius);
                int id=Building(horizontal?(front,edge):(edge,front));
                if(id==0) continue;
                var a=Anchor(id);
                double center=(horizontal?a.y:a.x)+.5;
                if((center-side)*sign<=1) continue;
                double shift=-sign*Math.Abs(step);
                double x=horizontal?X:X+shift,y=horizontal?Y+shift:Y;
                if(!Clear(x,y)) return false;
                X=x; Y=y;
                return true;
            }
            return false;
        }

        public void Move(double u,double v,double seconds)
        {
            if(seconds<=0 || (u==0 && v==0)) return;
            double x=(u/128-v/64)*seconds,y=(-u/128-v/64)*seconds;
            int steps=Math.Max(1,(int)Math.Ceiling(Math.Max(Math.Abs(x),Math.Abs(y))/.06));
            x/=steps; y/=steps;
            for(int i=0;i<steps;i++)
            {
                if(Clear(X+x,Y+y)) { X+=x; Y+=y; }
                else if(EaseCorner(x,y)) continue;
                else if(x!=0 && Clear(X+x,Y)) X+=x;
                else if(y!=0 && Clear(X,Y+y)) Y+=y;
                else break;
            }
            Position=(Index(X),Index(Y));
        }
    }
}

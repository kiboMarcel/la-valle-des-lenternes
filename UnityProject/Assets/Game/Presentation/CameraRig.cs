using UnityEngine;
using V=UnityEngine.Vector3;

namespace Valley.Presentation
{
    public sealed class CameraRig
    {
        public static Vector2 Follow(Vector2 center,Vector2 actor,float dt)=>
            Vector2.Lerp(center,actor,1-Mathf.Exp(-dt/.12f));

        public static Vector2 Bound(Vector2 point,Vector2 viewport,float scale,int zones)
        {
            var half=viewport/(2*scale);
            // Garder au moins un quart du champ sur les bornes des zones ouvertes.
            float padX=Mathf.Min(half.x*.5f,256);
            float padY=Mathf.Min(half.y*.5f,256);
            float right=zones==1?960:1984;
            float bottom=zones==1?-960:zones==2?-1472:-1984;
            return new Vector2(Mathf.Clamp(point.x,-960-padX,right+padX),
                Mathf.Clamp(point.y,bottom-padY,padY));
        }
        V lookAhead;
        float blend,from,to,elapsed;
        bool ready;

        internal (float size,V offset) Frame(RiveFrame f,float dt,float height,float unit,V right)
        {
            float next=f.village?1:0;
            if(next!=to){from=blend;to=next;elapsed=0;}
            elapsed+=dt;
            blend=!ready||f.calm?to:Mathf.Lerp(from,to,Mathf.SmoothStep(0,1,elapsed/.55f));
            ready=true;
            float size=f.matched?height/(2*f.scale*f.canvasScale*unit):Mathf.Lerp(4.95f,8.5f,blend)*1.25f/f.scale;

            var offset=V.zero;
            if(!f.matched)
            {
                offset+=right*(.31f*(1-blend));
                var dir=ShoreView.Grid(f.move);
                var lead=new V(dir.x,0,-dir.y);
                var target=V.ClampMagnitude(lead*.22f,.53f);
                lookAhead=f.calm||f.village||!f.follow?V.zero:
                    V.Lerp(lookAhead,target,1-Mathf.Exp(-dt*6));
                offset+=lookAhead;
            }
            else lookAhead=V.zero;
            return (size,offset);
        }
    }
}

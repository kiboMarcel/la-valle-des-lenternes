using UnityEngine;
using V=UnityEngine.Vector2;

namespace Valley.Presentation
{
    public sealed partial class ShoreArt
    {
        // Coordonnées des planches mesurées depuis le haut gauche de chaque source.
        void Picture(Rect sheet,float left,float top,float right,float bottom,
            float width,float height,float foot,bool flip=false,bool light=false,float opacity=1)
        {
            int n=mesh.currentVertCount;
            Color tint=bright || light?Color.white:Color.Lerp(Color.white,new Color(shade.x,shade.y,shade.z),.6f);
            tint.a=opacity;
            float half=width*.5f;
            void Corner(float x,float y,float u,float v)
            {
                var uv=new V(sheet.x+sheet.width*u,sheet.y+sheet.height*(1-v))/2048f;
                mesh.AddVert((origin+new V(x,y-foot)-View.Center)*View.Scale,tint,uv);
            }
            if(flip) (left,right)=(right,left);
            Corner(-half,0,left,bottom);
            Corner(-half,height,left,top);
            Corner(half,height,right,top);
            Corner(half,0,right,bottom);
            mesh.AddTriangle(n,n+1,n+2);
            mesh.AddTriangle(n,n+2,n+3);
        }

        // Coordonnées dans WALK01, en pixels de la planche originale 1536 × 1024.
        static readonly int[] StepCenters={178,467,751,1034,1364};
        static readonly int[] StepFeet={305,650,991};
        void DrawResidentStep(int id,int frame,bool left)
        {
            int center=StepCenters[id-1];
            int half=id==5?144:124;
            float top=StepFeet[frame]-309;
            float height=id==4?64:id==5?86:107;
            float width=height*(2*half)/320;
            Picture(new Rect(1024,683,512,341),(center-half)/1536f,Mathf.Max(2,top)/1024,
                (center+half)/1536f,(StepFeet[frame]+11)/1024f,width,height,id>=4?6:4,left);
        }

        void Resident(int id,bool crossing=false)
        {
            var anchor=origin;
            float phase=(Time.unscaledTime+id*2.73f)%14;
            bool left=phase>=7;
            float elapsed=phase%7;
            bool roaming=View.SceneId==0 && !View.Open && (anchor-View.Actor).sqrMagnitude>110*110;
            bool walking=crossing || (roaming && elapsed<.8f);
            if(roaming)
            {
                float offset=Mathf.Lerp(-17,17,Mathf.Clamp01(elapsed/.8f))*(left?-1:1);
                origin+=new V(offset,-offset*.5f);
            }
            Oval(0,0,22,7,0x647453);
            if(walking)
            {
                int step=(int)((crossing?Time.unscaledTime:elapsed)*10)%4;
                DrawResidentStep(id,step==3?1:step,!crossing && left);
                origin=anchor;
                return;
            }
            float size=id==4?84:id==5?78:103;
            float x=id%3/3f,y=id/3*.5f;
            Picture(new Rect(512,0,512,341),x+.005f,y+.002f,x+1f/3-.005f,y+.498f,
                size,size,id==4?10:5,origin.x>View.Actor.x);
            origin=anchor;
        }

        bool facingLeft,facingAway;
        int pose;
        public void AnimateActor()
        {
            if(!View) return;
            bool walking=View.Moving;
            if(walking)
            {
                var direction=View.Motion;
                if(Mathf.Abs(direction.x)>.01f) facingLeft=direction.x<0;
                if(Mathf.Abs(direction.y)>.01f) facingAway=direction.y>0;
            }
            int next=walking?(int)(Time.time*(View.Running?16:10))%6:(int)(Time.time*2)%4;
            if(next!=pose) { pose=next; SetVerticesDirty(); }
        }

        void DrawNao()
        {
            bool walking=View.Moving;
            int row=(walking?0:2)+(facingAway?1:0);
            float x=(193+236*pose)/1536f;
            float top=row*.25f;
            Oval(0,0,23,7,0x60735a);
            Picture(new Rect(1024,0,1024,683),x-.064f,top+.002f,x+.064f,top+.248f,
                84,109,row==1?10:6,facingLeft,true);
        }

        void Cat()
        {
            Resident(4);
            Oval(0,80,15,15,Dark);
            Box(-2,78,4,11,Sun); Box(-2,71,4,4,Sun);
        }

        void Lantern(bool lit)
        {
            float x=(lit?1128f:392f)/1536;
            Picture(new Rect(0,0,512,341),x-.18f,.03f,x+.18f,.97f,64,111,12,false,lit);
        }

        void Structure(Rect sheet,float x,float y,float w,float h,float size,bool preview)
        {
            var diff=View.Actor-origin;
            bool behind=Mathf.Abs(diff.x)<size*.49f && diff.y>0 && diff.y<size*.75f;
            Picture(sheet,x,y,x+w,y+h,size,size,65,false,false,preview?.6f:behind?.48f:1);
        }

        void Building(int id)
        {
            bool built=id==1?View.DockBuilt:View.Built(id);
            bool preview=!built && (id==1?View.DockPreview:View.Preview(id));
            int row=built && View.Life.Upgraded(id)?2:built || preview?1:0;
            float top=row==0?0:row==1?.32f:.644f;
            float bottom=row==0?.315f:row==1?.64f:.995f;
            Structure(new Rect(0,1024,1024,1013),(id-1)/3f+.004f,top,.325f,bottom-top,238,preview);
        }

        void DrawPlot(int slot)
        {
            bool ghost=View.Ghost==slot;
            int id=ghost?View.GhostId:View.Life.plots[slot];
            if(id==0) { Tile(50,0,0x9e875f); Tile(43,0,0xf4d8a5); return; }
            origin+=new V(0,-32);
            int column=id==4?(View.Life.fern?1:0):id-5;
            Structure(new Rect(1024,1024,1024,1024),column*.5f+.003f,id==4?.003f:.503f,.494f,.494f,218,ghost);
        }
    }
}

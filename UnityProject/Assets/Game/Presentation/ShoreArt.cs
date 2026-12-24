using UnityEngine;
using UnityEngine.UI;
using Valley.Domain;
using V=UnityEngine.Vector2;
using static Valley.Presentation.ShoreView;

namespace Valley.Presentation
{
    public sealed partial class ShoreArt : MaskableGraphic
    {
        public ShoreView View;
        Texture2D atlas;
        public override Texture mainTexture=>atlas?atlas:base.mainTexture;
        protected override void Awake()
        {
            base.Awake();
            atlas=Resources.Load<Texture2D>("Village");
        }
        VertexHelper mesh;
        V origin;
        const int Dark=0x233e42, Paper=0xffefd2, Wood=0x874a37, Sun=0xffbf63;
        void Vertex(V p,int rgb,V uv=default)
        {
            var tint=new Color32((byte)(rgb>>16),(byte)(rgb>>8),(byte)rgb,255);
            if(rgb!=Sun && !bright)
            {
                tint.r=(byte)(tint.r*shade.x);
                tint.g=(byte)(tint.g*shade.y);
                tint.b=(byte)(tint.b*shade.z);
            }
            mesh.AddVert((origin+p-View.Center)*View.Scale,tint,uv);
        }

        void Ground(int row,int seed)
        {
            var center=new V(128+(seed&3)*256,424+row*128);
            int n=mesh.currentVertCount;
            Vertex(new V(-64.5f,0),0xffffff,(center+new V(-120,0))/2048);
            Vertex(new V(0,32.25f),0xffffff,(center+new V(0,60))/2048);
            Vertex(new V(64.5f,0),0xffffff,(center+new V(120,0))/2048);
            Vertex(new V(0,-32.25f),0xffffff,(center+new V(0,-60))/2048);
            mesh.AddTriangle(n,n+1,n+2);
            mesh.AddTriangle(n,n+2,n+3);
        }
        void Quad(V a,V b,V c,V d,int color)
        {
            int n=mesh.currentVertCount;
            Vertex(a,color); Vertex(b,color); Vertex(c,color); Vertex(d,color);
            mesh.AddTriangle(n,n+1,n+2); mesh.AddTriangle(n,n+2,n+3);
        }
        void Box(float x,float y,float w,float h,int color) =>
            Quad(new V(x,y),new V(x,y+h),new V(x+w,y+h),new V(x+w,y),color);
        void Oval(float x,float y,float w,float h,int color)
        {
            int n=mesh.currentVertCount;
            for(int i=0;i<12;i++)
            {
                float a=i*Mathf.PI/6;
                Vertex(new V(x+w*Mathf.Cos(a),y+h*Mathf.Sin(a)),color);
                if(i>1) mesh.AddTriangle(n,n+i-1,n+i);
            }
        }
        void Tile(float w,float y,int color) =>
            Quad(new V(-w,y),new V(0,y+w/2),new V(w,y),new V(0,y-w/2),color);
        void DrawFirstTarget()
        {
            origin=Project(View.FirstTarget);
            float pulse=View.GuidePulse;
            float radius=(View.FirstTarget.x==12?81:48)+3*pulse;
            V Ring(int i,float r)
            {
                float angle=i*Mathf.PI/16;
                return new V(r*Mathf.Cos(angle),r*.49f*Mathf.Sin(angle));
            }
            for(int i=0;i<32;i++)
            {
                Quad(Ring(i,radius+3),Ring(i+1,radius+3),Ring(i+1,radius-6),Ring(i,radius-6),Dark);
                Quad(Ring(i,radius+1),Ring(i+1,radius+1),Ring(i+1,radius-4),Ring(i,radius-4),Sun);
            }
            origin.y+=112+9*pulse;
            void Arrow(float size,int tint)
            {
                Box(-10*size,20*size,20*size,27*size,tint);
                Quad(new V(-27*size,26*size),new V(27*size,26*size),new V(0,-4*size),new V(0,-4*size),tint);
            }
            Arrow(1.22f,Dark);
            origin.y+=4;
            Arrow(.91f,Sun);
        }
        void Tree(int seed)
        {
            Oval(0,1,46,16,0x749677);
            Box(-7,0,14,73,Wood);
            int top=seed%3==0?0xe39152:0x569577;
            int baseColor=seed%3==0?0xb95842:0x307262;
            Oval(0,60,55,36,baseColor);
            Oval(21,81,34,29,baseColor);
            Oval(-23,81,36,30,top);
            Oval(5,100,35,26,top);
            Oval(-10,113,18,8,seed%3==0?Sun:0x90b57b);
        }
        void RegionObject(int x,int y,int z)
        {
            if((x,y)==(23,8) || (x,y)==(27,25))
            {
                origin+=new V(0,32);
                Building(z);
            }
            else if((x,y)==(18,8) || (x,y)==(24,19))
            {
                Resident(z);
            }
            else if((x,y)==(26,8) || (x,y)==(24,27))
                Lantern(z==2?View.Map.Zones==3:View.Festival);
            else if((x,y)==(24,21) || (x,y)==(29,6) || (x,y)==(28,25))
            {
                Box(-30,-4,60,12,Dark); Box(-19,8,38,63,0x536372);
                Box(-14,65,28,10,Paper);
                for(int j=0;j<3;j++) Box(-8,22+12*j,16,4,Paper);
            }
            else if((x,y)==(24,15))
            {
                Box(-35,0,9,80,Wood); Box(26,0,9,80,Wood); Box(-46,72,92,10,Wood);
            }
            else if(Shore.Building((x,y))==0 && x!=24 && y!=8 && HasTrees(x,y))
            {
                if(z==2)
                {
                    for(int k=-1;k<=1;k++)
                    {
                        int h=92+k*18;
                        Box(k*17,0,7,h,0x386047);
                        for(int j=1;j<4;j++) Box(k*17-1,j*21,9,3,0xb7c784);
                        Oval(k*22,h,17,7,0x42775e);
                        Oval(k*18+8,h-17,14,5,0x60965d);
                    }
                }
                else if(View.Scenery==2)
                {
                    Box(-5,0,10,64,Wood);
                    Oval(0,68,47,26,0xd26a88); Oval(-20,85,30,20,0xffb8bc);
                    Oval(12,90,31,23,0xffd7d4);
                }
                else Tree(x+y);
            }
        }

        bool HasTrees(int x,int y)
        {
            if(((x*31+y*13+x*y*7+x*x*3)%23)>=5) return false;
            for(int i=0;i<=2;i++)
            {
                if(View.Map.Sites.ContainsKey((x-i,y-i)) || Shore.Building((x-i,y-i))!=0) return false;
            }
            return Mathf.Abs(origin.x-View.Actor.x)>65 || origin.y>View.Actor.y || origin.y<View.Actor.y-160;
        }

        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();
            if(!View) return;
            long started=DeviceSample.Active?System.Diagnostics.Stopwatch.GetTimestamp():0;
            mesh=vh;
            bright=false;
            shade=Tints[View.LocalLight];
            origin=View.Center;
            var half=rectTransform.rect.size/(2*View.Scale);
            Box(-half.x,-half.y,half.x*2,half.y*2,0x337780);
            for(int i=0;i<260;i++)
            {
                origin=new V((i*337%2900)-1450,(i*191%3100)-2030);
                float ripple=Mathf.Sin(Time.unscaledTime*1.3f+i*2);
                Box(7*ripple,0,14+i%49+6*ripple,3,i%3==0?0x75b7b1:0x438d91);
            }
            origin=Project((7,8))+new V(64,0);
            Tile(1033,-26,0x225e67);
            Tile(1029,-13,0x987551);
            Tile(1026,0,0xe9cb91);
            for(int x=0;x<16;x++)
            for(int y=0;y<16;y++)
            {
                origin=Project((x,y));
                int hash=x*71+y*37+x*y*3;
                bool trail=y==8||x==6&&y>=3&&y<=11||y==10&&x>=9&&x<=13;
                Ground(Shore.Dock((x,y))?4:trail?3:0,hash);
            }
            for(int z=2;z<=View.Map.Zones;z++)
            {
                int y0=z==2?0:16;
                origin=Project((23,y0+8))+new V(64,0);
                Tile(1026,-19,0x304f52);
                Tile(1024,0,0xe0c699);
                for(int x=16;x<32;x++)
                for(int y=y0;y<y0+16;y++)
                {
                    origin=Project((x,y));
                    if(Mathf.Abs(origin.x-View.Center.x)>half.x+110) continue;
                    bool path=x==24 || y==8 || z==3 && y==26;
                    Ground(path?3:z-1,x*31+y*13+x*y);
                    if((x==16&&y!=8)||(y==16&&x!=24))
                        Tile(58,0,0x577071);
                }
            }
            if(View.Lit)
            {
                DrawFox((13,10));
                if(View.Festival) DrawFox((22,26));
            }
            for(int sum=0;sum<=62;sum++)
            {
                for(int x=0;x<32;x++)
                {
                    int y=sum-x;
                    if(!Shore.Inside((x,y),View.Map.Zones)) continue;
                    origin=Project((x,y));
                    if(Mathf.Abs(origin.x-View.Center.x)>half.x+150 || Mathf.Abs(origin.y-View.Center.y)>half.y+160) continue;
                    if(x>=16) { RegionObject(x,y,y<16?2:3); continue; }
                    if((x,y)==(13,9)) { origin=Project((12,8))+new V(0,-32); Building(1); }
                    else if((x,y)==(15,8))
                    {
                        Box(-32,0,8,82,Wood); Box(24,0,8,82,Wood);
                        Box(-43,72,86,9,0xb64c35); Box(-47,83,94,6,Dark);
                    }
                    else if(View.Map.Sites.TryGetValue((x,y),out var id))
                    {
                        switch(id)
                        {
                            case "Tom": Cat(); break;
                            case "Mina": Resident(1); break;
                            case "Lanterne": Lantern(View.Lit); break;
                            case "Parcelle": DrawPlot(Shore.Slot((x,y))); break;
                            case "Place": Tile(49,0,0x9e875f); Tile(42,0,0xf4d8a5); break;
                            case "Bois flotté": for(int j=0;j<3;j++) Box(-24+j*4,j*8,39,7,Wood); break;
                            case "Pierres": Oval(0,7,22,15,0x627579); Oval(-7,13,12,8,0x9fae9f); break;
                            case "Roseaux": for(int j=-2;j<=2;j++) Box(j*7,0,5,44-j*j*5,0x557c4b); break;
                            case "Ruban": if(!View.Life.Has(0)) Box(-13,0,26,10,0xd24f37); break;
                        }
                    }
                    else if((y==0||x==0||y==15||x==15||y==4||y==13) && y!=8 && x!=6 && (x+y*7)%3!=0)
                        Tree(x*y+x+y);
                }
            }
            VillageDetails();
            origin=View.Actor;
            DrawNao();
            if(View.ShowFirstTarget) DrawFirstTarget();
            if(View.Lit && !View.Gazing && View.SceneId==0)
            {
                origin=Project(View.NextGoal().cell);
                Oval(0,114,16,16,Dark); Box(-2,112,4,12,Sun); Box(-2,105,4,4,Sun);
            }
            float time=Time.unscaledTime;
            if(View.Map.Zones==3 && !View.Festival)
            {
                origin=View.Center;
                for(int i=0;i<65;i++)
                    Box(i*137%(half.x*2)-half.x,half.y-(time*380+i*71)%(half.y*2),1.5f,13,0xd8e8df);
            }
            if(View.Scenery==1)
            {
                for(int i=0;i<14;i++)
                {
                    float dx=(time*36+i*89)%1180-590;
                    origin=Project((24,27))+new V(dx,-425+Mathf.Abs(dx-192)*.5f);
                    Oval(0,-8,18,6,0x235668); Box(-10,0,20,29,Sun); Box(-7,6,14,19,Paper);
                }
            }
            if(View.Festival)
            {
                for(int i=0;i<8;i++)
                {
                    origin=Project((24,27))+new V(i*78-270,156+Mathf.Sin(i+time)*10);
                    Oval(0,0,15,20,i%2==0?Sun:0xff7f57);
                    Box(-9,-23,18,5,Wood);
                }
            }
            DrawEncounter();
            if(started!=0)
            {
                DeviceSample.MeshTicks+=System.Diagnostics.Stopwatch.GetTimestamp()-started;
                DeviceSample.MeshCount++;
            }
        }
    }
}

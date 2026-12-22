using UnityEngine;
using UnityEngine.UI;
using Valley.Domain;
using V=UnityEngine.Vector2;
using static Valley.Presentation.ShoreView;

namespace Valley.Presentation
{
    // Décor provisoire, dans le même repère isométrique que les gestes.
    public sealed partial class ShoreArt : MaskableGraphic
    {
        public ShoreView View;
        Texture2D lanterns;
        public override Texture mainTexture=>lanterns?lanterns:base.mainTexture;
        protected override void Awake()
        {
            base.Awake();
            lanterns=Resources.Load<Texture2D>("LAN01");
        }
        VertexHelper mesh;
        V origin;
        const int Dark=0x233e42, Paper=0xffefd2, Wood=0x874a37, Sun=0xffbf63;
        void Vertex(V p,int rgb)
        {
            var tint=new Color32((byte)(rgb>>16),(byte)(rgb>>8),(byte)rgb,255);
            if(rgb!=Sun && !bright)
            {
                tint.r=(byte)(tint.r*shade.x);
                tint.g=(byte)(tint.g*shade.y);
                tint.b=(byte)(tint.b*shade.z);
            }
            mesh.AddVert((origin+p-View.Center)*View.Scale,tint,V.zero);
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
        void Person(bool nao)
        {
            Oval(0,0,24,9,0x6c8569);
            Box(-12,-1,8,16,Dark); Box(4,-1,8,16,Dark);
            Quad(new V(-19,8),new V(-12,41),new V(11,41),new V(19,8),nao?0x253956:0xb44936);
            Box(-15,19,30,6,Sun);
            if(nao) Quad(new V(-23,3),new V(-18,0),new V(22,39),new V(19,43),Dark);
            Oval(0,50,19,20,Dark); Oval(0,47,15,13,0xf6c397);
            Box(-8,47,3,4,Dark); Box(5,47,3,4,Dark);
            if(nao)
            {
                Oval(0,59,28,7,Wood);
                Quad(new V(-29,60),new V(-3,76),new V(3,76),new V(29,60),Sun);
                Box(-16,33,32,6,0xe65438);
            }
            else Oval(0,70,10,10,Dark);
        }
        void Cat()
        {
            Oval(0,0,24,8,0x85816b);
            Oval(14,15,8,16,Wood);
            Oval(0,12,14,15,Paper);
            Quad(new V(-17,28),new V(-16,48),new V(0,36),new V(16,48),Wood);
            Box(9,30,7,15,Wood);
            Oval(0,29,18,15,Paper); Oval(-8,35,10,7,0xb96434);
            Box(-9,28,4,5,Dark); Box(5,28,4,5,Dark); Box(-2,22,4,3,Wood);
            Box(-11,13,22,4,0xc54236);
            Oval(0,73,15,15,Dark);
            Box(-2,71,4,11,Sun); Box(-2,64,4,4,Sun);
        }
        void Lantern(bool lit)
        {
            int n=mesh.currentVertCount;
            float u=(lit?1128f:392f)/1536f;
            var tint=lit?Color.white:Color.Lerp(Color.white,new Color(shade.x,shade.y,shade.z),.45f);
            void Corner(float x,float y,float du,float v) =>
                mesh.AddVert((origin+new V(x,y)-View.Center)*View.Scale,tint,new V(u+du,v));
            Corner(-32,-12,-.18f,.03f);
            Corner(-32,99,-.18f,.97f);
            Corner(32,99,.18f,.97f);
            Corner(32,-12,.18f,.03f);
            mesh.AddTriangle(n,n+1,n+2);
            mesh.AddTriangle(n,n+2,n+3);
        }
        void Deck()
        {
            for(int i=0;i<8;i++)
            {
                bool broken=i==3||i==6;
                if(broken && !View.DockBuilt && !View.DockPreview) continue;
                var a=new V(-103+i*14,-i*7);
                Quad(a,a+new V(102,51),a+new V(114,45),a+new V(12,-6),
                    broken && !View.DockBuilt?Paper:i%2==0?0xbf8353:0xd79f6c);
            }
            if(View.DockBuilt)
            {
                Box(94,0,8,104,Wood);
                Quad(new V(95,104),new V(52,90),new V(52,88),new V(95,72),Paper);
                Quad(new V(-101,30),new V(-101,36),new V(0,-15),new V(0,-21),Dark);
                Quad(new V(0,-15),new V(101,36),new V(101,30),new V(0,-21),Dark);
            }
            foreach(float x in new[]{-100f,100f,0f})
            {
                float y=x==0?-54:0;
                Box(x-7,y,14,39,Wood); Oval(x,y+39,8,4,Sun);
            }
        }

        void Building(int n)
        {
            Tile(116,-4,0x75574b);
            Tile(105,0,0xdba66b);
            bool built=View.Built(n);
            int timber=built?Wood:0x736a61;
            Box(-51,0,10,74,timber); Box(41,0,10,74,timber);
            if(!built && !View.Preview(n))
            {
                Quad(new V(-50,53),new V(-46,64),new V(62,10),new V(57,1),timber);
                return;
            }
            Box(-40,5,80,70,built?Paper:0xbbd6b6);
            Box(-14,5,28,56,timber);
            for(int i=0;i<2;i++)
            {
                float y=65+i*31,w=85-i*22;
                Quad(new V(-w,y),new V(-18,y+40),new V(18,y+40),new V(w,y),n==2?0x285450:0x463c55);
                Box(-w,y,2*w,6,built?Sun:Paper);
            }
            Box(-4,130,8,20,Wood);
            Oval(0,152,9,9,Sun);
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
                Person(false);
                Box(-15,12,30,22,z==2?0x367361:0x745186);
                Box(-22,57,44,7,z==2?Sun:Paper);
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
            mesh=vh;
            bright=false;
            shade=Tints[View.LocalLight];
            origin=View.Center;
            var half=rectTransform.rect.size/(2*View.Scale);
            Box(-half.x,-half.y,half.x*2,half.y*2,0x337780);
            for(int i=0;i<260;i++)
            {
                origin=new V((i*337%2900)-1450,(i*191%3100)-2030);
                Box(0,0,14+i%49,3,i%3==0?0x75b7b1:0x438d91);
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
                Tile(64.5f,0,Shore.Dock((x,y))?0x45888a:trail?0xe6c48d:
                    hash%4==0?0xacc47d:hash%3==0?0xb9ca85:0xb3c680);
                if(!Shore.Dock((x,y)))
                {
                    Box(-22+hash%30,9,9,4,trail?0xc7a373:0x8dab69);
                    Box(12,-8,5,5,trail?0xf5d9a6:hash%2==0?Paper:0x94b36c);
                }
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
                    Tile(64.4f,0,path?0xebcd95:z==2?((x+y)%2==0?0x88b58b:0x91bf8c):
                        ((x+y)%2==0?0xa0acb2:0xb4bcb7));
                    if((x==16&&y!=8)||(y==16&&x!=24))
                        Tile(58,0,0x577071);
                }
            }
            if(View.Lit)
            {
                origin=Project((13,10));
                if(View.Festival) DrawFox((22,26));
                origin=Project((13,10));
                Oval(0,14,26,13,0xd86932);
                Oval(22,25,17,15,Paper);
                Quad(new V(8,31),new V(8,49),new V(22,37),new V(36,48),Wood);
                Box(24,24,5,4,Dark);
                Oval(-28,22,17,8,Paper);
            }
            foreach(var point in View.Map.Path)
            {
                origin=Project(point);
                Oval(0,0,8,5,Dark); Oval(0,1,5,3,Sun);
            }
            bool drawn=false;
            for(int sum=0;sum<=62;sum++)
            {
                for(int x=0;x<32;x++)
                {
                    int y=sum-x;
                    if(!Shore.Inside((x,y),View.Map.Zones)) continue;
                    origin=Project((x,y));
                    if(Mathf.Abs(origin.x-View.Center.x)>half.x+150 || Mathf.Abs(origin.y-View.Center.y)>half.y+160) continue;
                    if(x>=16) { RegionObject(x,y,y<16?2:3); continue; }
                    if((x,y)==(13,9)) { origin=Project((12,8))+new V(0,-32); Deck(); }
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
                            case "Mina": Person(false); break;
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
                if(!drawn && -View.Actor.y<=sum*32)
                {
                    origin=View.Actor;
                    if(View.Map.Sites.ContainsKey(View.Map.Position) && View.Map.Path.Count==0)
                        origin+=new V(-36,-34);
                    Person(true);
                    drawn=true;
                }
            }
            VillageDetails();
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
        }
    }
}

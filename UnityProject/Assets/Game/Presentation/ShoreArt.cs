using UnityEngine;
using UnityEngine.UI;
using Valley.Domain;
using V=UnityEngine.Vector2;
using static Valley.Presentation.ShoreView;

namespace Valley.Presentation
{
    // Décor provisoire, dans le même repère isométrique que les gestes.
    public sealed class ShoreArt : MaskableGraphic
    {
        public ShoreView View;
        VertexHelper mesh;
        V origin;
        const int Dark=0x233e42, Paper=0xffefd2, Wood=0x874a37, Sun=0xffbf63;
        void Vertex(V p,int rgb)
        {
            mesh.AddVert((origin+p-View.Center)*View.Scale,
                new Color32((byte)(rgb>>16),(byte)(rgb>>8),(byte)rgb,255),V.zero);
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
        void Lantern()
        {
            if(View.Lit)
            {
                Oval(0,43,40,40,0xffce69);
                Oval(0,44,30,32,0xffeb9d);
            }
            Box(-15,0,30,8,Dark); Box(-5,7,10,43,Wood);
            Box(-14,34,28,29,Dark); Box(-10,38,20,21,View.Lit?Paper:0xb99877);
            Box(-2,37,4,23,Dark);
            Quad(new V(-21,62),new V(-3,75),new V(3,75),new V(21,62),Dark);
            Box(-21,60,42,4,Wood);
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

        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();
            if(!View) return;
            mesh=vh;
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
            if(View.Lit)
            {
                origin=Project((15,8));
                for(int i=0;i<5;i++)
                {
                    Box(38+i*20,-20-i*10,23,9,Sun);
                    Oval(105+i*28,-67-i*14,7,4,Paper);
                }
                origin+=new V(74,-33);
                Person(false);
                Box(-21,53,42,7,0x549061);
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
            for(int sum=0;sum<=30;sum++)
            {
                for(int x=0;x<16;x++)
                {
                    int y=sum-x;
                    if(y<0||y>15) continue;
                    origin=Project((x,y));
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
                            case "Lanterne": Lantern(); break;
                            case "Parcelle": Tile(50,0,0x9e875f); Tile(43,0,0xd5b578); break;
                            case "Bois flotté": for(int j=0;j<3;j++) Box(-24+j*4,j*8,39,7,Wood); break;
                            case "Pierres": Oval(0,7,22,15,0x627579); Oval(-7,13,12,8,0x9fae9f); break;
                            case "Roseaux": for(int j=-2;j<=2;j++) Box(j*7,0,5,44-j*j*5,0x557c4b); break;
                            case "Ruban": Box(-13,0,26,10,0xd24f37); break;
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
        }
    }
}

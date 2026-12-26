using UnityEngine;
using Valley.Domain;
using V=UnityEngine.Vector3;

namespace Valley.Presentation
{
    public sealed partial class World3DRenderer
    {
        const int Cedar=0x804536, Bark=0x513337, Rail=0xd88a4b, Ink=0x223e52;
        static void Pine(RiveMesh m,float x,float z,float s,bool autumn)
        {
            m.Round(x,.014f,z,0,s*.59f,0,0x56715a,.73f);
            m.Round(x,0,z,.095f*s,.048f*s,s*.98f,Bark,1,7);
            if(autumn)
            {
                for(int i=0;i<6;i++)
                {
                    float dx=i==5?0:.38f*Mathf.Cos(i*2.51f);
                    float dz=i==5?0:.39f*Mathf.Sin(i*2.51f);
                    float level=(.75f+i*.126f)*s;
                    int tint=i<2?0xc24d2e:i<4?0xe67136:0xf7a03d;
                    m.Round(dx,level-.22f*s,dz,.18f*s,.5f*s,.26f*s,tint,1,7);
                    m.Round(dx,level+.04f*s,dz,.5f*s,.28f*s,.27f*s,tint,1,7);
                }
                return;
            }
            for(int i=0;i<3;i++)
            {
                var r=(.65f-.12f*i)*s;
                var y=(.49f+.32f*i)*s;
                int tint=i==0?0x21575a:i==1?0x37755d:0x609454;
                m.Round(x,y,z,r*.75f,r,.12f*s,tint,.93f,8);
                m.Round(x,y+.12f*s,z,r,r*.25f,.38f*s,tint,.93f,8);
            }
        }
        void Landscape()
        {
            var m=new RiveMesh(); var detail=new RiveMesh();
            var rng=new System.Random(351);
            float F()=>(float)rng.NextDouble();
            m.Face(new V(-48,-.25f,-48),new V(-48,-.25f,55),new V(55,-.25f,55),new V(55,-.25f,-48),0x399497,0,true);
            m.Block(7.5f,-.3f,7.5f,16,.29f,16,0x88644d);
            for(int x=0;x<16;x++)
            for(int z=0;z<16;z++)
            {
                bool path=z==8 || x==6&&z>=3&&z<=11 || z==10&&x>=9&&x<=13;
                bool shore=x==0||z==0||x==15||z==15;
                bool tree=!path&&!sites.ContainsKey((x,z))&&!Shore.Dock((x,z)) &&
                    (shore && (x*3+z)%4!=0 || (x*7+z*11)%13==0 && (z<6 || z>11));
                var a=new V(x-.5f,0,z-.5f);
                m.Face(a,a+V.forward,a+V.forward+V.right,a+V.right,0xffffff,soil:true);
                if(path)
                {
                    for(int k=0;k<3;k++)
                    {
                        float along=(k+.5f)/3-.5f;
                        float side=F()*.32f-.16f;
                        float px=x+(x==6?side:along),pz=z+(x==6?along:side);
                        detail.Round(px,.006f,pz,0,.04f+F()*.068f,0,0xd9b87b,.64f,7);
                    }
                }
                if(shore)
                {
                    float sx=x+(x==0?-.54f:x==15?.54f:0);
                    float sz=z+(z==0?-.54f:z==15?.54f:0);
                    m.Round(sx,-.24f,sz,.6f,.36f,.31f,0x648184,.9f,7);
                    detail.Round(sx,-.225f,sz,0,.81f,0,0x7cc6b6);
                }
                if(tree)
                {
                    var pine=new RiveMesh();
                    Pine(pine,0,0,.85f+F()*.5f,(x+z)%4==0);
                    for(int j=0;j<4;j++)
                        pine.Pebble(F()-.5f,.14f,F()-.5f,.21f,.14f,.194f,j%2==0?0x4c814c:0x85a449,6);
                    var obj=Make("Pin",pine);
                    obj.transform.localPosition=new V(x,0,z);
                    trees.Add(obj);
                }
                for(int j=0;j<5;j++)
                {
                    float px=x+F()-.5f,pz=z+F()-.5f;
                    if(path)
                        detail.Round(px,.008f,pz,0,.025f+F()*.055f,0,j%2==0?0xc19965:0xf7d699,.55f,5);
                    else
                    {
                        float h=.05f+F()*.09f;
                        var foot=new V(px,.01f,pz);
                        detail.Face(foot,foot+new V(.02f,h,.03f),foot+V.right*.045f,foot,j==0?0xffdb83:0x648c4f);
                        if(j==0 && (x+z)%3==0)
                            for(int k=0;k<4;k++)
                                detail.Round(px+.16f*F(),h*.7f,pz+.16f*F(),.028f,.05f,.035f,k==0?0xffb439:0xffe5ab,1,5);
                    }
                }
            }
            foreach(var pair in sites)
            {
                var (x,z)=pair.Key;
                if(Shore.Zone(pair.Key)!=1)continue;
                switch(pair.Value)
                {
                    case "Bois flotté":
                        for(int k=0;k<4;k++)
                            m.Block(x,.035f+k/2*.14f,z+(k%2-.5f)*.19f,.74f,.14f,.16f,k%2==0?Cedar:Rail);
                        m.Block(x,.04f,z,.09f,.31f,.41f,Bark); break;
                    case "Pierres":
                        for(int k=0;k<5;k++)m.Round(x+F()*.49f-.25f,0,z+F()*.4f-.2f,.24f,.135f,.15f+F()*.2f,k%2==0?0x6a7473:0x97a29a,1,6);
                        break;
                    case "Roseaux":
                        for(int k=0;k<9;k++)
                        {
                            float px=x+F()*.6f-.3f, pz=z+F()*.4f-.2f,h=.3f+F()*.25f;
                            m.Block(px,0,pz,.032f,h,.032f,0x567544);
                            m.Block(px,h,pz,.055f,.15f,.055f,0xffdc98);
                        }
                        break;
                    case "Place":
                        m.Round(x,.012f,z,0,.69f,0,0xb39671);
                        m.Round(x,.018f,z,0,.59f,0,0xe4c18d);break;
                    case "Parcelle":
                        m.Block(x+.5f,.013f,z+.5f,1.88f,.025f,1.88f,0xb78a5a);break;
                }
            }
            // Portique de la sortie vers les bambous.
            foreach(float z in new[]{7.32f,8.68f})m.Block(15,.01f,z,.12f,1.57f,.12f,0xb84429);
            m.Block(15,1.24f,8,.13f,.1f,1.94f,0xb84429);
            m.Block(15,1.55f,8,.21f,.13f,2.26f,Ink);
            Make("Rive",m);
            extras=Make("Herbes et écume",detail);
        }
        GameObject Dock(bool repaired)
        {
            var m=new RiveMesh();
            m.Block(0,.003f,0,1.99f,.01f,1.99f,0x367d80);
            for(int i=0;i<11;i++)
            {
                if(!repaired && (i==3||i==7||i==8))continue;
                m.Block((i-5)*.176f,.075f,0,.164f,.11f,repaired?1.78f:1.33f+i%3*.17f,
                    i%2==0?0xb66b3e:0xd99554);
            }
            foreach(float x in new[]{-.83f,.83f})
            foreach(float z in new[]{-.82f,.82f})
            {
                m.Round(x,0,z,.098f,.098f,.58f,Cedar);
                m.Round(x,.46f,z,.106f,.106f,.07f,0xe6ba72);
            }
            if(repaired)m.Block(0,.41f,-.82f,1.78f,.07f,.09f,Bark);
            var obj=Make(repaired?"Ponton restauré":"Ponton brisé",m);
            var a=Shore.Anchor(1);
            obj.transform.localPosition=new V(a.x+.5f,0,a.y+.5f);
            return obj;
        }
        GameObject Canopy()
        {
            var m=new RiveMesh();
            foreach(float x in new[]{-.68f,.68f})
            foreach(float z in new[]{-.74f,-.01f}) m.Block(x,.15f,z,.084f,1.05f,.084f,Cedar);
            m.Block(0,1.12f,-.37f,1.78f,.09f,.98f,Rail);
            for(int i=-8;i<=8;i++)
            {
                float x=i*.113f;
                float lift=.13f*Mathf.Pow(i/8f,4);
                for(int j=-4;j<=4;j++)
                    m.Block(x,1.48f+lift-Mathf.Abs(j)*.07f,-.37f+j*.154f,.112f,.085f,.165f,
                        j==0?Ink:i%2==0?0x34536b:0x476579);
            }
            m.Block(0,.79f,-.07f,.6f,.34f,.03f,0xb13b29);
            m.Block(0,.8f,-.045f,.045f,.32f,.025f,0xffd78a);
            var obj=Make("Auvent du ponton",m);
            obj.transform.localPosition=whole.transform.localPosition;
            return obj;
        }
    }
}

using UnityEngine;
using V=UnityEngine.Vector2;
using Valley.Domain;
using static Valley.Presentation.ShoreView;

namespace Valley.Presentation
{
    public sealed partial class ShoreArt
    {
        static readonly Vector3[] Tints={new Vector3(1,.99f,.95f),Vector3.one,
            new Vector3(1,.69f,.55f),new Vector3(.35f,.46f,.66f)};
        Vector3 shade;
        bool bright;

        void DrawPlot(int slot)
        {
            int id=View.Ghost==slot?View.GhostId:View.Life.plots[slot];
            if(id==0) { Tile(50,0,0x9e875f); Tile(43,0,0xd5b578); return; }
            origin+=new V(0,-32);
            Tile(120,-8,Wood);
            Tile(120,0,View.Ghost==slot?Paper:0xd6b471);
            if(id==4)
            {
                Tile(98,0,0x4c8867);
                for(int i=-2;i<=2;i++)
                {
                    int h=30-i*i*4;
                    Box(i*30,-10,4,h,Dark);
                    Oval(i*30-5,2,10,5,0xa4c465);
                    Oval(i*30+5,7,10,5,0x759850);
                    Oval(i*30,h-9,10,10,View.Life.fern?0x83b760:0x9668bb);
                }
                return;
            }
            if(id==5)
            {
                Box(-56,0,112,64,Paper);
                Box(-15,0,30,57,Wood);
                Box(-47,24,23,25,Sun); Box(24,24,23,25,Sun);
            }
            Box(-60,0,7,75,Wood); Box(53,0,7,75,Wood);
            Quad(new V(-86,65),new V(-35,112),new V(35,112),new V(86,65),id==5?0x9a403c:0x336064);
            Box(-85,62,170,6,View.Ghost==slot?Paper:Sun);
            if(id==6)
                for(int i=-2;i<=2;i++) Box(i*18,22+i*5,9,40-i*5,Sun);
        }
        void DrawFox((int,int) cell)
        {
            origin=Project(cell);
            Oval(0,14,26,13,0xd86932); Oval(22,25,17,15,Paper);
            Box(24,24,5,4,Dark); Oval(-28,22,17,8,Paper);
        }
        void VillageDetails()
        {
            var life=View.Life;
            if(View.Lit && !life.Has(1)) { origin=Project((20,5)); Box(-15,4,30,11,0xd93237); }
            if(View.Map.Zones==3 && !life.Has(2)) { origin=Project((20,22)); Box(-15,4,30,11,0xd93237); }
            if(life.Upgraded(1) || life.Has(4))
            {
                origin=Project((12,8));
                for(int i=-3;i<=3;i++) { Oval(i*15,-22-Mathf.Abs(i*6),6,5,life.Upgraded(1)?0xe75443:Paper); }
            }
            if((life.Rewards&1)!=0)
            {
                origin=Project((7,8)); Oval(-33,4,17,10,Wood);
                for(int j=0;j<3;j++) Box(-44+j*9,7,6,8,j==1?Sun:Paper);
            }
            if((life.Rewards&16)!=0)
            {
                foreach(var point in new[]{(13,10),(22,26)})
                {
                    origin=Project(point);
                    for(int j=1;j<6;j++) Oval(12*j,-7*j,6,5,0xffade1);
                }
            }
            if(View.Invited)
            {
                for(int i=-1;i<2;i++)
                {
                    origin=Project((6,6))+new V(i*65,45+Mathf.Sin(Time.unscaledTime*2+i)*4);
                    Person(false);
                    Box(-15,12,30,22,i==1?0x367361:i==0?0x745186:0xb44936);
                }
            }
            if(View.Gazing && life.Upgraded(3))
            {
                bright=true;
                origin=View.Center;
                for(int i=0;i<70;i++)
                {
                    int x=(i*241)%1400-700,y=(i*137)%800+110;
                    float s=2+Mathf.Sin(Time.unscaledTime*3+i);
                    Box(x-s,y-s,2*s,2*s,Paper);
                }
                bright=false;
            }
        }
        void DrawEncounter()
        {
            if(View.SceneId==0) return;
            bright=true;
            origin=View.Center+V.up*108;
            float time=Time.unscaledTime;
            int step=View.Stage;
            int accent=View.Variant?0x98e2dd:Sun;
            float progress=step==0?0:Mathf.Clamp01((time-View.EventStart)/2);
            Oval(0,20,307,162,Dark);
            Oval(0,20,295,152,View.LocalLight==3?0x233553:0x386567);
            switch(View.SceneId)
            {
                case 1:
                    Box(60,0,148,16,accent); Box(70,-28,10,34,Wood); Box(188,-28,10,34,Wood);
                    origin+=new V(-148+progress*275,16+Mathf.Abs(Mathf.Sin(time*6))*5);
                    Cat(); break;
                case 2:
                    Person(false);
                    origin+=new V(120+Mathf.Sin(time)*25,96);
                    Tile(74,0,accent);
                    if(step==1) Oval(0,0,27,11,0x42996a);
                    if(step==2) { Oval(0,0,19,19,Dark); Oval(7,6,14,14,accent); }
                    break;
                case 3:
                    Box(-76,-64,12,192,Paper);
                    if(step!=0) Quad(new V(-66,121),new V(123,93),new V(108,15),new V(-66,55),accent);
                    break;
                case 4:
                    for(int i=0;i<3;i++)
                    {
                        float y=i==1?103:-25;
                        Oval(i*158-158,y,18+Mathf.Sin(time*4+i)*4,18,(View.Fireflies&(1<<i))!=0?accent:0x8e9959);
                        if(i>0 && ((View.Fireflies>>(i-1))&3)==3)
                        {
                            int x=i*158-158;
                            Quad(new V(x-158,78-y),new V(x-158,83-y),new V(x,y+5),new V(x,y),Paper);
                        }
                    }
                    break;
                case 5:
                    Box(-130,112,260,9,accent);
                    for(int i=-2;i<3;i++) Box(i*43,6+i*14+(step>0?Mathf.Sin(time*7+i)*10:0),17,104-i*14,Paper);
                    break;
                case 6:
                    if(step!=0) { Box(-104,-40,10,145,Wood); Box(-128,96,256,20,accent); }
                    Oval(0,0,52,24,0xd86932); Oval(39,23,25,25,Paper); Oval(-62,12,23,13,Paper);
                    for(int j=0;j<14;j++) Box(-245+36*j,125-(time*150+j*23)%65,3,22,0xaedbeb);
                    break;
                case 7:
                case 9:
                    for(int i=0;i<8;i++)
                    {
                        float x=(time*36+i*64)%512-256;
                        float y=28+Mathf.Sin(time+i)*38;
                        Oval(x,y,20,26,step==2?0xf77965:accent);
                        Box(x-12,y-32,24,6,Wood);
                    }
                    break;
                case 8:
                    float dx=-175+progress*350,dy=124-progress*165;
                    Quad(new V(dx-66,dy+41),new V(dx,dy+6),new V(dx,dy-7),new V(dx-62,dy+38),Paper);
                    Oval(dx,dy,12,12,accent);
                    break;
                case 10:
                    for(int i=-1;i<=1;i+=2)
                    {
                        Box(i*95-36,-62,72,105,Paper);
                        Oval(i*95,73,36,36,Paper);
                        Box(i*95-23,74,46,5,Dark);
                    }
                    break;
            }
        }
    }
}

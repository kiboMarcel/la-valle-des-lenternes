using UnityEngine;
using V=UnityEngine.Vector3;

namespace Valley.Presentation
{
    public sealed partial class World3DRenderer
    {
        GameObject plan, sparks, lilies;
        Transform tom, tomShade;
        readonly Transform[] paws=new Transform[4];
        V home;
        float finish,lifeTime;

        void BuildRiverLife()
        {
            var plants=new RiveMesh();
            var random=new System.Random(451);
            float Sample()=>(float)random.NextDouble();
            for(int i=0;i<60;i++)
            {
                float along=Sample()*17-1;
                float outwards=1.45f+Sample()*3.2f;
                float x=i%2==0?along:i%4==1?-outwards:15+outwards;
                float z=i%2!=0?along:i%4==0?-outwards:15+outwards;
                if(i%3==0)
                {
                    plants.Pebble(x,-.26f,z,.37f,.26f,.46f,0x526f71,7);
                    plants.Pebble(x+.25f,-.25f,z+.24f,.24f,.17f,.25f,0x889689,7);
                    for(int j=0;j<6;j++)
                    {
                        var p=new V(x+.28f+Sample()*.24f,-.23f,z+Sample()*.3f);
                        plants.Face(p,p+V.right*.065f,p+new V(Sample()*.2f,.3f+Sample()*.42f,0),p,0xabb857);
                    }
                    continue;
                }
                for(int j=0;j<4;j++)
                {
                    float px=x+Sample()*.84f,pz=z+Sample()*.77f;
                    float r=.11f+Sample()*.14f;
                    plants.Round(px,-.22f+j*.008f,pz,0,r,0,j%2==0?0x468466:0x7aa453,.85f,9);
                    if(j==3 && i%2==0)
                    {
                        for(int k=0;k<5;k++)
                            plants.Round(px+.065f*Mathf.Cos(k*1.257f),-.19f,pz+.065f*Mathf.Sin(k*1.257f),
                                .025f,.06f,.075f,0xffdfcb,1,6);
                        plants.Round(px,-.17f,pz,.054f,.04f,.093f,0xffb842);
                    }
                }
            }
            lilies=Make("Nénuphars",plants);
            var lines=new RiveMesh();
            var glints=new RiveMesh();
            for(int i=0;i<12;i++)
            {
                float d=(i-5.5f)*.2f;
                foreach(int side in new[]{-1,1})
                {
                    lines.Block(d,.17f,side*1.17f,.124f,.026f,.042f,0xffdf90,255);
                    lines.Block(side*1.17f,.17f,d,.042f,.026f,.124f,0xffdf90,255);
                }
                float a=i*Mathf.PI/6;
                float y=.18f+Sample()*1.15f;
                float x=Mathf.Cos(a)*1.22f,z=Mathf.Sin(a)*1.22f;
                glints.Round(x,y,z,0,.055f,.11f,0xffcb57,1,5,255);
                glints.Round(x,y+.11f,z,.055f,0,.11f,0xfff3b4,1,5,255);
            }
            plan=Make("Tracé du ponton",lines);
            plan.transform.localPosition=whole.transform.localPosition;
            sparks=Make("Éclats de restauration",glints);
            sparks.SetActive(false);
        }
        internal void CelebrateDock()=>finish=Time.unscaledTime+1.6f;
        void OnDisable()=>finish=0;
        void RiverLife(RiveFrame frame)
        {
            plan.SetActive(frame.preview);
            lilies.SetActive(!frame.low);
            if(frame.paused || frame.calm || !frame.built)finish=0;
            float left=finish-Time.unscaledTime;
            sparks.SetActive(left>0);
            if(left>0)
            {
                float t=1-left/1.6f;
                sparks.transform.localPosition=whole.transform.localPosition+V.up*t*1.25f;
                sparks.transform.localRotation=Quaternion.Euler(0,35*t,0);
                sparks.transform.localScale=V.one*(1-Mathf.SmoothStep(0,1,Mathf.Max(0,t-.68f)/.32f));
            }
            if(!frame.paused && !frame.calm)lifeTime+=Time.unscaledDeltaTime;
            float phase=frame.calm?0:Mathf.Clamp01((lifeTime%12-6)/4);
            float arc=phase*2*Mathf.PI;
            float walk=Mathf.Sin(phase*Mathf.PI);
            float height=walk*.068f;
            var delta=new V(.21f*Mathf.Sin(arc),0,.15f*(1-Mathf.Cos(arc)));
            tomShade.localPosition=home+delta;
            tom.localPosition=home+delta+V.up*height;
            tom.localRotation=Quaternion.Euler(0,24+66*Mathf.Min(1,walk*3)-phase*360,0);
            for(int i=0;i<4;i++)
            {
                float step=arc*4+(i==0||i==3?0:Mathf.PI);
                paws[i].localPosition=new V(i%2==0?-.079f:.079f,
                    .066f-height+walk*.055f*Mathf.Max(0,Mathf.Sin(step)),
                    (i<2?.102f:-.126f)+walk*.069f*Mathf.Cos(step));
            }
        }
    }
}

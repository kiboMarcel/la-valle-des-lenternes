using UnityEngine;
using UnityEngine.UI;
using Valley.Domain;

namespace Valley.Presentation
{
    public sealed class FishingRing : MaskableGraphic
    {
        float radius;
        bool ready,replay,decorated;
        public void Set(Fishing fish,bool variant,bool upgraded)
        {
            decorated=upgraded;
            float t=(float)fish.Phase;
            radius=t<2?Mathf.Lerp(290,118,t/2):t<=3.5f?118:Mathf.Lerp(118,12,(t-3.5f)*2);
            ready=fish.Ready;
            replay=variant;
            SetVerticesDirty();
        }

        protected override void OnPopulateMesh(VertexHelper mesh)
        {
            mesh.Clear();
            void Ring(float size,float width,Color32 tint,float y=50)
            {
                int first=mesh.currentVertCount;
                for(int i=0;i<=72;i++)
                {
                    var offset=new Vector2(0,y);
                    var angle=i*Mathf.PI/36;
                    var axis=new Vector2(Mathf.Cos(angle),Mathf.Sin(angle));
                    mesh.AddVert(offset+axis*size,tint,Vector2.zero);
                    mesh.AddVert(offset+axis*(size-width),tint,Vector2.zero);
                    if(i==0) continue;
                    int v=first+2*i;
                    mesh.AddTriangle(v-2,v-1,v);
                    mesh.AddTriangle(v,v-1,v+1);
                }
            }
            var shine=new Color32(255,206,105,255);
            var ivory=new Color32(255,245,219,255);
            Ring(365,365,replay?new Color32(48,65,95,255):new Color32(24,74,84,255));
            Ring(328,2,new Color32(94,162,161,255));
            if(ready) Ring(160,160,new Color32(255,209,100,60));
            Ring(118,7,ivory);
            Ring(radius,ready?18:9,shine);
            Ring(35,35,ivory);
            Ring(22,22,new Color32(201,75,48,255),59);
            Ring(7,7,shine,86);
            if(decorated) Ring(14,6,shine,59);
        }
    }
}

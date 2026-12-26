using UnityEngine;
using UnityEngine.UI;

namespace Valley.Presentation
{
    public sealed class ResourceMark : MaskableGraphic
    {
        public int kind;
        protected override void OnPopulateMesh(VertexHelper mesh)
        {
            mesh.Clear();
            float scale=rectTransform.rect.width/80;
            void Shape(Color32 tint,params Vector2[] points)
            {
                int start=mesh.currentVertCount;
                foreach(var p in points) mesh.AddVert(p*scale,tint,Vector2.zero);
                for(int i=2;i<points.Length;i++) mesh.AddTriangle(start,start+i-1,start+i);
            }
            void Disk(float r,Color32 tint)
            {
                var points=new Vector2[12];
                for(int i=0;i<12;i++)
                    points[i]=new Vector2(-19, -10)+new Vector2(Mathf.Cos(i*Mathf.PI/6),Mathf.Sin(i*Mathf.PI/6))*r;
                Shape(tint,points);
            }
            var straw=new Color32(255,211,127,255);
            if(kind==0)
            {
                var bark=new Color32(164,80,35,255);
                Shape(bark,new(-30,3),new(11,32),new(32,5),new(-9,-24));
                Shape(new Color32(220,139,68,255),new(-30,3),new(11,32),new(22,24),new(-20,-8));
                Disk(18,straw);
                Disk(11,bark);
                Disk(6,straw);
            }
            else if(kind==1)
            {
                Shape(new Color32(133,161,181,255),new(-35,-9),new(-15,25),new(12,29),new(35,-8),new(17,-24),new(-22,-24));
                Shape(new Color32(220,235,235,255),new(-35,-9),new(-15,25),new(12,29),new(-5,-4));
                Shape(new Color32(89,114,141,255),new(-5,-4),new(35,-8),new(17,-24),new(-22,-24));
            }
            else
            {
                Shape(new Color32(140,187,112,255),new(-4,-31),new(-30,11),new(-33,30),new(-11,11));
                Shape(new Color32(188,211,122,255),new(-9,-31),new(-4,25),new(6,37),new(6,-3));
                Shape(new Color32(101,165,112,255),new(-2,-32),new(12,12),new(33,29),new(25,5));
                Shape(straw,new(-15,-21),new(-16,-12),new(13,-9),new(13,-18));
            }
        }
    }
}

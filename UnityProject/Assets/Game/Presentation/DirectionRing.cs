using UnityEngine;
using UnityEngine.UI;

namespace Valley.Presentation
{
    public sealed class DirectionRing : MaskableGraphic
    {
        protected override void OnPopulateMesh(VertexHelper mesh)
        {
            mesh.Clear();
            float radius=rectTransform.rect.width*.4f;
            Vector2 Point(float angle,float r)=>new Vector2(Mathf.Cos(angle),Mathf.Sin(angle))*(r*radius);
            for(int i=0;i<48;i++)
            {
                float a=i*Mathf.PI/24,b=(i+1)*Mathf.PI/24;
                int k=mesh.currentVertCount;
                var tint=new Color32(255,237,188,155);
                mesh.AddVert(Point(a,.92f),tint,Vector2.zero);
                mesh.AddVert(Point(a,1),tint,Vector2.zero);
                mesh.AddVert(Point(b,1),tint,Vector2.zero);
                mesh.AddVert(Point(b,.92f),tint,Vector2.zero);
                mesh.AddTriangle(k,k+1,k+2);
                mesh.AddTriangle(k,k+2,k+3);
            }
            int n=mesh.currentVertCount;
            var gold=new Color32(255,179,60,240);
            mesh.AddVert(Point(-.24f,.72f),gold,Vector2.zero);
            mesh.AddVert(Point(0,1.24f),gold,Vector2.zero);
            mesh.AddVert(Point(.24f,.72f),gold,Vector2.zero);
            mesh.AddTriangle(n,n+1,n+2);
        }
    }
}

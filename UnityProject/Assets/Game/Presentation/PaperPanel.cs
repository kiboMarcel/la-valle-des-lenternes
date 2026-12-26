using UnityEngine;
using UnityEngine.UI;

namespace Valley.Presentation
{
    public sealed class PaperPanel : Image
    {
        protected override void OnPopulateMesh(VertexHelper mesh)
        {
            mesh.Clear();
            Rect r=rectTransform.rect;
            void Layer(float inset,float shift,Color32 tint)
            {
                var half=r.size*.5f-Vector2.one*inset;
                float radius=Mathf.Min(name=="Pause"?72:46,half.x,half.y);
                Vector2 center=r.center+Vector2.up*shift;
                int k=mesh.currentVertCount;
                mesh.AddVert(center,tint,Vector2.zero);
                for(int i=0;i<4;i++)
                {
                    var corner=center+Vector2.Scale(new Vector2(i==0||i==3?1:-1,i<2?1:-1),half-Vector2.one*radius);
                    for(int j=0;j<=8;j++)
                    {
                        float angle=(i+j/8f)*Mathf.PI*.5f;
                        mesh.AddVert(corner+radius*new Vector2(Mathf.Cos(angle),Mathf.Sin(angle)),tint,Vector2.zero);
                    }
                }
                for(int i=0;i<36;i++) mesh.AddTriangle(k,k+1+(i+1)%36,k+1+i);
            }
            Layer(0,-6,new Color32(74,45,31,185));
            Layer(0,0,new Color32(234,198,128,name=="Fiche"?(byte)235:(byte)115));
            Layer(3,0,color);
        }
    }
}

using UnityEngine;
using UnityEngine.UI;

namespace Valley.Presentation
{
    public sealed class HudIcon : MaskableGraphic
    {
        public string symbol;
        protected override void OnPopulateMesh(VertexHelper mesh)
        {
            mesh.Clear();
            float scale=rectTransform.rect.width/28f;
            void Stroke(float width,params int[] path)
            {
                Vector2 At(int i)=>new Vector2(path[i]-14,14-path[i+1])*scale;
                for(int i=2;i<path.Length;i+=2)
                {
                    var a=At(i-2);
                    var b=At(i);
                    var v=(b-a).normalized*(scale*width*.5f);
                    var n=new Vector2(-v.y,v.x);
                    int k=mesh.currentVertCount;
                    mesh.AddVert(a-v+n,color,Vector2.zero);
                    mesh.AddVert(b+v+n,color,Vector2.zero);
                    mesh.AddVert(b+v-n,color,Vector2.zero);
                    mesh.AddVert(a-v-n,color,Vector2.zero);
                    mesh.AddTriangle(k,k+1,k+2);
                    mesh.AddTriangle(k,k+2,k+3);
                }
            }
            switch(symbol)
            {
                case "Lueur":
                    Stroke(1,14,1,14,4,10,4,10,6,18,6,18,4,14,4);
                    Stroke(2,10,7,7,10,7,17,10,20,18,20,21,17,21,10,18,7,10,7);
                    Stroke(1,11,22,17,22); Stroke(1,14,23,14,26); Stroke(1,8,11,20,11); Stroke(1,8,16,20,16); break;
                case "Coffre":
                    Stroke(2,3,11,6,6,22,6,25,11,25,22,3,22,3,11,25,11);
                    Stroke(1,8,6,8,22); Stroke(1,20,6,20,22); Stroke(2,14,12,14,15); break;
                case "Sceau":
                    Stroke(1,14,2,26,14,14,26,2,14,14,2);
                    Stroke(1,14,21,14,13,8,11,10,16,14,18,19,15,20,11,14,13,14,8);
                    Stroke(2,14,7,14,7); break;
                case "Pause": Stroke(4,10,7,10,21); Stroke(4,18,7,18,21); break;
                case "Village":
                case "Ponton":
                    Stroke(2,3,12,9,9,14,4,19,9,25,12,3,12);
                    Stroke(2,7,13,7,21,21,21,21,13);
                    Stroke(2,11,21,11,16,17,16,17,21);
                    if(symbol=="Ponton") Stroke(1,2,25,8,24,14,25,20,24,26,25);
                    else Stroke(2,3,22,25,22);
                    break;
                case "Incarner":
                    Stroke(2,3,12,14,5,25,12,3,12);
                    Stroke(2,8,13,10,17,14,19,18,17,20,13);
                    Stroke(2,5,24,14,20,23,24); break;
                case "Carnet":
                    Stroke(2,14,7,9,5,3,5,3,21,9,21,14,23,19,21,25,21,25,5,19,5,14,7,14,23); break;
                case "Sac":
                    Stroke(2,11,10,8,4,14,6,20,4,17,10,23,17,23,21,19,24,9,24,5,21,5,17,11,10);
                    Stroke(2,8,10,20,10); break;
                case "MapMenu":
                    Stroke(2,3,7,10,4,18,7,25,4,25,21,18,24,10,21,3,24,3,7);
                    Stroke(2,10,4,10,21); Stroke(2,18,7,18,24); break;
                case "FirstStep": Stroke(2,4,14,24,14); Stroke(2,17,7,24,14,17,21); break;
            }
        }
    }
}

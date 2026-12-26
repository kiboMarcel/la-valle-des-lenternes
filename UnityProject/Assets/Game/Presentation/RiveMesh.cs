using System.Collections.Generic;
using UnityEngine;
using V=UnityEngine.Vector3;

namespace Valley.Presentation
{
    // Les sommets utilisent le repère logique (x, hauteur, y).
    internal sealed class RiveMesh
    {
        readonly List<V> vertices=new List<V>();
        readonly List<Color32> colors=new List<Color32>();
        readonly List<Vector2> uv=new List<Vector2>();
        readonly List<int> indices=new List<int>();
        public void Face(V a,V b,V c,V d,int rgb,byte glow=0,bool water=false,bool soil=false)
        {
            int n=vertices.Count;
            vertices.Add(a); vertices.Add(b); vertices.Add(c); vertices.Add(d);
            for(int i=0;i<4;i++)
            {
                colors.Add(new Color32((byte)(rgb>>16),(byte)(rgb>>8),(byte)rgb,glow));
                uv.Add(new Vector2(soil?-3:water?-2:-1,0));
            }
            indices.Add(n);indices.Add(n+1);indices.Add(n+2);
            indices.Add(n);indices.Add(n+2);indices.Add(n+3);
        }
        public void Block(float x,float h,float z,float w,float height,float depth,int c,byte glow=0)
        {
            var a=new V(x-w/2,h,z-depth/2);
            var b=a+V.forward*depth; var d=a+V.right*w; var e=b+V.right*w;
            var u=V.up*height;
            Face(a+u,b+u,e+u,d+u,c,glow);
            Face(a,b,b+u,a+u,c,glow); Face(b,e,e+u,b+u,c,glow);
            Face(e,d,d+u,e+u,c,glow); Face(d,a,a+u,d+u,c,glow);
            Face(a,d,e,b,c,glow);
        }
        public void Round(float x,float h,float z,float r,float top,float height,int c,float aspect=1,int count=10,byte glow=0)
        {
            var center=new V(x,h,z);
            var upper=center+V.up*height;
            V Dir(int i) {float t=i*2*Mathf.PI/count;return new V(Mathf.Cos(t),0,aspect*Mathf.Sin(t));}
            for(int i=0;i<count;i++)
            {
                var d=Dir(i); var e=Dir(i+1);
                if(height!=0) Face(center+d*r,upper+d*top,upper+e*top,center+e*r,c,glow);
                if(top>0) Face(upper,upper+top*e,upper+top*d,upper,c,glow);
            }
        }
        public void Pebble(float x,float h,float z,float w,float v,float d,int color,int n=9)
        {
            // Ellipsoïde aplati, sans disques internes entre les anneaux.
            V Point(int i,int j)
            {
                float a=2*Mathf.PI*i/n,b=(j/5f-.5f)*Mathf.PI;
                return new V(x+w*Mathf.Cos(a)*Mathf.Cos(b),h+v*Mathf.Sin(b),z+d*Mathf.Sin(a)*Mathf.Cos(b));
            }
            for(int j=0;j<5;j++)
            for(int i=0;i<n;i++)
                Face(Point(i,j),Point(i,j+1),Point(i+1,j+1),Point(i+1,j),color);
        }
        public Mesh Finish()
        {
            var m=new Mesh{name="Rive · géométrie locale"};
            if(vertices.Count>65535)m.indexFormat=UnityEngine.Rendering.IndexFormat.UInt32;
            m.SetVertices(vertices);m.SetColors(colors);m.SetUVs(0,uv);m.SetTriangles(indices,0);
            m.RecalculateNormals();
            return m;
        }
    }
}

using System.Collections.Generic;
using UnityEngine;
using Valley.Domain;
using V=UnityEngine.Vector3;
using U=UnityEngine.Vector2;

namespace Valley.Presentation
{
    public sealed partial class World3DRenderer : MonoBehaviour,IWorldRenderer,IWorldProjection
    {
        const float Unit=90.50967f;
        Camera eye;
        Material paint;
        readonly List<Mesh> meshes=new List<Mesh>();
        readonly List<GameObject> trees=new List<GameObject>();
        readonly Dictionary<(int x,int y),string> sites=new Dictionary<(int,int),string>();
        readonly GameObject[] plots=new GameObject[3];
        readonly int[] plotIds=new int[3];
        GameObject extras,broken,whole,roof,marker,ribbon,flame,rain,nao,shadow,upgrade;
        readonly U[] coords=new U[4];
        Mesh actorMesh;
        float blend,from,to,elapsed;
        bool ready,away,left;
        int pose=-1;
        public float ProjectionScale {get;private set;}=1;
        public void SetVisible(bool visible)=>gameObject.SetActive(visible);
        public U ScreenToGrid(U screen)
        {
            Ray ray=eye.ScreenPointToRay(screen);
            var p=ray.GetPoint(-ray.origin.y/ray.direction.y);
            return new U(p.x,-p.z);
        }
        GameObject Make(string label,RiveMesh builder)
        {
            var obj=new GameObject(label,typeof(MeshFilter),typeof(MeshRenderer));
            obj.layer=30;
            obj.transform.SetParent(transform,false);
            var mesh=builder.Finish();
            meshes.Add(mesh);
            obj.GetComponent<MeshFilter>().sharedMesh=mesh;
            var renderer=obj.GetComponent<MeshRenderer>();
            renderer.sharedMaterial=paint;
            renderer.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
            renderer.receiveShadows=false;
            return obj;
        }
        void OnDestroy()
        {
            foreach(var m in meshes)Destroy(m);
            if(paint)Destroy(paint);
        }
        V Site(string key)
        {
            foreach(var s in sites)if(s.Value==key)return new V(s.Key.x,0,s.Key.y);
            throw new System.InvalidOperationException(key);
        }
        void Atlas(Mesh mesh,float x,float y,float w,float h)
        {
            coords[0]=new U(x,y)/2048;
            coords[1]=new U(x,y+h)/2048;
            coords[2]=new U(x+w,y+h)/2048;
            coords[3]=new U(x+w,y)/2048;
            mesh.uv=coords;
        }
        GameObject Figure(string label,V pos,float width,float height,int id)
        {
            var m=new RiveMesh();
            var r=new V(.707107f,0,-.707107f)*(width*.5f);
            var up=new V(-.353553f,.866025f,-.353553f)*height;
            var b=V.up*.022f;
            m.Face(b-r,b-r+up,b+r+up,b+r,0xffffff,155);
            var obj=Make(label,m);
            obj.transform.localPosition=pos;
            var mesh=obj.GetComponent<MeshFilter>().sharedMesh;
            if(id<0)actorMesh=mesh;
            else
            {
                float trim=id==4?.054f:.024f;
                Atlas(mesh,512+512*(id%3/3f+.005f),341*((id<3?.502f:.002f)+trim),512*(1f/3-.01f),341*(.496f-trim));
            }
            var sh=new RiveMesh();
            sh.Round(0,.025f,0,0,width*.245f,0,0x595637,.84f);
            var disc=Make("Ombre",sh);
            disc.transform.localPosition=pos;
            if(id<0)shadow=disc;
            return obj;
        }
        internal void Build(Dictionary<(int x,int y),string> data)
        {
            foreach(var pair in data)sites.Add(pair.Key,pair.Value);
            // Conversion du repère grille vers Unity. La réflexion de Z conserve la droite de l'écran.
            transform.localScale=new V(1,1,-1);
            eye=new GameObject("Caméra Rive",typeof(Camera)).GetComponent<Camera>();
            eye.transform.SetParent(transform,false);
            eye.orthographic=true;
            eye.nearClipPlane=.1f;eye.farClipPlane=100;
            eye.clearFlags=CameraClearFlags.SolidColor;
            eye.cullingMask=1<<30;
            eye.allowHDR=false;
            eye.depth=10;
            eye.transform.rotation=Quaternion.Euler(30,-45,0);
            paint=new Material(Resources.Load<Shader>("Rive"));
            paint.SetTexture("_Atlas",Resources.Load<Texture2D>("Village"));
            paint.SetVector("_Sun",new Vector4(.65f,.72f,-.24f,0));
            Landscape();
            broken=Dock(false);whole=Dock(true);roof=Canopy();
            nao=Figure("Nao",V.zero,.88f,1.15f,-1);
            Figure("Tom",Site("Tom"),.77f,.71f,4);
            Figure("Mina",Site("Mina"),1,.97f,1);
            var nets=new RiveMesh();
            for(int i=0;i<3;i++)
            {
                nets.Round(.45f,.19f,.42f,.212f,.2f,.32f,Rail,1,12);
                nets.Round(.45f,.2f+i*.13f,.42f,.216f,.216f,.035f,Bark,1,12);
            }
            upgrade=Make("Tonneau",nets);
            upgrade.transform.localPosition=whole.transform.localPosition;
            var pole=new RiveMesh();
            pole.Round(0,.015f,0,.24f,.18f,.14f,0x65504a);
            pole.Block(0,.13f,0,.1f,.51f,.1f,Cedar);
            pole.Round(0,.56f,0,.23f,.21f,.1f,Rail);
            pole.Round(0,.94f,0,.31f,.06f,.18f,Ink,1,6);
            pole.Round(0,1.1f,0,.054f,.035f,.1f,Rail);
            Make("Lanterne",pole).transform.localPosition=Site("Lanterne");
            var light=new RiveMesh();
            light.Round(0,.66f,0,.177f,.177f,.29f,0xffc65b,1,8,255);
            flame=Make("Mèche",light);
            flame.transform.localPosition=Site("Lanterne");
            pole=new RiveMesh();pole.Round(0,.66f,0,.166f,.166f,.29f,0x9e5436);
            Make("Papier",pole).transform.localPosition=Site("Lanterne");
            var cloth=new RiveMesh();cloth.Block(0,.06f,0,.51f,.06f,.14f,0xd74c39);
            ribbon=Make("Ruban",cloth);ribbon.transform.localPosition=Site("Ruban");
            var arrow=new RiveMesh();
            arrow.Round(0,0,0,.01f,.17f,.23f,0xffc154,1,8,255);
            arrow.Round(0,.21f,0,.062f,.062f,.18f,0xffdf8e,1,8,255);
            marker=Make("Objectif",arrow);
            var drops=new RiveMesh();
            for(int i=0;i<84;i++)drops.Block((i*71%97)/6f,0,(i*53%101)/6f,.009f,.2f,.012f,0xd4eeee);
            rain=Make("Pluie",drops);
        }
        internal void Present(RiveFrame f)
        {
            float next=f.village?1:0;
            if(next!=to){from=blend;to=next;elapsed=0;}
            elapsed+=Time.unscaledDeltaTime;
            blend=!ready||f.calm?to:Mathf.Lerp(from,to,Mathf.SmoothStep(0,1,elapsed/.55f));
            ready=true;
            float size=f.matched?Screen.height/(2*f.scale*f.canvasScale*Unit):Mathf.Lerp(4.95f,8.5f,blend)*1.25f/f.scale;
            eye.orthographicSize=size;
            ProjectionScale=Screen.height/(2*size*f.canvasScale*Unit);
            eye.transform.position=new V(f.center.x,0,-f.center.y)-eye.transform.forward*40;
            if(!f.matched) eye.transform.position+=eye.transform.right*(.31f*(1-blend));
            eye.backgroundColor=new Color32(41,88,101,255);
            eye.allowMSAA=!f.low;
            paint.SetColor("_Tint",f.phase==3?new Color(.39f,.5f,.75f):f.phase==2?new Color(1,.71f,.58f):
                f.wet?new Color(.76f,.88f,.91f):Color.white);
            paint.SetFloat("_Wind",f.low||f.calm?0:1);
            extras.SetActive(!f.low);ribbon.SetActive(f.showRibbon);
            broken.SetActive(!f.built);whole.SetActive(f.built);
            upgrade.SetActive(f.upgraded);
            flame.SetActive(f.lit);
            float t=Time.unscaledTime;
            rain.SetActive(f.wet&&!f.low&&!f.calm);
            rain.transform.localPosition=V.up*(4-t*4%4);
            var actor=new V(f.actor.x,0,f.actor.y);
            nao.transform.localPosition=shadow.transform.localPosition=actor;
            bool walking=f.move.sqrMagnitude>.001f;
            if(walking)
            {
                if(Mathf.Abs(f.move.x)>.01f) left=f.move.x<0;
                if(Mathf.Abs(f.move.y)>.01f) away=f.move.y>0;
            }
            int row=(walking?0:2)+(away?1:0);
            int frame=walking?(int)(t*(f.move.magnitude>128?16:10))%6:(int)(t*2)%4;
            int key=frame+row*6+(left?24:0);
            if(key!=pose)
            {
                pose=key;
                float x=(193+236*frame)/1536f;
                Atlas(actorMesh,1024+1024*(x+(left?.064f:-.064f)),683*(.764f-row*.25f),1024*(left?-.128f:.128f),683*.234f);
            }
            bool Hides(V p,float w,float h)
            {
                V delta=p-actor;
                float y=(delta.x+delta.z)*.353553f;
                return y>0 && y<h && Mathf.Abs(delta.x-delta.z)*.707107f<w;
            }
            roof.SetActive(f.built && !Hides(roof.transform.localPosition,1.45f,1.8f));
            foreach(var tree in trees)tree.SetActive(!Hides(tree.transform.localPosition,.87f,2.2f));
            marker.SetActive(f.guide&&f.goal.x<16&&f.goal.y<16);
            marker.transform.localPosition=new V(f.goal.x,1.35f+(f.calm?0:.08f*Mathf.Sin(t*3)),f.goal.y);
            for(int i=0;i<3;i++)
            {
                int id=i==0?f.plots.a:i==1?f.plots.b:f.plots.c;
                if(id==plotIds[i])continue;
                plotIds[i]=id;
                if(id==0){if(plots[i])plots[i].SetActive(false);continue;}
                var point=Shore.Plot(i);
                if(!plots[i]) plots[i]=Figure("Parcelle",new V(point.x+.5f,0,point.y+.5f),2.3f,2.3f,0);
                plots[i].SetActive(true);
                Atlas(plots[i].GetComponent<MeshFilter>().sharedMesh,1027+(id==6?512:0),id==4?1539:1027,506,506);
            }
        }
    }
}

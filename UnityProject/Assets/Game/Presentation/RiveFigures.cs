using UnityEngine;
using V=UnityEngine.Vector3;

namespace Valley.Presentation
{
    public sealed partial class World3DRenderer
    {
        const int Hair=0x282132,Skin=0xffc386,Straw=0xe2ac58,Silk=0xf9dd9e;
        readonly Transform[] feet=new Transform[2],arms=new Transform[2];
        Transform tail,minaHead;
        float stride;
        GameObject Part(GameObject parent,string label,RiveMesh mesh,V offset)
        {
            var obj=Make(label,mesh);
            obj.transform.SetParent(parent.transform,false);
            obj.transform.localPosition=offset;
            return obj;
        }
        GameObject Traveler(bool hero)
        {
            int cloth=hero?0x284663:0xa93930;
            int trim=hero?0x436b7d:0xdd5937;
            var body=new RiveMesh();
            body.Round(0,.24f,0,.223f,.146f,.29f,cloth,.81f,12);
            body.Round(0,.24f,0,.226f,.22f,.026f,trim,.82f,12);
            body.Round(0,.51f,0,.147f,.192f,.2f,trim,.76f,12);
            body.Round(0,.452f,0,.18f,.172f,.105f,hero?0xce5333:0xffb743,.87f,12);
            body.Round(0,.5f,0,.182f,.178f,.018f,Silk,.87f,12);
            body.Block(0,.45f,-.151f,.21f,.116f,.084f,hero?Cedar:Straw);
            body.Face(new V(-.14f,.716f,.105f),new V(-.085f,.716f,.137f),
                new V(.088f,.55f,.14f),new V(.035f,.55f,.158f),Silk);
            body.Face(new V(.14f,.716f,.105f),new V(.085f,.716f,.137f),
                new V(-.088f,.55f,.145f),new V(-.035f,.55f,.16f),Silk);
            body.Round(0,.686f,0,.115f,.11f,.092f,hero?0xcb4d27:Silk);
            var obj=Make(hero?"Nao":"Mina",body);
            obj.transform.localPosition=hero?V.zero:Site("Mina");
            obj.transform.localRotation=Quaternion.Euler(0,hero?65:15,0);
            var head=new RiveMesh();
            head.Pebble(0,.18f,-.02f,.235f,.236f,.222f,Hair,14);
            head.Pebble(0,.148f,.045f,.203f,.186f,.197f,Skin,14);
            foreach(int side in new[]{-1,1})
            {
                head.Pebble(side*.078f,.15f,.222f,.021f,.036f,.014f,Hair);
                head.Pebble(side*.115f,.106f,.201f,.035f,.012f,.01f,0xee855f);
                head.Pebble(side*.185f,.179f,.103f,.04f,.135f,.05f,Hair);
                head.Pebble(side*.072f,.286f,.144f,.106f,.053f,.054f,Hair);
                var leg=new RiveMesh();
                leg.Round(0,-.24f,0,.054f,.077f,.235f,hero?0x503b36:0x472836);
                leg.Round(0,-.205f,0,.061f,.062f,.061f,0x9e734b);
                leg.Pebble(0,-.264f,.032f,.078f,.046f,.117f,Hair);
                var foot=Part(obj,side<0?"Pas gauche":"Pas droit",leg,new V(.094f*side,.306f,0));
                var sleeve=new RiveMesh();
                sleeve.Round(0,-.236f,0,.095f,.084f,.235f,cloth);
                sleeve.Round(0,-.22f,0,.098f,.098f,.032f,Silk);
                sleeve.Pebble(0,-.255f,.016f,.06f,.068f,.061f,Skin);
                var arm=Part(obj,"Manche",sleeve,new V(side*.168f,.673f,0));
                arm.transform.localRotation=Quaternion.Euler(-14,0,side*13);
                if(hero){feet[side<0?0:1]=foot.transform;arms[side<0?0:1]=arm.transform;}
                else head.Pebble(side*.16f,.235f,-.182f,.105f,.11f,.114f,Hair);
            }
            if(hero)
            {
                head.Round(0,.306f,0,.41f,.404f,.031f,0x834329,1,18);
                head.Round(0,.337f,0,.407f,.054f,.172f,Straw,1,18);
                head.Round(0,.467f,0,.15f,.088f,.033f,0xb75730,1,18);
                head.Round(0,.5f,0,.08f,.035f,.032f,Silk);
                for(int i=0;i<12;i++)
                {
                    float a=Mathf.PI*i/6;
                    var rim=new V(.403f*Mathf.Sin(a),.342f,.403f*Mathf.Cos(a));
                    var u=new V(.007f*Mathf.Cos(a),0,-.007f*Mathf.Sin(a));
                    var tip=V.up*.54f;
                    head.Face(rim-u,rim+u,tip+u,tip-u,0xbf8240);
                }
            }
            else
            {
                head.Pebble(0,.372f,-.13f,.148f,.145f,.13f,Hair);
                head.Round(0,.339f,-.135f,.153f,.154f,.03f,0xe36239);
                head.Block(-.19f,.353f,.003f,.32f,.021f,.021f,Straw);
                head.Pebble(-.275f,.358f,.01f,.054f,.057f,.045f,0xffb633);
            }
            var face=Part(obj,"Visage",head,new V(0,.74f,0));
            if(!hero)minaHead=face.transform;
            return obj;
        }
        void MakeCat()
        {
            var m=new RiveMesh();
            m.Pebble(0,.21f,-.036f,.154f,.199f,.163f,0xcd6832);
            m.Pebble(0,.193f,.079f,.11f,.164f,.079f,Silk);
            m.Pebble(0,.411f,.021f,.194f,.175f,.168f,0xe08039,12);
            m.Pebble(0,.349f,.126f,.125f,.087f,.08f,0xffedc4);
            for(int i=-1;i<=1;i+=2)
            {
                m.Round(.116f*i,.5f,.031f,.088f,.008f,.161f,0xb45629,.66f,5);
                m.Pebble(.081f*i,.421f,.178f,.022f,.032f,.017f,Hair);
                m.Pebble(.079f*i,.066f,.102f,.066f,.058f,.092f,Silk);
            }
            m.Pebble(0,.381f,.205f,.022f,.016f,.01f,Hair);
            m.Round(0,.264f,0,.162f,.16f,.037f,0xc83426);
            m.Pebble(0,.251f,.164f,.031f,.033f,.025f,Straw);
            var cat=Make("Tom",m);
            cat.transform.localPosition=Site("Tom");
            cat.transform.localRotation=Quaternion.Euler(0,24,0);
            var plume=new RiveMesh();
            for(int i=0;i<7;i++)plume.Pebble(.043f*i,.009f*i*i,0,.061f,.071f,.052f,i%3==0?0x994223:Straw);
            tail=Part(cat,"Queue",plume,new V(.106f,.094f,-.101f)).transform;
        }
        GameObject Shade(V pos,float r)
        {
            var m=new RiveMesh();
            m.Round(0,.022f,0,0,r,0,0x8c784d,.76f,14);
            m.Round(0,.025f,0,0,r*.7f,0,0x68513c,.73f,14);
            var obj=Make("Ombre",m);
            obj.transform.localPosition=pos;
            return obj;
        }
        void AnimateFigures(RiveFrame f,float time)
        {
            bool walking=f.move.sqrMagnitude>.001f;
            if(walking)
            {
                var dir=ShoreView.Grid(f.move);
                var turn=Quaternion.LookRotation(new V(dir.x,0,dir.y));
                nao.transform.localRotation=Quaternion.RotateTowards(nao.transform.localRotation,turn,Time.deltaTime*720);
                stride+=Time.deltaTime*(f.move.magnitude>128?16:10);
            }
            float swing=walking?Mathf.Sin(stride)*32:0;
            for(int i=0;i<2;i++)
            {
                int sign=i==0?-1:1;
                feet[i].localRotation=Quaternion.Euler(sign*swing,0,0);
                arms[i].localRotation=Quaternion.Euler(-10-sign*swing*.72f,0,sign*13);
            }
            tail.localRotation=Quaternion.Euler(0,f.calm?0:Mathf.Sin(time*2)*21,0);
            minaHead.localRotation=Quaternion.Euler(0,f.calm?0:Mathf.Sin(time*1.3f)*12,0);
        }
    }
}

using UnityEngine;
using Valley.Domain;

namespace Valley.Presentation
{
    public sealed partial class ShoreView
    {
        readonly AudioSource[] layers=new AudioSource[5];
        static readonly string[] LayerNames={"River","Bamboo","Pass","Rain","Festival"};
        AudioClip step,wood,collect,confirm,error;
        float stride;
        static AudioClip Sound(string id)=>Resources.Load<AudioClip>("Audio/"+id);

        void BuildSoundscape()
        {
            for(int i=0;i<layers.Length;i++)
            {
                var source=layers[i]=gameObject.AddComponent<AudioSource>();
                source.clip=Sound(LayerNames[i]);
                source.loop=true;
                source.volume=0;
                source.Play();
            }
            step=Sound("Step");
            wood=Sound("Wood");
            collect=Sound("Collect");
            confirm=Sound("Confirm");
            error=Sound("Error");
            ApplyAudio();
        }

        void ApplyAudio()
        {
            bool silent=unfocused || suspended;
            if(music) music.mute=silent || !tracks;
            if(effects) effects.mute=silent || !sounds;
            for(int i=0;i<layers.Length;i++)
                if(layers[i]) layers[i].mute=silent || !(i==4?tracks:sounds);
        }

        void MixSoundscape(float dt)
        {
            bool party=sceneId==9 || (sheet.gameObject.activeSelf &&
                (currentSheet=="La fête" || currentSheet=="Générique"));
            int zone=Shore.Zone(Map.Position)-1;
            for(int i=0;i<layers.Length;i++)
            {
                bool active=i==zone || (i==3 && Map.Zones==3 && !Festival) || (i==4 && party);
                float peak=i==4?.42f:i==3?.32f:.64f;
                var source=layers[i];
                source.volume=Mathf.MoveTowards(source.volume,active?peak:0,peak*dt/1.5f);
            }
            music.volume=Mathf.MoveTowards(music.volume,party?0:1,dt/1.5f);
            if(!Moving || Open) { stride=0; return; }
            stride+=Motion.magnitude*dt;
            if(stride>=54)
            {
                stride%=54;
                effects.PlayOneShot(step,.36f);
            }
        }
    }
}

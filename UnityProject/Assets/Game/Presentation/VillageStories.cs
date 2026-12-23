using UnityEngine;
using Valley.Domain;

namespace Valley.Presentation
{
    public sealed partial class ShoreView
    {
        static readonly string[] Rewards={"Panier de Tom","Poutre gravée","Air de flûte","Croquis","Traces fleuries","Fête"};
        static readonly string[] Events={"","Banc au soleil","Cerf-volant","Fanion","Lucioles","Mélodie","Sous l’auvent","Procession","Étoile filante"};
        static readonly string[] Prompts={"","Tom vous attend près de la rivière.","Choisissez le motif du cerf-volant de Mina.",
            "Accrochez le fanion sur la place.","Reliez trois lucioles dans le ciel.",
            "Sora fait chanter les brins de bambou.","La pluie redouble. Le renard cherche un abri.",
            "Choisissez la couleur des lanternes.","Yui vous montre une étoile qui traverse le ciel."};
        static readonly string[] Verbs={"","Me montrer","Feuilles","Suspendre","Lucioles","Écouter","Abriter Haku","Or","Observer"};
        public int SceneId=>sceneId;
        public int Stage=>stage;
        public int Fireflies { get; private set; }
        public bool Variant=>variant;
        int sceneId,stage,sceneLight;
        bool replay,variant;
        public float EventStart { get; private set; }
        float nextLifeFrame;
        AudioSource music;
        AudioClip bells,flute;

        void People()
        {
            Choice("CallMina","Mina",()=>{HidePanel();Show("Mina");});
            if(Lit) Choice("CallSora","Sora",()=>{HidePanel();Show("Sora");});
            if(Story.l2) Choice("CallYui","Yui",()=>{HidePanel();Show("Yui");});
        }
        void Square()
        {
            Center=Project((6,6))+Vector2.down*100;
            Page("La place",Invited?"Les trois habitants sont réunis.":Festival?"Invitez Mina, Sora et Yui à la fête.":"La fête suivra la dernière lumière.");
            if(Festival && !Invited) Choice("Invite","Inviter",()=>{ session.Discover("invite"); Party(); });
            if(Invited) { People(); Choice("Party","Rejouer la fête",Party); }
        }
        void Party()
        {
            Page("La fête","Les habitants se retrouvent sur la place. Les lanternes s’allument en musique.");
            Center=Project((6,6))+Vector2.down*120;
            sceneId=9; sceneLight=2;
            effects.PlayOneShot(bells);
        }

        bool SideInteraction(string id)
        {
            var (x,y)=selectedCell;
            string key;
            switch(id)
            {
                case "Place": Square(); return true;
                case "Parcelle": PlotPanel(Shore.Slot(selectedCell)); return true;
                case "Ruban": key=x==3?"R1":y<16?"R2":"R3"; break;
                case "Clairière": key="clairiere"; break;
                case "Statue": key=x==29?"statue2":"statue3"; break;
                case "Haku": key=x==13?"fox1":"fox3"; break;
                default:return false;
            }
            bool changed=session.Discover(key);
            string info=changed?"Découverte inscrite au carnet.":"Ce lieu garde son secret.";
            if(id=="Ruban")
            {
                int total=(Life.Has(0)?1:0)+(Life.Has(1)?1:0)+(Life.Has(2)?1:0);
                info=!Lit?"Allumez la première lanterne.":total==3?"Le panier de Tom est décoré.":total+" / 3 rubans. Le dernier ruban est au col.";
            }
            if(id=="Clairière")
            {
                info=!Story.l2?"Suspendez le carillon.":Life.Has(5)?"Air de flûte découvert.":"Revenez de nuit. Changez l’heure dans Village +.";
                if(changed) effects.PlayOneShot(flute);
            }
            if(id=="Statue") info=!Story.l2?"Le carillon réveillera les statues.":(Life.Rewards&8)!=0?"Les deux statues figurent au carnet.":"Un premier croquis. Trouvez l’autre statue.";
            if(id=="Haku") info=(Life.Rewards&16)!=0?"Les pas de Haku deviennent des fleurs.":"Retrouvez Haku à la rivière et au col.";
            Notice(id,info);
            return true;
        }

        void Memories()
        {
            Page("Souvenirs","Choisissez une piste pour voir sa prochaine étape.\nLes récompenses acquises portent une étoile.");
            for(int i=0;i<6;i++)
            {
                int k=i;
                bool won=(Life.Rewards&(1<<k))!=0;
                Choice("Side"+k,(won?"* ":"")+Rewards[k],()=>Track(k));
            }
            Choice("Cards","Vignettes",Cards);
            if(Invited) Choice("Party","Rejouer la fête",Party);
        }
        void Track(int k)
        {
            if(Story.Lanterns<(k<2?1:k<4?2:3)) { body.text="Poursuivez la quête principale pour ouvrir cette piste."; return; }
            if((Life.Rewards&(1<<k))!=0)
            {
                if(k==5) Party();
                else
                {
                    if(k==2) effects.PlayOneShot(flute);
                    body.text=k==3?"Croquis des deux statues de la vallée.":Rewards[k]+" · Souvenir acquis.";
                    if(k==3) { sceneId=10; sceneLight=1; }
                }
                return;
            }
            if(k==0 && Life.Has(0) && Life.Has(1) && !Story.l2)
            { body.text="Le dernier ruban est au col."; return; }
            (int,int) target=k==0?(!Life.Has(0)?(3,5):!Life.Has(1)?(20,5):(20,22)):
                k==1?(Life.Has(3)?(9,8):(12,8)):k==2?(24,4):
                k==3?(Life.Has(6)?(28,25):(29,6)):k==4?(Life.Has(8)?(22,26):(13,10)):(6,6);
            HidePanel();
            Center=Project(target);
            hint.text=k==2?"Visitez la clairière de nuit.":"Touchez le repère au centre de la carte.";
            Refresh();
        }

        void Offer()
        {
            int id=Life.offer;
            if(id==0) return;
            Page(Events[id],Prompts[id]);
            Choice("Accept","Accepter",()=>BeginEvent(id,false));
            Choice("Refuse","Décliner",()=>{session.ResolveEvent(id,false); HidePanel();});
        }
        void Cards()
        {
            Page("Vignettes","Rejouez une rencontre découverte.");
            for(int i=1;i<=8;i++)
            {
                int id=i;
                if((Life.cards&(1<<(id-1)))!=0) Choice("E0"+i,Events[i],()=>ReplayEvent(id));
            }
            if(slotCount==0) body.text="Après la première lumière, une rencontre peut apparaître toutes les quatre minutes de jeu actif.";
        }
        public void ReplayEvent(int id)
        {
            if(id>=1 && id<=8 && (Life.cards&(1<<(id-1)))!=0) BeginEvent(id,true);
        }
        void BeginEvent(int id,bool fromBook)
        {
            Page(Events[id],Prompts[id]);
            replay=fromBook;
            variant=(Life.cards&(1<<(id-1)))!=0;
            sceneId=id;
            sceneLight=fromBook?(id<=4?id-1:id>=7?3:1):Life.light;
            stage=0;
            Fireflies=0;
            Center=Project(id==5?(18,8):id==8?(24,19):id==1||id==7?(13,10):(6,6))+Vector2.down*70;
            Choice("Participate",id==4?"Luciole 1 / 3":Verbs[id],()=>{
                if(id!=4) Participate(false);
                else for(int i=0;i<3;i++) if((Fireflies&(1<<i))==0) { LightFirefly(i); break; }
            });
            if(id==2||id==7) Choice("Other",id==2?"Lunes":"Corail",()=>Participate(true));
        }
        void LightFirefly(int index)
        {
            if((Fireflies&(1<<index))!=0) return;
            Fireflies|=1<<index;
            Participate(false);
        }
        void Participate(bool other)
        {
            int id=sceneId;
            stage=other?2:stage+1;
            EventStart=Time.unscaledTime;
            if(id==4 && stage<3)
            {
                options[0].GetComponentInChildren<UnityEngine.UI.Text>().text="Luciole "+(stage+1)+" / 3";
                Refresh();
                return;
            }
            if(!replay) session.ResolveEvent(id,true);
            if(id==5) effects.PlayOneShot(bells);
            body.text=Events[id]+" · "+(variant?"Souvenir rejoué.":"Vignette ajoutée au carnet.");
            foreach(var o in options) o.gameObject.SetActive(false);
            Refresh();
        }
        void AnimateLife()
        {
            if(Time.unscaledTime<nextLifeFrame) return;
            nextLifeFrame=Time.unscaledTime+.08f;
            Refresh();
        }

        static AudioClip Tune(string id,int[] notes)
        {
            const int rate=22050,beat=11025;
            var samples=new float[beat*notes.Length];
            for(int i=0;i<samples.Length;i++)
            {
                float t=(i%beat)/(float)rate;
                float phase=2*Mathf.PI*notes[i/beat]*t;
                samples[i]=.16f*Mathf.Sin(phase)*Mathf.Min(1,t*60)*Mathf.Exp(-8*t)*Mathf.Min(1,(.5f-t)*35);
            }
            var clip=AudioClip.Create(id,samples.Length,1,rate,false);
            clip.SetData(samples,0);
            return clip;
        }
        void BuildSound()
        {
            gameObject.AddComponent<AudioListener>();
            music=gameObject.AddComponent<AudioSource>();
            music.loop=true;
            music.mute=!tracks;
            effects=gameObject.AddComponent<AudioSource>();
            effects.mute=!sounds;
            BuildSoundscape();
            bells=Tune("Carillon",new[]{523,659,784,659,523,0,392,0});
            flute=Tune("Clairière",new[]{392,440,523,587,659,587,523,0});
            if(Life.music!=0) StartMusic(Life.music);
        }
        void PlayMusic(int index)
        {
            if(session.Music(index)) StartMusic(index);
        }
        void StartMusic(int index)
        {
            music.Stop();
            if(index==0) return;
            music.clip=index==1?bells:flute;
            music.Play();
        }
        void OnDestroy()
        {
            if(bells) Destroy(bells);
            if(flute) Destroy(flute);
        }
    }
}

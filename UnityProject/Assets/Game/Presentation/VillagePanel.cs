using System;
using UnityEngine;
using UnityEngine.UI;
using Valley.Application;
using Valley.Domain;
using Point=System.ValueTuple<int,int>;

namespace Valley.Presentation
{
    public sealed partial class ShoreView
    {
        static readonly string[] Periods={"Matin","Jour","Soir","Nuit"};
        static readonly string[] Names={"","Ponton","Atelier","Pavillon","Jardin","Maison de thé","Kiosque"};
        RectTransform panel;
        Text heading,body,clockText;
        Image offerButton,beamButton;
        readonly Image[] options=new Image[8];
        int slotCount,minute=-1;
        RectTransform panelClose;
        bool suspended,gazing;
        Point selectedCell;
        public bool PanelOpen=>panel && panel.gameObject.activeSelf;
        public bool Gazing=>gazing;
        public VillageLife Life=>Story.life;
        public int DayTime=>Life.time;
        public int LocalLight=>sceneId>0?sceneLight:Life.Phase;
        public int Ghost=-1;
        public int GhostId;
        public bool Invited=>Life.Has(10);

        void BuildLifeUI()
        {
            var clock=ButtonAt(safe,"Life","", -236,-406,542,Home,1);
            clockText=clock.GetComponentInChildren<Text>();
            RegisterText(clockText,37);
            offerButton=ButtonAt(safe,"Offer","Rencontre",275,-406,464,Offer,1);
            offerButton.gameObject.SetActive(false);
            clock.transform.SetSiblingIndex(sheet.GetSiblingIndex());
            offerButton.transform.SetSiblingIndex(sheet.GetSiblingIndex());
            beamButton=ButtonAt(sheet,"Beam","Examiner la poutre",0,862,820,()=>{
                Back();
                session.Discover("beam");
                Notice("La poutre","Une gravure apparaît. Parlez à Mina pour retrouver le motif du ponton.");
            });
            beamButton.gameObject.SetActive(false);
            panel=Box(safe,"Vie du village",0,454,1050,908,ink);
            heading=Label(Box(panel,"Nom",0,839,1008,96,Color.clear),"",50,gold);
            body=Label(Box(panel,"Texte",0,717,995,152,Color.clear),"",36,cream);
            for(int i=0;i<options.Length;i++)
                options[i]=ButtonAt(panel,"Choix"+i,"",0,0,479,()=>{});
            panelClose=ButtonAt(panel,"RetourVillage","Fermer",0,76,960,Back).rectTransform;
            panel.gameObject.SetActive(false);
            BuildSound();
        }

        public void PassTime(double seconds)
        {
            if(session==null) return;
            bool active=!Open && !suspended && !Moving && !session.Pending;
            session.Tick(seconds,!Open && !suspended);
            if(session.Pending && currentSheet!="Sauvegarde") Show("Sauvegarde");
            int m=DayTime/1000;
            if(m!=minute)
            {
                minute=m;
                clockText.text=$"{m/60:00} h {m%60:00}   ·   Village +";
                Refresh();
            }
            bool visible=Life.offer!=0 && !Open;
            if(offerButton.gameObject.activeSelf!=visible) offerButton.gameObject.SetActive(visible);
            if(sceneId>0 || (active && Invited) || gazing) AnimateLife();
        }

        void HidePanel()
        {
            if(panel) panel.gameObject.SetActive(false);
            Ghost=-1;
            sceneId=0;
            Refresh();
        }
        void Page(string caption,string text)
        {
            CancelInput();
            CloseMap();
            if(session.Pending || session.Locked) { Show("Sauvegarde"); return; }
            sheet.gameObject.SetActive(false);
            panel.gameObject.SetActive(true);
            heading.text=caption;
            body.text=text;
            Ghost=-1;
            sceneId=0;
            panelClose.sizeDelta=new Vector2(960,144);
            panelClose.anchoredPosition=new Vector2(0,76);
            slotCount=0;
            foreach(var item in options) item.gameObject.SetActive(false);
            Refresh();
        }

        void Choice(string id,string text,Action run)
        {
            int i=slotCount++;
            var item=options[i];
            item.gameObject.name=id;
            item.rectTransform.anchoredPosition=new Vector2(i%2==0?-247:247,565-i/2*151);
            var label=item.GetComponentInChildren<Text>();
            RegisterText(label,text.Length>20?32:37);
            label.text=text;
            item.color=i==0?new Color32(63,109,104,255):slate;
            var button=item.GetComponent<Button>();
            button.onClick.RemoveAllListeners();
            button.onClick.AddListener(()=>{
                run();
                if(!gazing && effects) effects.PlayOneShot(session.Pending?error:confirm,.35f);
                if(session.Pending) Show("Sauvegarde");
            });
            item.gameObject.SetActive(true);
        }
        void Notice(string name,string text)
        {
            Page(name,text);
            Choice("Memories","Souvenirs",Memories);
        }
        void StopForConstruction()
        {
            Map.Path.Clear();
            Steer(Vector2.zero);
            SaveLocation();
        }
        void Home()
        {
            if(Open) return;
            Page("Vie du village",Periods[Life.Phase]+"   ·   "+clockText.text.Split('·')[0]+"\n"+Amounts(Story.stock));
            Choice("Clock","Heure",Clock);
            Choice("Memories","Souvenirs",Memories);
            Choice("Plots","Parcelles",Plots);
            Choice("Upgrades","Améliorations",Upgrades);
            Choice("Square","La place",Square);
            Choice("Contemplate","Contempler",EnterGaze);
            if(Life.offer!=0) Choice("Offered","Rencontre",Offer);
            if(Invited) Choice("Festival","Rejouer la fête",Party);
        }
        bool gazeReady;
        void EnterGaze()
        {
            CancelInput();
            HidePanel();
            gazeReady=false;
            gazing=true;
            safe.gameObject.SetActive(false);
            Refresh();
        }
        void ExitGaze()
        {
            CancelInput();
            gazing=false; safe.gameObject.SetActive(true); Refresh();
        }
        void Clock()
        {
            Page("Heure du village","Un jour dure 24 minutes de jeu.\nChanger d’heure est gratuit.");
            for(int i=0;i<4;i++)
            {
                int k=i;
                Choice("Phase"+k,Periods[k],()=>{ session.SetPhase(k); HidePanel(); });
            }
        }
        void Plots()
        {
            Page("Parcelles","Choisissez une parcelle de la rive.");
            for(int i=0;i<3;i++)
            {
                int k=i;
                Choice("Plot"+i,PlotName(i),()=>PlotPanel(k));
            }
        }
        string PlotName(int n)=> (n+1)+" · "+(Life.plots[n]==0?"Libre":Names[Life.plots[n]]);
        void PlotPanel(int slot)
        {
            StopForConstruction();
            int id=Life.plots[slot];
            Center=Project(Shore.Plot(slot))+Vector2.down*140;
            Page(PlotName(slot),Story.lit?"Un seul exemplaire de chaque ouvrage.":"Allumez la lanterne de la rive.");
            if(id==0)
            {
                for(int i=4;i<=6;i++)
                {
                    int n=i;
                    if(!Life.Contains(n) && Story.Lanterns>=Catalog.Buildings["B0"+n].gate)
                        Choice("Build"+n,Names[n],()=>Purchase("B0"+n,slot));
                }
                if(Story.lit && slotCount==0) body.text="Le kiosque se débloque avec le carillon.";
                return;
            }
            Choice("Move","Déplacer",()=>MoveMenu(slot));
            if(id==4) Choice("Plant",Life.fern?"Planter des iris":"Fougères",()=>{session.Garden(); PlotPanel(slot);});
            if(id==5) People();
            if(id==6)
            {
                Choice("Music1","Carillon",()=>PlayMusic(1));
                if(Life.Has(5)) Choice("Music2","Flûte",()=>PlayMusic(2));
                Choice("Music0","Silence",()=>PlayMusic(0));
            }
        }
        void MoveMenu(int slot)
        {
            Page("Déplacer "+Names[Life.plots[slot]],"Déplacement gratuit. Une parcelle occupée échange son bâtiment avec le vôtre.");
            long rev=Story.revision;
            for(int i=0;i<3;i++)
            {
                int k=i;
                if(i!=slot) Choice("Plot"+i,PlotName(i),()=>{
                    if(!session.Exchange(slot,k,rev)) { body.text="Emplacement bloqué. Déplacez Nao ou actualisez."; return; }
                    Map.Sync(Story); PlotPanel(k);
                });
            }
        }
        void Upgrades()
        {
            Page("Améliorations","Chaque lanterne débloque l’amélioration de son ouvrage.");
            for(int i=1;i<=Story.Lanterns;i++)
            {
                int k=i;
                if(!Life.Upgraded(k)) Choice("Upgrade"+k,Names[k],()=>Purchase("U0"+k,-1));
            }
            if(slotCount==0 && Lit) body.text="Toutes les améliorations disponibles sont installées.";
        }
        void Purchase(string code,int plot)
        {
            int n=code[2]-'0';
            var plan=Economy.Missing(Story,code);
            bool need=Array.Exists(plan,a=>a>0);
            string[] effects={"","Filets et flotteur décorés","Brins roses","Ciel étoilé en contemplation",
                "Iris ou fougères","Dialogues des habitants","Musiques découvertes"};
            Page(Names[n]+(plot<0?" · niveau 2":""),"Coût   "+Amounts(Catalog.Buildings[code].cost)+
                "\nStock   "+Amounts(Story.stock)+"\n"+(need?$"Récoltes : {plan[0]} bois, {plan[1]} pierre, {plan[2]} fibre":effects[n]));
            Ghost=plot; GhostId=n;
            Center=Project(plot<0?Shore.Anchor(n):Shore.Plot(plot))+Vector2.down*155;
            var command=new Order(need?"lot":code,Story.revision,code,plot);
            Choice("Purchase",need?"Réunir le nécessaire":"Confirmer",()=>{
                if(!session.Execute(command))
                {
                    body.text=session.Pending?session.Notice:"Emplacement ou stock indisponible. Éloignez Nao de la parcelle.";
                    return;
                }
                stockLabel.text=Amounts(Story.stock);
                Map.Sync(Story);
                if(need) Purchase(code,plot);
                else if(plot>=0) PlotPanel(plot);
                else Upgrades();
            });
            Choice("Cancel","Annuler",HidePanel);
        }
    }
}

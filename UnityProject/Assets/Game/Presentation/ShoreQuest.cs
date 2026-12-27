using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using Valley.Domain;
using System;

namespace Valley.Presentation
{
    public sealed partial class ShoreView
    {
        Profile Story=>session.State;
        public bool Lit=>Story.lit;
        public int Reply=>Story.answer;
        Action primary,secondary;
        Image second;
        RectTransform water;
        FishingRing ring;
        Text prompt,score,helpText,leaveText;
        bool? switchTo;
        bool quitPrompt;
        float normalHeight;
        int FirstStage=>!Story.examined?1:!DockBuilt?2:!Story.memory?3:Reply==0?4:5;
        internal (int x,int y) FirstTarget=>FirstStage switch {
            2 or 3 => (12,8), 4 => (9,8), _ => (8,8)
        };
        internal bool ShowFirstTarget=>hints && !Lit && !Open && !session.Pending && !session.Locked;
        internal float GuidePulse=>Story.calm?0:Mathf.Sin(Time.unscaledTime*3);
        string FirstInstruction=>FirstStage switch {
            1=>"1/5 · Examinez la lanterne près de Tom.",
            2=>"2/5 · Réparez le ponton en bois.",
            3=>"3/5 · Pêchez au ponton ou confiez la pêche à Mina.",
            4=>"4/5 · Parlez à Mina et choisissez une réponse.",
            _=>"5/5 · Touchez la lanterne puis « Allumer »."
        };
        string Objective=>Lit?NextGoal().message:hints?FirstInstruction:
            !Story.examined?"Examinez la lanterne près de Tom.":
            !DockBuilt?"Réparez le ponton sur la rive.":
            !Story.memory?"Pêchez ou confiez la ligne à Mina.":
            Reply==0?"Parlez à Mina près de la lanterne.":"Allumez la lanterne de la rive.";

        void Guide()
        {
            if(Open) return;
            var target=Lit?NextGoal().cell:FirstTarget;
            var delta=Project(target)-Actor;
            string arrow=(Mathf.Abs(delta.x)>16?(delta.x>0?"→":"←"):"")+
                (Mathf.Abs(delta.y)>16?(delta.y>0?"↑":"↓"):"");
            following=false;
            previewUntil=Village?0:Time.unscaledTime+3;
            Center=Bound(Project(target));
            hint.text=!Lit && hints?Objective:arrow+" "+Objective;
            Refresh();
        }

        void BuildQuestUI()
        {
            normalHeight=description.rectTransform.sizeDelta.y;
            second=ButtonAt(sheet,"Alternative","",0,385,966,()=>secondary?.Invoke());
            water=Box(safe,"Pêche",0,0,0,0,ink);
            water.anchorMin=Vector2.zero;
            water.anchorMax=Vector2.one;
            Label(Box(water,"G01",0,-108,995,136,Color.clear,1),"Le reflet argenté",66,gold);
            score=Label(Box(water,"Prises",0,-241,990,116,Color.clear,1),"",45,cream);
            var pool=Box(water,"Reflet",0,60,1000,830,Color.clear,.5f);
            ring=pool.gameObject.AddComponent<FishingRing>();
            ring.raycastTarget=false;
            water.gameObject.AddComponent<FishingTap>().Hit=Strike;
            prompt=Label(Box(water,"Signal",0,-222,974,186,Color.clear,.5f),"",48,cream);
            var help=ButtonAt(water,"Aide","",0,396,984,()=>{
                if(quitPrompt) { quitPrompt=false; switchTo=null; }
                else session.Round?.Assist();
                TickFishing(0);
            });
            helpText=help.GetComponentInChildren<Text>();
            var leave=ButtonAt(water,"Quitter","Retour",0,230,984,()=>{
                if(!quitPrompt) { AskLeave(null); return; }
                var next=switchTo;
                LeaveFishing();
                if(next.HasValue) Mode(next.Value);
            });
            leaveText=leave.GetComponentInChildren<Text>();
            ButtonAt(water,"Changer","Changer de mode",0,68,984,()=>AskLeave(!Village));
            water.gameObject.SetActive(false);
        }

        void QuestSheet(string id,ref string verb)
        {
            primary=secondary=null;
            string option=null;
            var close=sheet.Find("Fermer").GetComponentInChildren<Text>();
            if(id=="Ponton" && DockBuilt)
            {
                title.text="Le reflet argenté";
                description.text="Souvenir : écaille lumineuse"+(Story.memory?"  (acquis)":"")+
                    (Story.best>0?"\nRecord : "+Story.best+" touches":"\nDeux prises pour remonter le filet.");
                verb=Story.memory?"Rejouer":"Pêcher";
                primary=()=>StartFishing(false);
                option="Confier à Mina";
                secondary=()=>StartFishing(true);
                close.text="Retour";
            }
            else if(id=="Motif du ponton")
                description.text="Mina grave la poutre. Un motif de vagues décore désormais le ponton.";
            else if(id=="Mina" && Story.memory && Reply==0)
            {
                description.text="J’ai gardé une planche de chaque maison. Écoute comme elles sonnent différemment.";
                verb="On en fera un pont.";
                option="Et celle qui ne sonne plus ?";
                primary=()=>Respond(2);
                secondary=()=>Respond(1);
            }
            else if(id=="Mina" && Reply!=0 || id=="Mèche")
            {
                title.text="Mina";
                description.text=(Reply==1?"Mina montre une gravure sur la planche.":"Mina écoute le bois comme on écoute un cœur.")+
                    (Lit?"\nLa rive a retrouvé sa lumière.":"\nElle dépose la mèche dans la lanterne.");
            }
            else if(id=="Lanterne")
            {
                description.text=Lit?"La flamme guide Haku vers la rive.":Reply==0?
                    "Le Sceau révèle un reflet sous le ponton. Mina peut tresser une mèche avec son écaille lumineuse.\n"+Objective:
                    "La mèche est en place. Une silhouette attend dans le reflet.";
                if(!Lit && Reply!=0)
                {
                    verb="Allumer";
                    primary=()=>{
                        if(session.Light())
                        {
                            Map.Zones=Story.Zones;
                            Center=Project((10,8));
                            Show("Haku");
                        }
                        else if(session.Pending) Show("Sauvegarde");
                    };
                }
            }
            else if(id=="Haku")
            {
                title.text="La première lumière";
                description.text="Haku, le renard-esprit, traverse l’eau. « Nao, ton Sceau a réveillé une route ! »\nLe chemin des bambous est ouvert. Sora vous attend.";
                verb="Ouvrir le carnet";
                primary=()=>Show("Carnet");
            }
            else if(ChapterSheet(id,ref verb,ref option)) { }
            else if(id=="Souvenir")
            {
                title.text="Écaille lumineuse";
                description.text="Le filet scintille. Le souvenir est inscrit au carnet.\n"+Objective;
            }
            else if(id=="Carnet")
            {
                title.text=Story.ending!=0?"La fête":Story.l2?"La porte ouverte":Lit?"Le bruit du vent":"Le reflet";
                description.text=(Lit?"Premier nom : Haku\n":"")+
                    (Story.memory?"Écaille lumineuse":"")+(Story.m2?" · Carillon tressé":"")+
                    (Story.m3?"\nFragment de ciel":"")+"\n"+
                    (Story.ending!=0?"Fin choisie : "+SceneName(Story.ending)+"\n":"")+Objective;
                verb="Me montrer";
                primary=()=>{ Back(); Guide(); };
                option="Quêtes et souvenirs";
                secondary=()=>{ Back(); Memories(); };
            }
            if(hints && !Lit && verb==null && (id=="Lanterne" || id=="Souvenir" || id=="Mèche"))
            {
                verb=Village?"Voir la suite sur la carte":"Montrer la prochaine étape";
                primary=()=>{ Back(); Guide(); };
            }
            second.gameObject.SetActive(secondary!=null);
            second.GetComponentInChildren<Text>().text=option??"";
            ((RectTransform)description.transform.parent).anchoredPosition=new Vector2(0,secondary!=null?550:474);
            ((RectTransform)description.transform.parent).sizeDelta=new Vector2(972,secondary!=null?176:normalHeight);
            RegisterText(description,secondary!=null?37:40);
            Refresh();
        }

        void Respond(int value)
        {
            if(session.Answer(value)) Show("Mèche");
            else if(session.Pending) Show("Sauvegarde");
        }

        void StartFishing(bool delegated)
        {
            if(!session.BeginFishing()) { if(session.Pending) Show("Sauvegarde"); return; }
            if(delegated) { ResolveFishing(true); return; }
            switchTo=null;
            quitPrompt=false;
            water.gameObject.SetActive(true);
            TickFishing(0);
        }

        void AskLeave(bool? mode)
        {
            switchTo=mode;
            quitPrompt=true;
            TickFishing(0);
        }

        void LeaveFishing()
        {
            water.gameObject.SetActive(false);
            session.CancelFishing();
            Show("Ponton");
        }

        void ResolveFishing(bool delegated)
        {
            water.gameObject.SetActive(false);
            if(session.FinishFishing(delegated)) Show("Souvenir");
            else Show(session.Pending?"Sauvegarde":"Ponton");
        }

        public void Strike()
        {
            if(quitPrompt || session.Round==null) return;
            session.Round.Strike();
            if(session.Round.Complete) ResolveFishing(false);
            else TickFishing(0);
        }

        public void TickFishing(double dt)
        {
            var f=session.Round;
            if(f==null) return;
            if(!quitPrompt) f.Advance(dt);
            ring.Set(f,Story.memory,Story.life.Upgraded(1));
            string signal=quitPrompt?"Quitter sans valider la pêche ?":f.Used?"Attendez le prochain cercle…":
                f.Ready?"Maintenant !":"Touchez quand les cercles se rejoignent";
            if(prompt.text!=signal) prompt.text=signal;
            prompt.color=f.Ready?gold:cream;
            score.text=f.Hits==0?"Mina tient la ligne   ·   0 / 2":"Une prise !   ·   1 / 2";
            helpText.transform.parent.gameObject.SetActive(quitPrompt||f.CanAssist);
            helpText.text=quitPrompt?"Continuer":"Figer le cercle au bon moment";
            leaveText.text=quitPrompt?"Quitter la pêche":"Retour";
        }
    }

    public sealed class FishingTap : MonoBehaviour, IPointerDownHandler
    {
        public Action Hit;
        public void OnPointerDown(PointerEventData data)=>Hit?.Invoke();
    }
}

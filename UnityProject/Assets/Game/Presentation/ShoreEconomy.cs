using UnityEngine;
using UnityEngine.UI;
using Valley.Application;
using Valley.Domain;

namespace Valley.Presentation
{
    public sealed partial class ShoreView
    {
        GameSession session;
        readonly Color32 paper=new Color32(23,44,47,243);
        readonly Text[] counters=new Text[3];
        Text actionLabel;
        Text reward;
        int rewardIndex;
        float rewardStart;
        void DisplayStock(int[] amounts,int[] previous=null)
        {
            for(int i=0;i<3;i++)
            {
                counters[i].text=amounts[i].ToString();
                if(previous==null || amounts[i]<=previous[i]) continue;
                if(!reward)
                {
                    reward=Label(Box(safe,"Gain",0,0,420,110,paper,.5f),"",48,gold);
                    reward.transform.parent.GetComponent<Image>().raycastTarget=false;
                }
                rewardIndex=i;
                rewardStart=Time.unscaledTime;
                reward.text="+"+(amounts[i]-previous[i])+" "+Catalog.Resources[i];
                reward.transform.parent.gameObject.SetActive(true);
                AnimateReward();
            }
        }
        void AnimateReward()
        {
            if(!reward || !reward.isActiveAndEnabled) return;
            float t=(Time.unscaledTime-rewardStart)/.85f;
            var card=reward.transform.parent;
            if(t>=1 || Open){card.gameObject.SetActive(false);return;}
            var target=counters[rewardIndex].transform.position;
            var origin=safe.TransformPoint(new Vector3(0,safe.rect.height*.16f,0));
            card.position=Vector3.Lerp(origin,target,Story.calm?0:Mathf.SmoothStep(0,1,t*t));
            card.localScale=Vector3.one*(Story.calm?1:1-.58f*t*t);
        }
        Button action;
        Order order;
        float zoomDue;
        bool preview;
        string currentSheet;
        public bool DockBuilt => session.State.dock;
        public bool DockPreview => preview && Open;
        static string Amounts(int[] n) =>
            $"{n[0]} bois   ·   {n[1]} {(n[1]>1?"pierres":"pierre")}   ·   {n[2]} {(n[2]>1?"fibres":"fibre")}";

        void RestoreSession()
        {
            var state=session.State;
            Map.Sync(state);
            Map.Restore(state.x,state.y);
            Scale=state.zoom;
            Mode(state.village);
            DisplayStock(state.stock);
            hint.text=session.Notice!=""?session.Notice:Objective;
            if(session.Locked || session.Pending) Show("Sauvegarde");
            else if(state.activePuzzle!=0)
            {
                session.CancelPuzzle();
                Show(state.activePuzzle==2?"Atelier":"Pavillon");
            }
            else if(state.fishing)
            {
                session.CancelFishing();
                Show("Ponton");
            }
            Refresh();
        }

        void SaveLocation()
        {
            zoomDue=0;
            session.Checkpoint(Map.Position,Village,Scale);
            if(session.Pending) Show("Sauvegarde");
        }

        void OnApplicationPause(bool paused)
        {
            suspended=paused;
            ApplyAudio();
            if(paused && session!=null)
            {
                CancelInput();
                if(session.Round!=null) LeaveFishing();
                if(session.Board!=null) ClosePuzzle();
                SaveLocation();
                session.FlushTime();
            }
        }
        void OnApplicationQuit()
        {
            if(session!=null) { SaveLocation(); session.FlushTime(); }
        }

        void ConfigureSheet(string id)
        {
            currentSheet=id;
            var state=session.State;
            string verb=null;
            order=null;
            preview=false;
            action.interactable=true;
            var close=sheet.Find("Fermer").GetComponentInChildren<Text>();
            close.text="Fermer";
            if(id=="Sauvegarde" || id=="Archivage")
            {
                description.text=id=="Archivage"?"Conserver les anciens fichiers et recommencer sur la rive ?":session.Notice;
                verb=id=="Archivage"?"Confirmer la nouvelle partie":"Réessayer";
                if(session.CanArchive) close.text=id=="Archivage"?"Annuler":"Archiver et recommencer";
            }
            else if(id=="Sac") description.text=Amounts(state.stock)+"\nMaximum de 99 par ressource.";
            else if(id=="Ponton")
            {
                if(DockBuilt) description.text="Le reflet argenté";
                else
                {
                    var plan=Economy.Missing(state,"B01");
                    bool gather=System.Array.Exists(plan,n=>n!=0);
                    var cost=Catalog.Buildings["B01"].cost;
                    // Le stock complet reste dans le bandeau, la fiche détaille les ressources requises.
                    string Required(int[] n)=>cost[2]!=0?Amounts(n):
                        $"{n[0]} bois · {n[1]} {(n[1]>1?"pierres":"pierre")}";
                    description.text="Coût : "+Required(cost)+"\nStock : "+Required(state.stock)+"\n";
                    description.text+=gather
                        ? "Récoltes nécessaires\nBois × "+plan[0]+"   Pierre × "+plan[1]+"   Fibre × "+plan[2]+"\nSans réparation automatique."
                        : "La réparation donne accès à la pêche.";
                    verb=gather?"Réunir le nécessaire":"Réparer";
                    order=new Order(gather?"lot":"B01",state.revision);
                    close.text="Annuler";
                    preview=true;
                    Center=Project((12,8))-Vector2.up*100;
                }
            }
            else
            {
                int index=id=="Bois flotté"?0:id=="Pierres"?1:id=="Roseaux"?2:-1;
                if(index>=0)
                {
                    int gain=Mathf.Min(Catalog.Yield[index],Catalog.Limit-state.stock[index]);
                    description.text="Stock   "+Amounts(state.stock)+"\n"+
                        (gain==0?"Stock au maximum.":"Récolte   +"+gain+" "+Catalog.Resources[index]);
                    action.interactable=gain!=0;
                    order=new Order(Catalog.Resources[index],state.revision);
                    verb=Village?"Confier":"Ramasser";
                }
            }
            QuestSheet(id,ref verb);
            bool repair=id=="Ponton" && !DockBuilt && order?.Action=="B01";
            if(repair) {description.text="Le Sceau révèle un lieu de pêche.";verb="Genèse · Réparer";}
            DockLayout(repair);
            actionLabel.text=verb??"";
            action.gameObject.SetActive(verb!=null);
            if(session.Locked || session.Pending)
                close.text=session.CanArchive?close.text:"Réessayer";
        }

        void Confirm()
        {
            if(!Open) return;
            if(session.Locked || session.Pending)
            {
                bool done=currentSheet=="Archivage"?session.ArchiveAndRestart():session.Retry();
                if(done)
                {
                    RestoreSession();
                    if(session.NewGame) BeginArrival(true);
                }
                else Show("Sauvegarde");
                return;
            }
            if(primary!=null) { primary(); return; }
            if(order==null) return;
            var cmd=order;
            order=null;
            var before=session.State;
            bool accepted=session.Execute(cmd);
            effects.PlayOneShot(!accepted?error:cmd.Action==cmd.Building?wood:collect);
            if(accepted && vibration && UnityEngine.Application.isMobilePlatform) Handheld.Vibrate();
            DisplayStock(session.State.stock);
            if(session.Pending) { Show("Sauvegarde"); return; }
            if(accepted && cmd.Building!="B01")
            {
                Show(cmd.Building=="B02"?"Atelier":"Pavillon");
                return;
            }
            Back();
            if(!accepted) { hint.text=session.Notice; return; }
            if(InPreview && cmd.Action=="B01" && DockBuilt && !Story.calm) rive.CelebrateDock();
            int i=System.Array.IndexOf(Catalog.Resources,cmd.Action);
            if(i>=0) DisplayStock(session.State.stock,before.stock);
            hint.text=i>=0?"Récolte   +"+(session.State.stock[i]-before.stock[i])+" "+cmd.Action:
                cmd.Action=="lot"?"Stock prêt. Touchez le ponton pour réparer.":Objective;
        }
    }
}

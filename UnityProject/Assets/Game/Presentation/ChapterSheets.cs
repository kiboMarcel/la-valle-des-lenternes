using UnityEngine;
using Valley.Domain;
using Valley.Application;

namespace Valley.Presentation
{
    public sealed partial class ShoreView
    {
        int previewEnd;
        float nextFrame;
        void AnimateRegions()
        {
            if(Time.unscaledTime<nextFrame || suspended || unfocused) return;
            nextFrame=Time.unscaledTime+.1f;
            Refresh();
        }
        public int Scenery=>previewEnd!=0?previewEnd:Story.scenery;
        public bool Festival=>Story.ending!=0;
        public bool Built(int n)=>Story.Built(n);
        public bool Preview(int n)=>Open && preview && currentSheet==(n==2?"Atelier":"Pavillon");
        static string SceneName(int n)=>n==1?"la rivière":"la montagne";
        public ((int x,int y) cell,string message) NextGoal()
        {
            if(!Story.sora) return ((18,8),"Rencontrez Sora dans les bambous.");
            if(!Story.workshop) return ((22,7),"Restaurez l’atelier des vents.");
            if(!Story.m2) return ((22,7),"Tressez le carillon avec Sora.");
            if(!Story.l2) return ((26,8),"Suspendez le carillon à la lanterne.");
            if(!Story.stone) return ((24,21),"Lisez la stèle du col.");
            if(!Story.pavilion) return ((26,24),"Restaurez le pavillon du col.");
            if(!Story.m3) return ((26,24),"Orientez les miroirs du pavillon.");
            if(!Story.yui) return ((24,19),"Parlez à Yui au nord de la stèle.");
            return ((24,27),Festival?"Jeu libre · Fête au sanctuaire":"Choisissez la lumière au sanctuaire.");
        }

        void Choose(int choice)
        {
            previewEnd=choice;
            Center=Project((24,27))+Vector2.down*285;
            Show("Aperçu");
        }

        bool ChapterSheet(string id,ref string verb,ref string option)
        {
            switch(id)
            {
                case "Sora":
                    description.text="« Nao, ton Sceau peut relever cet atelier. Moi, je sais rendre sa voix au vent. »\n"+Objective;
                    break;
                case "Atelier":
                case "Pavillon":
                    int n=id=="Atelier"?2:3;
                    string code="B0"+n;
                    title.text=n==2?"Atelier des vents":"Pavillon du col";
                    if(!Story.Built(n))
                    {
                        var plan=Economy.Missing(Story,code);
                        bool need=System.Array.Exists(plan,q=>q>0);
                        description.text="Coût   "+Amounts(Catalog.Buildings[code].cost)+"\nStock   "+Amounts(Story.stock)+
                            (n==2?"\nOuvre le tressage.":"\nOuvre les miroirs.")+
                            (need?$"\nRécoltes : bois × {plan[0]}, pierre × {plan[1]}, fibre × {plan[2]}\nLa restauration reste à confirmer.":"");
                        verb=need?"Réunir le nécessaire":"Restaurer";
                        order=new Order(need?"lot":code,Story.revision,code);
                        preview=true;
                        Center=Project(Shore.Anchor(n))+Vector2.down*100;
                        sheet.Find("Fermer").GetComponentInChildren<UnityEngine.UI.Text>().text="Annuler";
                    }
                    else
                    {
                        int best=n==2?Story.best2:Story.best3;
                        description.text=(n==2?"Souvenir : carillon tressé":"Souvenir : fragment de ciel")+
                            (best>0?"\nRecord : "+best+" gestes":"");
                        verb=(n==2?Story.m2:Story.m3)?"Rejouer":"Jouer";
                        option=n==2?"Confier à Sora":"Confier à Yui";
                        primary=()=>StartPuzzle(n,false);
                        secondary=()=>StartPuzzle(n,true);
                        sheet.Find("Fermer").GetComponentInChildren<UnityEngine.UI.Text>().text="Retour";
                    }
                    break;
                case "Carillon":
                    title.text="Lanterne des bambous";
                    description.text=Story.l2?"Le carillon chante sous la pluie.":Objective;
                    if(!Story.l2 && Story.m2 && Story.sora)
                    {
                        verb="Suspendre le carillon";
                        primary=()=>{
                            session.Hang();
                            Map.Zones=Story.Zones;
                            Show("La crue");
                        };
                    }
                    break;
                case "La crue":
                    description.text="Une pluie fine tombe. Dans le reflet, Yui retient la porte pendant la crue. Le col est ouvert.";
                    break;
                case "Stèle":
                    description.text="« Les cités ont gardé leur lumière pour elles. Une à une, les routes se sont endormies. »\n"+Objective;
                    break;
                case "Yui":
                    description.text=Story.yui?"« Cette nuit-là, j’ai fermé la porte pour sauver le village. Où guideras-tu la lumière ? »":Objective;
                    break;
                case "Sanctuaire":
                    if(Festival)
                    {
                        description.text="La fête continue. La lumière éclaire "+SceneName(Story.scenery)+
                            ".\nLe carnet garde votre premier choix.";
                        verb="Éclairer "+SceneName(3-Story.scenery);
                        primary=()=>{ session.SwitchScene(); Back(); };
                        option="Revoir le générique";
                        secondary=()=>Show("Générique");
                    }
                    else if(Story.yui)
                    {
                        description.text="Où porter la lumière ?\nVous pourrez voir le décor avant de confirmer.";
                        verb="Éclairer la rivière"; option="Éclairer la montagne";
                        primary=()=>Choose(1);
                        secondary=()=>Choose(2);
                    }
                    else description.text=Objective;
                    break;
                case "Aperçu":
                    description.text=(previewEnd==1?"Des lanternes descendent la rivière.":"Les cerisiers du col refleurissent.")+
                        "\nInscrire ce choix dans le carnet ?";
                    verb="Confirmer";
                    primary=()=>{
                        int choice=previewEnd;
                        previewEnd=0;
                        session.End(choice);
                        Map.Sync(Story);
                        Show("La fête");
                    };
                    break;
                case "La fête":
                    description.text="Fin de l’acte I · Les lanternes oubliées\nTrois lumières brillent. Mina déplie un plan. « Et si on bâtissait des maisons pour ceux qui reviendront ? »";
                    verb="Générique"; primary=()=>Show("Générique");
                    break;
                case "Générique":
                    description.text="L’Empire des esprits · Fin du prototype\nAvec Nao, Tom, Mina, Sora, Yui et Haku.\nLe quartier viendra plus tard. La vallée reste à explorer librement.";
                    verb="Continuer en jeu libre"; primary=Back;
                    break;
                case "Carillon tressé":
                case "Fragment de ciel":
                    description.text="Souvenir inscrit dans le carnet.\n"+Objective;
                    break;
                default:return false;
            }
            if(!session.Pending) hint.text=Objective;
            return true;
        }
    }
}

using UnityEngine;
using UnityEngine.UI;

namespace Valley.Presentation
{
    public sealed partial class ShoreView
    {
        RectTransform arrival;
        Text arrivalTitle,arrivalText,arrivalCount,arrivalAction;
        HudIcon arrivalIcon;
        int pageIndex;
        bool firstArrival;
        bool Arriving=>arrival && arrival.gameObject.activeSelf;

        public void BeginArrival(bool first)
        {
            if(session.Pending || session.Locked || Open || gazing)return;
            CancelInput();
            CloseMap();
            firstArrival=first;
            pageIndex=0;
            if(!arrival)
            {
                arrival=Box(canvas.transform,"Prologue",0,0,0,0,Color.clear);
                var crest=Box(arrival,"Cartouche",0,-244,970,390,paper,1);
                arrivalIcon=Symbol(crest,"Sceau",0,70,166,gold);
                var act=Label(Box(crest,"Acte",0,-101,942,146,Color.clear,.5f),
                    "Acte I · Les lanternes oubliées",43,cream);
                act.fontStyle=FontStyle.Bold;
                var page=Box(arrival,"Récit",0,411,1024,782,paper);
                arrivalCount=Label(Box(page,"Étape",0,707,930,84,Color.clear),"",33,gold);
                arrivalTitle=Label(Box(page,"Titre du récit",0,600,944,118,Color.clear),"",57,cream);
                arrivalTitle.fontStyle=FontStyle.Bold;
                arrivalText=Label(Box(page,"Voix",0,389,940,298,Color.clear),"",43,cream);
                MakeScrollable(arrivalText);
                ButtonAt(page,"ArrivalSkip","Passer",-302,119,336,EndArrival);
                var next=ButtonAt(page,"ArrivalNext","",180,119,574,()=>{
                    if(pageIndex==2) EndArrival();
                    else {pageIndex++; ShowPage();}
                });
                next.color=gold;
                arrivalAction=next.GetComponentInChildren<Text>();
                arrivalAction.color=ink;
            }
            arrival.gameObject.SetActive(true);
            safe.gameObject.SetActive(false);
            FitArrival();
            ShowPage();
        }
        void FitArrival()
        {
            if(!Arriving)return;
            arrival.anchorMin=safe.anchorMin;
            arrival.anchorMax=safe.anchorMax;
            arrival.sizeDelta=safe.sizeDelta;
            arrival.localScale=safe.localScale;
        }
        void ShowPage()
        {
            arrivalCount.text="L’EMPIRE DES ESPRITS    ·    "+(pageIndex+1)+" / 3";
            switch(pageIndex)
            {
                case 0:
                    arrivalIcon.symbol="Lueur";
                    arrivalTitle.text="Une autre rive";
                    arrivalText.text="Je m’appelle Nao. J’ai touché une vieille lanterne dans la rue. Quand j’ai rouvert les yeux, la ville avait disparu.";
                    arrivalAction.text="Suivre Tom";
                    break;
                case 1:
                    arrivalIcon.symbol="Coffre";
                    arrivalTitle.text="L’abri de Tom";
                    arrivalText.text="Un chat roux me mène à un abri. Tom, dit son collier. Dans le coffre, 6 bois et 3 pierres. De quoi rebâtir le ponton.";
                    arrivalAction.text="Lire le sceau";
                    break;
                default:
                    arrivalIcon.symbol="Sceau";
                    arrivalTitle.text="Le Sceau de la Genèse";
                    arrivalText.text="Un signe brûle dans ma paume. Je vois les ruines debout. Avec les matériaux, je peux les restaurer en un instant.";
                    arrivalAction.text="Voir la lanterne";
                    break;
            }
            arrivalIcon.SetVerticesDirty();
        }
        void EndArrival()
        {
            if(!Arriving)return;
            CancelInput();
            arrival.gameObject.SetActive(false);
            safe.gameObject.SetActive(true);
            if(firstArrival) session.FinishArrival();
            if(session.Pending) Show("Sauvegarde");
            else hint.text=Objective;
            Refresh();
        }
    }
}

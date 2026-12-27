using UnityEngine;
using UnityEngine.UI;

namespace Valley.Presentation
{
    public sealed partial class ShoreView
    {
        readonly RectTransform[] tabs=new RectTransform[4];
        RectTransform dockTable,nav;
        readonly Text[] materialCounts=new Text[4];
        readonly Color32 selectedPaper=new Color32(50,96,92,255);

        HudIcon Symbol(Transform parent,string id,float x,float y,float size,Color color)
        {
            var icon=Box(parent,"Icône "+id,x,y,size,size,Color.clear,.5f).gameObject.AddComponent<HudIcon>();
            icon.symbol=id;
            icon.color=color;
            icon.raycastTarget=false;
            return icon;
        }
        void BuildChrome()
        {
            var pause=safe.Find("Pause");
            Symbol(pause,"Pause",0,0,74,gold);
            nav=Box(safe,"Navigation",0,112,1020,192,paper);
            nav.SetSiblingIndex(village.transform.GetSiblingIndex());
            int i=0;
            foreach(string id in new[]{"Village","Incarner","Carnet","Sac"})
            {
                var tab=(RectTransform)safe.Find(id);
                tabs[i++]=tab;
                Symbol(tab,id,0,0,64,gold);
                RegisterText(tab.GetComponentInChildren<Text>(),37);
                tab.GetComponent<Image>().color=paper;
            }
            var map=safe.Find("MapMenu");
            Symbol(map,"MapMenu",-86,0,60,cream);
            var caption=map.GetComponentInChildren<Text>();
            caption.rectTransform.anchoredPosition=new Vector2(36,0);
            caption.rectTransform.sizeDelta=new Vector2(184,130);
            Symbol(stepButton.transform,"FirstStep",291,0,64,ink);
            stepLabel.rectTransform.sizeDelta=new Vector2(596,138);
            stepLabel.rectTransform.anchoredPosition=new Vector2(-38,0);
            LayoutChrome();
        }

        void LayoutChrome()
        {
            bool large=percent>=150;
            float up=large?128:0;
            nav.sizeDelta=new Vector2(1020,192+up);
            nav.anchoredPosition=new Vector2(0,112+up/2);
            for(int i=0;i<tabs.Length;i++)
            {
                var tab=tabs[i];
                tab.sizeDelta=large?new Vector2(492,144):new Vector2(244,168);
                tab.anchoredPosition=large?new Vector2(i%2==0?-250:250,i<2?251:101):new Vector2((i-1.5f)*250,112);
                var label=tab.GetComponentInChildren<Text>();
                label.rectTransform.sizeDelta=large?new Vector2(380,136):new Vector2(240,86);
                label.rectTransform.anchoredPosition=large?new Vector2(38,0):new Vector2(0,-35);
                tab.GetComponentInChildren<HudIcon>().rectTransform.anchoredPosition=large?new Vector2(-190,0):new Vector2(0,34);
            }
            foreach(var id in new[]{"FirstStep","AideMarche","MapMenu","Carte"})
            {
                var r=(RectTransform)safe.Find(id);
                r.anchoredPosition=new Vector2(id=="MapMenu"?369:id=="Carte"?0:-147,(id=="Carte"?475:310)+up);
                if(id!="Carte") r.sizeDelta=new Vector2(id=="MapMenu"?282:726,148);
            }
        }

        void BuildDockTable()
        {
            dockTable=Box(sheet,"Coût du ponton",0,493,936,910,Color.clear);
            Symbol(dockTable,"Ponton",-390,371,138,gold);
            void Cell(string id,string text,float x,float y,int width,int size,Color tone)
            {
                var t=Label(Box(dockTable,id,x,y,width,95,Color.clear,.5f),text,size,tone);
                if(x<0)t.alignment=TextAnchor.MiddleLeft;
            }
            Cell("Zone","POTENTIEL · LA RIVE",40,414,674,32,gold);
            Cell("Ouvrage","Le ponton",-51,340,490,58,cream);
            Cell("Matière","Matériau",-263,91,370,37,cream);
            Cell("Débit","Coût",105,91,220,37,cream);
            Cell("Possession","Stock",354,91,220,37,cream);
            for(int i=0;i<2;i++)
            {
                float y=-17-i*118;
                var name=i==0?"bois":"pierre";
                Box(dockTable,"Trait",0,y+57,910,3,slate,.5f).GetComponent<Image>().raycastTarget=false;
                var mark=Box(dockTable,"Symbole",-408,y,72,72,Color.clear,.5f).gameObject.AddComponent<ResourceMark>();
                mark.kind=i;
                mark.raycastTarget=false;
                Cell("Nom",i==0?"Bois":"Pierre",-215,y,280,44,cream);
                for(int j=0;j<2;j++)
                    materialCounts[i*2+j]=Label(Box(dockTable,(j==0?"Coût ":"Stock ")+name,j==0?105:354,y,212,108,Color.clear,.5f),"",46,j==0?gold:cream);
            }
            dockTable.gameObject.SetActive(false);
        }
        void DockLayout(bool show)
        {
            dockTable.gameObject.SetActive(show);
            title.transform.parent.gameObject.SetActive(!show);
            sheet.sizeDelta=new Vector2(1032,show?988:780);
            sheet.anchoredPosition=new Vector2(0,show?508:390);
            var cancel=(RectTransform)sheet.Find("Fermer");
            var confirm=(RectTransform)action.transform;
            cancel.sizeDelta=new Vector2(show?332:760,144);
            cancel.anchoredPosition=show?new Vector2(-300,126):new Vector2(0,76);
            confirm.sizeDelta=new Vector2(show?578:966,144);
            confirm.anchoredPosition=show?new Vector2(177,126):new Vector2(0,230);
            foreach(var r in new[]{cancel,confirm})
                r.GetComponentInChildren<Text>(true).rectTransform.sizeDelta=r.sizeDelta-new Vector2(18,4);
            if(!show)return;
            var area=(RectTransform)description.transform.parent;
            area.anchoredPosition=new Vector2(0,704);
            area.sizeDelta=new Vector2(930,152);
            var cost=Valley.Domain.Catalog.Buildings["B01"].cost;
            for(int i=0;i<2;i++)
            {
                materialCounts[i*2].text=cost[i].ToString();
                materialCounts[i*2+1].text=Story.stock[i].ToString();
            }
        }
    }
}

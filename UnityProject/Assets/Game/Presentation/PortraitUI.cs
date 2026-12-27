using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Valley.Presentation
{
    public sealed partial class ShoreView
    {
        RectTransform mapMenu;
        Rect lastArea;
        Vector2Int lastScreen;
        readonly Dictionary<Text,int> baseSizes=new Dictionary<Text,int>();
        const string Pref="vallee.ui.";
        int percent;
        bool hints,sounds,tracks,vibration;
        float reminder;
        Text help;
        Text stepLabel;
        Image stepButton;
        AudioSource effects;

        void ReadPreferences()
        {
            percent=Mathf.Clamp(PlayerPrefs.GetInt(Pref+"text",100),100,150);
            showRing=PlayerPrefs.GetInt(Pref+"ring",0)!=0;
            hints=PlayerPrefs.GetInt(Pref+"help",1)!=0;
            sounds=PlayerPrefs.GetInt(Pref+"effects",1)!=0;
            tracks=PlayerPrefs.GetInt(Pref+"music",1)!=0;
            vibration=PlayerPrefs.GetInt(Pref+"vibration",0)!=0;
        }

        void RegisterText(Text t,int size)
        {
            baseSizes[t]=size;
            ApplyText(t,size);
        }
        void ApplyText(Text t,int size)
        {
            t.fontSize=size*percent/100;
            t.resizeTextForBestFit=t!=description && t!=body;
            t.resizeTextMinSize=Mathf.Min(size,30);
            t.resizeTextMaxSize=t.fontSize;
        }
        void MakeScrollable(Text text)
        {
            var area=(RectTransform)text.transform.parent;
            var target=area.gameObject.AddComponent<Image>();
            target.color=Color.clear;
            area.gameObject.AddComponent<RectMask2D>();
            var scroll=area.gameObject.AddComponent<ScrollRect>();
            scroll.viewport=area;
            scroll.content=text.rectTransform;
            scroll.horizontal=false;
            scroll.movementType=ScrollRect.MovementType.Clamped;
            var rect=text.rectTransform;
            rect.anchorMin=new Vector2(0,1);
            rect.anchorMax=Vector2.one;
            rect.pivot=new Vector2(.5f,1);
            rect.sizeDelta=new Vector2(-18,0);
            rect.anchoredPosition=Vector2.zero;
            text.alignment=TextAnchor.UpperCenter;
            text.resizeTextForBestFit=false;
            text.gameObject.AddComponent<ContentSizeFitter>().verticalFit=ContentSizeFitter.FitMode.PreferredSize;
            text.RegisterDirtyVerticesCallback(()=>{
                if(rect && rect.gameObject.activeInHierarchy) rect.anchoredPosition=Vector2.zero;
            });
        }

        void Fit()
        {
            var size=new Vector2Int(Screen.width,Screen.height);
            var area=Screen.safeArea;
            if(size==lastScreen && area==lastArea) return;
            lastScreen=size;
            lastArea=area;
            ApplySafeArea(size,area);
            FitArrival();
        }

        void ApplySafeArea(Vector2Int size,Rect area)
        {
            if(area.width<=0 || area.height<=0) area=new Rect(0,0,size.x,size.y);
            safe.anchorMin=new Vector2(area.xMin/size.x,area.yMin/size.y);
            safe.anchorMax=new Vector2(area.xMax/size.x,area.yMax/size.y);
            var scale=Mathf.Min(size.x/1080f,size.y/1920f);
            float factor=Mathf.Min(1,Mathf.Min(area.width/1080f,area.height/1920f)/scale);
            safe.localScale=new Vector3(factor,factor,1);
            safe.sizeDelta=area.size/scale*(1/factor-1);
        }

        void ToggleGoal()
        {
            bool show=!hint.transform.parent.gameObject.activeSelf;
            hint.transform.parent.gameObject.SetActive(show);
            safe.Find("ToggleGoal").GetComponentInChildren<Text>().text=show?"▲":"▼";
        }
        void CloseMap()
        {
            if(mapMenu) mapMenu.gameObject.SetActive(false);
        }
        void BuildMapMenu()
        {
            mapMenu=Box(safe,"Carte",0,340,1050,160,ink);
            ButtonAt(mapMenu,"Recentrer","Recentrer",-336,80,342,()=>{ CloseMap(); Recenter(); });
            ButtonAt(mapMenu,"Guide","Guide",0,80,304,()=>{ CloseMap(); Guide(); });
            ButtonAt(mapMenu,"Moins","−",248,80,160,()=>Zoom(Scale-.15f));
            ButtonAt(mapMenu,"Plus","+",427,80,160,()=>Zoom(Scale+.15f));
            mapMenu.anchoredPosition=new Vector2(0,427);
            CloseMap();
            ButtonAt(safe,"MapMenu","Carte",382,263,250,()=>{
                if(!Open) mapMenu.gameObject.SetActive(!mapMenu.gameObject.activeSelf);
            });
            help=Label(Box(safe,"AideMarche",-132,263,758,144,ink),"Glissez et maintenez pour marcher.",36,cream);
            help.transform.parent.GetComponent<Image>().raycastTarget=false;
            stepButton=ButtonAt(safe,"FirstStep","",-132,263,758,OpenFirstStep);
            stepButton.color=gold;
            stepLabel=stepButton.GetComponentInChildren<Text>();
            stepLabel.color=ink;
            stepButton.gameObject.SetActive(false);
            reminder=Time.unscaledTime;
        }
        bool NeedsVillage=>!Village && !Map.InReach(FirstTarget);
        void OpenFirstStep()
        {
            if(!ShowFirstTarget) return;
            if(NeedsVillage)
            {
                Mode(true);
                if(Village) Guide();
                return;
            }
            if(Village) Guide();
            Visit(FirstTarget);
        }
        void UpdateHelp()
        {
            AnimateReward();
            bool guided=ShowFirstTarget;
            if(guided!=stepButton.gameObject.activeSelf) stepButton.gameObject.SetActive(guided);
            if(guided)
                stepLabel.text=NeedsVillage?"Mode Village":FirstStage switch {
                    1=>"Examiner la lanterne", 2=>"Voir le ponton", 3=>"Ouvrir la pêche",
                    4=>"Parler à Mina", _=>"Voir la lanterne"
                };
            if(Moving||Open||Village) reminder=Time.unscaledTime+15;
            bool show=!guided&&hints&&!Open&&!Village&&!Moving&&Time.unscaledTime>=reminder;
            if(show!=help.transform.parent.gameObject.activeSelf) help.transform.parent.gameObject.SetActive(show);
        }
        void PausePage()
        {
            Page("Pause","La Vallée des lanternes · "+UnityEngine.Application.version);
            Choice("Resume","Reprendre",Back);
            Choice("Settings","Réglages",SettingsPage);
            Choice("Contemplate","Contempler",EnterGaze);
            Choice("Files","Sauvegarde",()=>FilesPage("Importez uniquement un export original non modifié."));
            PreviewMenu();
            Choice("ReplayArrival","Revoir le prologue",()=>{HidePanel();BeginArrival(false);});
            if(slotCount==7) ShareLastRow();
        }
        void SettingsPage()
        {
            Page("Réglages","Ces réglages sont conservés sur cet appareil.");
            string State(bool on)=>on?" · oui":" · non";
            void Save(string key,bool on)
            {
                PlayerPrefs.SetInt(Pref+key,on?1:0);
                ApplyAudio();
                PlayerPrefs.Save();
                SettingsPage();
            }
            Choice("TextSize","Texte "+percent+" %",()=>{
                percent=percent>=150?100:percent+25;
                PlayerPrefs.SetInt(Pref+"text",percent);
                PlayerPrefs.Save();
                foreach(var entry in baseSizes) ApplyText(entry.Key,entry.Value);
                LayoutChrome();
                SettingsPage();
            });
            Choice("Help","Aide"+State(hints),()=>{
                Save("help",hints=!hints);
                hint.text=Objective;
                Refresh();
            });
            Choice("Calm","Mode calme"+State(Story.calm),()=>{ session.ToggleCalm(); SettingsPage(); });
            Choice("Music","Musique"+State(tracks),()=>{ tracks=!tracks; music.mute=!tracks; Save("music",tracks); });
            Choice("Sounds","Sons"+State(sounds),()=>{ sounds=!sounds; effects.mute=!sounds; Save("effects",sounds); });

            Choice("Vibration","Vibrations"+State(vibration),()=>{
                vibration=!vibration;
                if(vibration && UnityEngine.Application.isMobilePlatform) Handheld.Vibrate();
                Save("vibration",vibration);
            });
            Choice("Ring","Anneau"+State(showRing),()=>Save("ring",showRing=!showRing));
            ShareLastRow();
        }
        void ShareLastRow()
        {
            options[6].rectTransform.anchoredPosition=new Vector2(-247,76);
            panelClose.sizeDelta=new Vector2(479,144);
            panelClose.anchoredPosition=new Vector2(247,76);
        }
    }
}

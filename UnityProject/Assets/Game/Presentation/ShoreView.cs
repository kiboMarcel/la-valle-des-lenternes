using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using UnityEngine.InputSystem.EnhancedTouch;
using Valley.Application;
using Valley.Domain;
using FingerTouch = UnityEngine.InputSystem.EnhancedTouch.Touch;
using Point = System.ValueTuple<int,int>;

namespace Valley.Presentation
{
    public sealed partial class ShoreView : MonoBehaviour
    {
        public readonly Shore Map=new Shore();
        public float Scale { get; private set; }=1.25f;
        public bool Open => Arriving || sheet!=null && (sheet.gameObject.activeSelf || PanelOpen || gazing);
        public string Message => hint.text;
        public bool Village { get; private set; }
        public Vector2 Center { get; private set; }
        public Vector2 Actor { get; private set; }
        public static Vector2 Project((int x,int y) p) => new Vector2(64*(p.x-p.y),-32*(p.x+p.y));

        Canvas canvas;
        RectTransform safe,sheet;
        Text hint,title,description;
        Image village,incarnate;
        ShoreArt art;
        Vector2 steering;
        Vector2 ProjectedPosition=>new Vector2((float)(64*(Map.X-Map.Y)),(float)(-32*(Map.X+Map.Y)));
        readonly Color32 ink=new Color32(24,48,53,255), cream=new Color32(255,243,211,255),
            gold=new Color32(255,198,107,255), slate=new Color32(47,80,82,255);
        static readonly System.Collections.Generic.Dictionary<string,string> Details=new System.Collections.Generic.Dictionary<string,string>{
            ["Tom"]="Tom observe le reflet de la lanterne.",
            ["Lanterne"]="La mèche a disparu. Le courant l’a emportée.",
            ["Mina"]="La charpentière examine les planches du ponton.",
            ["Parcelle"]="Terrain libre pour un futur bâtiment.",
            ["Pause"]="La vallée"
        };

        RectTransform Box(Transform parent,string id,float x,float y,float w,float h,Color color,float anchor=0)
        {
            var r=new GameObject(id,typeof(RectTransform)).GetComponent<RectTransform>();
            r.SetParent(parent,false);
            r.anchorMin=r.anchorMax=new Vector2(.5f,anchor);
            r.anchoredPosition=new Vector2(x,y);
            r.sizeDelta=new Vector2(w,h);
            if(color.a>0)
            {
                bool rounded=id is "Stock" or "Pause" or "Life" or "Objectif" or "ToggleGoal" or "Navigation"
                    or "Village" or "Incarner" or "Carnet" or "Sac" or "FirstStep" or "MapMenu" or "Fiche"
                    or "Cartouche" or "Récit" or "ArrivalNext" or "ArrivalSkip" or "Action" or "Fermer" or "Alternative" or "AideMarche";
                Image image=rounded?r.gameObject.AddComponent<PaperPanel>():r.gameObject.AddComponent<Image>();
                image.color=color;
            }
            return r;
        }

        Text Label(RectTransform panel,string value,int size,Color color)
        {
            var r=Box(panel,"Texte",0,0,panel.sizeDelta.x-18,panel.sizeDelta.y-4,Color.clear,.5f);
            var t=r.gameObject.AddComponent<Text>();
            t.font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            t.alignment=TextAnchor.MiddleCenter;
            t.fontSize=size;
            t.color=color;
            t.text=value;
            t.raycastTarget=false;
            RegisterText(t,size);
            return t;
        }

        Image ButtonAt(Transform parent,string id,string caption,float x,float y,float width,
            UnityEngine.Events.UnityAction action,float anchor=0)
        {
            var r=Box(parent,id,x,y,width,144,slate,anchor);
            var btn=r.gameObject.AddComponent<Button>();
            btn.targetGraphic=r.GetComponent<Image>();
            btn.onClick.AddListener(action);
            Label(r,caption,42,cream);
            return r.GetComponent<Image>();
        }

        public void Setup(GameSession game)
        {
            session=game;
            ReadPreferences();
            new GameObject("Input",typeof(EventSystem),typeof(InputSystemUIInputModule));
            canvas=new GameObject("Rive",typeof(Canvas),typeof(CanvasScaler),typeof(GraphicRaycaster)).GetComponent<Canvas>();
            canvas.renderMode=RenderMode.ScreenSpaceOverlay;
            var scaler=canvas.GetComponent<CanvasScaler>();
            scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution=new Vector2(1080,1920);
            scaler.screenMatchMode=CanvasScaler.ScreenMatchMode.Expand;
            var field=Box(canvas.transform,"Z1",0,0,0,0,ink);
            field.anchorMin=Vector2.zero;
            field.anchorMax=Vector2.one;
            backdrop=field.GetComponent<Image>();
            backdrop.raycastTarget=false;
            requested=CanPreview && !UnityEngine.Application.isEditor && PlayerPrefs.GetInt("v01.rive",RiveApp?1:0)==1;
            var world=Box(field,"Paysage",0,0,0,0,Color.clear,.5f);
            world.anchorMin=Vector2.zero;
            world.anchorMax=Vector2.one;
            art=world.gameObject.AddComponent<ShoreArt>();
            art.View=this;
            art.raycastTarget=false;
            safe=Box(canvas.transform,"Zone sûre",0,0,0,0,Color.clear);
            Fit();
            var stock=Box(safe,"Stock",-249,-99,522,144,paper,1);
            for(int i=0;i<3;i++)
            {
                float x=(i-1)*174;
                var mark=Box(stock,"Ressource "+i,x-45,0,78,78,Color.clear,.5f).gameObject.AddComponent<ResourceMark>();
                mark.kind=i;
                mark.raycastTarget=false;
                counters[i]=Label(Box(stock,"Quantité",x+39,0,98,110,Color.clear,.5f),"",46,cream);
            }
            ButtonAt(safe,"Pause","",435,-99,144,()=>Show("Pause"),1).color=paper;
            hint=Label(Box(safe,"Objectif",-80,-274,854,166,paper,1),"Touchez Tom, le chat près de Nao.",40,gold);
            ButtonAt(safe,"ToggleGoal","▲",435,-274,144,ToggleGoal,1).color=paper;
            village=ButtonAt(safe,"Village","Village",-382,103,250,()=>Mode(true));
            incarnate=ButtonAt(safe,"Incarner","Incarner",-120,103,260,()=>Mode(false));
            ButtonAt(safe,"Carnet","Carnet",145,103,244,()=>Show("Carnet"));
            ButtonAt(safe,"Sac","Sac",393,103,228,()=>Show("Sac"));
            BuildMapMenu();
            BuildChrome();
            sheet=Box(safe,"Fiche",0,390,1032,780,ink);
            BuildDockTable();

            title=Label(Box(sheet,"Titre",0,704,990,110,Color.clear),"",55,gold);
            description=Label(Box(sheet,"Détails",0,474,972,322,Color.clear),"",40,cream);
            action=ButtonAt(sheet,"Action","",0,230,966,Confirm).GetComponent<Button>();
            actionLabel=action.GetComponentInChildren<Text>();
            action.image.color=gold;
            actionLabel.color=ink;
            ButtonAt(sheet,"Fermer","Fermer",0,76,760,()=>{
                if(session.CanArchive && currentSheet!="Archivage")
                {
                    ConfigureSheet("Archivage");
                    title.text="Nouvelle partie ?";
                }
                else if(session.CanArchive) Show("Sauvegarde");
                else if(session.Pending || session.Locked) Confirm();
                else Back();
            });
            sheet.gameObject.SetActive(false);
            BuildQuestUI();
            BuildPuzzleUI();
            BuildLifeUI();
            MakeScrollable(description);
            MakeScrollable(body);
            RestoreSession();
            if(UnityEngine.Application.identifier=="com.koffi.valleelanternes.testp06")
                gameObject.AddComponent<DeviceSample>();
        }

        bool nativeBack;
        volatile bool backRequested;
#if UNITY_ANDROID && !UNITY_EDITOR
        // Le rappel Android s'exécute sur le fil de l'interface du téléphone.
        sealed class BackCallback : AndroidJavaProxy
        {
            readonly ShoreView owner;
            public BackCallback(ShoreView view) : base("android.window.OnBackInvokedCallback") => owner=view;
            [UnityEngine.Scripting.Preserve]
            public void onBackInvoked() => owner.backRequested=true;
        }
        BackCallback callback;
        void RegisterBack(bool enable)
        {
            using var version=new AndroidJavaClass("android.os.Build$VERSION");
            if(version.GetStatic<int>("SDK_INT")<33) return;
            using var player=new AndroidJavaClass("com.unity3d.player.UnityPlayer");
            var activity=player.GetStatic<AndroidJavaObject>("currentActivity");
            callback ??= new BackCallback(this);
            activity.Call("runOnUiThread",new AndroidJavaRunnable(()=>{
                using var dispatcher=activity.Call<AndroidJavaObject>("getOnBackInvokedDispatcher");
                if(enable) dispatcher.Call("registerOnBackInvokedCallback",1000000,callback);
                else dispatcher.Call("unregisterOnBackInvokedCallback",callback);
                activity.Dispose();
            }));
            nativeBack=enable;
        }
#endif
        void OnEnable()
        {
            EnhancedTouchSupport.Enable();
#if UNITY_ANDROID && !UNITY_EDITOR
            RegisterBack(true);
#endif
        }
        void OnDisable()
        {
            CancelInput();
            EnhancedTouchSupport.Disable();
#if UNITY_ANDROID && !UNITY_EDITOR
            RegisterBack(false);
#endif
        }
        void Refresh() => art.SetVerticesDirty();
        float previewUntil,checkpointElapsed;
        bool following;
        public Vector2 Motion {get; private set;}
        public bool Moving=>Motion.sqrMagnitude>.0001f;
        public bool Running=>Motion.sqrMagnitude>=128*128-.1f;

        Vector2 Bound(Vector2 point)=>CameraRig.Bound(point,safe.rect.size,Scale,Story.Zones);
        void Recenter() { following=false; previewUntil=0; Center=Actor; Refresh(); }
        void Mode(bool overhead)
        {
            if(PanelOpen || gazing) return;
            if(session.Board!=null) { RequestExit(); return; }
            if(session.Round!=null) { AskLeave(overhead); return; }
            if(session.Locked || session.Pending) return;
            CancelInput();
            Village=overhead;
            CloseMap();
            sheet.gameObject.SetActive(false);
            Map.Path.Clear();
            steering=Vector2.zero;
            Actor=ProjectedPosition;
            village.color=Village?selectedPaper:paper;
            incarnate.color=Village?paper:selectedPaper;
            village.GetComponentInChildren<Text>().color=Village?gold:cream;
            incarnate.GetComponentInChildren<Text>().color=Village?cream:gold;
            hint.text=Objective;
            Recenter();
            SaveLocation();
        }

        void Show(string id)
        {
            CancelInput();
            CloseMap();
            if(PanelOpen && id!="Sauvegarde") return;
            if(id=="Sauvegarde") HidePanel();
            if(session.Round!=null || session.Board!=null) return;
            if(id=="Pause" && !session.Locked && !session.Pending) { PausePage(); return; }
            if(id=="Sora") session.MeetSora();
            if(id=="Stèle") session.ReadStone();
            if(id=="Yui") session.MeetYui();
            if(id=="Mina" && session.Discover("Mina")) id="Motif du ponton";
            if(id=="Lanterne" && !session.State.examined && !session.Locked && !session.Pending)
                session.Examine();
            if(session.Locked || session.Pending) id="Sauvegarde";
            sheet.gameObject.SetActive(true);
            title.text=id;
            description.text=Details.TryGetValue(id,out string info)?info:"Un repère de la rive.";
            ConfigureSheet(id);
            beamButton.gameObject.SetActive(id=="Ponton" && Story.lit && !Story.life.Has(3));
            Refresh();
        }
        public void Back()
        {
            if(Arriving){EndArrival();return;}
            if(mapMenu.gameObject.activeSelf) { CloseMap(); return; }
            if(gazing) { ExitGaze(); return; }
            if(PanelOpen) { HidePanel(); return; }
            if(session.Board!=null) { ClosePuzzle(); return; }
            if(session.Round!=null) { LeaveFishing(); return; }
            if(session.Locked || session.Pending) { Show("Sauvegarde"); return; }
            if(Open)
            {
                sheet.gameObject.SetActive(false);
                previewEnd=0;
                hint.text=Objective;
                if(preview && !Village)
                {
                    previewUntil=0;
                    following=true;
                }
                if(currentSheet=="Lanterne" || currentSheet=="Mina" || currentSheet=="Mèche"
                    || currentSheet=="Souvenir" || currentSheet=="Haku") hint.text=Objective;
                preview=false;
                Refresh();
            }
            else Show("Pause");
        }
        public void Drag(Vector2 delta)
        {
            if(!Village||Open) return;
            var c=Center-delta/Projection.ProjectionScale;
            previewUntil=0;
            Center=Bound(c);
            Refresh();
        }
        public void Zoom(float scale)
        {
            if(Open) return;
            Scale=Mathf.Clamp(scale,.75f,1.6f);
            Center=Bound(Center);
            zoomDue=Time.unscaledTime+.4f;
            Refresh();
        }
        public void Visit(Point cell)
        {
            if(Open) return;
            selectedCell=cell;
            if(Shore.Zone(cell)>Story.Zones)
            {
                hint.text=Map.Plan(cell);
                Refresh();
                return;
            }
            int building=Shore.Building(cell);
            int plot=Shore.Slot(cell);
            if(plot>=0) cell=Shore.Plot(plot);
            var anchor=Shore.Anchor(building);
            if(building!=0) cell=anchor;
            Map.Sites.TryGetValue(cell,out string site);
            if(Village)
            {
                if(site!=null && !SideInteraction(site)) Show(site);
                return;
            }
            if(site==null) return;
            if(!Map.InReach(cell))
            {
                hint.text="Approchez-vous · "+Objective;
                return;
            }
            Steer(Vector2.zero);
            hint.text=site=="Tom"?Details["Tom"]:site+" · Vous êtes arrivé.";
            if(site!="Tom" && !SideInteraction(site)) Show(site);
        }

        public void Steer(Vector2 offsetDp)
        {
            var speed=Shore.Velocity(offsetDp.x,offsetDp.y);
            var next=new Vector2((float)speed.u,(float)speed.v);
            bool stopped=next==Vector2.zero && steering!=Vector2.zero;
            steering=next;
            if(stopped)
            {
                Motion=Vector2.zero;
                checkpointElapsed=0;
                SaveLocation();
                Refresh();
            }
        }

        public void Advance(float dt)
        {
            if(Open||Village||suspended||unfocused||dt<=0) return;
            if(steering!=Vector2.zero)
            {
                if(previewUntil>0) hint.text=Objective;
                previewUntil=0;
                following=true;
                var previous=Actor;
                Map.Move(steering.x,steering.y,dt);
                Actor=ProjectedPosition;
                bool wasMoving=Moving;
                Motion=(Actor-previous)/dt;
                if(Moving) checkpointElapsed+=dt;
                if(checkpointElapsed>=3 || wasMoving&&!Moving)
                {
                    checkpointElapsed=0;
                    SaveLocation();
                }
                if(Moving||wasMoving) Refresh();
            }
            if(previewUntil>0 && Time.unscaledTime>=previewUntil)
            {
                previewUntil=0;
                following=true;
                hint.text=Objective;
            }
            if(!following) return;
            Center=Bound(CameraRig.Follow(Center,Actor,dt));
            if((Center-Actor).sqrMagnitude<.01f) Recenter();
            else Refresh();
        }

        void TapWorld(Vector2 p)
        {
            if(sceneId==4 && stage<3)
            {
                var localTap=(p-new Vector2(Screen.width,Screen.height)*.5f)/canvas.scaleFactor/Scale;
                for(int j=0;j<3;j++)
                {
                    if(Vector2.Distance(localTap,new Vector2(j*158-158,j==1?211:83))>70) continue;
                    LightFirefly(j);
                    return;
                }
            }
            if(Open) return;
            var grid=ScreenToGrid(p);
            var local=new Vector2(64*(grid.x-grid.y),-32*(grid.x+grid.y));
            if(ShowFirstTarget)
            {
                var offset=local-Project(FirstTarget);
                if(Mathf.Abs(offset.x)<38 && offset.y>=62 && offset.y<=187)
                {
                    Visit(FirstTarget);
                    return;
                }
            }
            var cell=Shore.Cell(local.x,local.y);
            if(Vector2.Distance(local,Project((15,8))+Vector2.up*45)<43) cell=(16,8);
            if(Vector2.Distance(local,Project((24,15))+Vector2.up*45)<43) cell=(24,16);
            float nearest=44;
            foreach(var entry in Map.Sites)
            {
                if(!Shore.Inside(entry.Key,Map.Zones)) continue;
                var d=Vector2.Distance(local,Project(entry.Key)+Vector2.up*24);
                if(d<nearest) { nearest=d; cell=entry.Key; }
            }
            Visit(cell);
        }

        void Update()
        {
            if(!canvas) return;
            PassTime(Time.deltaTime);
            MixSoundscape(Time.unscaledDeltaTime);
            PollFile();
            if(gazing)
            {
                bool contact=FingerTouch.activeTouches.Count>0 ||
                    Mouse.current!=null && Mouse.current.leftButton.isPressed;
                if(!contact) gazeReady=true;
                if(backRequested || Keyboard.current!=null && Keyboard.current.escapeKey.wasPressedThisFrame ||
                    gazeReady && contact)
                {
                    backRequested=false;
                    ExitGaze();
                }
                return;
            }
            TickFishing(Time.unscaledDeltaTime);
            AnimateRegions();
            if(zoomDue>0 && Time.unscaledTime>=zoomDue && !Open) SaveLocation();
            Fit();
            UpdateHelp();
            if(backRequested||(!nativeBack && Keyboard.current!=null && Keyboard.current.escapeKey.wasPressedThisFrame))
            {
                backRequested=false;
                if(session.Round!=null && !quitPrompt) AskLeave(null);
                else Back();
            }
            ReadContacts();
            Advance(Time.deltaTime);
            if(!Open) art.AnimateActor();
        }
    }
}

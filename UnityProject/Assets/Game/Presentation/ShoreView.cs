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
        public bool Open => sheet!=null && (sheet.gameObject.activeSelf || PanelOpen || gazing);
        public string Message => hint.text;
        public bool Village { get; private set; }
        public Vector2 Center { get; private set; }
        public Vector2 Actor { get; private set; }
        public static Vector2 Project((int x,int y) p) => new Vector2(64*(p.x-p.y),-32*(p.x+p.y));

        Canvas canvas;
        RectTransform safe,sheet;
        Text hint,title,description,increment;
        Image village,incarnate;
        ShoreArt art;
        ICounter counter;
        float progress;
        string pending;
        readonly Color32 ink=new Color32(24,48,53,255), cream=new Color32(255,243,211,255),
            gold=new Color32(255,198,107,255), slate=new Color32(47,80,82,255);
        static readonly System.Collections.Generic.Dictionary<string,string> Details=new System.Collections.Generic.Dictionary<string,string>{
            ["Tom"]="Tom observe le reflet de la lanterne.",
            ["Lanterne"]="La mèche a disparu. Le courant l’a emportée.",
            ["Mina"]="La charpentière examine les planches du ponton.",
            ["Parcelle"]="Terrain libre pour un futur bâtiment.",
            ["Pause"]="La rive   /   Prototype 02"
        };

        RectTransform Box(Transform parent,string id,float x,float y,float w,float h,Color color,float anchor=0)
        {
            var r=new GameObject(id,typeof(RectTransform)).GetComponent<RectTransform>();
            r.SetParent(parent,false);
            r.anchorMin=r.anchorMax=new Vector2(.5f,anchor);
            r.anchoredPosition=new Vector2(x,y);
            r.sizeDelta=new Vector2(w,h);
            if(color.a>0) r.gameObject.AddComponent<Image>().color=color;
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

        public void Setup(ICounter storage,GameSession game)
        {
            session=game;
            counter=storage;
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
            field.GetComponent<Image>().raycastTarget=false;
            var world=Box(field,"Paysage",0,0,0,0,Color.clear,.5f);
            world.anchorMin=Vector2.zero;
            world.anchorMax=Vector2.one;
            art=world.gameObject.AddComponent<ShoreArt>();
            art.View=this;
            art.raycastTarget=false;
            safe=Box(canvas.transform,"Zone sûre",0,0,0,0,Color.clear);
            Fit();
            stockLabel=Label(Box(safe,"Stock",-110,-99,792,144,ink,1),"",40,cream);
            ButtonAt(safe,"Pause","Pause",398,-99,218,()=>Show("Pause"),1);
            hint=Label(Box(safe,"Objectif",0,-251,1014,134,ink,1),"Touchez Tom, le chat près de Nao.",40,gold);
            village=ButtonAt(safe,"Village","Village",-382,103,250,()=>Mode(true));
            incarnate=ButtonAt(safe,"Incarner","Incarner",-120,103,260,()=>Mode(false));
            ButtonAt(safe,"Carnet","Carnet",145,103,244,()=>Show("Carnet"));
            ButtonAt(safe,"Sac","Sac",393,103,228,()=>Show("Sac"));
            ButtonAt(safe,"Recentrer","Recentrer",-336,266,342,Recenter);
            ButtonAt(safe,"Guide","Où aller ?",0,266,304,Guide);
            ButtonAt(safe,"Moins","−",248,266,160,()=>Zoom(Scale-.15f));
            ButtonAt(safe,"Plus","+",427,266,160,()=>Zoom(Scale+.15f));
            sheet=Box(safe,"Fiche",0,390,1050,780,ink);
            title=Label(Box(sheet,"Titre",0,704,990,110,Color.clear),"",55,gold);
            description=Label(Box(sheet,"Détails",0,474,972,322,Color.clear),"",40,cream);
            var count=ButtonAt(sheet,"Increment","",0,230,760,()=>{
                counter.Increment();
                increment.text="Compteur : "+counter.Value;
            });
            increment=count.GetComponentInChildren<Text>();
            filesButton=ButtonAt(sheet,"Files","Sauvegarde",0,862,820,()=>FilesPage("Transférer la partie avec un fichier JSON."));
            filesButton.gameObject.SetActive(false);
            action=ButtonAt(sheet,"Action","",0,230,966,Confirm).GetComponent<Button>();
            actionLabel=action.GetComponentInChildren<Text>();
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
            RestoreSession();
        }

        void Fit()
        {
            var area=Screen.safeArea;
            safe.anchorMin=new Vector2(0,area.yMin/Screen.height);
            safe.anchorMax=new Vector2(1,area.yMax/Screen.height);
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
            EnhancedTouchSupport.Disable();
#if UNITY_ANDROID && !UNITY_EDITOR
            RegisterBack(false);
#endif
        }
        void Refresh() => art.SetVerticesDirty();
        void Recenter() { Center=Actor; Refresh(); }
        void Mode(bool overhead)
        {
            if(PanelOpen || gazing) return;
            if(session.Board!=null) { RequestExit(); return; }
            if(session.Round!=null) { AskLeave(overhead); return; }
            if(session.Locked || session.Pending) return;
            Village=overhead;
            sheet.gameObject.SetActive(false);
            Map.Path.Clear();
            pending=null;
            progress=0;
            Actor=Project(Map.Position);
            village.color=Village?gold:slate;
            incarnate.color=Village?slate:gold;
            village.GetComponentInChildren<Text>().color=Village?ink:cream;
            incarnate.GetComponentInChildren<Text>().color=Village?cream:ink;
            hint.text=Objective;
            Recenter();
            SaveLocation();
        }

        void Show(string id)
        {
            if(PanelOpen && id!="Sauvegarde") return;
            if(id=="Sauvegarde") HidePanel();
            if(session.Round!=null || session.Board!=null) return;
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
            increment.transform.parent.gameObject.SetActive(id=="Pause");
            filesButton.gameObject.SetActive(id=="Pause");
            increment.text="Compteur : "+counter.Value;
            ConfigureSheet(id);
            beamButton.gameObject.SetActive(id=="Ponton" && Story.lit && !Story.life.Has(3));
            Refresh();
        }
        public void Back()
        {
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
                if(preview && !Village) Recenter();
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
            var c=Center-delta/Scale;
            Center=new Vector2(Mathf.Clamp(c.x,-960,Lit?1984:960),Mathf.Clamp(c.y,-960-512*(Story.Zones-1),0));
            Refresh();
        }
        public void Zoom(float scale)
        {
            if(Open) return;
            Scale=Mathf.Clamp(scale,.75f,1.6f);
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
                pending=null;
                Actor=Project(Map.Position);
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
            progress=0;
            Actor=Project(Map.Position);
            var approach=site!=null && building==0;
            var error=plot>=0?Map.Plan((Shore.Plot(plot).x,4)):
                Map.Plan(building==0?cell:(anchor.x,anchor.y+2),approach);
            pending=error==""?site:null;
            hint.text=error!=""?error:site==null?"En chemin…":"En route vers "+site;
            if(Map.Path.Count==0) Arrive();
            Recenter();
        }
        void Arrive()
        {
            SaveLocation();
            if(pending!=null)
            {
                hint.text=pending=="Tom"?Details["Tom"]:pending+" · Vous êtes arrivé.";
                if(pending!="Tom" && !SideInteraction(pending)) Show(pending);
            }
            else if(hint.text=="En chemin…") hint.text="Touchez un autre point de la rive.";
            pending=null;
        }
        public void Advance(float dt)
        {
            if(Open||Map.Path.Count==0) return;
            progress+=dt*4;
            while(progress>=1 && Map.Path.Count>0) { Map.Step(); progress--; }
            Actor=Project(Map.Position);
            if(Map.Path.Count>0) Actor=Vector2.Lerp(Actor,Project(Map.Path.Peek()),progress);
            else Arrive();
            Recenter();
        }

        Vector2 start,last;
        float gap;
        bool held,dragging,blocked,multi;
        bool OverHud(Vector2 p)
        {
            if(Open) return true;
            var hits=new System.Collections.Generic.List<RaycastResult>();
            EventSystem.current.RaycastAll(new PointerEventData(EventSystem.current){position=p},hits);
            return hits.Count>0;
        }
        void Begin(Vector2 p)
        {
            held=true;
            dragging=false;
            blocked=OverHud(p);
            last=start=p;
        }
        void Move(Vector2 p,bool end)
        {
            if(!held) return;
            float dp=Screen.dpi>0?Screen.dpi/160f:canvas.scaleFactor*3;
            if(Vector2.Distance(p,start)>10*dp) dragging=true;
            if(!blocked&&!multi&&dragging) Drag((p-last)/canvas.scaleFactor);
            last=p;
            if(!end) return;
            held=false;
            if(!multi && !dragging && sceneId==4 && stage<3)
            {
                var localTap=(p-new Vector2(Screen.width,Screen.height)*.5f)/canvas.scaleFactor/Scale;
                for(int j=0;j<3;j++)
                {
                    if(Vector2.Distance(localTap,new Vector2(j*158-158,j==1?211:83))>70) continue;
                    LightFirefly(j);
                    return;
                }
            }
            if(blocked||multi||dragging||OverHud(p)) return;
            var local=(p-new Vector2(Screen.width,Screen.height)*.5f)/canvas.scaleFactor/Scale+Center;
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
            PollFile();
            if(!Open) art.AnimateActor();
            if(gazing)
            {
                if(backRequested || FingerTouch.activeTouches.Count>0 || Mouse.current!=null && Mouse.current.leftButton.wasPressedThisFrame)
                { backRequested=false; ExitGaze(); }
                return;
            }
            TickFishing(Time.unscaledDeltaTime);
            AnimateRegions();
            if(zoomDue>0 && Time.unscaledTime>=zoomDue && !Open) SaveLocation();
            Fit();
            if(backRequested||(!nativeBack && Keyboard.current!=null && Keyboard.current.escapeKey.wasPressedThisFrame))
            {
                backRequested=false;
                if(session.Round!=null && !quitPrompt) AskLeave(null);
                else Back();
            }
            var touches=FingerTouch.activeTouches;
            if(touches.Count>=2)
            {
                var a=touches[0].screenPosition;
                var b=touches[1].screenPosition;
                float distance=Vector2.Distance(a,b);
                if(!multi) blocked=OverHud(a)||OverHud(b);
                if(multi&&!blocked&&gap>1) Zoom(Scale*distance/gap);
                multi=true;
                held=false;
                gap=distance;
            }
            else if(touches.Count==1)
            {
                var touch=touches[0];
                if(!multi && touch.began) Begin(touch.screenPosition);
                if(touch.phase==UnityEngine.InputSystem.TouchPhase.Canceled) held=false;
                else Move(touch.screenPosition,touch.ended);
            }
            else
            {
                multi=false;
                var mouse=Mouse.current;
                if(mouse!=null)
                {
                    if(mouse.leftButton.wasPressedThisFrame) Begin(mouse.position.ReadValue());
                    Move(mouse.position.ReadValue(),mouse.leftButton.wasReleasedThisFrame);
                }
            }
            Advance(Time.deltaTime);
        }
    }
}

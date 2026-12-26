using UnityEngine;
using UnityEngine.UI;
using Valley.Domain;

namespace Valley.Presentation
{
    public interface IWorldProjection
    {
        Vector2 ScreenToGrid(Vector2 screen);
        float ProjectionScale { get; }
    }
    public interface IWorldRenderer
    {
        void SetVisible(bool visible);
    }

    public sealed partial class ShoreArt : IWorldRenderer,IWorldProjection
    {
        public void SetVisible(bool visible) { enabled=visible; }
        public float ProjectionScale=>View.Scale;
        public Vector2 ScreenToGrid(Vector2 screen)
        {
            var p=(screen-new Vector2(Screen.width,Screen.height)*.5f)/canvas.scaleFactor/View.Scale+View.Center;
            return ShoreView.Grid(p);
        }
    }

    public sealed partial class ShoreView
    {
        World3DRenderer rive;
        Image backdrop;
        bool requested,low,matched;
        bool RiveApp=>UnityEngine.Application.identifier=="com.koffi.valleelanternes.rive3d";
        bool CanPreview=>UnityEngine.Application.isEditor || RiveApp ||
            UnityEngine.Application.identifier=="com.koffi.valleelanternes.testp06";
        bool InPreview=>rive && rive.gameObject.activeSelf;
        IWorldProjection Projection=>InPreview?(IWorldProjection)rive:art;
        internal static Vector2 Grid(Vector2 point)=>new Vector2(point.x/128-point.y/64,-point.x/128-point.y/64);
        Vector2 ScreenToGrid(Vector2 p)=>Projection.ScreenToGrid(p);
        void PreviewMenu()
        {
            if(!CanPreview) return;
            Choice("Rive3D",requested?"Rive · 2,5D":"Rive · 3D",()=>{
                requested=!requested;
                if(!UnityEngine.Application.isEditor) PlayerPrefs.SetInt("v01.rive",requested?1:0);
                HidePanel(); UpdateRive();
            });
            if(!requested) return;
            Choice("RiveSettings","Vue et détails",PreviewSettings);
        }
        void PreviewSettings()
        {
            Page("Vue de la Rive",matched?"Même échelle que la vue 2,5D.":"Caméra proche en Incarnation, large en Village.");
            Choice("RiveMatch",matched?"Vue immersive":"Comparer à la 2,5D",()=>{matched=!matched;HidePanel();});
            Choice("RiveLow",low?"Détails élevés":"Détails réduits",()=>{low=!low;HidePanel();});
            Choice("ReturnPause","Retour à la pause",PausePage);
        }
        void LateUpdate()
        {
            if(canvas && (requested || InPreview)) UpdateRive();
        }
        void UpdateRive()
        {
            var center=Grid(Center);
            bool show=requested && SceneId==0 && Ghost<0 && center.x<15.5f && center.y<15.5f &&
                Shore.Zone(Map.Position)==1;
            if(show && !rive)
            {
                var root=new GameObject("Rive V01");
                root.transform.SetParent(transform,false);
                rive=root.AddComponent<World3DRenderer>();
                rive.Build(Map.Sites);
            }
            if(art.enabled==show)
            {
                art.SetVisible(!show);
                backdrop.enabled=!show;
                if(rive) rive.SetVisible(show);
                if(!show) Refresh();
            }
            if(!show) return;
            var goal=Lit?NextGoal().cell:FirstTarget;
            rive.Present(new RiveFrame{
                actor=Grid(Actor),center=center,goal=new Vector2(goal.Item1,goal.Item2),
                scale=Scale,canvasScale=canvas.scaleFactor,village=Village,low=low,matched=matched,
                phase=LocalLight,lit=Lit,wet=Story.l2&&!Festival,calm=Story.calm,move=Motion,follow=!Open && previewUntil<=0,
                guide=!Open && (ShowFirstTarget || Lit),built=DockBuilt||DockPreview,preview=DockPreview&&!DockBuilt,paused=Open||suspended||unfocused,
                upgraded=Life.Upgraded(1),showRibbon=!Life.Has(0),plots=(Life.plots[0],Life.plots[1],Life.plots[2])
            });
        }
    }

    internal struct RiveFrame
    {
        public Vector2 actor,center,goal,move;
        public bool village,low,matched,lit,wet,calm,guide,built,upgraded,showRibbon,follow,preview,paused;
        public float scale,canvasScale;
        public int phase;
        public (int a,int b,int c) plots;
    }
}

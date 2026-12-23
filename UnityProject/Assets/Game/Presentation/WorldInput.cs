using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using Valley.Domain;
using Contact=UnityEngine.InputSystem.EnhancedTouch.Touch;

namespace Valley.Presentation
{
    public sealed partial class ShoreView
    {
        enum Gesture { Idle, WorldPending, WorldMove, VillagePan, HudOwned, Pinch, SuppressedUntilAllReleased }
        Gesture gesture;
        int owner,partner;
        Vector2 start,last;
        float gap;
        bool unfocused;
        readonly System.Collections.Generic.List<RaycastResult> hits=new System.Collections.Generic.List<RaycastResult>();
        bool OverHud(Vector2 p)
        {
            if(Open && !(sceneId==4 && stage<3)) return true;
            var system=EventSystem.current;
            if(!system) return true;
            system.RaycastAll(new PointerEventData(system){position=p},hits);
            return hits.Count>0;
        }
        void CancelInput()
        {
            gesture=Gesture.SuppressedUntilAllReleased;
            Steer(Vector2.zero);
        }
        void OnApplicationFocus(bool focused)
        {
            unfocused=!focused;
            if(music) music.mute=!focused || !tracks;
            if(effects) effects.mute=!focused || !sounds;
            if(!focused) CancelInput();
        }
        void Single(int id,Vector2 p,bool begin,bool end)
        {
            if(begin && gesture==Gesture.Idle)
            {
                owner=id;
                start=last=p;
                gesture=OverHud(p)?Gesture.HudOwned:Gesture.WorldPending;
            }
            if(gesture==Gesture.Idle || gesture==Gesture.SuppressedUntilAllReleased) return;
            if(owner!=id || gesture==Gesture.Pinch) { CancelInput(); return; }
            if(gesture==Gesture.HudOwned) return;
            var delta=(p-start)/Shore.PixelsPerDp(Screen.dpi);
            if(delta.magnitude>Shore.Dead)
                gesture=Village?Gesture.VillagePan:Gesture.WorldMove;
            if(end)
            {
                bool tap=gesture==Gesture.WorldPending && !OverHud(p);
                CancelInput();
                if(tap) TapWorld(p);
                return;
            }
            if(!Open && gesture==Gesture.WorldMove) Steer(delta);
            if(!Open && gesture==Gesture.VillagePan) Drag((p-last)/canvas.scaleFactor);
            last=p;
        }
        void Pinch(Contact a,Contact b)
        {
            Steer(Vector2.zero);
            if(Open || a.ended || b.ended || gesture==Gesture.HudOwned ||
               gesture==Gesture.SuppressedUntilAllReleased) { CancelInput(); return; }
            float distance=Vector2.Distance(a.screenPosition,b.screenPosition);
            if(gesture==Gesture.Pinch)
            {
                if(!((owner==a.touchId && partner==b.touchId)||(owner==b.touchId && partner==a.touchId)))
                { CancelInput(); return; }
                if(gap>1) Zoom(Scale*distance/gap);
            }
            else
            {
                if(gesture!=Gesture.Idle && owner!=a.touchId && owner!=b.touchId ||
                   OverHud(a.startScreenPosition)||OverHud(b.startScreenPosition))
                { CancelInput(); return; }
                owner=a.touchId;
                partner=b.touchId;
                gesture=Gesture.Pinch;
            }
            gap=distance;
        }
        void ReadContacts()
        {
            if(suspended||unfocused) { CancelInput(); return; }
            var touches=Contact.activeTouches;
            if(touches.Count>2) { CancelInput(); return; }
            if(touches.Count==2) { Pinch(touches[0],touches[1]); return; }
            if(touches.Count==1)
            {
                var t=touches[0];
                if(t.phase==UnityEngine.InputSystem.TouchPhase.Canceled) CancelInput();
                else Single(t.touchId,t.screenPosition,t.began,t.ended);
                return;
            }
            var mouse=Mouse.current;
            if(mouse!=null && (mouse.leftButton.isPressed||mouse.leftButton.wasReleasedThisFrame))
            {
                Single(-1,mouse.position.ReadValue(),mouse.leftButton.wasPressedThisFrame,mouse.leftButton.wasReleasedThisFrame);
                return;
            }
            if(gesture!=Gesture.Idle) { Steer(Vector2.zero); gesture=Gesture.Idle; }
        }
    }
}

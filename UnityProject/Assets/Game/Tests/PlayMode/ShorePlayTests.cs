using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Valley.Presentation;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using Phase = UnityEngine.InputSystem.TouchPhase;

public class ShorePlayTests : IsolatedProfile
{
    [UnityTest]
    public IEnumerator PinchDoesNotMoveNao()
    {
        yield return SceneManager.LoadSceneAsync("World");
        yield return null;
        var view=Object.FindFirstObjectByType<ShoreView>();
        var settings=InputSystem.settings;
        var background=settings.backgroundBehavior;
        settings.backgroundBehavior=InputSettings.BackgroundBehavior.IgnoreFocus;
#if UNITY_EDITOR
        var routing=settings.editorInputBehaviorInPlayMode;
        settings.editorInputBehaviorInPlayMode=InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
#endif
        var screen=InputSystem.AddDevice<Touchscreen>();
        void Send(int id,float x,Phase phase) =>
            InputSystem.QueueStateEvent(screen,new TouchState {
                touchId=id,position=new Vector2(Screen.width*x,Screen.height*.5f),phase=phase
            });
        try
        {
            float initial=view.Scale;
            Send(1,.38f,Phase.Began);
            Send(2,.62f,Phase.Began);
            yield return null;
            yield return null;
            var touches=UnityEngine.InputSystem.EnhancedTouch.Touch.activeTouches;
            Assert.AreEqual(2,touches.Count,"Contacts détectés en PlayMode");
            var distance=Vector2.Distance(touches[0].screenPosition,touches[1].screenPosition);
            Send(1,.26f,Phase.Moved);
            Send(2,.74f,Phase.Moved);
            yield return null;
            yield return null;
            touches=UnityEngine.InputSystem.EnhancedTouch.Touch.activeTouches;
            Assert.Greater(Vector2.Distance(touches[0].screenPosition,touches[1].screenPosition),distance,"Écart des contacts");
            Send(1,.26f,Phase.Ended);
            yield return null;
            Send(2,.74f,Phase.Ended);
            yield return null;
            Assert.Greater(view.Scale,initial,$"Écran {Screen.width} × {Screen.height}");
            Assert.IsEmpty(view.Map.Path);
            Assert.AreEqual((6,8),view.Map.Position);
            yield return null;
            Send(3,.5f,Phase.Began);
            yield return null;
            Send(3,.78f,Phase.Moved);
            yield return null;
            yield return null;
            view.Advance(.1f);
            Assert.AreNotEqual(ShoreView.Project((6,8)),view.Actor);
            Send(4,.3f,Phase.Began);
            yield return null;
            yield return null;
            var paused=view.Actor;
            view.Advance(.2f);
            Assert.AreEqual(paused,view.Actor,"Deux doigts doivent interrompre la marche");
            Send(5,.4f,Phase.Began);
            yield return null;
            Send(3,.78f,Phase.Ended);
            Send(4,.3f,Phase.Ended);
            yield return null;
            Send(5,.67f,Phase.Moved);
            yield return null;
            Send(5,.67f,Phase.Ended);
            yield return null;
            Assert.AreEqual(paused,view.Actor);
            Assert.False(view.Open);
            yield return null;
            Send(6,.5f,Phase.Began);
            yield return null;
            Send(6,.3f,Phase.Moved);
            yield return null;
            view.SendMessage("OnApplicationFocus",false,SendMessageOptions.DontRequireReceiver);
            paused=view.Actor;
            view.Advance(.2f);
            Assert.AreEqual(paused,view.Actor);
            view.SendMessage("OnApplicationFocus",true,SendMessageOptions.DontRequireReceiver);
            Send(6,.3f,Phase.Ended);
            yield return null;
        }
        finally
        {
            InputSystem.RemoveDevice(screen);
            settings.backgroundBehavior=background;
#if UNITY_EDITOR
            settings.editorInputBehaviorInPlayMode=routing;
#endif
        }
    }

    [UnityTest]
    public IEnumerator Controls()
    {
        yield return SceneManager.LoadSceneAsync("World");
        yield return null;
        var view=Object.FindFirstObjectByType<ShoreView>();
        void Click(string id) => GameObject.Find(id).GetComponent<Button>().onClick.Invoke();
        view.Visit((7,8));
        Assert.That(view.Message,Does.Contain("Tom"));
        view.Visit((1,8));
        for(int i=0;i<6;i++) view.Advance(0.3f);
        Assert.AreEqual((6,8),view.Map.Position,"Un tap au sol ne déplace plus Nao");
        view.Visit((12,8));
        Assert.That(view.Message,Does.Contain("Approchez-vous"));
        Assert.False(view.Open);
        view.Visit((7,8));
        view.Advance(0.3f);
        view.Steer(new Vector2(-64,32));
        view.Advance(1);
        var midway=view.Actor;
        view.Advance(1);
        Assert.AreNotEqual(midway,view.Actor);
        view.Steer(Vector2.zero);
        var stopped=view.Actor;
        view.Advance(.3f);
        Assert.AreEqual(stopped,view.Actor);
        var reached=view.Map.Position;
        Assert.IsEmpty(view.Map.Path);
        Click("Village");
        Click("Incarner");
        Assert.IsEmpty(view.Map.Path);
        Assert.AreEqual(reached,view.Map.Position);
        Assert.AreEqual(1,Object.FindObjectsByType<ShoreView>(FindObjectsSortMode.None).Length);
        Click("Village");
        view.Drag(new Vector2(90,30));
        view.Zoom(2);
        Assert.AreEqual(1.6f,view.Scale);
        view.Visit((12,8));
        Assert.True(view.Open);
        view.Visit((4,1));
        view.Back();
        Assert.False(view.Open);
        Assert.AreEqual(reached,view.Map.Position);
        Click("Incarner");
        view.Visit((16,8));
        Assert.That(view.Message,Does.Contain("lanterne"));
        view.Map.Blocked.UnionWith(new[]{(1,0),(0,1)});
        view.Visit((0,0));
        Assert.IsNotEmpty(view.Map.Plan((0,0)));
        Assert.AreEqual(reached,view.Map.Position);
    }
}

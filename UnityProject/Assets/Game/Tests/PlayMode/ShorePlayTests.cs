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
    [TestCase(1080,1920)]
    [TestCase(1080,2340)]
    [TestCase(1080,2400)]
    public void FollowIsStable(int width,int height)
    {
        var size=new Vector2(width,height);
        var center=CameraRig.Bound(new Vector2(9000,-9000),size,1,1);
        Assert.AreEqual(new Vector2(1216,-1216),center);
        var p=center;
        for(int i=0;i<6;i++) p=CameraRig.Follow(p,Vector2.zero,.02f);
        Assert.Less(Vector2.Distance(p,CameraRig.Follow(center,Vector2.zero,.12f)),.001f);
    }

    [UnityTest] public IEnumerator CompareRive()
    {
        yield return SceneManager.LoadSceneAsync("World");
        yield return null;
        var view=Object.FindFirstObjectByType<ShoreView>();
        void Click(string id)
        {
            var go=GameObject.Find(id);
            Assert.NotNull(go,id);
            go.GetComponent<Button>().onClick.Invoke();
        }
        var initial=view.Actor;
        Click("Pause"); Click("Rive3D");
        yield return null;
        yield return null;
        var rig=GameObject.Find("Caméra Rive");
        Assert.NotNull(rig);
        var camera=rig.GetComponent<Camera>();
        Assert.True(camera.orthographic);
        if(System.Environment.GetEnvironmentVariable("VALLEE_RIVE_CAPTURE")=="1")
        {
            var frame=new RenderTexture(1080,2400,24);
            var image=new Texture2D(1080,2400,TextureFormat.RGB24,false);
            var previous=RenderTexture.active;
            try
            {
                camera.targetTexture=frame;
                camera.Render();
                RenderTexture.active=frame;
                image.ReadPixels(new Rect(0,0,1080,2400),0,0);
                System.IO.File.WriteAllBytes(System.IO.Path.Combine(UnityEngine.Application.dataPath,
                    "..","..","Artifacts","V01-Relief-Editor.rgb"),image.GetRawTextureData());
            }
            finally
            {
                RenderTexture.active=previous;
                camera.targetTexture=null;
                frame.Release();
                Object.Destroy(frame);
                Object.Destroy(image);
            }
        }
        foreach(string name in new[]{"Nao","Mina","Tom"})
        {
            var figure=GameObject.Find(name);
            Assert.NotNull(figure,name);
            var mesh=figure.GetComponent<MeshFilter>().sharedMesh;
            Assert.Greater(mesh.vertexCount,100,name);
            Assert.Greater(mesh.bounds.size.z,.2f,name);
        }
        foreach(var path in new[]{"Nao/Visage/Regard","Mina/Visage/Regard","Tom/Regard"})
        {
            var eyes=GameObject.Find(path);
            Assert.IsNotNull(eyes,path);
            Assert.Greater(eyes.GetComponent<MeshFilter>().sharedMesh.bounds.size.x,.15f);
        }
        var foot=GameObject.Find("Nao/Pas gauche").transform;
        var rest=foot.localRotation;
        view.Steer(new Vector2(60,0));
        view.Advance(.09f);
        yield return null;
        yield return null;
        Assert.Greater(Quaternion.Angle(rest,foot.localRotation),.001f);
        view.Steer(Vector2.zero);
        var stopped=view.Actor;
        yield return null;
        yield return null;
        Assert.AreEqual(stopped,view.Actor);
        Assert.Less(Quaternion.Angle(rest,foot.localRotation),.01f);
        initial=stopped;
        var origin=camera.WorldToScreenPoint(new Vector3(6,0,-8));
        var east=camera.WorldToScreenPoint(new Vector3(7,0,-8))-origin;
        var south=camera.WorldToScreenPoint(new Vector3(6,0,-9))-origin;
        Assert.Greater(east.x,0); Assert.Less(south.x,0);
        Assert.Less(east.y,0); Assert.Less(south.y,0);
        Assert.AreEqual(2,Mathf.Abs(east.x/east.y),.001f);
        Click("Pause"); Click("RiveSettings"); Click("RiveMatch");
        Click("Pause"); Click("RiveSettings"); Click("RiveLow");
        foreach(float zoom in new[]{.75f,1.25f,1.6f})
        {
            view.Zoom(zoom);
            yield return null;
            yield return null;
            for(int i=0;i<16;i++)
            for(int j=0;j<16;j++)
            {
                var point=camera.WorldToScreenPoint(new Vector3(i,0,-j));
                var cell=(Vector2)typeof(ShoreView).GetMethod("ScreenToGrid",
                    System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic)
                    .Invoke(view,new object[]{(Vector2)point});
                Assert.Less((cell-new Vector2(i,j)).magnitude,.002f);
            }
        }
        for(int i=0;i<10;i++) { Click(i%2==0?"Village":"Incarner"); yield return null; }
        Assert.AreEqual(initial,view.Actor);
        Assert.False(view.Village);
        Click("Pause"); Click("Rive3D");
        yield return null;
        Assert.False(camera && camera.isActiveAndEnabled);
        Assert.AreEqual(initial,view.Actor);
        Click("Pause"); Click("Rive3D");
        for(int i=0;i<20;i++)
        {
            var dir=new Vector2(Mathf.Cos(i*Mathf.PI/4),Mathf.Sin(i*Mathf.PI/4));
            view.Steer(dir*64);
            view.Advance(.08f);
            view.Steer(Vector2.zero);
            var stop=view.Actor;
            view.Advance(.25f);
            Assert.AreEqual(stop,view.Actor);
            Assert.False(view.Open);
        }
    }

    [UnityTest] public IEnumerator FollowAndResume()
    {
        yield return SceneManager.LoadSceneAsync("World");
        yield return null;
        var v=Object.FindFirstObjectByType<ShoreView>();
        void Click(string id)=>GameObject.Find(id).GetComponent<Button>().onClick.Invoke();
        var initial=v.Actor;
        v.Steer(new Vector2(65,0));
        v.Advance(.08f);
        Assert.True(v.Running);
        Assert.Greater(v.Center.x,initial.x);
        Assert.Less(v.Center.x,v.Actor.x,"La caméra doit amortir le mouvement");
        var reached=v.Actor;
        Click("Village");
        v.Drag(new Vector2(200,80));
        Click("Incarner");
        Click("MapMenu");
        Click("Guide");
        Assert.AreEqual(reached,v.Actor);
        v.Steer(new Vector2(65,0));
        v.Advance(.1f);
        Assert.AreEqual(reached.x+25.6f,v.Actor.x,.01f);
        v.Steer(Vector2.zero);
        Assert.False(v.Moving);
        v.Steer(new Vector2(20,0));
        v.Advance(.02f);
        Assert.True(v.Moving);
        Assert.False(v.Running);
        v.Steer(Vector2.zero);
        var store=new Valley.Infrastructure.FileStore(root);
        var p=store.Load().Profile;
        Assert.AreEqual(v.Map.Position,(p.x,p.y));
        v.SendMessage("OnApplicationPause",true);
        v.SendMessage("OnApplicationPause",false);
        CollectionAssert.AreEqual(p.stock,store.Load().Profile.stock);
        yield return SceneManager.LoadSceneAsync("World");
        yield return null;
        Assert.AreEqual(ShoreView.Project((p.x,p.y)),Object.FindFirstObjectByType<ShoreView>().Actor);
    }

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
        const string pref="vallee.ui.ring";
        int savedRing=PlayerPrefs.GetInt(pref,-1);
        void SendAt(int id,Vector2 p,Phase phase) =>
            InputSystem.QueueStateEvent(screen,new TouchState {
                touchId=id,position=p,phase=phase
            });
        void Send(int id,float x,Phase phase) =>
            SendAt(id,new Vector2(Screen.width*x,Screen.height*.5f),phase);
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
            var stationary=view.Actor;
            float expanded=view.Scale;
            Send(9,.26f,Phase.Began);
            Send(10,.74f,Phase.Began);
            yield return null;
            yield return null;
            Send(9,.36f,Phase.Moved);
            Send(10,.64f,Phase.Moved);
            yield return null;
            yield return null;
            Assert.Less(view.Scale,expanded);
            Send(10,.64f,Phase.Ended);
            yield return null;
            Send(9,.7f,Phase.Moved);
            yield return null;
            view.Advance(.2f);
            Send(9,.7f,Phase.Ended);
            yield return null;
            yield return null;
            Assert.AreEqual(stationary,view.Actor,"Doigt restant après levée inverse");
            Assert.False(view.Open);
            var pause=GameObject.Find("Pause").GetComponent<RectTransform>();
            var hud=RectTransformUtility.WorldToScreenPoint(null,pause.TransformPoint(pause.rect.center));
            SendAt(11,hud,Phase.Began);
            yield return null;
            Send(11,.5f,Phase.Moved);
            yield return null;
            view.Advance(.2f);
            Send(11,.5f,Phase.Ended);
            yield return null;
            yield return null;
            Assert.AreEqual(stationary,view.Actor,"Glissement depuis le HUD");
            Assert.False(view.Open);
            void Press(string id)=>GameObject.Find(id).GetComponent<Button>().onClick.Invoke();
            Press("Pause"); Press("Settings");
            var toggle=GameObject.Find("Ring").GetComponent<RectTransform>();
            var close=GameObject.Find("RetourVillage").GetComponent<RectTransform>();
            Assert.Greater(close.anchoredPosition.x-toggle.anchoredPosition.x,(toggle.rect.width+close.rect.width)/2);
            if(savedRing!=1) Press("Ring");
            Assert.AreEqual(1,PlayerPrefs.GetInt(pref));
            view.Back();
            yield return null;
            Assert.IsNull(GameObject.Find("Direction"));
            Send(3,.5f,Phase.Began);
            yield return null;
            Send(3,.78f,Phase.Moved);
            yield return null;
            yield return null;
            view.Advance(.1f);
            Assert.AreNotEqual(ShoreView.Project((6,8)),view.Actor);
            Assert.False(GameObject.Find("Direction").GetComponent<Graphic>().raycastTarget);
            Send(3,.5f,Phase.Moved);
            yield return null;
            yield return null;
            Assert.IsNull(GameObject.Find("Direction"));
            Assert.False(view.Moving);
            Send(3,.78f,Phase.Moved);
            yield return null;
            yield return null;
            Assert.NotNull(GameObject.Find("Direction"));
            Send(4,.3f,Phase.Began);
            yield return null;
            yield return null;
            Assert.IsNull(GameObject.Find("Direction"));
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
            yield return null;
            GameObject.Find("Pause").GetComponent<Button>().onClick.Invoke();
            Send(7,.45f,Phase.Began);
            yield return null;
            GameObject.Find("Contemplate").GetComponent<Button>().onClick.Invoke();
            Send(7,.45f,Phase.Ended);
            yield return null;
            Assert.True(view.Gazing,"Le contact initial ne doit pas quitter la contemplation");
            yield return null;
            yield return null;
            var before=view.Actor;
            Send(8,.5f,Phase.Began);
            yield return null;
            Send(8,.75f,Phase.Moved);
            yield return null;
            Send(8,.75f,Phase.Ended);
            yield return null;
            Assert.False(view.Gazing);
            Assert.AreEqual(before,view.Actor);
        }
        finally
        {
            if(savedRing<0) PlayerPrefs.DeleteKey(pref); else PlayerPrefs.SetInt(pref,savedRing);
            PlayerPrefs.Save();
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

using NUnit.Framework;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;
using Valley.Presentation;
using Valley.Infrastructure;

public class FishingTests : IsolatedProfile
{
    [UnityTest] public IEnumerator DockPreviewIsReversible()
    {
        yield return SceneManager.LoadSceneAsync("World");
        yield return null;
        var view=Object.FindFirstObjectByType<ShoreView>();
        void Click(string id)=>GameObject.Find(id).GetComponent<Button>().onClick.Invoke();
        Click("Pause"); Click("Rive3D"); Click("Village");
        yield return null;
        yield return null;
        Assert.NotNull(GameObject.Find("Nénuphars"));
        Assert.NotNull(GameObject.Find("Ponton brisé"));
        view.Visit((12,8));
        yield return null;
        yield return null;
        Assert.NotNull(GameObject.Find("Tracé du ponton"));
        Assert.IsNull(GameObject.Find("Éclats de restauration"));
        Click("Fermer");
        yield return null;
        yield return null;
        Assert.NotNull(GameObject.Find("Ponton brisé"));
        Assert.IsNull(GameObject.Find("Tracé du ponton"));
        Assert.False(view.DockBuilt);
        view.Visit((12,8));
        var button=GameObject.Find("Action").GetComponent<Button>();
        button.onClick.Invoke();
        button.onClick.Invoke();
        yield return null;
        yield return null;
        Assert.NotNull(GameObject.Find("Ponton restauré"));
        Assert.NotNull(GameObject.Find("Éclats de restauration"));
        Click("Pause");
        yield return null;
        yield return null;
        Assert.IsNull(GameObject.Find("Éclats de restauration"));
        var saved=new FileStore(root).Load().Profile;
        Assert.True(saved.dock);
        CollectionAssert.AreEqual(new[]{2,1,0},saved.stock);
    }

    [UnityTest] public IEnumerator GuidedFirstLight()=>RunGuide(false);
    [UnityTest] public IEnumerator GuidedFirstLightInVolume()=>RunGuide(true);
    static void CaptureScene(string file)
    {
        var camera=GameObject.Find("Caméra Rive").GetComponent<Camera>();
        var previous=RenderTexture.active;
        var target=camera.targetTexture;
        var frame=RenderTexture.GetTemporary(1080,2400,24);
        var image=new Texture2D(1080,2400,TextureFormat.RGB24,false);
        try
        {
            camera.targetTexture=frame;
            camera.Render();
            RenderTexture.active=frame;
            image.ReadPixels(new Rect(0,0,1080,2400),0,0);
            System.IO.File.WriteAllBytes(System.IO.Path.Combine(Application.dataPath,
                "..","..","Artifacts",file+".rgb"),image.GetRawTextureData());
        }
        finally
        {
            RenderTexture.active=previous;
            camera.targetTexture=target;
            RenderTexture.ReleaseTemporary(frame);
            Object.Destroy(image);
        }
    }

    IEnumerator RunGuide(bool volume)
    {
        yield return SceneManager.LoadSceneAsync("World");
        yield return null;
        var view=Object.FindFirstObjectByType<ShoreView>();
        void Click(string id)
        {
            var obj=GameObject.Find(id);
            Assert.NotNull(obj,id);
            obj.GetComponent<Button>().onClick.Invoke();
        }
        bool capture=volume && System.Environment.GetEnvironmentVariable("VALLEE_UI_CAPTURE")=="1";
        var start=view.Actor;
        if(volume)
        {
            Click("Pause"); Click("Rive3D");
            if(capture){yield return new WaitForSecondsRealtime(.7f); CaptureScene("RiveNature");}
            yield return null;
            yield return null;
        }
        Click("FirstStep");
        Assert.True(view.Village);
        Assert.False(view.Open);
        for(int step=1;step<=5;step++)
        {
            yield return null;
            yield return null;
            StringAssert.Contains(step+"/5",view.Message);
            Click("FirstStep");
            Assert.True(view.Open);
            if(step==1)
            {
                Click("Action");
                Assert.False(view.Open);
                Assert.AreEqual(ShoreView.Project((12,8)),view.Center);
            }
            else
            {
                if(step==2 && capture){yield return new WaitForSecondsRealtime(.7f); CaptureScene("PontonNature");}
                if(step==2) Assert.False(view.DockBuilt);
                Click(step==3?"Alternative":"Action");
                if(view.Open) view.Back();
            }
        }
        yield return null;
        yield return null;
        Assert.True(view.Lit);
        var saved=new FileStore(root).Load().Profile;
        Assert.AreEqual(2,saved.answer);
        Assert.True(saved.memory && saved.dock && saved.lit);
        CollectionAssert.AreEqual(new[]{2,1,0},saved.stock);
        Assert.IsNull(GameObject.Find("FirstStep"));
        Assert.AreEqual(start,view.Actor);
    }

    [UnityTest] public IEnumerator FirstLight()
    {
        yield return SceneManager.LoadSceneAsync("World");
        yield return null;
        var view=Object.FindFirstObjectByType<ShoreView>();
        void Click(string name)=>GameObject.Find(name).GetComponent<Button>().onClick.Invoke();
        Click("Village");
        view.Visit((8,8));
        view.Back();
        view.Visit((12,8));
        Click("Action");
        view.Visit((12,8));
        var text=GameObject.Find("Détails").GetComponentInChildren<Text>().rectTransform;
        Assert.AreEqual(0,text.anchoredPosition.y);
        Assert.AreEqual(550,((RectTransform)text.parent).anchoredPosition.y);
        Click("Action");
        view.TickFishing(1.99);
        view.Strike();
        view.TickFishing(4.01);
        view.Strike();
        view.Strike();
        Assert.False(new FileStore(root).Load().Profile.memory);
        view.TickFishing(5.5);
        view.Strike();
        Assert.True(new FileStore(root).Load().Profile.memory);
        view.Back();
        view.Visit((9,8));
        view.Back();
        Assert.AreEqual(0,new FileStore(root).Load().Profile.answer);
        view.Visit((9,8));
        Click("Action");
        view.Back();
        view.Visit((8,8));
        Click("Action");
        Assert.True(new FileStore(root).Load().Profile.lit);
    }
}

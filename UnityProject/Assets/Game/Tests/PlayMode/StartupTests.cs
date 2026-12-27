using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;
using Valley.Bootstrap;

public class StartupTests : IsolatedProfile
{
    [UnityTest] public IEnumerator FirstArrivalAndReplay()
    {
        yield return SceneManager.LoadSceneAsync("Boot");
        for(int i=0;i<300 && !GameObject.Find("ArrivalNext");i++)yield return null;
        var view=Object.FindFirstObjectByType<Valley.Presentation.ShoreView>();
        void Click(string id)=>GameObject.Find(id).GetComponent<Button>().onClick.Invoke();
        Assert.True(view.Open);
        var time=view.DayTime;
        var actor=view.Actor;
        view.PassTime(30);
        view.Advance(.5f);
        Assert.AreEqual(time,view.DayTime);
        Assert.AreEqual(actor,view.Actor);
        Click("ArrivalNext"); Click("ArrivalNext"); Click("ArrivalNext");
        Assert.False(view.Open);
        var store=new Valley.Infrastructure.FileStore(root);
        var initial=store.Export();
        CollectionAssert.AreEqual(new[]{6,3,0},store.Load().Profile.stock);
        Assert.False(store.Load().Profile.examined);
        Click("Pause"); Click("ReplayArrival"); Click("ArrivalSkip");
        Assert.AreEqual(initial,store.Export());
        yield return SceneManager.LoadSceneAsync("Boot");
        for(int i=0;i<300 && !GameObject.Find("Pause");i++)yield return null;
        Assert.NotNull(GameObject.Find("Pause"));
        Assert.IsNull(GameObject.Find("ArrivalNext"));
    }

    [UnityTest] public IEnumerator ExistingActOneSaves()
    {
        foreach(var id in new[]{"L1","L3","L3-fin2"})
        {
            var file=System.IO.Path.Combine(Application.dataPath,"..","..","specs","preuves","E00","profils",id+".json");
            var store=new Valley.Infrastructure.FileStore(root);
            var data=System.IO.File.ReadAllText(file);
            Assert.True(store.Import(data,store.Load().Profile.revision));
            var previous=store.Export();
            yield return SceneManager.LoadSceneAsync("Boot");
            for(int i=0;i<300 && !GameObject.Find("Pause");i++)yield return null;
            Assert.NotNull(GameObject.Find("Pause"));
            Assert.IsNull(GameObject.Find("ArrivalNext"));
            Assert.AreEqual(previous,store.Export());
        }
    }

    [UnityTest] public IEnumerator DockAtLargeText()
    {
        var store=new Valley.Infrastructure.FileStore(root);
        Assert.True(store.Save(new Valley.Domain.Profile {revision=1,stock=new[]{6,3,0},village=true,examined=true}));
        yield return SceneManager.LoadSceneAsync("World");
        yield return null;
        var view=Object.FindFirstObjectByType<Valley.Presentation.ShoreView>();
        view.Visit((12,8));
        yield return null;
        var table=GameObject.Find("Coût du ponton");
        Assert.NotNull(table);
        foreach(var column in new[]{"Coût bois","Stock bois","Coût pierre","Stock pierre"})
        {
            var value=table.transform.Find(column).GetComponentInChildren<Text>();
            Assert.AreEqual(column switch {"Coût bois"=>"4","Stock bois"=>"6","Coût pierre"=>"2",_=>"3"},value.text);
        }
        var details=GameObject.Find("Détails").GetComponentInChildren<Text>();
        details.fontSize=60;
        Canvas.ForceUpdateCanvases();
        Assert.That(details.text,Does.Contain("pêche"));
        Assert.LessOrEqual(details.preferredHeight,((RectTransform)details.transform.parent).rect.height);
    }

    [UnityTest] public IEnumerator CompactStockAndSheet()
    {
        var store=new Valley.Infrastructure.FileStore(root);
        Assert.True(store.Save(new Valley.Domain.Profile {revision=1,stock=new[]{99,0,99},village=true,examined=true}));
        yield return SceneManager.LoadSceneAsync("World");
        yield return null;
        var view=Object.FindFirstObjectByType<Valley.Presentation.ShoreView>();
        var stock=GameObject.Find("Stock");
        var amounts=stock.GetComponentsInChildren<Text>();
        CollectionAssert.AreEqual(new[]{"99","0","99"},System.Array.ConvertAll(amounts,t=>t.text));
        foreach(var icon in stock.GetComponentsInChildren<Valley.Presentation.ResourceMark>())
            Assert.False(icon.raycastTarget);
        Assert.AreEqual(3,stock.GetComponentsInChildren<Valley.Presentation.ResourceMark>().Length);
        view.Visit((12,8));
        yield return null;
        var card=GameObject.Find("Fiche").GetComponent<RectTransform>();
        Assert.LessOrEqual(card.rect.height,((RectTransform)card.parent).rect.height*.55f);
        Assert.True(GameObject.Find("Action").GetComponent<Button>().IsInteractable());
        view.Back();
        CollectionAssert.AreEqual(new[]{99,0,99},store.Load().Profile.stock);
    }

    [UnityTest] public IEnumerator SafePortraitLayouts()
    {
        yield return SceneManager.LoadSceneAsync("World");
        yield return null;
        var view=Object.FindFirstObjectByType<Valley.Presentation.ShoreView>();
        foreach(var id in new[]{"Pause","Village","Incarner","Carnet","Sac","MapMenu"})
            Assert.IsFalse(GameObject.Find(id).GetComponentInChildren<Valley.Presentation.HudIcon>().raycastTarget,id);
        GameObject.Find("MapMenu").GetComponent<Button>().onClick.Invoke();
        CheckFormats(view,false);
    }

    [UnityTest] public IEnumerator SanctuaryPortraitLayouts()
    {
        var store=new Valley.Infrastructure.FileStore(root);
        Assert.True(store.Save(new Valley.Domain.Profile {revision=1,dock=true,examined=true,memory=true,
            answer=1,lit=true,village=true,sora=true,workshop=true,m2=true,l2=true,pavilion=true,
            stone=true,m3=true,yui=true}));
        yield return SceneManager.LoadSceneAsync("World");
        yield return null;
        var view=Object.FindFirstObjectByType<Valley.Presentation.ShoreView>();
        view.Visit((24,27));
        yield return null;
        CheckFormats(view,true);
        Assert.AreEqual(0,store.Load().Profile.ending);
    }

    static void CheckFormats(Valley.Presentation.ShoreView view,bool sanctuary)
    {
        var safe=GameObject.Find("Zone sûre").GetComponent<RectTransform>();
        var parent=(RectTransform)safe.parent;
        var flags=System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic;
        var apply=view.GetType().GetMethod("ApplySafeArea",flags);
        var container=new GameObject("Format simulé",typeof(RectTransform)).GetComponent<RectTransform>();
        container.SetParent(parent,false);
        safe.SetParent(container,false);
        var corners=new Vector3[4];
        foreach(int height in new[]{1920,2340,2400})
        foreach(int percent in new[]{100,150})
        {
            container.sizeDelta=new Vector2(1080,height);
            var area=new Rect(60,45,1000,height-130);
            apply.Invoke(view,new object[]{new Vector2Int(1080,height),area});
            view.GetType().GetField("percent",flags).SetValue(view,percent);
            foreach(var label in safe.GetComponentsInChildren<Text>())
            {
                var font=(System.Collections.Generic.Dictionary<Text,int>)view.GetType().GetField("baseSizes",flags).GetValue(view);
                view.GetType().GetMethod("ApplyText",flags).Invoke(view,new object[]{label,font[label]});
            }
            Canvas.ForceUpdateCanvases();
            if(sanctuary)
            {
                foreach(string name in new[]{"Action","Alternative","Fermer"})
                {
                    var choice=GameObject.Find(name).GetComponent<Button>();
                    Assert.True(choice.IsInteractable(),name);
                    var label=choice.GetComponentInChildren<Text>();
                    Assert.LessOrEqual(label.preferredHeight,label.rectTransform.rect.height+1,name);
                }
            }
            foreach(var button in safe.GetComponentsInChildren<Button>())
            {
                var rect=(RectTransform)button.transform;
                rect.GetWorldCorners(corners);
                foreach(var point in corners)
                {
                    var p=(Vector2)container.InverseTransformPoint(point)+container.sizeDelta/2;
                    Assert.That(p.x,Is.InRange(area.xMin-.1f,area.xMax+.1f),button.name);
                    Assert.That(p.y,Is.InRange(area.yMin-.1f,area.yMax+.1f),button.name);
                }
                Assert.GreaterOrEqual(Mathf.Min(rect.rect.width,rect.rect.height)*safe.localScale.x,126,button.name);
            }
        }
        safe.SetParent(parent,false);
        Object.Destroy(container.gameObject);
    }

    [UnityTest]
    public IEnumerator BootOpensWorldAndStorageStaysIsolated()
    {
        string key = "test." + System.Guid.NewGuid();
        Startup.CounterKey = key;
        try
        {
            yield return SceneManager.LoadSceneAsync("Boot");
            for (int i = 0; i < 300 && GameObject.Find("ArrivalSkip") == null; i++)
                yield return null;
            Assert.AreEqual("World", SceneManager.GetActiveScene().name);
            GameObject.Find("ArrivalSkip").GetComponent<Button>().onClick.Invoke();
            GameObject.Find("Pause").GetComponent<Button>().onClick.Invoke();
            Assert.IsNull(GameObject.Find("Increment"));
            void Click(string id)=>GameObject.Find(id).GetComponent<Button>().onClick.Invoke();
            Click("Settings");
            Assert.NotNull(GameObject.Find("TextSize"));
            Click("RetourVillage");
            Click("MapMenu");
            Assert.NotNull(GameObject.Find("Guide"));
            Click("MapMenu");
            Assert.IsNull(GameObject.Find("Guide"));
            var counter=new Valley.Infrastructure.LocalCounter(key);
            counter.Increment();
            Assert.AreEqual(1,counter.Value);
            Assert.AreEqual(1, PlayerPrefs.GetInt(key));
        }
        finally
        {
            Startup.CounterKey = Startup.DefaultKey;
            PlayerPrefs.DeleteKey(key);
            PlayerPrefs.Save();
        }
    }
}

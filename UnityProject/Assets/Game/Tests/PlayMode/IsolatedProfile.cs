using System.Collections;
using System.IO;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;
using Valley.Application;
using Valley.Bootstrap;
using Valley.Infrastructure;
using Valley.Presentation;

public abstract class IsolatedProfile
{
    protected string root;
    [SetUp] public void NewProfile()
    {
        root=Path.Combine(Path.GetTempPath(),"P02-"+System.Guid.NewGuid());
        Startup.TestDirectory=root;
    }
    [TearDown] public void RemoveProfile()
    {
        Startup.TestDirectory=null;
        if(Directory.Exists(root)) Directory.Delete(root,true);
    }
}

public class DockTests : IsolatedProfile
{
    [UnityTest]
    public IEnumerator RepairAndReload()
    {
        yield return SceneManager.LoadSceneAsync("World");
        yield return null;
        void Click(string id)=>GameObject.Find(id).GetComponent<Button>().onClick.Invoke();
        var view=Object.FindFirstObjectByType<ShoreView>();
        Click("Village");
        view.Visit((12,8));
        Assert.True(view.DockPreview);
        Click("Fermer");
        Assert.False(view.DockBuilt);
        view.Visit((13,9));
        var button=GameObject.Find("Action").GetComponent<Button>();
        button.onClick.Invoke();
        button.onClick.Invoke();
        Assert.True(view.DockBuilt);
        yield return SceneManager.LoadSceneAsync("World");
        yield return null;
        view=Object.FindFirstObjectByType<ShoreView>();
        Assert.True(view.DockBuilt);
        Assert.True(view.Village);
        var store=new FileStore(root);
        CollectionAssert.AreEqual(new[]{2,1,0},store.Load().Profile.stock);
        view.Visit((4,9));
        Click("Action");
        CollectionAssert.AreEqual(new[]{5,1,0},store.Load().Profile.stock);
        Click("Incarner");
        view.Steer(new Vector2(-64,-32)*2);
        view.Advance(Mathf.Sqrt(5120)*3/256);
        view.Steer(Vector2.zero);
        view.Visit((5,11));
        for(int i=0;i<10;i++) view.Advance(.3f);
        Click("Action");
        CollectionAssert.AreEqual(new[]{5,3,0},store.Load().Profile.stock);
    }
}

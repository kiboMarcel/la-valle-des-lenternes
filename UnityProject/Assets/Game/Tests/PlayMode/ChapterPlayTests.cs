using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;
using Valley.Domain;
using Valley.Infrastructure;
using Valley.Presentation;

public class ChapterPlayTests : IsolatedProfile
{
    [UnityTest] public IEnumerator FinalChoicesAndScrolling()
    {
        var store=new FileStore(root);
        Assert.True(store.Save(new Profile {revision=1,dock=true,examined=true,memory=true,answer=1,
            lit=true,village=true,sora=true,workshop=true,m2=true,l2=true,pavilion=true,stone=true,m3=true,yui=true}));
        yield return SceneManager.LoadSceneAsync("World");
        yield return null;
        var view=Object.FindFirstObjectByType<ShoreView>();
        view.Visit((24,27));
        yield return null;
        var scroll=GameObject.Find("Détails").GetComponent<ScrollRect>();
        var text=scroll.content.GetComponent<Text>();
        var original=text.text;
        var button=GameObject.Find("Action").GetComponent<Button>();
        var y=button.transform.position.y;
        text.fontSize=56;
        text.text=string.Join("\n",new[]{original,original,original,original});
        yield return null;
        Canvas.ForceUpdateCanvases();
        Assert.Greater(scroll.content.rect.height,scroll.viewport.rect.height);
        scroll.verticalNormalizedPosition=0;
        yield return null;
        Assert.Greater(scroll.content.anchoredPosition.y,0);
        Assert.AreEqual(y,button.transform.position.y,.1f);
        Assert.True(GameObject.Find("Fermer").activeInHierarchy);
        GameObject.Find("Alternative").GetComponent<Button>().onClick.Invoke();
        button.onClick.Invoke();
        Assert.AreEqual(2,store.Load().Profile.ending);
    }

    [UnityTest] public IEnumerator EightPositions()
    {
        var store=new FileStore(root);
        Assert.True(store.Save(new Profile {revision=1,dock=true,examined=true,memory=true,answer=1,
            lit=true,village=true,sora=true,workshop=true,m2=true,l2=true,pavilion=true,stone=true}));
        yield return SceneManager.LoadSceneAsync("World");
        yield return null;
        var view=Object.FindFirstObjectByType<ShoreView>();
        void Click(string id)=>GameObject.Find(id).GetComponent<Button>().onClick.Invoke();
        view.Visit((26,24));
        for(int mask=0;mask<8;mask++)
        {
            Click("Action");
            for(int i=0;i<3;i++) if((mask&(1<<i))!=0) Click("Piece"+i);
            Assert.AreEqual(mask==7,store.Load().Profile.m3);
            if(mask!=7) view.Back();
        }
    }

    [UnityTest] public IEnumerator PlayToFestival()
    {
        var store=new FileStore(root);
        Assert.True(store.Save(new Profile {revision=1,dock=true,examined=true,memory=true,answer=1,lit=true,village=true,stock=new[]{2,1,0}}));
        yield return SceneManager.LoadSceneAsync("World");
        yield return null;
        var v=Object.FindFirstObjectByType<ShoreView>();
        void Click(string name="Action")=>GameObject.Find(name).GetComponent<Button>().onClick.Invoke();
        v.Visit((18,8)); v.Back();
        v.Visit((22,7)); Click(); Click(); Click();
        Click("Piece0"); Click("Piece1"); Click("Piece0"); Click("Indice");
        Click("Piece2"); Click("Piece1"); Click("Piece0");
        Assert.True(store.Load().Profile.m2);
        v.Back(); v.Visit((26,8)); Click(); v.Back();
        v.Visit((24,21)); v.Back();
        v.Visit((26,24)); Click(); Click(); Click();
        Click("Indice"); Click("Guider"); Click("Guider"); Click("Guider");
        Assert.True(store.Load().Profile.m3);
        v.Back(); v.Visit((24,19)); v.Back();
        v.Visit((24,27)); Click(); v.Back();
        Assert.AreEqual(0,store.Load().Profile.ending);
        v.Visit((24,27)); Click("Alternative"); Click();
        Assert.AreEqual(2,store.Load().Profile.ending);
        v.Back(); v.Visit((24,27)); Click();
        Assert.AreEqual(1,store.Load().Profile.scenery);
    }
}

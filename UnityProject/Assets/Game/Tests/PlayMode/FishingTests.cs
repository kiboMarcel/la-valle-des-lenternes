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

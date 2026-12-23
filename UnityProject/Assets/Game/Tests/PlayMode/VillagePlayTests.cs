using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Valley.Presentation;
using Valley.Domain;
using Valley.Infrastructure;

public class VillagePlayTests : IsolatedProfile
{
    [UnityTest] public IEnumerator RegionalAudio()
    {
        yield return SceneManager.LoadSceneAsync("World");
        yield return null;
        var view=Object.FindFirstObjectByType<ShoreView>();
        var sources=view.GetComponents<AudioSource>();
        foreach(string id in new[]{"River","Bamboo","Pass","Rain","Festival"})
        {
            var loop=System.Array.Find(sources,s=>s.clip && s.clip.name==id);
            Assert.NotNull(loop,id);
            Assert.True(loop.loop);
            Assert.GreaterOrEqual(loop.clip.length,8);
        }
        view.SendMessage("OnApplicationFocus",false);
        foreach(var source in sources) Assert.True(source.mute);
        view.SendMessage("OnApplicationFocus",true);
    }

    [UnityTest] public IEnumerator WalkBehindStructures()
    {
        for(int id=1;id<=3;id++) yield return CheckStructure(id);
    }

    IEnumerator CheckStructure(int id)
    {
        var store=new FileStore(root);
        var anchor=Shore.Anchor(id);
        int row=anchor.y-1;
        Assert.True(store.Save(new Profile {revision=100*id,dock=true,examined=true,memory=true,
            answer=1,lit=true,workshop=true,sora=true,m2=true,l2=true,pavilion=true,stone=true,
            x=anchor.x-3,y=row}));
        yield return SceneManager.LoadSceneAsync("World");
        yield return null;
        var view=Object.FindFirstObjectByType<ShoreView>();
        var art=Object.FindFirstObjectByType<ShoreArt>();
        foreach(int x in new[]{anchor.x,anchor.x+1,anchor.x})
        {
            int delta=x-view.Map.Position.x;
            view.Steer(new Vector2(64,-32)*Mathf.Sign(delta));
            view.Advance(Mathf.Abs(delta)*Mathf.Sqrt(5120)/256);
            view.Steer(Vector2.zero);
            Assert.AreEqual((x,row),view.Map.Position);
            // En mode sans GPU le CanvasRenderer peut être absent.
            using var vertices=new VertexHelper();
            var populate=typeof(ShoreArt).GetMethod("OnPopulateMesh",
                System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic,
                null,new[]{typeof(VertexHelper)},null);
            populate.Invoke(art,new object[]{vertices});
            int roof=-1,actor=-1;
            UIVertex vertex=default;
            for(int i=0;i<vertices.currentVertCount;i++)
            {
                vertices.PopulateUIVertex(ref vertex,i);
                var uv=vertex.uv0;
                if(uv.x>(id-1)/6f && uv.x<id/6f && uv.y>.67f && uv.y<.85f) roof=i;
                if(uv.x>.5f && uv.y<.3335f) actor=i;
            }
            Assert.GreaterOrEqual(roof,0);
            Assert.Greater(actor,roof);
            vertices.PopulateUIVertex(ref vertex,actor);
            Assert.AreEqual(255,vertex.color.a);
            vertices.PopulateUIVertex(ref vertex,roof);
            if(x==anchor.x) Assert.Less((int)vertex.color.a,255);
            else Assert.AreEqual(255,vertex.color.a);
        }
    }

    [UnityTest] public IEnumerator ResidentFrames()
    {
        yield return SceneManager.LoadSceneAsync("World");
        yield return null;
        var art=Object.FindFirstObjectByType<ShoreArt>();
        var flags=System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic;
        var draw=typeof(ShoreArt).GetMethod("DrawResidentStep",flags);
        Assert.NotNull(draw,"Poses de marche des habitants absentes");
        var field=typeof(ShoreArt).GetField("mesh",flags);
        var previous=field.GetValue(art);
        using var vertices=new VertexHelper();
        try
        {
            field.SetValue(art,vertices);
            for(int id=1;id<=5;id++)
            {
                var frames=new System.Collections.Generic.HashSet<float>();
                for(int frame=0;frame<3;frame++)
                {
                    vertices.Clear();
                    draw.Invoke(art,new object[]{id,frame,false});
                    Assert.AreEqual(4,vertices.currentVertCount);
                    UIVertex v=default;
                    for(int j=0;j<4;j++)
                    {
                        vertices.PopulateUIVertex(ref v,j);
                        Assert.That(v.uv0.x,Is.InRange(.5f,.75f));
                        Assert.That(v.uv0.y,Is.InRange(683/2048f,.5f));
                    }
                    frames.Add(v.uv0.y);
                }
                Assert.AreEqual(3,frames.Count);
            }
        }
        finally { field.SetValue(art,previous); }
    }

    [UnityTest] public IEnumerator VillageAndMemories()
    {
        var store=new FileStore(root);
        var p=new Profile {revision=10,dock=true,examined=true,memory=true,answer=1,village=true,
            lit=true,workshop=true,sora=true,m2=true,l2=true,stone=true,m3=true,pavilion=true,yui=true,ending=2,scenery=1};
        p.life.plots=new[]{4,5,6};
        p.life.cards=255;
        Assert.True(store.Save(p));
        yield return SceneManager.LoadSceneAsync("World");
        yield return null;
        var view=Object.FindFirstObjectByType<ShoreView>();
        var art=Object.FindFirstObjectByType<ShoreArt>();
        Assert.AreEqual("Village",art.mainTexture.name);
        Assert.AreEqual(2048,art.mainTexture.width);
        Assert.AreEqual(2048,art.mainTexture.height);
        using(var ground=new VertexHelper())
        {
            typeof(ShoreArt).GetMethod("OnPopulateMesh",
                System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic,
                null,new[]{typeof(VertexHelper)},null).Invoke(art,new object[]{ground});
            UIVertex v=default;
            int textured=0;
            for(int i=0;i<ground.currentVertCount;i++)
            {
                ground.PopulateUIVertex(ref v,i);
                if(v.uv0.x<.5f && v.uv0.y>.17f && v.uv0.y<.50f) textured++;
            }
            Assert.Greater(textured,0,"Sols régionaux absents du maillage");
            Assert.Less(ground.currentVertCount,65000);
        }
        void Click(string id)=>GameObject.Find(id).GetComponent<Button>().onClick.Invoke();
        view.Visit((2,2)); Click("Move"); Click("Plot2");
        CollectionAssert.AreEqual(new[]{6,5,4},store.Load().Profile.life.plots);
        view.Back();
        var start=view.DayTime;
        view.PassTime(1440);
        Assert.AreEqual(start,view.DayTime);
        Click("Pause");
        view.PassTime(14*86400);
        Assert.AreEqual(start,view.DayTime);
        view.Back();
        view.PassTime(240);
        Click("Offer"); Click("Accept"); Click("Participate");
        while(GameObject.Find("Participate")) Click("Participate");
        view.Back();
        for(int i=1;i<=8;i++)
        {
            view.ReplayEvent(i);
            Click("Participate");
            while(GameObject.Find("Participate")) Click("Participate");
            view.Back();
        }
        Assert.AreEqual(255,store.Load().Profile.life.cards);
        view.Visit((3,5)); view.Back(); view.Visit((20,5)); view.Back(); view.Visit((20,22)); view.Back();
        view.Visit((12,8)); Click("Beam"); view.Back(); view.Visit((9,8)); view.Back();
        Click("Life"); Click("Clock"); Click("Phase3");
        view.Visit((24,4)); view.Back();
        view.Visit((29,6)); view.Back(); view.Visit((28,25)); view.Back();
        view.Visit((13,10)); view.Back(); view.Visit((22,26)); view.Back();
        view.Visit((6,6)); Click("Invite"); view.Back();
        Assert.AreEqual(63,store.Load().Profile.life.Rewards);
    }
}

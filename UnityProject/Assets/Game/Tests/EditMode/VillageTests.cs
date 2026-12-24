using NUnit.Framework;
using Valley.Domain;
using Valley.Application;
using Valley.Infrastructure;
using System.IO;

public class VillageTests
{
    string root;
    GameSession g;
    FileStore store;
    [SetUp] public void Setup()
    {
        root=Path.Combine(Path.GetTempPath(),"P05-"+System.Guid.NewGuid());
        store=new FileStore(root);
        g=new GameSession(store);
    }
    [TearDown] public void Remove()
    {
        if(Directory.Exists(root)) Directory.Delete(root,true);
    }
    void Buy(string id,int plot=-1)
    {
        var p=g.State;
        if(System.Array.Exists(Economy.Missing(p,id),x=>x>0))
            Assert.True(g.Execute(new Order("lot",p.revision,id,plot)),id);
        var order=new Order(id,g.State.revision,id,plot);
        Assert.True(g.Execute(order),id);
        Assert.False(g.Execute(order));
        Assert.True(g.State.Valid);
    }

    [Test] public void RejectEditedExportsWithoutChangingProfile()
    {
        Buy("B01");
        string original=store.Export();
        long revision=g.State.revision;
        Assert.NotNull(store.Preview(original));
        int comma=original.IndexOf(',');
        string missing="{"+original.Substring(comma+1);
        string future=original.Replace("\"schemaVersion\":4","\"schemaVersion\":5");
        Assert.AreNotEqual(original,future);
        foreach(string text in new[]{"",original.TrimEnd('}')," "+original,missing,future})
        {
            Assert.IsNull(store.Preview(text));
            Assert.False(store.Import(text,revision));
            Assert.AreEqual(original,store.Export());
        }
        Assert.IsEmpty(Directory.GetFiles(root,"avant-import-*.json"));
        Assert.True(store.Import(original,revision));
        Assert.AreEqual(revision+1,store.Load().Profile.revision);
    }

    [Test] public void RetryPurchaseAfterBlockedWrite()
    {
        Assert.True(store.Save(g.State));
        string before=store.Export();
        Directory.CreateDirectory(store.Temp);
        var purchase=new Order("B01",g.State.revision,"B01",-1);
        Assert.True(g.Execute(purchase));
        Assert.True(g.Pending);
        Assert.AreEqual("Sauvegarde en attente",g.Notice);
        Assert.AreEqual(before,store.Export());
        Assert.False(g.Execute(purchase));
        Directory.Delete(store.Temp);
        Assert.True(g.Retry());
        var restored=new GameSession(store);
        Assert.False(restored.Execute(purchase));
        Assert.AreEqual(g.State.revision,restored.State.revision);
        Assert.True(restored.State.dock);
        CollectionAssert.AreEqual(g.State.stock,restored.State.stock);
    }

    [Test] public void RecoverInterruptedPurchaseAndProtectNewerFiles()
    {
        Buy("B01");
        string latest=store.Export();
        string previous=File.ReadAllText(store.Backup);
        File.WriteAllText(store.Current,previous);
        File.WriteAllText(store.Temp,latest);
        Assert.AreEqual(latest,store.Export());
        File.WriteAllText(store.Backup,latest);
        File.WriteAllText(store.Temp,"{");
        Assert.AreEqual(latest,store.Export());
        string future=latest.Replace("\"schemaVersion\":4","\"schemaVersion\":5");
        File.WriteAllText(store.Temp,future);
        Assert.IsNull(store.Load().Profile);
        Assert.False(store.Save(g.State));
        Assert.AreEqual(future,File.ReadAllText(store.Temp));
        Assert.AreEqual(latest,File.ReadAllText(store.Backup));
    }

    [Test] public void VisualReferenceProfiles()
    {
        void Snapshot(string name,int zones,int ending)
        {
            string folder=Path.Combine(UnityEngine.Application.dataPath,"..","..","specs","preuves","V00","profils");
            string path=Path.Combine(folder,name+".json");
            var source=store.Preview(store.Export());
            Assert.NotNull(source);
            Assert.AreEqual(4,source.schemaVersion);
            Assert.AreEqual(zones,source.Zones);
            Assert.AreEqual(ending,source.ending);
            Assert.True(Shore.Accessible(source));
            source.utc="2026-12-24T00:00:00.0000000Z";
            // Chaque commande crée un GUID aléatoire. Seule la fixture reçoit un ID stable.
            if(name!="neuf")
            {
                Assert.True(System.Guid.TryParseExact(source.lastOrder,"N",out _));
                source.lastOrder=source.revision.ToString("x32");
            }
            string expected=UnityEngine.JsonUtility.ToJson(source);
            if(System.Environment.GetEnvironmentVariable("VALLEE_CREATE_V00")=="1" && !File.Exists(path))
            {
                Directory.CreateDirectory(folder);
                File.WriteAllText(path,expected);
            }
            string export=File.ReadAllText(path);
            Assert.AreEqual(expected,export,name);
            var isolated=new FileStore(Path.Combine(root,name));
            Assert.True(isolated.Import(export,0),name);
            var restored=isolated.Load().Profile;
            Assert.True(restored.Valid);
            Assert.AreEqual(1,restored.revision);
            restored.revision=source.revision;
            restored.utc=source.utc;
            Assert.AreEqual(expected,UnityEngine.JsonUtility.ToJson(restored),name);
        }
        Assert.True(store.Save(g.State));
        Snapshot("neuf",1,0);
        Buy("B01"); g.Examine(); g.BeginFishing(); g.FinishFishing(true); g.Answer(2); g.Light();
        Snapshot("L1",2,0);
        Buy("B04",0); Buy("B05",1); Buy("U01");
        Buy("B02"); g.MeetSora(); g.BeginPuzzle(2); g.FinishPuzzle(true); g.Hang();
        Buy("B06",2); Buy("U02"); Buy("B03"); g.ReadStone();
        Snapshot("L2",3,0);
        g.BeginPuzzle(3); g.FinishPuzzle(true); g.MeetYui(); g.End(1); Buy("U03");
        Snapshot("L3",3,1);
    }

    [Test] public void AllPurchases()
    {
        Assert.False(g.Execute(new Order("lot",0,"B04",0)));
        Buy("B01"); g.Examine(); g.BeginFishing(); g.FinishFishing(true); g.Answer(2); g.Light();
        Buy("B04",0); Buy("B05",1); Buy("U01");
        Buy("B02"); g.MeetSora(); g.BeginPuzzle(2); g.FinishPuzzle(true); g.Hang();
        Buy("B06",2); Buy("U02"); Buy("B03"); g.ReadStone();
        g.BeginPuzzle(3); g.FinishPuzzle(true); g.MeetYui(); g.End(1); Buy("U03");
        var before=g.State;
        Assert.True(g.Exchange(0,2,before.revision));
        Assert.False(g.Exchange(0,2,before.revision));
        g=new GameSession(store);
        CollectionAssert.AreEqual(new[]{6,5,4},g.State.life.plots);
        CollectionAssert.AreEqual(before.stock,g.State.stock);
        Assert.AreEqual(7,g.State.life.levels);
        Assert.True(Shore.Accessible(g.State));
        g.State.x=2; g.State.y=2;
        Assert.False(Shore.Accessible(g.State));
    }

    [Test] public void TimeAndOffers()
    {
        g.Tick(1440);
        Assert.AreEqual(480000,g.State.life.time);
        g.Tick(14*86400,false);
        Assert.AreEqual(480000,g.State.life.time);
        CollectionAssert.AreEqual(new[]{6,3,0},g.State.stock);
        var v=new VillageLife();
        int seen=0,older=0,last=0;
        for(int i=0;i<160;i++)
        {
            // Échantillonner les quatre phases malgré les huit minutes par essai.
            v.time=(VillageLife.Starts[i%4]+1440000-240000)%1440000;
            v.Advance(240000,3);
            int id=v.offer;
            Assert.AreNotEqual(0,id);
            Assert.AreNotEqual(last,id);
            Assert.AreNotEqual(older,id);
            older=last; last=id;
            v.Advance(240000,3);
            Assert.AreEqual(id,v.offer);
            v.Resolve(i>2);
            if(i>2) seen|=1<<(id-1);
            Assert.AreEqual(seen,v.cards);
        }
        Assert.AreEqual(255,seen);
    }

    [Test] public void RefusalAndPhaseChanges()
    {
        var life=new VillageLife();
        life.Advance(240000,1);
        Assert.AreEqual(2,life.offer);
        life.Resolve(false);
        life.time=480000;
        life.Advance(240000,1);
        Assert.AreEqual(0,life.offer);
        life.time=840000;
        life.Advance(240000,1);
        Assert.AreEqual(3,life.offer);
        life.Resolve(false);
        life.Advance(240000,1);
        Assert.AreEqual(4,life.offer);
        life.Resolve(false);
        life.time=480000;
        life.Advance(240000,1);
        Assert.AreEqual(2,life.offer);
    }

    [Test] public void TransferAfterSecondLantern()
    {
        var source=new FileStore(Path.Combine(root,"source"));
        Assert.True(source.Save(new Profile {revision=4,dock=true,examined=true,memory=true,answer=1,
            lit=true,workshop=true,sora=true,m2=true,l2=true}));
        var text=source.Export();
        Assert.True(store.Save(new Profile {revision=9}));
        string previous=store.Export();
        Assert.False(store.Import(text,8));
        Assert.True(store.Import(text,9));
        Assert.AreEqual(previous,File.ReadAllText(Directory.GetFiles(root,"avant-import-*.json")[0]));
        Assert.True(store.Load().Profile.l2);
        Assert.AreEqual(10,store.Load().Profile.revision);
        var saved=store.Export();
        foreach(var bad in new[]{"{}",text.Substring(1),text.Replace("\"schemaVersion\":4","\"schemaVersion\":5"),
            text.Replace("\"m2\":true","\"m2\":false"),new string('x',65537)})
        {
            Assert.False(store.Import(bad,10));
            Assert.AreEqual(saved,store.Export());
        }
    }

    [Test] public void TasksAndMigration()
    {
        var p=new Profile {schemaVersion=3,revision=10,dock=true,examined=true,memory=true,answer=1,
            lit=true,workshop=true,sora=true,m2=true,l2=true,stone=true,m3=true,pavilion=true,yui=true,ending=2,scenery=1};
        var json=UnityEngine.JsonUtility.ToJson(p);
        Directory.CreateDirectory(root);
        File.WriteAllText(store.Current,json.Substring(0,json.IndexOf(",\"life\":",System.StringComparison.Ordinal))+"}");
        g=new GameSession(store);
        Assert.False(g.Locked);
        Assert.AreEqual(2,g.State.ending);
        Assert.False(g.Discover("clairiere"));
        g.SetPhase(3);
        foreach(string id in new[]{"R1","R2","R3","beam","Mina","clairiere","statue2","statue3","fox1","fox3","invite"})
        {
            Assert.True(g.Discover(id),id);
            Assert.False(g.Discover(id));
        }
        g.Tick(240);
        var next=new GameSession(store);
        Assert.AreEqual(63,next.State.life.Rewards);
        Assert.AreNotEqual(0,next.State.life.offer);
        Assert.AreEqual(g.State.life.offer,next.State.life.offer);
    }
}

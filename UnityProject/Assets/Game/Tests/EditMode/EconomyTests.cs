using System;
using System.IO;
using NUnit.Framework;
using Valley.Domain;
using Valley.Application;
using Valley.Infrastructure;

public class EconomyTests
{
    string root;
    FileStore store;
    GameSession game;
    [SetUp] public void Setup()
    {
        root=Path.Combine(Path.GetTempPath(),"Vallee-"+Guid.NewGuid());
        store=new FileStore(root);
        game=new GameSession(store);
    }
    [TearDown] public void Cleanup()
    {
        if(Directory.Exists(root)) Directory.Delete(root,true);
    }

    [Test] public void RepairOnce()
    {
        var cmd=new Order("B01",0);
        Assert.AreEqual(0,game.State.revision);
        CollectionAssert.AreEqual(new[]{6,3,0},game.State.stock);
        Assert.True(game.Execute(cmd));
        Assert.False(game.Execute(cmd));
        Assert.False(game.Execute(new Order("B01",1)));
        Assert.False(game.Execute(new Order("bois",0)));
        Assert.AreEqual(1,game.State.revision);
        CollectionAssert.AreEqual(new[]{2,1,0},game.State.stock);
        Assert.True(game.State.dock);
    }

    [Test] public void GatherAndClamp()
    {
        var p=new Profile { stock=new int[3] };
        Assert.False(Economy.Apply(p,"lot","B02",0));
        Assert.False(Economy.Apply(p,"B02","B02",1));
        CollectionAssert.AreEqual(new[]{2,1,2},Economy.Missing(p,"B02"));
        Assert.True(Economy.Apply(p,"lot","B02",1));
        CollectionAssert.AreEqual(new[]{6,2,4},p.stock);
        p.stock[0]=98;
        Assert.True(Economy.Apply(p,"bois","B01",0));
        Assert.AreEqual(99,p.stock[0]);
        Assert.False(Economy.Apply(p,"bois","B01",0));
        Assert.False(Economy.Apply(p,"inconnu","B01",0));
    }

    [Test] public void Recover()
    {
        Assert.True(game.Execute(new Order("B01",0)));
        var next=new GameSession(store);
        Assert.True(next.State.dock);
        CollectionAssert.AreEqual(new[]{2,1,0},next.State.stock);
        next.Execute(new Order("bois",1));
        File.Copy(store.Current,store.Temp);
        File.WriteAllText(store.Current,"illisible");
        var recovered=new GameSession(store);
        Assert.That(recovered.Notice,Does.Contain("récupérée"));
        Assert.AreEqual(2,recovered.State.revision);
        Assert.True(recovered.Execute(new Order("pierre",2)));
        File.WriteAllText(store.Current,"illisible");
        var backup=new GameSession(store);
        Assert.True(backup.State.dock);
        Assert.AreEqual(2,backup.State.revision);
        Assert.False(store.Save(new Profile()));
    }

    [Test] public void FutureAndDamage()
    {
        Directory.CreateDirectory(root);
        File.WriteAllText(store.Current,"{\"schemaVersion\":99}");
        var future=new GameSession(store);
        Assert.True(future.Locked);
        Assert.False(future.ArchiveAndRestart());
        Assert.False(future.Execute(new Order("bois",0)));
        StringAssert.Contains("99",File.ReadAllText(store.Current));
        File.WriteAllText(store.Current,"?");
        File.WriteAllText(store.Backup,"!");
        var damaged=new GameSession(store);
        Assert.True(damaged.Locked);
        Assert.False(damaged.Execute(new Order("bois",0)));
        Assert.AreEqual("!",File.ReadAllText(store.Backup));
        Assert.True(damaged.ArchiveAndRestart());
        Assert.AreEqual(1,Directory.GetDirectories(root).Length);
    }

    sealed class FullDisk : ISaveStore
    {
        public bool full=true;
        public LoadResult Load()=>new LoadResult(new Profile());
        public bool Save(Profile p)
        {
            if(full) throw new IOException("disque plein");
            return true;
        }
        public bool Archive()=>false;
    }
    [Test] public void Retry()
    {
        var disk=new FullDisk();
        var session=new GameSession(disk);
        session.Execute(new Order("B01",0));
        Assert.True(session.Pending);
        Assert.False(session.Execute(new Order("bois",1)));
        disk.full=false;
        Assert.True(session.Retry());
        Assert.False(session.Pending);
        Assert.AreEqual(1,session.State.revision);
        Assert.True(session.State.dock);
    }
}

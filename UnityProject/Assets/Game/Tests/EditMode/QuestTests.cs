using NUnit.Framework;
using Valley.Domain;
using Valley.Application;
using Valley.Infrastructure;
using System.IO;

public class QuestTests
{
    string root;
    FileStore store;
    GameSession game;
    [SetUp] public void Create()
    {
        root=Path.Combine(Path.GetTempPath(),"Q01-"+System.Guid.NewGuid());
        store=new FileStore(root);
        game=new GameSession(store);
    }
    [TearDown] public void Remove()
    {
        if(Directory.Exists(root)) Directory.Delete(root,true);
    }

    [Test] public void Timing()
    {
        var fish=new Fishing(false);
        fish.Advance(1.99);
        Assert.False(fish.Strike());
        fish.Advance(.2);
        Assert.False(fish.Strike());
        Assert.AreEqual(1,fish.Misses);
        fish.Advance(4-2.19);
        fish.Advance(2);
        Assert.True(fish.Strike());
        Assert.False(fish.Strike());
        fish.Advance(5.5);
        Assert.True(fish.Strike());
        Assert.True(fish.Complete);
        Assert.False(fish.Strike());
    }

    [Test] public void HelpAndCalm()
    {
        var fish=new Fishing(false);
        fish.Strike();
        fish.Advance(4);
        fish.Strike();
        Assert.True(fish.CanAssist);
        fish.Assist();
        fish.Advance(15);
        Assert.True(fish.Strike());
        fish.Advance(10);
        Assert.True(fish.Strike());
        var calm=new Fishing(true);
        calm.Advance(10);
        Assert.True(calm.Ready);
    }

    [TestCase(true,1)]
    [TestCase(false,2)]
    public void Quest(bool delegateFishing,int answer)
    {
        Assert.False(game.BeginFishing());
        Assert.False(game.Light());
        Assert.True(game.Execute(new Order("B01",0)));
        Assert.True(game.BeginFishing());
        Assert.False(game.FinishFishing(false));
        game=new GameSession(store);
        Assert.True(game.State.fishing);
        Assert.False(game.State.memory);
        game.CancelFishing();
        Assert.True(game.BeginFishing());
        if(!delegateFishing)
        {
            game.Round.Advance(2);
            game.Round.Strike();
            game.Round.Advance(4);
            game.Round.Strike();
        }
        Assert.True(game.FinishFishing(delegateFishing));
        Assert.False(game.FinishFishing(delegateFishing));
        game=new GameSession(store);
        Assert.True(game.State.memory);
        Assert.False(game.State.fishing);
        Assert.True(game.Answer(answer));
        Assert.False(game.Light());
        Assert.True(game.Examine());
        Assert.True(game.Light());
        Assert.False(game.Light());
        game=new GameSession(store);
        Assert.True(game.State.lit);
        Assert.True(game.BeginFishing());
        Assert.True(game.FinishFishing(true));
        Assert.True(game.State.lit);
        CollectionAssert.AreEqual(new[]{2,1,0},game.State.stock);
    }

    [Test] public void UpgradeCopy()
    {
        Directory.CreateDirectory(root);
        const string old=@"{""schemaVersion"":1,""contentVersion"":1,""revision"":3,""utc"":"""",""lastOrder"":"""",""stock"":[2,1,0],""dock"":true,""village"":true,""x"":6,""y"":8,""zoom"":1.25}";
        File.WriteAllText(store.Current,old);
        game=new GameSession(store);
        Assert.False(game.Locked);
        Assert.True(game.State.dock);
        Assert.AreEqual(2,game.State.schemaVersion);
        Assert.True(game.Examine());
        Assert.AreEqual(old,File.ReadAllText(store.Backup));
    }
}

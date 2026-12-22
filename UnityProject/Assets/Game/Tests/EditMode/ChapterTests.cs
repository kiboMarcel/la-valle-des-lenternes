using System.IO;
using NUnit.Framework;
using Valley.Application;
using Valley.Domain;
using Valley.Infrastructure;

public class ChapterTests
{
    [Test] public void UpgradeP03()
    {
        string root=Path.Combine(Path.GetTempPath(),"P03-"+System.Guid.NewGuid());
        try
        {
            Directory.CreateDirectory(root);
            var store=new FileStore(root);
            var old=UnityEngine.JsonUtility.ToJson(new Profile {
                schemaVersion=2,revision=10,stock=new[]{2,1,0},dock=true,lit=true,
                examined=true,memory=true,answer=1,best=2,x=8,y=8
            });
            old=old.Substring(0,old.IndexOf(",\"sora\":",System.StringComparison.Ordinal))+"}";
            File.WriteAllText(store.Current,old);
            var game=new GameSession(store);
            Assert.AreEqual(3,game.State.schemaVersion);
            Assert.AreEqual(2,game.State.Zones);
            Assert.AreEqual(2,game.State.best);
            Assert.True(game.MeetSora());
            Assert.AreEqual(old,File.ReadAllText(store.Backup));
        }
        finally { if(Directory.Exists(root)) Directory.Delete(root,true); }
    }
    [Test] public void Gates()
    {
        var m=new Shore { Zones=2 };
        Assert.AreEqual("",m.Plan((26,8)));
        CollectionAssert.Contains(m.Path,(15,8));
        CollectionAssert.Contains(m.Path,(16,8));
        Assert.AreNotEqual("",m.Plan((24,16)));
        m.Zones=3;
        Assert.AreEqual("",m.Plan((24,27)));
        CollectionAssert.Contains(m.Path,(24,15));
        CollectionAssert.Contains(m.Path,(24,16));
        Assert.AreNotEqual("",m.Plan((3,21)));
    }

    [Test] public void Puzzles()
    {
        var braid=new Puzzle(2,0);
        braid.Play(0); braid.Play(1); braid.Play(0);
        Assert.AreEqual(2,braid.Progress);
        Assert.AreEqual(2,braid.Hint);
        braid.Play(2); braid.Play(1); braid.Play(0);
        Assert.True(braid.Done);
        int wins=0;
        for(int mask=0;mask<8;mask++)
        {
            var board=new Puzzle(3,0);
            for(int i=0;i<3;i++) if((mask&(1<<i))!=0) board.Play(i);
            if(board.Done) wins++;
        }
        Assert.AreEqual(1,wins);
        var guided=new Puzzle(3,0);
        for(int i=0;i<3;i++) guided.Play(guided.Hint);
        Assert.True(guided.Done);
    }

    [TestCase(1,true)]
    [TestCase(2,false)]
    public void TwoEndings(int choice,bool delegated)
    {
        string root=Path.Combine(Path.GetTempPath(),"End-"+System.Guid.NewGuid());
        try
        {
            var store=new FileStore(root);
            var game=new GameSession(store);
            bool Order(string id,string building)=>game.Execute(new Order(id,game.State.revision,building));
            Assert.True(Order("B01","B01"));
            game.Examine(); game.BeginFishing();
            if(!delegated)
            {
                game.Round.Advance(2); game.Round.Strike();
                game.Round.Advance(4); game.Round.Strike();
            }
            game.FinishFishing(delegated); game.Answer(1); game.Light();
            foreach(int n in new[]{2,3})
            {
                var id="B0"+n;
                Assert.False(Order(id,id));
                Assert.True(Order("lot",id));
                Assert.False(game.State.Built(n));
                Assert.True(Order(id,id));
                Assert.False(Order(id,id));
                Assert.True(game.BeginPuzzle(n));
                if(!delegated)
                {
                    Assert.False(game.FinishPuzzle(false));
                    while(!game.Board.Done) game.Board.Play(game.Board.Hint);
                }
                Assert.True(game.FinishPuzzle(delegated));
                Assert.False(game.FinishPuzzle(true));
                if(n==2)
                {
                    Assert.False(game.Hang());
                    game.MeetSora();
                    Assert.True(game.Hang());
                }
            }
            CollectionAssert.AreEqual(new[]{0,0,0},game.State.stock);
            Assert.False(game.End(choice));
            game.ReadStone(); game.MeetYui();
            game=new GameSession(store);
            Assert.AreEqual(0,game.State.ending);
            Assert.True(game.End(choice));
            Assert.False(game.End(3-choice));
            Assert.True(game.SwitchScene());
            game=new GameSession(store);
            Assert.AreEqual(choice,game.State.ending);
            Assert.AreEqual(3-choice,game.State.scenery);
        }
        finally { if(Directory.Exists(root)) Directory.Delete(root,true); }
    }
}

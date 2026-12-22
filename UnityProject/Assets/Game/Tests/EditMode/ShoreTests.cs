using NUnit.Framework;
using Valley.Domain;

public class ShoreTests
{
    [Test]
    public void ProjectionAndRoutes()
    {
        for(int x=0;x<16;x++)
        for(int y=0;y<16;y++)
            Assert.AreEqual((x,y), Shore.Cell(64*(x-y), -32*(x+y)));
        var s = new Shore();
        Assert.AreEqual("",s.Plan((14,8)));
        Assert.AreEqual(10,s.Path.Count);
        while(s.Path.Count>0)
        {
            var (x,y)=s.Position;
            s.Step();
            Assert.AreEqual(1,System.Math.Abs(x-s.Position.x)+System.Math.Abs(y-s.Position.y));
            Assert.IsFalse(s.Blocked.Contains(s.Position));
        }
        Assert.AreEqual((14,8),s.Position);
    }

    [Test]
    public void Unreachable()
    {
        var s = new Shore();
        Assert.That(s.Plan((16,8)),Does.Contain("lanterne"));
        s.Blocked.UnionWith(new[]{(1,0),(0,1)});
        Assert.That(s.Plan((0,0)),Does.Contain("bloqué"));
        Assert.AreEqual((6,8),s.Position);
        Assert.IsEmpty(s.Path);
    }
}

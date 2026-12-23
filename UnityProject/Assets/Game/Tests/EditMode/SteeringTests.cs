using NUnit.Framework;
using Valley.Domain;
using System;

public class SteeringTests
{
    [Test] public void BrushPastBuildingCorners()
    {
        var s=new Shore {Zones=3};
        for(int id=1;id<=3;id++)
        foreach(int dx in new[]{-1,1})
        foreach(int dy in new[]{-1,1})
        foreach(bool horizontal in new[]{true,false})
        {
            var a=Shore.Anchor(id);
            int x=a.x+(dx>0?-1:2),y=a.y+(dy>0?-1:2);
            s.Restore(x,y);
            void Walk(int u,int v,double t)=>s.Move(64*(u-v),-32*(u+v),t);
            Walk(horizontal?0:dx,horizontal?dy:0,.46);
            for(int i=0;i<90;i++)
            {
                Walk(horizontal?dx:0,horizontal?0:dy,1.0/30);
                Assert.IsFalse(s.Blocked.Contains(s.Position));
            }
            Assert.AreEqual(horizontal?(x+3*dx,y):(x,y+3*dy),s.Position);
        }
    }
    [Test] public void SolidBuildingsFromAllSides()
    {
        var s=new Shore {Zones=3};
        for(int id=1;id<=3;id++)
        for(int lane=0;lane<2;lane++)
        {
            var a=Shore.Anchor(id);
            void Approach(int x,int y,int dx,int dy)
            {
                s.Restore(x,y);
                s.Move(64*(dx-dy),-32*(dx+dy),3);
                Assert.AreEqual((x,y),s.Position);
                Assert.LessOrEqual(Math.Abs(s.X-x)+Math.Abs(s.Y-y),.321);
            }
            Approach(a.x-1,a.y+lane,1,0);
            Approach(a.x+2,a.y+lane,-1,0);
            Approach(a.x+lane,a.y-1,0,1);
            Approach(a.x+lane,a.y+2,0,-1);
        }
    }
    [Test] public void ProjectedSpeed()
    {
        Assert.AreEqual(3,Shore.PixelsPerDp(0));
        Assert.AreEqual(3,Shore.PixelsPerDp(10000));
        foreach(int radius in new[]{0,10,45,65,120})
        for(int i=0;i<8;i++)
        {
            double a=i*Math.PI/4;
            var v=Shore.Velocity(radius*Math.Cos(a),radius*Math.Sin(a));
            int speed=radius<=10?0:radius==45?128:256;
            Assert.AreEqual(speed*Math.Cos(a),v.u,.001);
            Assert.AreEqual(speed*Math.Sin(a),v.v,.001);
        }
    }

    [Test] public void GatesAndCorners()
    {
        var s=new Shore();
        void Cross(int x,int y,bool down,bool pass)
        {
            s.Restore(x,y);
            s.Move(down?-64:64,-32,1);
            Assert.AreEqual(pass?(down?(x,y+1):(x+1,y)):(x,y),s.Position);
        }
        Cross(15,8,false,false);
        s.Zones=2;
        Cross(15,8,false,true);
        Cross(15,7,false,false);
        Cross(24,15,true,false);
        s.Zones=3;
        Cross(24,15,true,true);
        Cross(23,15,true,false);
        s.Restore(11,7);
        s.Move(0,-256,.5);
        Assert.Greater(s.X,12);
        // Glissement permis le long de la face nord du ponton.
        Assert.LessOrEqual(s.Y,7.321);
        s.Restore(5,5);
        s.Blocked.Add((6,5));
        s.Blocked.Add((5,6));
        s.Move(0,-256,5);
        Assert.AreEqual((5,5),s.Position);
        s.Restore(0,0);
        s.Move(0,256,8);
        Assert.AreEqual((0,0),s.Position);
        s.Restore(11,8);
        s.Move(64,-32,8);
        Assert.AreEqual((11,8),s.Position);
    }
}

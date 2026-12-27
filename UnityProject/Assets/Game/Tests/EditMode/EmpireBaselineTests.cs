using System;
using System.IO;
using NUnit.Framework;
using UnityEngine;
using Valley.Infrastructure;

public class EmpireBaselineTests
{
    [TestCase("neuf",4)]
    [TestCase("L1",4)]
    [TestCase("L2",4)]
    [TestCase("L3",4)]
    [TestCase("L3-fin2",4)]
    [TestCase("reglages",4)]
    [TestCase("peche",4)]
    [TestCase("enigme2",4)]
    [TestCase("enigme3",4)]
    [TestCase("v1",1)]
    [TestCase("v2",2)]
    [TestCase("v3",3)]
    public void TransferKeepsProgress(string name,int version)
    {
        var path=Path.Combine(Application.dataPath,"..","..","specs","preuves","E00","profils",name+".json");
        var source=File.ReadAllText(path);
        StringAssert.StartsWith("{\"schemaVersion\":"+version+",",source);
        var root=Path.Combine(Path.GetTempPath(),"Empire-"+Guid.NewGuid());
        Directory.CreateDirectory(root);
        try
        {
            var store=new FileStore(root);
            File.WriteAllText(store.Current,source);
            var original=store.Load().Profile;
            Assert.NotNull(original);
            Assert.AreEqual(4,original.schemaVersion);
            var export=store.Export();
            if(version==4) Assert.AreEqual(source,export);
            Assert.AreEqual(source,File.ReadAllText(store.Current));
            var copy=original.Copy();
            copy.stock[0]=98;
            copy.life.plots[0]=99;
            Assert.AreEqual(export,JsonUtility.ToJson(original));
            var target=new FileStore(Path.Combine(root,"import"));
            Assert.True(target.Import(export,0));
            Assert.False(target.Import(export,0));
            var loaded=new FileStore(Path.Combine(root,"import")).Load().Profile;
            Assert.AreEqual(1,loaded.revision);
            loaded.revision=original.revision;
            loaded.utc=original.utc;
            Assert.AreEqual(export,JsonUtility.ToJson(loaded));
            Assert.AreEqual(source,File.ReadAllText(path));
        }
        finally { Directory.Delete(root,true); }
    }
}

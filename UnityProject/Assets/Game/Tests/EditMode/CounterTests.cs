using NUnit.Framework;
using UnityEngine;
using Valley.Infrastructure;

public class CounterTests
{
    [Test]
    public void IncrementSurvivesRecreation()
    {
        string key = "test." + System.Guid.NewGuid();
        try
        {
            var counter = new LocalCounter(key);
            Assert.AreEqual(0, counter.Value);
            counter.Increment();
            Assert.AreEqual(1, new LocalCounter(key).Value);
        }
        finally
        {
            PlayerPrefs.DeleteKey(key);
            PlayerPrefs.Save();
        }
    }
}

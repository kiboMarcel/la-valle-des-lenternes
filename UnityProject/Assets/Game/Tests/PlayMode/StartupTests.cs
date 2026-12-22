using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;
using Valley.Bootstrap;

public class StartupTests : IsolatedProfile
{
    [UnityTest]
    public IEnumerator BootOpensWorldAndClickUpdatesLabel()
    {
        string key = "test." + System.Guid.NewGuid();
        Startup.CounterKey = key;
        try
        {
            yield return SceneManager.LoadSceneAsync("Boot");
            for (int i = 0; i < 300 && GameObject.Find("Pause") == null; i++)
                yield return null;
            Assert.AreEqual("World", SceneManager.GetActiveScene().name);
            GameObject.Find("Pause").GetComponent<Button>().onClick.Invoke();
            var button = GameObject.Find("Increment").GetComponent<Button>();
            button.onClick.Invoke();
            Assert.AreEqual("Compteur : 1", button.GetComponentInChildren<Text>().text);
            Assert.AreEqual(1, PlayerPrefs.GetInt(key));
        }
        finally
        {
            Startup.CounterKey = Startup.DefaultKey;
            PlayerPrefs.DeleteKey(key);
            PlayerPrefs.Save();
        }
    }
}

using UnityEngine;
using UnityEngine.SceneManagement;
using Valley.Infrastructure;
using Valley.Presentation;
using Valley.Application;
using System.IO;

namespace Valley.Bootstrap
{
    public sealed class Startup : MonoBehaviour
    {
        public const string DefaultKey = "p00.counter.v1";
        public static string CounterKey = DefaultKey;
        public static string TestDirectory;

        void Start()
        {
            if (gameObject.scene.name == "Boot")
                SceneManager.LoadSceneAsync("World");
            else
            {
                string root=TestDirectory??Path.Combine(UnityEngine.Application.persistentDataPath,"rive");
                var session=new GameSession(new FileStore(root));
                gameObject.AddComponent<ShoreView>().Setup(new LocalCounter(CounterKey),session);
            }
        }
    }
}

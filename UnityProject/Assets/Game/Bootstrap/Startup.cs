using UnityEngine;
using UnityEngine.SceneManagement;
using Valley.Infrastructure;
using Valley.Presentation;

namespace Valley.Bootstrap
{
    public sealed class Startup : MonoBehaviour
    {
        public const string DefaultKey = "p00.counter.v1";
        public static string CounterKey = DefaultKey;

        void Start()
        {
            if (gameObject.scene.name == "Boot")
                SceneManager.LoadSceneAsync("World");
            else
                gameObject.AddComponent<ShoreView>().Setup(new LocalCounter(CounterKey));
        }
    }
}

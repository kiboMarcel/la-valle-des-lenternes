using UnityEngine;
using Valley.Application;
using Valley.Domain;

namespace Valley.Infrastructure
{
    public sealed class LocalCounter : ICounter
    {
        readonly string key;
        public LocalCounter(string key) => this.key = key;
        public int Value => PlayerPrefs.GetInt(key, 0);

        public void Increment()
        {
            PlayerPrefs.SetInt(key, Counter.Next(Value));
            PlayerPrefs.Save();
        }
    }
}

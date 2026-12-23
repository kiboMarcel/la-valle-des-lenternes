using System.Collections;
using System.Collections.Generic;
using Unity.Profiling;
using Unity.Profiling.LowLevel.Unsafe;
using UnityEngine;

namespace Valley.Presentation
{
    // Instrumentation locale de la seule copie testp06. Aucun envoi réseau.
    public sealed class DeviceSample : MonoBehaviour
    {
        sealed class Counter
        {
            public string Name,Unit;
            public ProfilerRecorder Reader;
            public long Total,Peak;
            public int Count;
        }
        readonly List<Counter> counters=new List<Counter>();
        internal static bool Active {get; private set;}
        internal static long MeshTicks;
        internal static int MeshCount;

        static void Report(string message)
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            using var log=new AndroidJavaClass("android.util.Log");
            log.CallStatic<int>("i","ValleyC05",message);
#else
            Debug.Log(message);
#endif
        }

        IEnumerator Start()
        {
            var end=new WaitForEndOfFrame();
            yield return null;
            yield return end;
            Report("WORLD_READY");
            // Laisser passer le chargement et la mise en route des sources audio.
            yield return new WaitForSecondsRealtime(2);
            var handles=new List<ProfilerRecorderHandle>();
            ProfilerRecorderHandle.GetAvailable(handles);
            foreach(var handle in handles)
            {
                var desc=ProfilerRecorderHandle.GetDescription(handle);
                if(desc.Name!="Main Thread" && desc.Name!="GPU Frame Time" &&
                   desc.Name!="GC Allocated In Frame" && desc.Name!="Canvas.BuildBatch" &&
                   desc.Name!="Canvas.SendWillRenderCanvases") continue;
                var reader=ProfilerRecorder.StartNew(desc.Category,desc.Name);
                if(reader.Valid)
                    counters.Add(new Counter{Name=desc.Name,Unit=desc.UnitType.ToString(),Reader=reader});
                else reader.Dispose();
            }
            yield return end;
            MeshCount=0;
            MeshTicks=0;
            Active=true;
            for(int i=0;i<300;i++)
            {
                yield return end;
                foreach(var item in counters)
                {
                    if(item.Reader.Count==0) continue;
                    long value=item.Reader.LastValue;
                    item.Total+=value;
                    item.Peak=System.Math.Max(value,item.Peak);
                    item.Count++;
                }
            }
            Active=false;
            foreach(var item in counters)
                Report($"{item.Name} {item.Unit} samples={item.Count} total={item.Total} peak={item.Peak}");
            Report($"WORLD_MESH frames=300 builds={MeshCount} ticks={MeshTicks} frequency={System.Diagnostics.Stopwatch.Frequency}");
            Release();
        }

        void Release()
        {
            Active=false;
            foreach(var item in counters) item.Reader.Dispose();
            counters.Clear();
        }
        void OnDestroy()=>Release();
    }
}

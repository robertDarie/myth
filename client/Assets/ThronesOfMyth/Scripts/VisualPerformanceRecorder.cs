using System;
using System.IO;
using UnityEngine;
namespace ThronesOfMyth
{
    // Opt-in acceptance tool. Normal builds create no recorder and reserve no key.
    public sealed class VisualPerformanceRecorder : MonoBehaviour
    {
        [Serializable] private sealed class Report
        {
            public string unityVersion,platform,cpu,gpu,context,recordedAtUtc,qualityName;
            public int width,height,frames,systemMemoryMB,graphicsMemoryMB,vSync,targetFrameRate,gen0Collections,startFrame,endFrame,warningCount,errorCount;
            public int qualityLevel,antiAliasing,cityRenderSamples;
            public float shadowDistance;
            public float averageFrameMs,medianFrameMs,p95FrameMs,maxFrameMs,uiScale;
            public double realtimeStart,realtimeEnd,warmupSeconds;
            public long managedHeapStart,managedHeapEnd;
            public bool mixedPages,configurationChanged,focusInterrupted,legacyLighting,manualTrigger=true;
            public string note="Standalone frame intervals including vsync/frame cap; not GPU/CPU timings or proof of a memory leak. Opt-in capture only.";
        }
        private readonly float[] samples=new float[600];
        private int count;
        private bool recording,warming,mixedPages,configurationChanged,focusInterrupted;
        private int captureWidth,captureHeight,captureVsync,captureCap,captureQuality,captureAA,cityRenderSamples,startFrame,warningCount,errorCount;
        private float captureShadow;
        private double warmupUntil,realtimeStart;
        private long heapStart;
        private int collectionsStart;
        private PrototypeClient client;
        private InterfacePage page;
        private string context;
        private string outputFile;
        private float scale;
        private bool autoArmed,autoIgnoreFocus;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Initialize()
        {
            var arguments=Environment.GetCommandLineArgs();
            if(Array.IndexOf(arguments,"--thrones-profile")<0&&Array.IndexOf(arguments,"--thrones-profile-auto")<0)return;
            string output=null;
            int outputArgument=Array.IndexOf(arguments,"--thrones-profile-output");
            if(outputArgument>=0)
            {
                try
                {
                    if(outputArgument+1>=arguments.Length||!Path.IsPathRooted(arguments[outputArgument+1]))throw new ArgumentException("Supply an absolute JSON file path.");
                    output=Path.GetFullPath(arguments[outputArgument+1]);
                }
                catch(Exception error){Debug.LogWarning("Visual profiler output is invalid: "+error.Message);return;}
            }
            var root=new GameObject("Opt-in visual performance recorder");DontDestroyOnLoad(root);
            var recorder=root.AddComponent<VisualPerformanceRecorder>();
            recorder.outputFile=output;
            if(Array.IndexOf(arguments,"--thrones-profile-auto")>=0){recorder.autoArmed=true;recorder.autoIgnoreFocus=true;}
            Debug.Log("Visual profiler ready. F8 starts a 12-second warmup then 600 frames. Results: "+(output??Path.Combine(Application.persistentDataPath,"VisualReview")));
        }
        private void Start()
        {
            if(!autoArmed)return;
            client=FindFirstObjectByType<PrototypeClient>();
            if(client==null)return;
            warmupUntil=Time.realtimeSinceStartupAsDouble+8;warming=true;
        }
        private void Update()
        {
            if(Input.GetKeyDown(KeyCode.F8))
            {
                // A fixed-path acceptance capture is one complete sample. The existing
                // interactive recorder can still finish early and collect another sample.
                if(recording){if(outputFile==null)Finish();return;}
                if(warming)return;
                client=FindFirstObjectByType<PrototypeClient>();if(client==null)return;
                warmupUntil=Time.realtimeSinceStartupAsDouble+12;warming=true;return;
            }
            if(warming)
            {
                if(client==null){client=FindFirstObjectByType<PrototypeClient>();if(client==null){warming=false;return;}}
                if((!autoIgnoreFocus&&!Application.isFocused)||Time.realtimeSinceStartupAsDouble<warmupUntil)return;
                warming=false;count=0;mixedPages=false;configurationChanged=false;focusInterrupted=false;warningCount=0;errorCount=0;
                captureWidth=Screen.width;captureHeight=Screen.height;captureVsync=QualitySettings.vSyncCount;captureCap=Application.targetFrameRate;page=client.ReviewPage;context=page.ToString();scale=client.ReviewUiScale;
                captureQuality=QualitySettings.GetQualityLevel();captureAA=QualitySettings.antiAliasing;captureShadow=QualitySettings.shadowDistance;cityRenderSamples=0;
                if(page==InterfacePage.City)foreach(var target in Resources.FindObjectsOfTypeAll<RenderTexture>())if(target.name=="City overview render"){cityRenderSamples=target.antiAliasing;break;}
                heapStart=GC.GetTotalMemory(false);collectionsStart=GC.CollectionCount(0);startFrame=Time.frameCount;realtimeStart=Time.realtimeSinceStartupAsDouble;
                Application.logMessageReceived+=CountLog;recording=true;return;
            }
        }
        private void LateUpdate()
        {
            // Start with the next full frame interval after the warmup boundary.
            if(!recording||Time.frameCount==startFrame)return;
            if(!Application.isFocused){if(!autoIgnoreFocus){focusInterrupted=true;return;}focusInterrupted=true;}
            if(Screen.width!=captureWidth||Screen.height!=captureHeight||QualitySettings.vSyncCount!=captureVsync||Application.targetFrameRate!=captureCap||QualitySettings.GetQualityLevel()!=captureQuality||QualitySettings.antiAliasing!=captureAA||Mathf.Abs(QualitySettings.shadowDistance-captureShadow)>.001f||client!=null&&Mathf.Abs(client.ReviewUiScale-scale)>.001f)configurationChanged=true;
            if(client!=null&&client.ReviewPage!=page)mixedPages=true;
            samples[count++]=Time.unscaledDeltaTime*1000;
            if(count==samples.Length)Finish();
        }
        private void Finish()
        {
            recording=false;Application.logMessageReceived-=CountLog;if(count==0)return;
            long heapEnd=GC.GetTotalMemory(false);int collections=GC.CollectionCount(0)-collectionsStart;
            double realtimeEnd=Time.realtimeSinceStartupAsDouble;int endFrame=Time.frameCount;
            var sorted=new float[count];Array.Copy(samples,sorted,count);Array.Sort(sorted);float sum=0;foreach(float sample in sorted)sum+=sample;
            var report=new Report{unityVersion=Application.unityVersion,platform=Application.platform.ToString(),cpu=SystemInfo.processorType,gpu=SystemInfo.graphicsDeviceName,width=captureWidth,height=captureHeight,frames=count,systemMemoryMB=SystemInfo.systemMemorySize,graphicsMemoryMB=SystemInfo.graphicsMemorySize,vSync=captureVsync,targetFrameRate=captureCap,context=context,uiScale=scale,mixedPages=mixedPages,configurationChanged=configurationChanged,focusInterrupted=focusInterrupted,legacyLighting=WorldArtFactory.UseLegacyLighting,recordedAtUtc=DateTime.UtcNow.ToString("o"),startFrame=startFrame,endFrame=endFrame,realtimeStart=realtimeStart,realtimeEnd=realtimeEnd,warmupSeconds=12,warningCount=warningCount,errorCount=errorCount,averageFrameMs=sum/count,medianFrameMs=sorted[count/2],p95FrameMs=sorted[Mathf.CeilToInt(count*.95f)-1],maxFrameMs=sorted[count-1],managedHeapStart=heapStart,managedHeapEnd=heapEnd,gen0Collections=collections};
            report.qualityLevel=captureQuality;report.qualityName=QualitySettings.names[captureQuality];report.antiAliasing=captureAA;report.shadowDistance=captureShadow;report.cityRenderSamples=cityRenderSamples;
            try
            {
                string folder=outputFile==null?Path.Combine(Application.persistentDataPath,"VisualReview"):Path.GetDirectoryName(outputFile);Directory.CreateDirectory(folder);
                string file=outputFile??Path.Combine(folder,"performance-"+DateTime.UtcNow.ToString("yyyyMMdd-HHmmss-fff")+".json");
                string temporary=file+".tmp";File.WriteAllText(temporary,JsonUtility.ToJson(report,true));
                if(File.Exists(file))File.Replace(temporary,file,null);else File.Move(temporary,file);
                Debug.Log("Visual performance report saved: "+file);
            }
            catch(Exception error){Debug.LogWarning("Could not save visual performance capture: "+error.Message);}
            if(outputFile!=null){enabled=false;Destroy(gameObject);}
        }
        private void CountLog(string message,string stackTrace,LogType type)
        {
            if(type==LogType.Warning)warningCount++;
            else if(type==LogType.Error||type==LogType.Assert||type==LogType.Exception)errorCount++;
        }
        private void OnDestroy(){Application.logMessageReceived-=CountLog;}
    }
}

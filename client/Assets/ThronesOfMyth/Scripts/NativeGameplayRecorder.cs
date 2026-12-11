using System;
using System.Collections;
using System.IO;
using UnityEngine;
namespace ThronesOfMyth
{
    // Explicit QA opt-in: records the game's rendered backbuffer, never the desktop.
    public sealed class NativeGameplayRecorder : MonoBehaviour
    {
        private bool recording;
        private string folder;
        private bool autoArmed;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Initialize()
        {
            var args=Environment.GetCommandLineArgs();
            if(Array.IndexOf(args,"--thrones-record")<0&&Array.IndexOf(args,"--thrones-record-auto")<0)return;
            var root=new GameObject("Opt-in gameplay recorder",typeof(NativeGameplayRecorder));
            DontDestroyOnLoad(root);
            if(Array.IndexOf(args,"--thrones-record-auto")>=0)root.GetComponent<NativeGameplayRecorder>().autoArmed=true;
        }
        private void Start(){if(autoArmed)StartCoroutine(Record());}
        private void Update(){if(Input.GetKeyDown(KeyCode.F11)){if(recording)recording=false;else StartCoroutine(Record());}}
        private IEnumerator Record()
        {
            if(recording)yield break;
            folder=Path.Combine(Application.persistentDataPath,"GameplayQA",DateTime.UtcNow.ToString("yyyyMMdd-HHmmss"));Directory.CreateDirectory(folder);
            Debug.Log("GAMEPLAY_QA recording 5fps rendered player frames: "+folder);recording=true;int frame=0;float start=Time.realtimeSinceStartup,next=start;
            float limit=autoArmed?(TimberRoadPresentation.Enabled?70f:45f):180f;
            while(recording&&Time.realtimeSinceStartup-start<limit){
                yield return new WaitForEndOfFrame();
                if(Time.realtimeSinceStartup<next)continue;
                var image=ScreenCapture.CaptureScreenshotAsTexture();try{File.WriteAllBytes(Path.Combine(folder,(frame++).ToString("D6")+".jpg"),image.EncodeToJPG(80));}finally{Destroy(image);}
                next=start+frame*.2f;
            }
            recording=false;File.WriteAllText(Path.Combine(folder,"capture.txt"),"Actual continuous native player capture; target5fps; frames="+frame+"; elapsed="+(Time.realtimeSinceStartup-start)+"; recording overhead: do not use for representative timing."+(autoArmed?" auto":""));Debug.Log("GAMEPLAY_QA finished: "+folder);
            // Playtest / morning review own process lifetime when both flags are present.
            bool playtestOwnsQuit = Array.IndexOf(Environment.GetCommandLineArgs(), "--thrones-timber-road-playtest") >= 0
                || Array.IndexOf(Environment.GetCommandLineArgs(), "--thrones-timber-road-morning-review") >= 0;
            if (autoArmed && !playtestOwnsQuit) Application.Quit();
        }
    }
}

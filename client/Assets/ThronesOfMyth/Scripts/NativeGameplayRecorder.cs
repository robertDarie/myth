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
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Initialize(){if(Array.IndexOf(Environment.GetCommandLineArgs(),"--thrones-record")<0)return;DontDestroyOnLoad(new GameObject("Opt-in gameplay recorder",typeof(NativeGameplayRecorder)));}
        private void Update(){if(Input.GetKeyDown(KeyCode.F11)){if(recording)recording=false;else StartCoroutine(Record());}}
        private IEnumerator Record()
        {
            folder=Path.Combine(Application.persistentDataPath,"GameplayQA",DateTime.UtcNow.ToString("yyyyMMdd-HHmmss"));Directory.CreateDirectory(folder);
            Debug.Log("GAMEPLAY_QA recording 5fps rendered player frames: "+folder);recording=true;int frame=0;float start=Time.realtimeSinceStartup,next=start;
            while(recording&&Time.realtimeSinceStartup-start<180){
                yield return new WaitForEndOfFrame();
                if(Time.realtimeSinceStartup<next)continue;
                var image=ScreenCapture.CaptureScreenshotAsTexture();try{File.WriteAllBytes(Path.Combine(folder,(frame++).ToString("D6")+".jpg"),image.EncodeToJPG(80));}finally{Destroy(image);}
                next=start+frame*.2f;
            }
            recording=false;File.WriteAllText(Path.Combine(folder,"capture.txt"),"Actual continuous native player capture; target5fps; frames="+frame+"; elapsed="+(Time.realtimeSinceStartup-start)+"; recording overhead: do not use for representative timing.");Debug.Log("GAMEPLAY_QA finished: "+folder);
        }
    }
}

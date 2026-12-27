using UnityEngine;
using UnityEngine.SceneManagement;
namespace PilotSimulator.Core {
 public sealed class SimulatorBootstrap : MonoBehaviour {
  private static SimulatorBootstrap instance;
  [SerializeField, Range(30,120)] private int targetFrameRate=60;
  public static SimulatorBootstrap Instance => instance;
  private void Awake() {
   if(instance!=null && instance!=this){Destroy(gameObject);return;}
   instance=this; DontDestroyOnLoad(gameObject);
   Application.targetFrameRate=targetFrameRate; QualitySettings.vSyncCount=0;
   SceneManager.sceneLoaded+=OnSceneLoaded;
   Debug.Log("Pilot Simulator Unity runtime initialized.");
  }
  private void OnDestroy(){if(instance!=this)return;SceneManager.sceneLoaded-=OnSceneLoaded;instance=null;}
  private void OnSceneLoaded(Scene scene,LoadSceneMode mode){Debug.Log("Loaded scene: "+scene.name);}
 }
}
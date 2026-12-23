using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using System.IO;
using Vuforia;
public static class VerifyTrail{
 public static void Run(){
 var scene=EditorSceneManager.OpenScene("Assets/ForestLive.unity");
 var obs=Object.FindObjectOfType<ForestObserver>();
 var cfg=VuforiaConfiguration.Instance;
 var img=Resources.Load<Texture2D>("ForestTrail");
 Debug.Log("TRAILVERIFY: cfg="+AssetDatabase.GetAssetPath(cfg)+" keylen="+(cfg.Vuforia.LicenseKey??"").Length+" match="+(cfg.Vuforia.LicenseKey==File.ReadAllText("UserSettings/TrailAR.license").Trim())+" mode="+cfg.PlayMode.PlayModeType+" observer="+(obs!=null)+" prefab="+(obs&&obs.campPrefab)+" behaviour="+(obs&&obs.GetComponent<VuforiaBehaviour>())+" img="+img.isReadable);
 if(!obs||!obs.campPrefab||!obs.GetComponent<VuforiaBehaviour>()||!img.isReadable||cfg.Vuforia.LicenseKey!=File.ReadAllText("UserSettings/TrailAR.license").Trim()||cfg.PlayMode.PlayModeType!=PlayModeType.WEBCAM)throw new System.Exception("Missing setup");
 Debug.Log("TRAILVERIFY: references and local license reloaded, edit mode only");
 var obj=Object.Instantiate(obs.campPrefab);obj.transform.localScale=Vector3.one*obs.widthMetres;obj.SendMessage("Start");
 var b=new Bounds(Vector3.zero,Vector3.zero);foreach(var renderer in obj.GetComponentsInChildren<Renderer>())b.Encapsulate(renderer.bounds);
 Debug.Log("TRAILVERIFY: bounds "+b.ToString("F5")+" width "+obs.widthMetres+" depth "+(obs.widthMetres*img.height/img.width));
 if(b.min.y<-.0001f||Mathf.Max(b.max.x,-b.min.x)>obs.widthMetres*.5f||Mathf.Max(b.max.z,-b.min.z)>obs.widthMetres*img.height/img.width*.5f)throw new System.Exception("Model outside target");
 EditorSceneManager.OpenScene("Assets/CampPreview.unity");
 Debug.Log("TRAILVERIFY: passed");
 }
}

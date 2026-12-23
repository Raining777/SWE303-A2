using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using Vuforia;
using System.IO;
public static class PrepareTrail {
 [MenuItem("Trail/Configure live scene")]
 public static void Run(){
 const string image="Assets/Resources/ForestTrail.jpg";
 var imp=(TextureImporter)AssetImporter.GetAtPath(image);
 imp.isReadable=true;imp.textureCompression=TextureImporterCompression.Uncompressed;imp.mipmapEnabled=false;imp.npotScale=TextureImporterNPOTScale.None;imp.maxTextureSize=2048;imp.SaveAndReimport();
 var texture=Resources.Load<Texture2D>("ForestTrail");
 var cfg=VuforiaConfiguration.Instance;
 if(!AssetDatabase.Contains(cfg)) { AssetDatabase.CreateAsset(cfg,"Assets/Resources/VuforiaConfiguration.asset"); }
 var secret=File.ReadAllText("UserSettings/TrailAR.license").Trim();
 cfg.Vuforia.LicenseKey=secret;
 cfg.PlayMode.PlayModeType=PlayModeType.WEBCAM;
 EditorUtility.SetDirty(cfg);AssetDatabase.SaveAssets();
 var sc=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
 var go=new GameObject("ARCamera",typeof(Camera),typeof(AudioListener));go.tag="MainCamera";var c=go.GetComponent<Camera>();c.nearClipPlane=.01f;c.farClipPlane=100f;c.allowHDR=false;c.backgroundColor=Color.black;c.clearFlags=CameraClearFlags.SolidColor;c.depth=1;
 go.AddComponent<VuforiaBehaviour>();
 var observer=go.AddComponent<ForestObserver>();observer.campPrefab=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/TrailCamp.prefab");observer.widthMetres=.15f;
 var sun=new GameObject("Sun",typeof(Light));sun.GetComponent<Light>().type=LightType.Directional;sun.transform.rotation=Quaternion.Euler(49,-32,0);sun.GetComponent<Light>().intensity=1.25f;
 const string scene="Assets/ForestLive.unity";
 EditorSceneManager.SaveScene(sc,scene);
 EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene(scene,true),new EditorBuildSettingsScene("Assets/CampPreview.unity",false)};
 AssetDatabase.SaveAssets();
 Debug.Log("TRAILCHECK "+AssetDatabase.GetAssetPath(cfg)+" config="+(cfg.Vuforia.LicenseKey==secret)+" image="+texture.width+"x"+texture.height+" readable="+texture.isReadable+" prefab="+(observer.campPrefab!=null));
 EditorSceneManager.OpenScene("Assets/CampPreview.unity");
 }
}
